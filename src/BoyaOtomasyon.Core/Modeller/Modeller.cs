namespace BoyaOtomasyon.Core.Modeller;

public class Kullanici
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string KullaniciAdi { get; set; } = "";
}

public class IslemSonucu
{
    public bool Basarili { get; set; }
    public string Mesaj { get; set; } = "";
}

public class Marka
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
}

public class AracModeli
{
    public int Id { get; set; }
    public int MarkaId { get; set; }
    public string Ad { get; set; } = "";
    public int BaslangicYili { get; set; }
    public int BitisYili { get; set; }
}

public class Renk
{
    public string Kaynak { get; set; } = "";
    /// <summary>Formül bu koda ait değil, yalnızca renk adına bakılarak üretilen genel örnektir.</summary>
    public bool FormulAdaGore { get; set; }

    public bool OrnekFormulVar
    {
        get { return Id > 0 || FormulAdaGore; }
    }
    public int Id { get; set; }
    public string Kod { get; set; } = "";
    public string Ad { get; set; } = "";

    /// <summary>Ekran önizlemesi için yaklaşık renk, örn. #FFFFFF.</summary>
    public string HexRenk { get; set; } = "";
}

/// <summary>Karışımın yapılacağı boya sistemi, örn. Standox Standoblue.</summary>
public class BoyaMarkasi
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";

    public override string ToString()
    {
        return Ad;
    }
}

public class KarisimSatiri
{
    /// <summary>Üreticinin ürün numarası, örn. MIX 151 veya DX701.</summary>
    public string UrunNumarasi { get; set; } = "";
    public string UrunAdi { get; set; } = "";
    public decimal Gram { get; set; }
}

public sealed class KodEslesmesi
{
    public string Kod { get; init; } = "";
    public string Renk { get; init; } = "";
    public string Marka { get; init; } = "";
    public string Model { get; init; } = "";
    public int IlkYil { get; init; }
    public int SonYil { get; init; }
    public string ModelEtiketi
    {
        get { return Model.Length == 0 ? "Marka geneli" : Model; }
    }
    public string Yillar
    {
        get { return IlkYil == SonYil ? IlkYil.ToString() : IlkYil + "–" + SonYil; }
    }
}
