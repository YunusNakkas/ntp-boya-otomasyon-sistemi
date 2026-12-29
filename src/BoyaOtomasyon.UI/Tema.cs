using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI;

/// <summary>
/// Ortak görünüm. Zemin bilerek nötr gridir: renkli zemin, yanındaki boya renginin yanlış algılanmasına yol açar.
/// </summary>
public static class Tema
{
    public static readonly Color Zemin = Color.FromArgb(238, 239, 240);
    public static readonly Color Kagit = Color.White;
    public static readonly Color Murekkep = Color.FromArgb(32, 35, 38);
    public static readonly Color Soluk = Color.FromArgb(92, 97, 102);
    public static readonly Color Cizgi = Color.FromArgb(208, 211, 213);
    public static readonly Color Secim = Color.FromArgb(221, 232, 237);
    public static readonly Color Vurgu = Color.FromArgb(15, 92, 122);
    public static readonly Color Uyari = Color.FromArgb(138, 75, 0);
    public static readonly Color Hata = Color.FromArgb(168, 32, 38);

    public static readonly Font Govde = new Font("Segoe UI", 9.75F);
    public static readonly Font GovdeKalin = new Font("Segoe UI Semibold", 9.75F);
    public static readonly Font Bolum = new Font("Bahnschrift SemiBold", 13F);
    public static readonly Font Baslik = new Font("Bahnschrift SemiBold", 20F);
    public static readonly Font Kod = new Font("Bahnschrift SemiBold", 10.5F);
    public static readonly Font BuyukKod = new Font("Bahnschrift SemiBold", 28F);

    public static readonly Icon Simge = SimgeyiYukle();

    /// <summary>İlk form oluşturulmadan önce bir kez çağrılır.</summary>
    public static void Uygula()
    {
        UserLookAndFeel.Default.SetSkinStyle("WXI");
        WindowsFormsSettings.DefaultFont = Govde;
        WindowsFormsSettings.SetAccentColor(Vurgu);
    }

    /// <summary>Forma simgeyi ve nötr zemini verir; InitializeComponent'ten hemen sonra çağrılır.</summary>
    public static void FormuHazirla(XtraForm form)
    {
        form.IconOptions.Icon = Simge;
        form.Appearance.BackColor = Zemin;
        form.Appearance.Options.UseBackColor = true;
    }

    /// <summary>Alanları gruplayan beyaz, yuvarlak köşeli kart.</summary>
    public static void Yuzey(PanelControl panel)
    {
        Yuzey(panel, Kagit);
    }

    /// <summary>Verilen renkte yuvarlak köşeli kart.</summary>
    public static void Yuzey(PanelControl panel, Color renk)
    {
        // WXI kabuğu çerçeveli panelde zemin rengini yok sayar; bu yüzden köşeler ve çerçeve ayrıca çizilir.
        panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        panel.Appearance.BackColor = renk;
        panel.Appearance.Options.UseBackColor = true;
        panel.Paint += Yuzey_Paint;
        panel.Resize += Yuzey_Resize;
    }

