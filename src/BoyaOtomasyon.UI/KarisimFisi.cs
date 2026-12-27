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
        "Gramlar eğitim amaçlı örnektir; gerçek boya karışımında kullanılmaz.";

    private readonly HesapKaydi _kayit;
    private readonly PrintingSystem _sistem;
    private readonly PrintableComponentLink _baglanti;

    /// <param name="tablo">Bileşenleri gösteren tablo; fişe ekrandaki sütunlarıyla basılır.</param>
    public KarisimFisi(HesapKaydi kayit, GridControl tablo)
    {
        _kayit = kayit;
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
        float y = SatirYaz(e.Graph, 0, "Boya Karışım Fişi", 16f, DXFontStyle.Bold);
        y = SatirYaz(e.Graph, y + 6, "Tarih: " + _kayit.Tarih.ToString("dd.MM.yyyy HH:mm"), 10f, DXFontStyle.Regular);
        y = SatirYaz(e.Graph, y, "Araç: " + _kayit.Arac, 10f, DXFontStyle.Regular);
        y = SatirYaz(e.Graph, y, "Renk: " + _kayit.Renk, 10f, DXFontStyle.Regular);
        y = SatirYaz(e.Graph, y, "Boya markası: " + _kayit.BoyaMarkasi, 10f, DXFontStyle.Regular);
        y = SatirYaz(e.Graph, y, "Miktar: " + _kayit.Litre.ToString("0.##") + " litre", 10f, DXFontStyle.Regular);
        SatirYaz(e.Graph, y, " ", 6f, DXFontStyle.Regular);
    }

    private void AltBilgiCiz(object? sender, CreateAreaEventArgs e)
    {
        float y = SatirYaz(e.Graph, 8, "Toplam: " + _kayit.ToplamGram.ToString("N1") + " g", 12f, DXFontStyle.Bold);
        SatirYaz(e.Graph, y + 6, Uyari, 9f, DXFontStyle.Italic);
    }

    /// <summary>Tam genişlikte bir satır yazar ve sonraki satırın başlayacağı yüksekliği döner.</summary>
    private static float SatirYaz(BrickGraphics grafik, float y, string metin, float punto, DXFontStyle stil)
    {
        grafik.Font = new DXFont("Segoe UI", punto, stil);
        grafik.BackColor = Color.Transparent;
        grafik.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
        float yukseklik = grafik.MeasureString(metin).Height * 1.2f;
        RectangleF alan = new RectangleF(0, y, grafik.ClientPageSize.Width, yukseklik);
        grafik.DrawString(metin, Color.Black, alan, BorderSide.None);
        return y + yukseklik;
    }
}