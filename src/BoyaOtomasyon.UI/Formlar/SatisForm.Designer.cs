using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BoyaOtomasyon.UI.Formlar;

partial class SatisForm
{
    private readonly LabelControl lblBaslik = new LabelControl();
    private readonly LabelControl lblBilgi = new LabelControl();
    private readonly PanelControl pnlSatis = new PanelControl();
    private readonly LabelControl lblMusteri = new LabelControl();
    private readonly LookUpEdit lkpMusteri = new LookUpEdit();
    private readonly SimpleButton btnMusteriler = new SimpleButton();
    private readonly LabelControl lblMaliyet = new LabelControl();
    private readonly LabelControl lblMaliyetTutar = new LabelControl();
    private readonly LabelControl lblKar = new LabelControl();
    private readonly TextEdit txtKar = new TextEdit();
    private readonly LabelControl lblKdv = new LabelControl();
    private readonly TextEdit txtKdv = new TextEdit();
    private readonly LabelControl lblFiyat = new LabelControl();
    private readonly TextEdit txtFiyat = new TextEdit();
    private readonly CheckEdit chkStok = new CheckEdit();
    private readonly LabelControl lblUyari = new LabelControl();
    private readonly SimpleButton btnKaydet = new SimpleButton();
    private readonly SimpleButton btnVazgec = new SimpleButton();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(544, 548);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        Text = "Satış";

        lblBaslik.Text = "Satışı kaydet";
        lblBaslik.Location = new Point(24, 20);
        lblBilgi.AutoSizeMode = LabelAutoSizeMode.None;
        lblBilgi.Location = new Point(24, 58);
        lblBilgi.Size = new Size(496, 40);

        pnlSatis.Location = new Point(24, 108);
        pnlSatis.Size = new Size(496, 360);
        pnlSatis.TabIndex = 0;

        lblMusteri.Text = "Müşteri (isteğe bağlı)";
        lblMusteri.Location = new Point(16, 12);
        lkpMusteri.Properties.AutoHeight = false;
        lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo("Plaka", 90, "Plaka"));
        lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", 160, "Müşteri"));
        lkpMusteri.Properties.ValueMember = "Id";
        lkpMusteri.Properties.DisplayMember = "Plaka";
        lkpMusteri.Properties.NullText = "Plaka seçin";
        lkpMusteri.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
        lkpMusteri.Properties.SearchMode = SearchMode.AutoFilter;
        lkpMusteri.Location = new Point(16, 34);
        lkpMusteri.Size = new Size(320, 32);
        lkpMusteri.TabIndex = 0;
        btnMusteriler.Text = "Müşteriler";
        btnMusteriler.Location = new Point(352, 34);
        btnMusteriler.Size = new Size(128, 32);
        btnMusteriler.TabIndex = 1;
        btnMusteriler.Click += btnMusteriler_Click;

        lblMaliyet.Text = "Maliyet (KDV hariç)";
        lblMaliyet.Location = new Point(16, 84);
        lblMaliyetTutar.Location = new Point(16, 108);
        lblKar.Text = "Kâr (%)";
        lblKar.Location = new Point(208, 84);
        AlanHazirla(txtKar, new Point(208, 106), 128, 2, 4);
        txtKar.EditValueChanged += Oran_EditValueChanged;
        lblKdv.Text = "KDV (%)";
        lblKdv.Location = new Point(352, 84);
        AlanHazirla(txtKdv, new Point(352, 106), 128, 3, 3);
        txtKdv.EditValueChanged += Oran_EditValueChanged;

        lblFiyat.Text = "Satış fiyatı (KDV dahil, TL)";
        lblFiyat.Location = new Point(16, 156);
        AlanHazirla(txtFiyat, new Point(16, 178), 464, 4, 8);

        chkStok.Properties.Caption = "Boyaları stoktan düş";
        chkStok.Location = new Point(14, 226);
        chkStok.Size = new Size(464, 24);
        chkStok.TabIndex = 5;
        lblUyari.AutoSizeMode = LabelAutoSizeMode.None;
        lblUyari.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblUyari.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
        lblUyari.Location = new Point(16, 258);
        lblUyari.Size = new Size(464, 96);

        btnKaydet.Text = "Satışı kaydet";
        btnKaydet.Location = new Point(24, 488);
        btnKaydet.Size = new Size(152, 36);
        btnKaydet.TabIndex = 1;
        btnKaydet.Click += btnKaydet_Click;
        btnVazgec.Text = "Vazgeç";
        btnVazgec.Location = new Point(400, 488);
        btnVazgec.Size = new Size(120, 36);
        btnVazgec.TabIndex = 2;
        btnVazgec.DialogResult = DialogResult.Cancel;

        pnlSatis.Controls.AddRange(new Control[] { lblMusteri, lkpMusteri, btnMusteriler, lblMaliyet, lblMaliyetTutar,
            lblKar, txtKar, lblKdv, txtKdv, lblFiyat, txtFiyat, chkStok, lblUyari });
        Controls.AddRange(new Control[] { lblBaslik, lblBilgi, pnlSatis, btnKaydet, btnVazgec });
        AcceptButton = btnKaydet;
        CancelButton = btnVazgec;
        ResumeLayout(false);
        PerformLayout();
    }

    private static void AlanHazirla(TextEdit alan, Point yer, int en, int sira, int tamBasamak)
    {
        OndalikAlan.Hazirla(alan.Properties, tamBasamak, 2);
        alan.Properties.AutoHeight = false;
        alan.Location = yer;
        alan.Size = new Size(en, 32);
        alan.TabIndex = sira;
    }
}