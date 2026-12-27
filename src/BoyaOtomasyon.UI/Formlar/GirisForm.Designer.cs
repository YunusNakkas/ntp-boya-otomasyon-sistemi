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
        lblBaslik = new DevExpress.XtraEditors.LabelControl();
        lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        lblParola = new DevExpress.XtraEditors.LabelControl();
        txtParola = new DevExpress.XtraEditors.TextEdit();
        btnGiris = new DevExpress.XtraEditors.SimpleButton();
        btnUyeOl = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
        SuspendLayout();
        //
        // lblBaslik
        //
        lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Location = new System.Drawing.Point(40, 30);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Boya Otomasyon Sistemi";
        //
        // lblKullaniciAdi
        //
        lblKullaniciAdi.Location = new System.Drawing.Point(40, 90);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.TabIndex = 1;
        lblKullaniciAdi.Text = "Kullanıcı adı";
        //
        // txtKullaniciAdi
        //
        txtKullaniciAdi.Location = new System.Drawing.Point(40, 110);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Properties.MaxLength = 50;
        txtKullaniciAdi.Size = new System.Drawing.Size(320, 30);
        txtKullaniciAdi.TabIndex = 2;
        //
        // lblParola
        //
        lblParola.Location = new System.Drawing.Point(40, 155);
        lblParola.Name = "lblParola";
        lblParola.TabIndex = 3;
        lblParola.Text = "Parola";
        //
        // txtParola
        //
        txtParola.Location = new System.Drawing.Point(40, 175);
        txtParola.Name = "txtParola";
        txtParola.Properties.MaxLength = 100;
        txtParola.Properties.UseSystemPasswordChar = true;
        txtParola.Size = new System.Drawing.Size(320, 30);
        txtParola.TabIndex = 4;
        //
        // btnGiris
        //
        btnGiris.Location = new System.Drawing.Point(40, 230);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new System.Drawing.Size(152, 36);
        btnGiris.TabIndex = 5;
        btnGiris.Text = "Giriş Yap";
        btnGiris.Click += btnGiris_Click;
        //
        // btnUyeOl
        //
        btnUyeOl.Location = new System.Drawing.Point(208, 230);
        btnUyeOl.Name = "btnUyeOl";
        btnUyeOl.Size = new System.Drawing.Size(152, 36);
        btnUyeOl.TabIndex = 6;
        btnUyeOl.Text = "Üye Ol";
        btnUyeOl.Click += btnUyeOl_Click;
        //
        // GirisForm
        //
        AcceptButton = btnGiris;
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(400, 300);
        Controls.Add(lblBaslik);
        Controls.Add(lblKullaniciAdi);
        Controls.Add(txtKullaniciAdi);
        Controls.Add(lblParola);
        Controls.Add(txtParola);
        Controls.Add(btnGiris);
        Controls.Add(btnUyeOl);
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

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
    private DevExpress.XtraEditors.LabelControl lblParola;
    private DevExpress.XtraEditors.TextEdit txtParola;
    private DevExpress.XtraEditors.SimpleButton btnGiris;
    private DevExpress.XtraEditors.SimpleButton btnUyeOl;
}
