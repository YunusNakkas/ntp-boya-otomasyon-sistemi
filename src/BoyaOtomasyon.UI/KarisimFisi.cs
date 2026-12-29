using BoyaOtomasyon.Core.Modeller;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;

namespace BoyaOtomasyon.UI;

/// <summary>Bir hesabın ustaya verilecek fişi: üstte araç ve renk, altta bileşen tablosu ve toplam.</summary>
public class KarisimFisi : IDisposable
{
    private const string Uyari =
        "Örnek formül, gerçek boyada kullanmayın.";

    private readonly HesapKaydi _kayit;
    private readonly Profil? _profil;
    private readonly PrintingSystem _sistem;
    private readonly PrintableComponentLink _baglanti;

    /// <param name="tablo">Bileşenleri gösteren tablo; fişe ekrandaki sütunlarıyla basılır.</param>
    public KarisimFisi(HesapKaydi kayit, GridControl tablo, Profil? profil = null)
    {
        _kayit = kayit;
        _profil = profil;
        _sistem = new PrintingSystem();
        _baglanti = new PrintableComponentLink(_sistem);
        _baglanti.Component = tablo;
        _baglanti.PaperKind = DXPaperKind.A4;
        _baglanti.CreateReportHeaderArea += BaslikCiz;
        _baglanti.CreateReportFooterArea += AltBilgiCiz;
    }

    public void PdfKaydet(string dosyaYolu)
    {
        _baglanti.CreateDocument();
        _baglanti.ExportToPdf(dosyaYolu);
    }

    /// <summary>Yazıcı seçme penceresini açar.</summary>
    public void Yazdir()
    {
        _baglanti.CreateDocument();
        _baglanti.PrintDlg();
    }

    /// <summary>Kayıt penceresinde önerilen ad; renk kodundaki / gibi karakterler - olur.</summary>
    public static string OnerilenDosyaAdi(HesapKaydi kayit)
    {
        string ad = "Karisim-" + kayit.RenkKodu + "-" + kayit.Tarih.ToString("yyyyMMdd-HHmm");
        foreach (char gecersiz in Path.GetInvalidFileNameChars())
        {
            ad = ad.Replace(gecersiz, '-');
        }
        return ad + ".pdf";
    }

    public void Dispose()
    {
        _baglanti.Dispose();
        _sistem.Dispose();
    }

    private void BaslikCiz(object? sender, CreateAreaEventArgs e)
    {
        BrickGraphics g = e.Graph;
        float y = SatirYaz(g, 0, "Boya karışım fişi", Tema.Baslik, Tema.Murekkep);
        y = SatirYaz(g, y, _kayit.Tarih.ToString("dd.MM.yyyy HH:mm"), Tema.Govde, Tema.Soluk);
        if (_profil != null)
        {
            if (!string.IsNullOrWhiteSpace(_profil.BayiAdi))
            {
                y = SatirYaz(g, y + 8, _profil.BayiAdi.Trim(), Tema.Bolum, Tema.Murekkep);
            }

            string yer = string.Join(" / ", new[] { _profil.Il, _profil.Ilce }
                .Where(DoluAlan));
            string iletisim = string.Join("  ·  ", new[] { _profil.Telefon, yer }
                .Where(DoluAlan));
            if (iletisim.Length > 0)
            {
                y = SatirYaz(g, y, iletisim, Tema.Govde, Tema.Soluk);
            }
            if (!string.IsNullOrWhiteSpace(_profil.AdSoyad))
            {
                y = SatirYaz(g, y, "Hazırlayan  " + _profil.AdSoyad.Trim(), Tema.Govde, Tema.Murekkep);
            }
        }
        y = SatirYaz(g, y + 16, _kayit.RenkKodu, Tema.BuyukKod, Tema.Murekkep, Tema.Zemin);
        y = SatirYaz(g, y, _kayit.RenkAdi, Tema.Bolum, Tema.Murekkep, Tema.Zemin);
        y = SatirYaz(g, y + 16, _kayit.Arac, Tema.GovdeKalin, Tema.Murekkep);
        y = SatirYaz(g, y, _kayit.BoyaMarkasi + "  ·  " + _kayit.Litre.ToString("0.##") + " litre",
            Tema.Govde, Tema.Soluk);
        SatirYaz(g, y + 16, "Karışım bileşenleri", Tema.Bolum, Tema.Murekkep);
    }

    private static bool DoluAlan(string deger)
    {
        return !string.IsNullOrWhiteSpace(deger);
    }

    private void AltBilgiCiz(object? sender, CreateAreaEventArgs e)
    {
        float y = SatirYaz(e.Graph, 16, "Toplam  " + _kayit.ToplamGram.ToString("N1") + " g",
            Tema.Baslik, Tema.Murekkep, Tema.Zemin);
        if (_kayit.KendiTarifi)
        {
            SatirYaz(e.Graph, y + 16, "Bayinin kendi tarifiyle hesaplandı.", Tema.GovdeKalin, Tema.Murekkep);
        }
        else
        {
            SatirYaz(e.Graph, y + 16, Uyari, Tema.GovdeKalin, Tema.Uyari);
        }
    }

    private static float SatirYaz(BrickGraphics grafik, float y, string metin, Font font,
        Color renk, Color? zemin = null)
    {
        grafik.Font = new DXFont(font.Name, font.SizeInPoints);
        grafik.BackColor = zemin ?? Tema.Kagit;
        grafik.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
        float genislik = grafik.ClientPageSize.Width;
        float yukseklik = grafik.MeasureString(metin, (int)genislik).Height + 8;
        RectangleF alan = new RectangleF(0, y, genislik, yukseklik);
        grafik.DrawString(metin, renk, alan, BorderSide.None);
        return y + yukseklik;
    }
}
