using System.Globalization;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;

namespace BoyaOtomasyon.UI;

internal static class OtomatikYedek
{
    private const string OnEk = "otomatik-";

    internal static void Alin(string dosya, DateTime gun)
    {
        try
        {
            if (!File.Exists(dosya) || new FileInfo(dosya).Length == 0)
            {
                return;
            }

            string klasor = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(dosya))!, "yedekler");
            Directory.CreateDirectory(klasor);
            string ad = OnEk + gun.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ".db";
            string hedef = Path.Combine(klasor, ad);
            if (!File.Exists(hedef))
            {
                var servis = new YedekServisi(new Veritabani(dosya));
                if (!servis.Yedekle(hedef).Basarili)
                {
                    return;
                }
            }

            // Elle alınan yedekler ve geri yükleme öncesi koruma dosyaları korunur.
            var dosyalar = new List<string>();
            foreach (string yol in Directory.EnumerateFiles(klasor, OnEk + "*.db"))
            {
                string tarih = Path.GetFileNameWithoutExtension(yol).Substring(OnEk.Length);
                if (DateTime.TryParseExact(tarih, "yyyyMMdd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out _))
                {
                    dosyalar.Add(yol);
                }
            }
            dosyalar.Sort(StringComparer.Ordinal);
            for (int i = 0; i < dosyalar.Count - 7; i++)
            {
                File.Delete(dosyalar[i]);
            }
        }
        catch (Exception)
        {
            // Yedekleme hatası uygulamanın açılmasını engellememeli.
        }
    }
}
