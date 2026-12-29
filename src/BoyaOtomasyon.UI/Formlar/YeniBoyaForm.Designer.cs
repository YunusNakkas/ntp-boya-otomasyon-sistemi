using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

partial class YeniBoyaForm
{
    private readonly LabelControl lblBaslik = new LabelControl();
    private readonly LabelControl lblMarka = new LabelControl();
    private readonly LabelControl lblNumara = new LabelControl();
    private readonly TextEdit txtNumara = new TextEdit();
    private readonly LabelControl lblAd = new LabelControl();
    private readonly TextEdit txtAd = new TextEdit();
    private readonly LabelControl lblGram = new LabelControl();
    private readonly TextEdit txtGram = new TextEdit();
    private readonly LabelControl lblFiyat = new LabelControl();
    private readonly TextEdit txtFiyat = new TextEdit();
    private readonly LabelControl lblUyari = new LabelControl();
    private readonly TextEdit txtUyari = new TextEdit();
    private readonly SimpleButton btnEkle = new SimpleButton();
    private readonly SimpleButton btnVazgec = new SimpleButton();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(480, 304);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        Text = "Yeni boya";

        lblBaslik.Text = "Yeni boya";
        lblBaslik.Location = new Point(24, 20);
        lblMarka.Location = new Point(24, 60);
        AlanHazirla(lblNumara, "Boya no", txtNumara, 24, 92, 136, 0);
        AlanHazirla(lblAd, "Boya adı", txtAd, 176, 92, 280, 1);
        AlanHazirla(lblGram, "Stok (g)", txtGram, 24, 164, 136, 2);
        AlanHazirla(lblFiyat, "Kilo fiyatı (TL)", txtFiyat, 176, 164, 132, 3);
        AlanHazirla(lblUyari, "Uyarı sınırı (g)", txtUyari, 324, 164, 132, 4);
        txtNumara.Properties.MaxLength = StokServisi.EnUzunNumara;
        txtAd.Properties.MaxLength = StokServisi.EnUzunAd;
        OndalikAlan.Hazirla(txtGram.Properties, 8, 2);
        OndalikAlan.Hazirla(txtFiyat.Properties, 7, 2);
        OndalikAlan.Hazirla(txtUyari.Properties, 8, 2);
        txtFiyat.ToolTip = "KDV hariç alış fiyatı";

        btnEkle.Text = "Boyayı ekle";
        btnEkle.Location = new Point(24, 244);
        btnEkle.Size = new Size(152, 36);
        btnEkle.TabIndex = 5;
        btnEkle.Click += btnEkle_Click;
        btnVazgec.Text = "Vazgeç";
        btnVazgec.Location = new Point(336, 244);
        btnVazgec.Size = new Size(120, 36);
        btnVazgec.TabIndex = 6;
        btnVazgec.DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[] { lblBaslik, lblMarka, btnEkle, btnVazgec });
        AcceptButton = btnEkle;
        CancelButton = btnVazgec;
        ResumeLayout(false);
        PerformLayout();
    }

    private void AlanHazirla(LabelControl etiket, string metin, TextEdit alan, int x, int y, int en, int sira)
    {
        etiket.Text = metin;
        etiket.Location = new Point(x, y);
        alan.Properties.AutoHeight = false;
        alan.Location = new Point(x, y + 22);
        alan.Size = new Size(en, 32);
        alan.TabIndex = sira;
        Controls.Add(etiket);
        Controls.Add(alan);
    }
}