using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

partial class OzetForm
{
    private readonly LabelControl lblBaslik = new LabelControl();
    private readonly SimpleButton btnKarisim = new SimpleButton();
    private readonly TableLayoutPanel tblKartlar = new TableLayoutPanel();
    private readonly PanelControl pnlSatis = new PanelControl();
    private readonly LabelControl lblSatis = new LabelControl();
    private readonly LabelControl lblSatisDeger = new LabelControl();
    private readonly LabelControl lblSatisNot = new LabelControl();
    private readonly PanelControl pnlKar = new PanelControl();
    private readonly LabelControl lblKar = new LabelControl();
    private readonly LabelControl lblKarDeger = new LabelControl();
    private readonly LabelControl lblKarNot = new LabelControl();
    private readonly PanelControl pnlAdet = new PanelControl();
    private readonly LabelControl lblAdet = new LabelControl();
    private readonly LabelControl lblAdetDeger = new LabelControl();
    private readonly LabelControl lblAdetNot = new LabelControl();
    private readonly PanelControl pnlStok = new PanelControl();
    private readonly LabelControl lblStok = new LabelControl();
    private readonly LabelControl lblStokDeger = new LabelControl();
    private readonly LabelControl lblStokNot = new LabelControl();
    private readonly TableLayoutPanel tblAlt = new TableLayoutPanel();
    private readonly PanelControl pnlGunler = new PanelControl();
    private readonly LabelControl lblGunler = new LabelControl();
    private readonly LabelControl lblGunlerBos = new LabelControl();
    private readonly ChartControl grfGunler = new ChartControl();
    private readonly PanelControl pnlRenkler = new PanelControl();
    private readonly LabelControl lblRenkler = new LabelControl();
    private readonly RenkPayiListesi renkPaylari = new RenkPayiListesi();
    private readonly PanelControl pnlSonSatislar = new PanelControl();
    private readonly LabelControl lblSonSatislar = new LabelControl();
    private readonly GridControl grdSatislar = new GridControl();
    private readonly GridView gvwSatislar = new GridView();
    private readonly PanelControl pnlAzalan = new PanelControl();
    private readonly LabelControl lblAzalan = new LabelControl();
    private readonly SimpleButton btnStok = new SimpleButton();
    private readonly GridControl grdAzalan = new GridControl();
    private readonly GridView gvwAzalan = new GridView();
    private readonly GridColumn colNumara = new GridColumn();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1072, 752);
        Text = "Özet";

        lblBaslik.Location = new Point(24, 20);
        btnKarisim.Text = "Yeni karışım";
        btnKarisim.Location = new Point(908, 20);
        btnKarisim.Size = new Size(140, 36);
        btnKarisim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKarisim.TabIndex = 0;
        btnKarisim.Click += btnKarisim_Click;

        TabloHazirla(tblKartlar, new Rectangle(24, 72, 1024, 108), new float[] { 25, 25, 25, 25 }, new float[] { 100 });
        tblKartlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tblKartlar.TabStop = false;
        KartHazirla(pnlSatis, lblSatis, lblSatisDeger, lblSatisNot, "Bu ayın satışı", "", 0, new Padding(0, 0, 12, 0));
        KartHazirla(pnlKar, lblKar, lblKarDeger, lblKarNot, "Bu ayın kârı", "KDV hariç", 1, new Padding(4, 0, 8, 0));
        KartHazirla(pnlAdet, lblAdet, lblAdetDeger, lblAdetNot, "Satış sayısı", "", 2, new Padding(8, 0, 4, 0));
        KartHazirla(pnlStok, lblStok, lblStokDeger, lblStokNot, "Azalan boya", "", 3, new Padding(12, 0, 0, 0));

        TabloHazirla(tblAlt, new Rectangle(24, 196, 1024, 532), new float[] { 62, 38 }, new float[] { 50, 50 });
        tblAlt.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tblAlt.TabIndex = 1;
        AlanHazirla(pnlGunler, lblGunler, "Günlük satış (TL)", 0, 0, new Padding(0, 0, 8, 8));
        AlanHazirla(pnlRenkler, lblRenkler, "En çok satılan renkler", 1, 0, new Padding(8, 0, 0, 8));
        AlanHazirla(pnlSonSatislar, lblSonSatislar, "Son satışlar", 0, 1, new Padding(0, 8, 8, 0));
        AlanHazirla(pnlAzalan, lblAzalan, "Azalan boyalar", 1, 1, new Padding(8, 8, 0, 0));

        IcineYerlestir(pnlGunler, grfGunler);
        lblGunlerBos.AutoSizeMode = LabelAutoSizeMode.None;
        IcineYerlestir(pnlGunler, lblGunlerBos);
        lblGunlerBos.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblGunlerBos.Text = "Bu ay satış yapılınca günlük tutarlar burada görünür";
        IcineYerlestir(pnlRenkler, renkPaylari);

        gvwSatislar.GridControl = grdSatislar;
        SutunEkle(gvwSatislar, new GridColumn(), "Tarih", "Tarih", 96, "dd.MM HH:mm", false);
        SutunEkle(gvwSatislar, new GridColumn(), "Plaka", "Plaka", 84, "", false);
        SutunEkle(gvwSatislar, new GridColumn(), "Renk", "Renk", 200, "", false);
        SutunEkle(gvwSatislar, new GridColumn(), "Durum", "Durum", 76, "", false);
        SutunEkle(gvwSatislar, new GridColumn(), "Satış (TL)", "Fiyat", 100, "n2", true);
        gvwSatislar.OptionsBehavior.Editable = false;
        gvwSatislar.OptionsMenu.EnableColumnMenu = false;
        gvwSatislar.CustomDrawEmptyForeground += gvwSatislar_CustomDrawEmptyForeground;
        grdSatislar.MainView = gvwSatislar;
        grdSatislar.ViewCollection.Add(gvwSatislar);
        grdSatislar.TabIndex = 0;
        IcineYerlestir(pnlSonSatislar, grdSatislar);

        gvwAzalan.GridControl = grdAzalan;
        SutunEkle(gvwAzalan, colNumara, "Boya no", "UrunNumarasi", 84, "", false);
        SutunEkle(gvwAzalan, new GridColumn(), "Boya adı", "UrunAdi", 150, "", false);
        SutunEkle(gvwAzalan, new GridColumn(), "Stok (g)", "Gram", 84, "#,0.##", true);
        gvwAzalan.OptionsBehavior.Editable = false;
        gvwAzalan.OptionsMenu.EnableColumnMenu = false;
        gvwAzalan.CustomDrawEmptyForeground += gvwAzalan_CustomDrawEmptyForeground;
        grdAzalan.MainView = gvwAzalan;
        grdAzalan.ViewCollection.Add(gvwAzalan);
        grdAzalan.TabIndex = 1;
        IcineYerlestir(pnlAzalan, grdAzalan);
        btnStok.Text = "Stoku aç";
        btnStok.Size = new Size(96, 32);
        btnStok.Location = new Point(pnlAzalan.Width - 112, 10);
        btnStok.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnStok.TabIndex = 0;
        btnStok.Click += btnStok_Click;
        pnlAzalan.Controls.Add(btnStok);

        Controls.Add(lblBaslik);
        Controls.Add(btnKarisim);
        Controls.Add(tblKartlar);
        Controls.Add(tblAlt);
        ResumeLayout(false);
        PerformLayout();
    }

    private static void TabloHazirla(TableLayoutPanel tablo, Rectangle yer, float[] sutunlar, float[] satirlar)
    {
        tablo.Bounds = yer;
        tablo.BackColor = Tema.Zemin;
        tablo.ColumnCount = sutunlar.Length;
        tablo.RowCount = satirlar.Length;
        foreach (float yuzde in sutunlar)
        {
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, yuzde));
        }
        foreach (float yuzde in satirlar)
        {
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, yuzde));
        }
    }

    private void KartHazirla(PanelControl kart, LabelControl ad, LabelControl deger, LabelControl not,
        string baslik, string aciklama, int sutun, Padding bosluk)
    {
        ad.Text = baslik;
        ad.Location = new Point(16, 12);
        deger.Location = new Point(16, 34);
        not.Text = aciklama;
        not.Location = new Point(16, 76);
        kart.Controls.AddRange(new Control[] { ad, deger, not });
        kart.Dock = DockStyle.Fill;
        kart.Margin = bosluk;
        tblKartlar.Controls.Add(kart, sutun, 0);
    }

    private void AlanHazirla(PanelControl alan, LabelControl baslik, string metin, int sutun, int satir, Padding bosluk)
    {
        alan.Size = new Size(400, 250);
        baslik.Text = metin;
        baslik.Location = new Point(16, 14);
        alan.Controls.Add(baslik);
        alan.Dock = DockStyle.Fill;
        alan.Margin = bosluk;
        tblAlt.Controls.Add(alan, sutun, satir);
    }

    private static void IcineYerlestir(PanelControl alan, Control icerik)
    {
        icerik.Bounds = new Rectangle(16, 50, alan.Width - 32, alan.Height - 66);
        icerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        alan.Controls.Add(icerik);
    }

    private static void SutunEkle(GridView gorunum, GridColumn sutun, string baslik, string alan, int en, string bicim, bool sayi)
    {
        sutun.Caption = baslik;
        sutun.FieldName = alan;
        sutun.Width = en;
        if (bicim.Length > 0)
        {
            sutun.DisplayFormat.FormatType = sayi ? DevExpress.Utils.FormatType.Numeric : DevExpress.Utils.FormatType.DateTime;
            sutun.DisplayFormat.FormatString = bicim;
        }
        gorunum.Columns.Add(sutun);
        sutun.VisibleIndex = gorunum.Columns.Count - 1;
    }
}