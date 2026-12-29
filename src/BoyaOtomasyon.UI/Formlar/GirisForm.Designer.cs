namespace BoyaOtomasyon.UI.Formlar;

partial class GirisForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        lblParola = new DevExpress.XtraEditors.LabelControl();
        txtParola = new DevExpress.XtraEditors.TextEdit();
        btnGiris = new DevExpress.XtraEditors.SimpleButton();
        btnUyeOl = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
        SuspendLayout();
        var baslik = new DevExpress.XtraEditors.LabelControl();
        baslik.Location = new Point(24, 8);
        baslik.Size = new Size(416, 40);
        var serit = new DevExpress.XtraEditors.PanelControl();
        serit.Dock = DockStyle.Top;
        serit.Size = new Size(464, 56);
        serit.TabIndex = 1;
        Tema.UstSerit(serit, baslik);
        serit.Controls.Add(baslik);
        var panel = new DevExpress.XtraEditors.PanelControl();
        panel.Location = new Point(24, 80);
        panel.Size = new Size(416, 228);
        panel.TabIndex = 0;
        Tema.Yuzey(panel);
        Tema.BirincilDugme(btnGiris);
        // lblKullaniciAdi
        //
        Tema.Etiket(lblKullaniciAdi, Tema.GovdeKalin, Tema.Murekkep);
        lblKullaniciAdi.Location = new Point(24, 24);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.TabIndex = 1;
        lblKullaniciAdi.Text = "Kullanıcı adı";
        //
        // txtKullaniciAdi
        //
        txtKullaniciAdi.Properties.AutoHeight = false;
        txtKullaniciAdi.Location = new Point(24, 48);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Properties.MaxLength = 50;
        txtKullaniciAdi.Size = new System.Drawing.Size(368, 32);
        txtKullaniciAdi.TabIndex = 2;
        //
        // lblParola
        //
        Tema.Etiket(lblParola, Tema.GovdeKalin, Tema.Murekkep);
        lblParola.Location = new Point(24, 96);
        lblParola.Name = "lblParola";
        lblParola.TabIndex = 3;
        lblParola.Text = "Parola";
        //
        // txtParola
        //
        txtParola.Properties.AutoHeight = false;
        txtParola.Location = new Point(24, 120);
        txtParola.Name = "txtParola";
        txtParola.Properties.MaxLength = 100;
        txtParola.Properties.UseSystemPasswordChar = true;
        txtParola.Size = new System.Drawing.Size(368, 32);
        txtParola.TabIndex = 4;
        //
        // btnGiris
        //
        btnGiris.Location = new Point(24, 168);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new System.Drawing.Size(176, 36);
        btnGiris.TabIndex = 5;
        btnGiris.Text = "Giriş Yap";
        btnGiris.Click += btnGiris_Click;
        //
        // btnUyeOl
        //
        btnUyeOl.Location = new Point(216, 168);
        btnUyeOl.Name = "btnUyeOl";
        btnUyeOl.Size = new System.Drawing.Size(176, 36);
        btnUyeOl.TabIndex = 6;
        btnUyeOl.Text = "Üye Ol";
        btnUyeOl.Click += btnUyeOl_Click;
        //
        // GirisForm
        //
        AcceptButton = btnGiris;
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new Size(464, 332);
        panel.Controls.Add(lblKullaniciAdi);
        panel.Controls.Add(txtKullaniciAdi);
        panel.Controls.Add(lblParola);
        panel.Controls.Add(txtParola);
        panel.Controls.Add(btnGiris);
        panel.Controls.Add(btnUyeOl);
        Controls.Add(panel);
        Controls.Add(serit);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "GirisForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Giriş";
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtParola.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
    private DevExpress.XtraEditors.LabelControl lblParola;
    private DevExpress.XtraEditors.TextEdit txtParola;
    private DevExpress.XtraEditors.SimpleButton btnGiris;
    private DevExpress.XtraEditors.SimpleButton btnUyeOl;
}
