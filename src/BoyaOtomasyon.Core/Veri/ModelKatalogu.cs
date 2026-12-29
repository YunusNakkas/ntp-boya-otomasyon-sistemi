using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Veri;

internal static class ModelKatalogu
{
    // Adından rengi anlaşılmayan ve kayıtlı tarifi olmayan kodlar (çift renkler, STARDUST gibi adlar) yüklenmez.
    // @Marka|Model|İlk yıl|Son yıl|Kaynak satırını kod|ad|ilk yıl|son yıl izler.
    public static void Yukle(SqliteConnection baglanti, SqliteTransaction islem)
    {
        using Stream kaynak = typeof(ModelKatalogu).Assembly.GetManifestResourceStream("Katalog.txt")
            ?? throw new InvalidDataException("Renk kataloğu bulunamadı.");
        using StreamReader okuyucu = new StreamReader(kaynak);
        using SqliteCommand ekle = baglanti.CreateCommand();
        ekle.Transaction = islem;
        ekle.CommandText = @"INSERT INTO ModelRenkleri (ModelId, Kod, Ad, IlkYil, SonYil, Kaynak)
                             VALUES ($model, $kod, $ad, $ilk, $son, $kaynak)";
        SqliteParameter model = ekle.Parameters.Add("$model", SqliteType.Integer);
        SqliteParameter kod = ekle.Parameters.Add("$kod", SqliteType.Text);
        SqliteParameter ad = ekle.Parameters.Add("$ad", SqliteType.Text);
        SqliteParameter ilk = ekle.Parameters.Add("$ilk", SqliteType.Integer);
        SqliteParameter son = ekle.Parameters.Add("$son", SqliteType.Integer);
        SqliteParameter adres = ekle.Parameters.Add("$kaynak", SqliteType.Text);
        ekle.Prepare();
        using SqliteCommand tarif = baglanti.CreateCommand();
        tarif.Transaction = islem;
        tarif.CommandText = @"SELECT EXISTS (SELECT 1 FROM Renkler r
                                JOIN AracModelleri a ON a.MarkaId = r.MarkaId
                                WHERE a.Id = $model AND r.Kod = $kod
                                  AND r.BaslangicYili <= $ilk AND r.BitisYili >= $son)";
        string? satir;
        while ((satir = okuyucu.ReadLine()) != null)
        {
            string[] alan = satir.Split('|');
            if (satir.StartsWith('@'))
            {
                model.Value = ModelId(baglanti, islem, alan[0].Substring(1), alan[1],
                    int.Parse(alan[2]), int.Parse(alan[3]));
                adres.Value = alan[4];
                continue;
            }
            kod.Value = alan[0];
            ad.Value = alan[1];
            ilk.Value = int.Parse(alan[2]);
            son.Value = int.Parse(alan[3]);
            if (!AdaGoreFormul.Var(alan[1]))
            {
                tarif.Parameters.Clear();
                tarif.Parameters.AddWithValue("$model", model.Value);
                tarif.Parameters.AddWithValue("$kod", alan[0]);
                tarif.Parameters.AddWithValue("$ilk", ilk.Value);
                tarif.Parameters.AddWithValue("$son", son.Value);
                if (Convert.ToInt64(tarif.ExecuteScalar()) == 0)
                {
                    continue;
                }
            }
            ekle.ExecuteNonQuery();
        }
    }

    private static long ModelId(SqliteConnection baglanti, SqliteTransaction islem,
        string marka, string model, int ilk, int son)
    {
        Veritabani.Calistir(baglanti, islem,
            "INSERT INTO Markalar (Ad) VALUES ($marka) ON CONFLICT(Ad) DO NOTHING",
            ("$marka", marka));
        Veritabani.Calistir(baglanti, islem,
            @"INSERT INTO AracModelleri (MarkaId, Ad, BaslangicYili, BitisYili)
              SELECT Id, $model, $ilk, $son FROM Markalar WHERE Ad = $marka
              ON CONFLICT(MarkaId, Ad) DO NOTHING",
            ("$marka", marka), ("$model", model), ("$ilk", ilk), ("$son", son));
        using SqliteCommand bul = baglanti.CreateCommand();
        bul.Transaction = islem;
        bul.CommandText = @"SELECT a.Id FROM AracModelleri a JOIN Markalar m ON a.MarkaId = m.Id
                            WHERE m.Ad = $marka AND a.Ad = $model";
        bul.Parameters.AddWithValue("$marka", marka);
        bul.Parameters.AddWithValue("$model", model);
        return Convert.ToInt64(bul.ExecuteScalar());
    }
}
