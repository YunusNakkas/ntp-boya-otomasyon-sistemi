using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

partial class MusterilerForm
{
    private readonly SimpleButton kapat = new SimpleButton();
    private readonly TextEdit arama = new TextEdit();
    private readonly GridControl aracTablosu = new GridControl();
    private readonly GridView araclar = new GridView();
    private readonly GridControl satisTablosu = new GridControl();
    private readonly GridView gecmis = new GridView();
    private readonly LabelControl gecmisBasligi = new LabelControl();
    private readonly SimpleButton yeni = new SimpleButton();
    private readonly SimpleButton ekArac = new SimpleButton();
    private readonly SimpleButton duzenle = new SimpleButton();
    private readonly SimpleButton sil = new SimpleButton();
    private readonly SimpleButton ac = new SimpleButton();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(984, 628);
        MinimumSize = new Size(984, 570);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Müşteriler ve araçlar";
        var baslik = new LabelControl { Text = Text, Location = new Point(24, 24) };
        Tema.Etiket(baslik, Tema.Baslik, Tema.Murekkep);
        arama.Properties.AutoHeight = false;
        arama.Properties.NullValuePrompt = "Plaka, ad veya telefon ara";
        arama.SetBounds(24, 78, 350, 32);
        arama.TabIndex = 0;
        arama.EditValueChanged += Ara;
        Dugme(yeni, "Yeni müşteri", 390, 150, 1, Duzenle);
        Dugme(ekArac, "Müşteriye araç ekle", 556, 164, 2, Duzenle);
        Dugme(duzenle, "Düzenle", 736, 112, 3, Duzenle);
        Dugme(sil, "Sil", 864, 96, 4, Sil);

        Tablo(aracTablosu, araclar, 128, 202, 5);
        aracTablosu.Anchor |= AnchorStyles.Top;
        araclar.Columns.AddVisible("Plaka", "Plaka").Width = 122;
        araclar.Columns.AddVisible("AdSoyad", "Müşteri").Width = 182;
        araclar.Columns.AddVisible("Telefon", "Telefon").Width = 144;
        araclar.Columns.AddVisible("Marka", "Marka").Width = 128;
        araclar.Columns.AddVisible("Model", "Model").Width = 140;
        var yil = araclar.Columns.AddVisible("Yil", "Yıl");
        yil.Width = 65;
        yil.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        yil.DisplayFormat.FormatString = "0;-0;''";
        araclar.Columns.AddVisible("RenkKodu", "Renk kodu").Width = 106;
        araclar.FocusedRowChanged += SecimDegisti;
        araclar.CustomDrawEmptyForeground += AracBos;

        gecmisBasligi.Location = new Point(24, 346);
        gecmisBasligi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Tema.Etiket(gecmisBasligi, Tema.Bolum, Tema.Murekkep);
        Tablo(satisTablosu, gecmis, 376, 176, 6);
        var tarih = gecmis.Columns.AddVisible("Tarih", "Tarih");
        tarih.Width = 160;
        tarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        gecmis.Columns.AddVisible("Renk", "Renk").Width = 246;
        gecmis.Columns.AddVisible("BoyaMarkasi", "Boya markası").Width = 186;
        gecmis.Columns.AddVisible("Litre", "Litre").Width = 86;
        var fiyat = gecmis.Columns.AddVisible("Fiyat", "Satış (TL)");
        fiyat.Width = 128;
        fiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        fiyat.DisplayFormat.FormatString = "n2";
        gecmis.Columns.AddVisible("Durum", "Durum").Width = 100;
        gecmis.CustomDrawEmptyForeground += SatisBos;

