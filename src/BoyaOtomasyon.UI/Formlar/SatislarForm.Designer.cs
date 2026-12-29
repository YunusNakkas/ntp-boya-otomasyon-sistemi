using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

partial class SatislarForm
{
    private readonly SimpleButton kapat = new SimpleButton();
    private readonly DateEdit ilk = new DateEdit();
    private readonly DateEdit son = new DateEdit();
    private readonly GridControl tablo = new GridControl();
    private readonly GridView liste = new GridView();
    private readonly LabelControl durum = new LabelControl();
    private readonly LabelControl toplam = new LabelControl();
    private readonly LabelControl maliyet = new LabelControl();
    private readonly LabelControl kar = new LabelControl();
    private readonly SimpleButton excel = new SimpleButton();
    private readonly SimpleButton iptal = new SimpleButton();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1080, 620);
        MinimumSize = new Size(870, 490);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Satışlar";
        var baslik = new LabelControl { Text = Text, Location = new Point(24, 24) };
        Tema.Etiket(baslik, Tema.Baslik, Tema.Murekkep);
        TarihAlani(ilk, "Başlangıç", 24, 0);
        TarihAlani(son, "Bitiş", 216, 1);
        durum.Location = new Point(408, 106);
        Tema.Etiket(durum, Tema.Govde, Tema.Soluk);

        tablo.SetBounds(24, 148, 1032, 292);
        tablo.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
        tablo.TabIndex = 2;
        tablo.MainView = liste;
        liste.GridControl = tablo;
        liste.OptionsBehavior.Editable = false;
        liste.OptionsBehavior.AutoPopulateColumns = false;
        liste.OptionsView.ColumnAutoWidth = false;
        liste.OptionsMenu.EnableColumnMenu = false;
        liste.OptionsCustomization.AllowFilter = false;
        liste.OptionsCustomization.AllowGroup = false;
        var tarih = liste.Columns.AddVisible("Tarih", "Tarih");
        tarih.Width = 148;
        tarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        liste.Columns.AddVisible("Durum", "Durum").Width = 84;
        liste.Columns.AddVisible("Plaka", "Plaka").Width = 112;
        liste.Columns.AddVisible("Musteri", "Müşteri").Width = 168;
        ParaSutunu("Fiyat", "Satış (TL)");
        ParaSutunu("Maliyet", "Maliyet (TL)");
        ParaSutunu("Kar", "Kâr (TL)");
        liste.Columns.AddVisible("KdvOrani", "KDV (%)").Width = 90;
        liste.Columns.AddVisible("Renk", "Renk").Width = 240;
        liste.Columns.AddVisible("Arac", "Araç").Width = 210;
        liste.Columns.AddVisible("BoyaMarkasi", "Boya markası").Width = 180;
        liste.Columns.AddVisible("Litre", "Litre").Width = 80;
        liste.FocusedRowChanged += SecimDegisti;
        liste.CustomDrawEmptyForeground += ListeBos;

        var panel = new PanelControl();
        panel.SetBounds(24, 456, 1032, 88);
        panel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        Tema.Yuzey(panel);
        Tutar(panel, toplam, "Satış (KDV dahil)", 24);
        Tutar(panel, maliyet, "Maliyet (KDV hariç)", 282);
        Tutar(panel, kar, "Kâr (KDV hariç)", 540);

        iptal.Text = "Satışı iptal et";
        iptal.SetBounds(24, 560, 152, 36);
        iptal.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        iptal.TabIndex = 3;
        iptal.Click += IptalEt;
        var aciklama = new LabelControl { Text = "İptaller toplamlara dahil edilmez." };
        aciklama.Location = new Point(192, 568);
        aciklama.Anchor = iptal.Anchor;
        Tema.Etiket(aciklama, Tema.Govde, Tema.Soluk);
        excel.Text = "Excel'e aktar";
        excel.SetBounds(770, 560, 158, 36);
        excel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        excel.TabIndex = 4;
        excel.Click += Aktar;
        Tema.BirincilDugme(excel);
        kapat.Text = "Kapat";
        kapat.DialogResult = DialogResult.Cancel;
        kapat.SetBounds(944, 560, 112, 36);
        kapat.Anchor = excel.Anchor;
        kapat.TabIndex = 5;
        CancelButton = kapat;
        Controls.AddRange(new Control[] { baslik, durum, tablo, panel, iptal, aciklama, excel, kapat });
        Load += TarihDegisti;
        ResumeLayout(false);
        PerformLayout();
    }

    private void TarihAlani(DateEdit alan, string metin, int x, int sira)
    {
        var etiket = new LabelControl { Text = metin, Location = new Point(x, 76) };
        Tema.Etiket(etiket, Tema.Govde, Tema.Soluk);
        alan.Properties.AutoHeight = false;
        alan.SetBounds(x, 100, 176, 32);
        alan.TabIndex = sira;
        Controls.Add(etiket);
        Controls.Add(alan);
    }

    private void ParaSutunu(string ad, string baslik)
    {
        var sutun = liste.Columns.AddVisible(ad, baslik);
        sutun.Width = 130;
        sutun.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        sutun.DisplayFormat.FormatString = "n2";
    }

    private static void Tutar(PanelControl panel, LabelControl alan, string baslik, int x)
    {
        var etiket = new LabelControl { Text = baslik, Location = new Point(x, 16) };
        Tema.Etiket(etiket, Tema.Govde, Tema.Soluk);
        alan.Location = new Point(x, 42);
        Tema.Etiket(alan, Tema.Bolum, Tema.Murekkep);
        panel.Controls.Add(etiket);
        panel.Controls.Add(alan);
    }
}
