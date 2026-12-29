using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;

namespace BoyaOtomasyon.UI.Formlar;

/// <summary>Açılış sayfası: ayın satışı ve kârı, en çok satılan renkler, son satışlar ve azalan boyalar.</summary>
public partial class OzetForm : XtraForm, ISayfa
{
    private readonly OzetServisi _ozetServisi;

    public event EventHandler? KarisimIstendi;
    public event EventHandler? StokIstendi;

    public OzetForm(OzetServisi ozetServisi)
    {
        _ozetServisi = ozetServisi;
        InitializeComponent();
        GorunumuUygula();
    }

    private void GorunumuUygula()
    {
        Tema.FormuHazirla(this);
        Tema.Etiket(lblBaslik, Tema.Baslik, Tema.Murekkep);
        Tema.Etiket(lblGunlerBos, Tema.Govde, Tema.Soluk);
        Tema.BirincilDugme(btnKarisim);
        KartGorunumu(pnlSatis, lblSatis, lblSatisDeger, lblSatisNot, true);
        KartGorunumu(pnlKar, lblKar, lblKarDeger, lblKarNot, false);
        KartGorunumu(pnlAdet, lblAdet, lblAdetDeger, lblAdetNot, false);
        KartGorunumu(pnlStok, lblStok, lblStokDeger, lblStokNot, false);
        foreach (PanelControl panel in new[] { pnlGunler, pnlRenkler, pnlSonSatislar, pnlAzalan })
        {
            Tema.Yuzey(panel);
        }
        foreach (LabelControl baslik in new[] { lblGunler, lblRenkler, lblSonSatislar, lblAzalan })
        {
            Tema.Etiket(baslik, Tema.Bolum, Tema.Murekkep);
        }
        Tema.Tablo(gvwSatislar);
        Tema.Tablo(gvwAzalan);
        colNumara.AppearanceCell.Font = Tema.Kod;
        colNumara.AppearanceCell.Options.UseFont = true;
        GrafigiHazirla();
    }

    private static void KartGorunumu(PanelControl kart, LabelControl ad, LabelControl deger, LabelControl not, bool vurgulu)
    {
        Tema.Yuzey(kart, vurgulu ? Tema.Vurgu : Tema.Kagit);
        Color soluk = vurgulu ? Color.White : Tema.Soluk;
        Tema.Etiket(ad, Tema.Govde, soluk);
        Tema.Etiket(deger, Tema.Baslik, vurgulu ? Color.White : Tema.Murekkep);
        Tema.Etiket(not, Tema.Govde, soluk);
    }

    private void GrafigiHazirla()
    {
        Series seri = new Series("Satış", ViewType.Bar);
        seri.ArgumentScaleType = ScaleType.DateTime;
        seri.ArgumentDataMember = "Gun";
        seri.ValueDataMembers.AddRange("Tutar");
        seri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
        seri.ToolTipPointPattern = "{A:d MMMM}: {V:N2} TL";
        SideBySideBarSeriesView cubuk = (SideBySideBarSeriesView)seri.View;
        cubuk.Color = Tema.Vurgu;
        cubuk.FillStyle.FillMode = FillMode.Solid;
        cubuk.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
        cubuk.BarWidth = 0.6;
        grfGunler.Series.Add(seri);
        grfGunler.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        grfGunler.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
        grfGunler.ToolTipEnabled = DevExpress.Utils.DefaultBoolean.True;
        grfGunler.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.False;
        grfGunler.BackColor = Tema.Kagit;
        // Kapatılmazsa küçük pencerede gün sayıları gizlenir.
        grfGunler.AutoLayout = false;
        grfGunler.Padding.All = 0;

        XYDiagram diyagram = (XYDiagram)grfGunler.Diagram;
        diyagram.DefaultPane.BorderVisible = false;
        diyagram.DefaultPane.BackColor = Tema.Kagit;
        diyagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
        diyagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Day;
        diyagram.AxisX.DateTimeScaleOptions.AutoGrid = false;
        diyagram.AxisX.DateTimeScaleOptions.GridSpacing = 3;
        diyagram.AxisX.Label.TextPattern = "{A:%d}";
        diyagram.AxisX.Color = Tema.Cizgi;
        diyagram.AxisX.WholeRange.AutoSideMargins = false;
        diyagram.AxisX.WholeRange.SideMarginsValue = 0.6;
        diyagram.AxisY.Label.TextPattern = "{V:#,0}";
        diyagram.AxisY.GridLines.Color = Tema.Zemin;
        diyagram.AxisY.Interlaced = false;
        diyagram.AxisY.Color = Tema.Kagit;
        diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = true;
        foreach (Axis eksen in new Axis[] { diyagram.AxisX, diyagram.AxisY })
        {
            eksen.Tickmarks.Visible = false;
            eksen.Tickmarks.MinorVisible = false;
            eksen.Label.TextColor = Tema.Soluk;
        }
    }

    public void SayfaOlarakHazirla()
    {
    }

    public bool Ayrilabilir()
    {
        return true;
    }

    public void Yenile()
    {
        DateTime bugun = DateTime.Today;
        Ozet ozet = _ozetServisi.Getir(bugun);
        lblBaslik.Text = bugun.ToString("MMMM yyyy") + " özeti";

        lblSatisDeger.Text = ozet.Satis.ToString("N2") + " TL";
        lblSatisNot.Text = ozet.OncekiAySatis > 0
            ? "Geçen ay " + ozet.OncekiAySatis.ToString("N2") + " TL"
            : "Geçen ay satış yok";
        lblKarDeger.Text = ozet.Kar.ToString("N2") + " TL";
        lblAdetDeger.Text = ozet.Adet.ToString();
        lblAdetNot.Text = ozet.Adet > 0 ? "Ortalama " + (ozet.Satis / ozet.Adet).ToString("N2") + " TL" : "Bu ay satış yok";
        int azalan = ozet.AzalanBoyalar.Count;
        lblStokDeger.Text = azalan.ToString();
        lblStokNot.Text = azalan > 0 ? "Uyarı sınırının altında" : "Bütün boyalar yeterli";
        Tema.Etiket(lblStokDeger, Tema.Baslik, azalan > 0 ? Tema.Hata : Tema.Murekkep);

        // Boş ayda grafik anlamsız bir eksen göstermesin.
        grfGunler.Visible = ozet.Satis > 0;
        lblGunlerBos.Visible = ozet.Satis == 0;
        grfGunler.DataSource = ozet.Gunler;
        renkPaylari.Goster(ozet.Renkler);
        grdSatislar.DataSource = ozet.SonSatislar;
        grdAzalan.DataSource = ozet.AzalanBoyalar;
    }

    private void gvwSatislar_CustomDrawEmptyForeground(object? sender, CustomDrawEventArgs e)
    {
        Tema.BosTabloMesaji(e, "Satış yok. Karışım hesaplayıp Satışı kaydet düğmesine basın.");
    }

    private void gvwAzalan_CustomDrawEmptyForeground(object? sender, CustomDrawEventArgs e)
    {
        Tema.BosTabloMesaji(e, "Uyarı sınırına inen boya yok");
    }

    private void btnKarisim_Click(object? sender, EventArgs e)
    {
        KarisimIstendi?.Invoke(this, EventArgs.Empty);
    }

    private void btnStok_Click(object? sender, EventArgs e)
    {
        StokIstendi?.Invoke(this, EventArgs.Empty);
    }
}