        ac.Text = "Ana ekranda aç";
        ac.SetBounds(666, 568, 166, 36);
        ac.TabIndex = 7;
        ac.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        ac.Click += AracAc;
        Tema.BirincilDugme(ac);
        kapat.Text = "Kapat";
        kapat.DialogResult = DialogResult.Cancel;
        kapat.SetBounds(848, 568, 112, 36);
        kapat.Anchor = ac.Anchor;
        kapat.TabIndex = 8;
        AcceptButton = ac;
        CancelButton = kapat;
        Controls.AddRange(new Control[] { baslik, arama, aracTablosu, gecmisBasligi, satisTablosu, ac, kapat });
        Load += Ara;
        ResumeLayout(false);
        PerformLayout();
    }

    private void Dugme(SimpleButton dugme, string metin, int x, int genislik, int sira, EventHandler olay)
    {
        dugme.Text = metin;
        dugme.SetBounds(x, 76, genislik, 36);
        dugme.TabIndex = sira;
        dugme.Click += olay;
        Controls.Add(dugme);
    }

    private static void Tablo(GridControl tablo, GridView liste, int y, int boy, int sira)
    {
        tablo.SetBounds(24, y, 936, boy);
        tablo.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        tablo.TabIndex = sira;
        tablo.MainView = liste;
        liste.GridControl = tablo;
        liste.OptionsBehavior.Editable = false;
        liste.OptionsBehavior.AutoPopulateColumns = false;
        liste.OptionsMenu.EnableColumnMenu = false;
        liste.OptionsCustomization.AllowFilter = false;
    }
}

partial class AracKaydiForm
{
    private readonly TextEdit ad = new TextEdit();
    private readonly TextEdit telefon = new TextEdit();
    private readonly TextEdit plaka = new TextEdit();
    private readonly TextEdit marka = new TextEdit();
    private readonly TextEdit model = new TextEdit();
    private readonly TextEdit yil = new TextEdit();
    private readonly TextEdit kod = new TextEdit();
    private readonly TextEdit notlar = new TextEdit();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(600, 492);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = MaximizeBox = false;
        Text = _arac.Id != 0 ? "Aracı düzenle" : _arac.MusteriId == 0 ? "Yeni müşteri" : "Müşteriye araç ekle";
        var baslik = new LabelControl { Text = Text, Location = new Point(24, 24) };
        Tema.Etiket(baslik, Tema.Baslik, Tema.Murekkep);
        var panel = new PanelControl();
        panel.SetBounds(24, 76, 552, 316);
        Tema.Yuzey(panel);
        Alan(panel, ad, "Ad soyad", 0, 100);
        Alan(panel, telefon, "Telefon", 1, 30);
        Alan(panel, plaka, "Plaka", 2, 40);
        Alan(panel, kod, "Renk kodu", 3, 30);
        Alan(panel, marka, "Marka", 4, 80);
        Alan(panel, model, "Model", 5, 80);
        Alan(panel, yil, "Yıl", 6, 4);
        Alan(panel, notlar, "Açıklama", 7, 250);
        var bilgi = new LabelControl { Location = new Point(24, 404) };
        bilgi.Text = "Ad ve telefon aynı müşterinin tüm araçlarında ortaktır.";
        Tema.Etiket(bilgi, Tema.Govde, Tema.Soluk);
        var kaydet = new SimpleButton { Text = "Kaydet", TabIndex = 1 };
        kaydet.SetBounds(296, 432, 140, 36);
        kaydet.Click += Kaydet;
        Tema.BirincilDugme(kaydet);
        var vazgec = new SimpleButton { Text = "Vazgeç", DialogResult = DialogResult.Cancel, TabIndex = 2 };
        vazgec.SetBounds(452, 432, 124, 36);
        AcceptButton = kaydet;
        CancelButton = vazgec;
        Controls.AddRange(new Control[] { baslik, panel, bilgi, kaydet, vazgec });
        ResumeLayout(false);
        PerformLayout();
    }

    private static void Alan(PanelControl panel, TextEdit alan, string ad, int sira, int uzunluk)
    {
        int x = 24 + sira % 2 * 260;
        int y = 24 + sira / 2 * 72;
        var etiket = new LabelControl { Text = ad, Location = new Point(x, y) };
        Tema.Etiket(etiket, Tema.Govde, Tema.Soluk);
        alan.Properties.AutoHeight = false;
        alan.Properties.MaxLength = uzunluk;
        alan.SetBounds(x, y + 24, 244, 32);
        alan.TabIndex = sira;
        panel.Controls.Add(etiket);
        panel.Controls.Add(alan);
    }
}