    private static void Yuzey_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not PanelControl panel)
        {
            return;
        }
        int cap = panel.LogicalToDeviceUnits(16);
        Rectangle alan = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
        using GraphicsPath kart = new GraphicsPath();
        kart.AddArc(alan.Left, alan.Top, cap, cap, 180, 90);
        kart.AddArc(alan.Right - cap, alan.Top, cap, cap, 270, 90);
        kart.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        kart.AddArc(alan.Left, alan.Bottom - cap, cap, cap, 90, 90);
        kart.CloseFigure();
        using Region koseler = new Region(panel.ClientRectangle);
        koseler.Exclude(kart);
        using SolidBrush zemin = new SolidBrush(Zemin);
        e.Graphics.FillRegion(zemin, koseler);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using Pen kalem = new Pen(panel.Appearance.BackColor == Kagit ? Cizgi : panel.Appearance.BackColor);
        e.Graphics.DrawPath(kalem, kart);
    }
    /// <summary>Boyut değişince eski çerçevenin izi kalmasın.</summary>
    private static void Yuzey_Resize(object? sender, EventArgs e)
    {
        if (sender is PanelControl panel)
        {
            panel.Invalidate();
        }
    }

    /// <summary>Ekranın asıl işini yapan düğme. Her ekranda en fazla bir tane bulunur.</summary>
    public static void BirincilDugme(SimpleButton dugme)
    {
        DugmeBoya(dugme.AppearanceHovered, Color.FromArgb(19, 110, 146), Color.White);
        DugmeBoya(dugme.AppearancePressed, Color.FromArgb(10, 70, 94), Color.White);
        dugme.EnabledChanged += BirincilDugme_EnabledChanged;
        BirincilDugme_EnabledChanged(dugme, EventArgs.Empty);
    }

    /// <summary>Kabuk, verilen zemin rengini pasif düğmede de kullanır; pasifken rengi kaldırıp kabuğun soluk görünümüne bırakır.</summary>
    private static void BirincilDugme_EnabledChanged(object? sender, EventArgs e)
    {
        if (sender is SimpleButton dugme)
        {
            if (dugme.Enabled)
            {
                DugmeBoya(dugme.Appearance, Vurgu, Color.White);
            }
            else
            {
                dugme.Appearance.Reset();
            }
        }
    }

    /// <summary>Koyu sol menüdeki düğme. Simge, Windows'un simge yazı tipinden çizilir.</summary>
    public static void MenuDugmesi(SimpleButton dugme, string simge)
    {
        dugme.ImageOptions.Image = SimgeCiz(simge, dugme.LogicalToDeviceUnits(20));
        dugme.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft;
        dugme.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        dugme.ImageOptions.ImageToTextIndent = dugme.LogicalToDeviceUnits(12);
        dugme.Padding = new Padding(dugme.LogicalToDeviceUnits(8), 0, 0, 0);
        DugmeBoya(dugme.AppearanceHovered, Color.FromArgb(58, 63, 68), Color.White);
        DugmeBoya(dugme.AppearancePressed, Color.FromArgb(46, 50, 54), Color.White);
        MenuSecimi(dugme, false);
    }

    /// <summary>Açık sayfanın menü düğmesini vurgular.</summary>
    public static void MenuSecimi(SimpleButton dugme, bool secili)
    {
        DugmeBoya(dugme.Appearance, secili ? Vurgu : Murekkep, secili ? Color.White : Cizgi);
        foreach (AppearanceObject gorunum in new[] { dugme.Appearance, dugme.AppearanceHovered, dugme.AppearancePressed })
        {
            gorunum.TextOptions.HAlignment = HorzAlignment.Near;
            gorunum.Options.UseTextOptions = true;
        }
    }

    private static Bitmap SimgeCiz(string simge, int kenar)
    {
        using Font aday = new Font("Segoe Fluent Icons", 10F);
        string aile = aday.Name == "Segoe Fluent Icons" ? aday.Name : "Segoe MDL2 Assets";
        Bitmap resim = new Bitmap(kenar, kenar);
        using Graphics cizim = Graphics.FromImage(resim);
        cizim.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using Font yazi = new Font(aile, kenar * 0.8F, GraphicsUnit.Pixel);
        using StringFormat bicim = new StringFormat(StringFormat.GenericTypographic);
        bicim.Alignment = StringAlignment.Center;
        bicim.LineAlignment = StringAlignment.Center;
        cizim.DrawString(simge, yazi, Brushes.White, new RectangleF(0, 0, kenar, kenar), bicim);
        return resim;
    }
    public static void Etiket(LabelControl etiket, Font font, Color renk)
    {
        etiket.Appearance.Font = font;
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
    }

    /// <summary>Salt okunur listelerin ortak görünümü. Sütunlar eklendikten sonra çağrılır.</summary>
    public static void Tablo(GridView gorunum)
    {
        gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.FocusRectStyle = DrawFocusRectStyle.None;
        gorunum.RowHeight = 32;

        gorunum.Appearance.HeaderPanel.Font = GovdeKalin;
        gorunum.Appearance.HeaderPanel.ForeColor = Soluk;
        gorunum.Appearance.HeaderPanel.Options.UseFont = true;
        gorunum.Appearance.HeaderPanel.Options.UseForeColor = true;
        SatirBoya(gorunum.Appearance.FocusedRow);
        SatirBoya(gorunum.Appearance.HideSelectionRow);

        // Fiş ve PDF aynı tabloyu basar; kabuğun gri kutulu baskı stili yerine ekrandaki sade görünüm kullanılır.
        gorunum.OptionsPrint.PrintVertLines = false;
        gorunum.AppearancePrint.HeaderPanel.Font = GovdeKalin;
        gorunum.AppearancePrint.HeaderPanel.ForeColor = Soluk;
        gorunum.AppearancePrint.HeaderPanel.BackColor = Kagit;
        gorunum.AppearancePrint.HeaderPanel.BorderColor = Cizgi;
        gorunum.AppearancePrint.HeaderPanel.Options.UseFont = true;
        gorunum.AppearancePrint.HeaderPanel.Options.UseForeColor = true;
        gorunum.AppearancePrint.HeaderPanel.Options.UseBackColor = true;
        gorunum.AppearancePrint.HeaderPanel.Options.UseBorderColor = true;
        gorunum.AppearancePrint.Lines.BackColor = Cizgi;
        gorunum.AppearancePrint.Lines.Options.UseBackColor = true;

        foreach (GridColumn sutun in gorunum.Columns)
        {
            if (sutun.DisplayFormat.FormatType == FormatType.Numeric)
            {
                sutun.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
            }
        }
    }

    /// <summary>Boş tablonun ortasına ne yapılacağını yazar; CustomDrawEmptyForeground içinden çağrılır.</summary>
    public static void BosTabloMesaji(CustomDrawEventArgs e, string mesaj)
    {
        using StringFormat bicim = new StringFormat();
        bicim.Alignment = StringAlignment.Center;
        bicim.LineAlignment = StringAlignment.Center;
        e.Cache.DrawString(mesaj, Govde, e.Cache.GetSolidBrush(Soluk), e.Bounds, bicim);
        e.Handled = true;
    }

    /// <summary>Uygulama adını ve simgeyi taşıyan koyu üst şerit.</summary>
    public static void UstSerit(PanelControl serit, LabelControl uygulamaAdi)
    {
        serit.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        serit.Appearance.BackColor = Murekkep;
        serit.Appearance.Options.UseBackColor = true;
        using (Icon simge = new Icon(Simge, serit.LogicalToDeviceUnits(new Size(32, 32))))
        {
            uygulamaAdi.ImageOptions.Image = simge.ToBitmap();
        }
        uygulamaAdi.AutoSizeMode = LabelAutoSizeMode.None;
        uygulamaAdi.ImageAlignToText = ImageAlignToText.LeftCenter;
        uygulamaAdi.Text = "Boya Otomasyon Sistemi";
        Etiket(uygulamaAdi, Bolum, Color.White);
    }

    private static void SatirBoya(AppearanceObject gorunum)
    {
        gorunum.BackColor = Secim;
        gorunum.ForeColor = Murekkep;
        gorunum.Options.UseBackColor = true;
        gorunum.Options.UseForeColor = true;
    }

    private static void DugmeBoya(AppearanceObject gorunum, Color zemin, Color yazi)
    {
        gorunum.BackColor = zemin;
        gorunum.ForeColor = yazi;
        gorunum.Font = GovdeKalin;
        gorunum.Options.UseBackColor = true;
        gorunum.Options.UseForeColor = true;
        gorunum.Options.UseFont = true;
    }

    private static Icon SimgeyiYukle()
    {
        using Stream? akis = typeof(Tema).Assembly.GetManifestResourceStream("BoyaOtomasyon.UI.Simge.ico");
        if (akis == null)
        {
            return SystemIcons.Application;
        }
        return new Icon(akis);
    }
}