using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

internal partial class RenkTanimaForm
{
    private readonly LabelControl lblArac = new LabelControl();
    private readonly SimpleButton btnAc = new SimpleButton();
    private readonly SimpleButton btnOrtala = new SimpleButton();
    private readonly SimpleButton btnBul = new SimpleButton();
    private readonly PanelControl onizleme = new PanelControl();
    private readonly GridControl grdGruplar = new GridControl();
    private readonly GridView gvwGruplar = new GridView();
    private readonly GridControl grdOneriler = new GridControl();
    private readonly GridView gvwOneriler = new GridView();
    private readonly SimpleButton btnKullan = new SimpleButton();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _fotograf?.Dispose();
            _fotograf = null;
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Fotoğraftan renk tanıma";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1040, 672);
        MinimumSize = new Size(992, 640);
        ShowInTaskbar = false;

        LabelControl baslik = new LabelControl();
        baslik.Text = Text;
        baslik.Location = new Point(24, 24);
        Tema.Etiket(baslik, Tema.Baslik, Tema.Murekkep);
        lblArac.AutoSizeMode = LabelAutoSizeMode.None;
        lblArac.Location = new Point(408, 24);
        lblArac.Size = new Size(608, 36);
        lblArac.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblArac.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
        lblArac.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        Tema.Etiket(lblArac, Tema.GovdeKalin, Tema.Soluk);

        btnAc.Text = "Fotoğraf aç";
        btnAc.Location = new Point(24, 76);
        btnAc.Size = new Size(136, 36);
        btnAc.TabIndex = 0;
        btnAc.Click += FotografAc;
        btnOrtala.Text = "Ortayı seç";
        btnOrtala.Location = new Point(176, 76);
        btnOrtala.Size = new Size(120, 36);
        btnOrtala.TabIndex = 1;
        btnOrtala.Click += OrtayiSec;
        btnBul.Text = "Renkleri bul";
        btnBul.Location = new Point(312, 76);
        btnBul.Size = new Size(136, 36);
        btnBul.TabIndex = 2;
        btnBul.Click += RenkleriBul;

        LabelControl ipucu = new LabelControl();
        ipucu.Text = "Kaportada yansıma olmayan bir alanı sürükleyerek seçin.";
        ipucu.Location = new Point(24, 128);
        Tema.Etiket(ipucu, Tema.Govde, Tema.Soluk);
        onizleme.Location = new Point(24, 152);
        onizleme.Size = new Size(512, 444);
        onizleme.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        onizleme.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        onizleme.Appearance.BackColor = Tema.Kagit;
        onizleme.Appearance.Options.UseBackColor = true;
        onizleme.TabStop = false;
        onizleme.Paint += FotografiCiz;
        onizleme.Resize += OnizlemeBoyutuDegisti;
        onizleme.MouseDown += SecimeBasla;
        onizleme.MouseMove += SecimiSurukle;
        onizleme.MouseUp += SecimiBitir;
        onizleme.MouseCaptureChanged += YakalamaDegisti;

        LabelControl gruplar = new LabelControl();
        gruplar.Text = "Fotoğraftaki renkler";
        gruplar.Location = new Point(552, 76);
        gruplar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Tema.Etiket(gruplar, Tema.Bolum, Tema.Murekkep);
        grdGruplar.Location = new Point(552, 108);
        grdGruplar.Size = new Size(464, 164);
        grdGruplar.Anchor = gruplar.Anchor;
        grdGruplar.TabIndex = 3;
        TabloyuHazirla(grdGruplar, gvwGruplar);
        gvwGruplar.Columns.AddVisible("Aile", "Renk ailesi").Width = 254;
        var pay = gvwGruplar.Columns.AddVisible("Oran", "Pay");
        pay.Width = 120;
        pay.DisplayFormat.FormatType = FormatType.Numeric;
        pay.DisplayFormat.FormatString = "P1";
        gvwGruplar.FocusedRowChanged += GrupDegisti;
        gvwGruplar.CustomDrawEmptyForeground += BosGruplariCiz;

        LabelControl oneriler = new LabelControl();
        oneriler.Text = "Önerilen boya kodları";
        oneriler.Location = new Point(552, 288);
        oneriler.Anchor = gruplar.Anchor;
        Tema.Etiket(oneriler, Tema.Bolum, Tema.Murekkep);
        grdOneriler.Location = new Point(552, 320);
        grdOneriler.Size = new Size(464, 276);
        grdOneriler.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        grdOneriler.TabIndex = 4;
        TabloyuHazirla(grdOneriler, gvwOneriler);
        var kod = gvwOneriler.Columns.AddVisible("Kod", "Kod");
        kod.Width = 106;
        kod.AppearanceCell.Font = Tema.Kod;
        kod.AppearanceCell.Options.UseFont = true;
        var ad = gvwOneriler.Columns.AddVisible("Ad", "Ad");
        ad.Width = 160;
        var cokSatir = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
        grdOneriler.RepositoryItems.Add(cokSatir);
        ad.ColumnEdit = cokSatir;
        kod.ColumnEdit = cokSatir;
        gvwOneriler.Columns.AddVisible("Dayanak", "Dayanak").Width = 114;
        gvwOneriler.OptionsView.RowAutoHeight = true;
        gvwOneriler.Appearance.Row.TextOptions.WordWrap = WordWrap.Wrap;
        gvwOneriler.CustomDrawEmptyForeground += BosOnerileriCiz;
        gvwOneriler.DoubleClick += OneriyeCiftTiklandi;

        LabelControl uyari = new LabelControl();
        uyari.Text = "Tahmindir. Araç etiketinden ve kartelayla doğrulayın.";
        uyari.Location = new Point(24, 620);
        uyari.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Tema.Etiket(uyari, Tema.GovdeKalin, Tema.Uyari);
        btnKullan.Text = "Kodu kullan";
        btnKullan.Location = new Point(744, 612);
        btnKullan.Size = new Size(144, 36);
        btnKullan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnKullan.TabIndex = 5;
        btnKullan.Click += KoduKullan;
        Tema.BirincilDugme(btnKullan);
        SimpleButton vazgec = new SimpleButton();
        vazgec.Text = "Vazgeç";
        vazgec.Location = new Point(904, 612);
        vazgec.Size = new Size(112, 36);
        vazgec.Anchor = btnKullan.Anchor;
        vazgec.TabIndex = 6;
        vazgec.DialogResult = DialogResult.Cancel;
        AcceptButton = btnKullan;
        CancelButton = vazgec;
        Controls.AddRange(new Control[] { baslik, lblArac, btnAc, btnOrtala, btnBul, ipucu, onizleme,
            gruplar, grdGruplar, oneriler, grdOneriler, uyari, btnKullan, vazgec });
        ResumeLayout(false);
        PerformLayout();
    }

    private void TabloyuHazirla(GridControl tablo, GridView gorunum)
    {
        tablo.MainView = gorunum;
        gorunum.GridControl = tablo;
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsBehavior.AutoPopulateColumns = false;
        gorunum.OptionsCustomization.AllowSort = false;
        gorunum.OptionsCustomization.AllowFilter = false;
        gorunum.OptionsMenu.EnableColumnMenu = false;
        gorunum.Columns.AddVisible("HexRenk", "Renk").Width = 68;
        gorunum.CustomDrawCell += RenkKutusunuCiz;
    }
}
