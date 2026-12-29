using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

partial class ParolaDegistirForm
{
    private readonly TextEdit mevcut = new TextEdit();
    private readonly TextEdit yeni = new TextEdit();
    private readonly TextEdit tekrar = new TextEdit();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(464, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        Text = "Parola değiştir";

        var baslik = new LabelControl();
        baslik.Text = Text;
        baslik.Location = new Point(24, 24);
        Tema.Etiket(baslik, Tema.Baslik, Tema.Murekkep);
        var panel = new PanelControl();
        panel.Location = new Point(24, 76);
        panel.Size = new Size(416, 300);
        Tema.Yuzey(panel);
        AlanEkle(panel, mevcut, "Mevcut parola", 0);
        AlanEkle(panel, yeni, "Yeni parola (en az " + KullaniciServisi.EnAzParolaUzunlugu + " karakter)", 1);
        AlanEkle(panel, tekrar, "Yeni parola (tekrar)", 2);

        var kaydet = new SimpleButton();
        kaydet.Text = "Parolayı değiştir";
        kaydet.Location = new Point(24, 240);
        kaydet.Size = new Size(176, 36);
        kaydet.TabIndex = 3;
        kaydet.Click += Kaydet;
        Tema.BirincilDugme(kaydet);
        var vazgec = new SimpleButton();
        vazgec.Text = "Vazgeç";
        vazgec.Location = new Point(216, 240);
        vazgec.Size = new Size(176, 36);
        vazgec.TabIndex = 4;
        vazgec.DialogResult = DialogResult.Cancel;
        panel.Controls.Add(kaydet);
        panel.Controls.Add(vazgec);
        Controls.Add(panel);
        Controls.Add(baslik);
        AcceptButton = kaydet;
        CancelButton = vazgec;
        ResumeLayout(false);
        PerformLayout();
    }

    private static void AlanEkle(PanelControl panel, TextEdit alan, string metin, int sira)
    {
        var etiket = new LabelControl();
        etiket.Text = metin;
        etiket.Location = new Point(24, 24 + sira * 72);
        Tema.Etiket(etiket, Tema.GovdeKalin, Tema.Murekkep);
        alan.Properties.UseSystemPasswordChar = true;
        alan.Properties.MaxLength = 100;
        alan.Properties.AutoHeight = false;
        alan.Size = new Size(368, 32);
        alan.Location = new Point(24, 48 + sira * 72);
        alan.TabIndex = sira;
        panel.Controls.Add(etiket);
        panel.Controls.Add(alan);
    }
}
