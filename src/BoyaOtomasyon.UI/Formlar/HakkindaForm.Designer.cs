using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

partial class HakkindaForm
{
    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        ClientSize = new Size(536, 276);
        Text = "Hakkında";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ShowInTaskbar = false;
        MaximizeBox = false;
        MinimizeBox = false;
        var baslik = new LabelControl();
        baslik.Location = new Point(24, 24);
        baslik.Text = Application.ProductName;
        Tema.Etiket(baslik, Tema.Baslik, Tema.Murekkep);
        var surum = new LabelControl();
        surum.Location = new Point(24, 68);
        surum.Text = "Sürüm " + typeof(HakkindaForm).Assembly.GetName().Version?.ToString(3);
        Tema.Etiket(surum, Tema.Govde, Tema.Soluk);
        var uyari = new LabelControl();
        uyari.Location = new Point(24, 116);
        uyari.Text = "Örnek formülleri gerçek boya karışımında kullanmayın.";
        Tema.Etiket(uyari, Tema.GovdeKalin, Tema.Uyari);
        var haklar = new LabelControl();
        haklar.Location = new Point(24, 152);
        haklar.Text = "Marka adları ve ticari markalar ilgili sahiplerine aittir.";
        Tema.Etiket(haklar, Tema.Govde, Tema.Murekkep);

        var klasor = new SimpleButton();
        klasor.Location = new Point(24, 216);
        klasor.Size = new Size(192, 36);
        klasor.Text = "Veri klasörünü aç";
        klasor.Click += KlasoruAc;
        var kapat = new SimpleButton();
        kapat.Location = new Point(400, 216);
        kapat.Size = new Size(112, 36);
        kapat.Text = "Kapat";
        kapat.DialogResult = DialogResult.Cancel;
        Tema.BirincilDugme(kapat);
        CancelButton = kapat;
        AcceptButton = kapat;
        Controls.AddRange(new Control[] { baslik, surum, uyari, haklar, klasor, kapat });
        ResumeLayout(false);
        PerformLayout();
    }
}
