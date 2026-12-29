namespace BoyaOtomasyon.UI.Formlar;

partial class UyeOlForm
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
        lblAdSoyad = new DevExpress.XtraEditors.LabelControl();
        txtAdSoyad = new DevExpress.XtraEditors.TextEdit();
        lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        lblParola = new DevExpress.XtraEditors.LabelControl();
        txtParola = new DevExpress.XtraEditors.TextEdit();
        lblParolaTekrar = new DevExpress.XtraEditors.LabelControl();
        txtParolaTekrar = new DevExpress.XtraEditors.TextEdit();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnVazgec = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtParolaTekrar.Properties).BeginInit();
        SuspendLayout();
        var baslik = new DevExpress.XtraEditors.LabelControl();
        baslik.Text = "Üye ol";
        baslik.Location = new Point(24, 24);
        Tema.Etiket(baslik, Tema.Baslik, Tema.Murekkep);
        var panel = new DevExpress.XtraEditors.PanelControl();
        panel.Location = new Point(24, 76);
        panel.Size = new Size(416, 372);
        panel.TabIndex = 0;
        Tema.Yuzey(panel);
        Tema.BirincilDugme(btnKaydet);
        //
        // lblAdSoyad
        //
        Tema.Etiket(lblAdSoyad, Tema.GovdeKalin, Tema.Murekkep);
        lblAdSoyad.Location = new Point(24, 24);
        lblAdSoyad.Name = "lblAdSoyad";
        lblAdSoyad.TabIndex = 0;
        lblAdSoyad.Text = "Ad soyad";
        //
        // txtAdSoyad
        //
        txtAdSoyad.Properties.AutoHeight = false;
        txtAdSoyad.Location = new Point(24, 48);
        txtAdSoyad.Name = "txtAdSoyad";
        txtAdSoyad.Properties.MaxLength = 100;
        txtAdSoyad.Size = new System.Drawing.Size(368, 32);
        txtAdSoyad.TabIndex = 1;
        //
        // lblKullaniciAdi
        //
        Tema.Etiket(lblKullaniciAdi, Tema.GovdeKalin, Tema.Murekkep);
        lblKullaniciAdi.Location = new Point(24, 96);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.TabIndex = 2;
        lblKullaniciAdi.Text = "Kullanıcı adı";
        //
        // txtKullaniciAdi
        //
        txtKullaniciAdi.Properties.AutoHeight = false;
        txtKullaniciAdi.Location = new Point(24, 120);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Properties.MaxLength = 50;
        txtKullaniciAdi.Size = new System.Drawing.Size(368, 32);
        txtKullaniciAdi.TabIndex = 3;
        //
        // lblParola
        //
        Tema.Etiket(lblParola, Tema.GovdeKalin, Tema.Murekkep);
        lblParola.Location = new Point(24, 168);
        lblParola.Name = "lblParola";
        lblParola.TabIndex = 4;
        lblParola.Text = "Parola (en az 6 karakter)";
        //
        // txtParola
        //
        txtParola.Properties.AutoHeight = false;
        txtParola.Location = new Point(24, 192);
        txtParola.Name = "txtParola";
        txtParola.Properties.MaxLength = 100;
        txtParola.Properties.UseSystemPasswordChar = true;
        txtParola.Size = new System.Drawing.Size(368, 32);
        txtParola.TabIndex = 5;
        //
        // lblParolaTekrar
        //
        Tema.Etiket(lblParolaTekrar, Tema.GovdeKalin, Tema.Murekkep);
        lblParolaTekrar.Location = new Point(24, 240);
        lblParolaTekrar.Name = "lblParolaTekrar";
        lblParolaTekrar.TabIndex = 6;
        lblParolaTekrar.Text = "Parola (tekrar)";
        //
        // txtParolaTekrar
        //
        txtParolaTekrar.Properties.AutoHeight = false;
        txtParolaTekrar.Location = new Point(24, 264);
        txtParolaTekrar.Name = "txtParolaTekrar";
        txtParolaTekrar.Properties.MaxLength = 100;
        txtParolaTekrar.Properties.UseSystemPasswordChar = true;
        txtParolaTekrar.Size = new System.Drawing.Size(368, 32);
        txtParolaTekrar.TabIndex = 7;
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(24, 312);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new System.Drawing.Size(176, 36);
        btnKaydet.TabIndex = 8;
        btnKaydet.Text = "Üye Ol";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnVazgec
        //
        btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnVazgec.Location = new Point(216, 312);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new System.Drawing.Size(176, 36);
        btnVazgec.TabIndex = 9;
        btnVazgec.Text = "Vazgeç";
        //
        // UyeOlForm
        //
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        CancelButton = btnVazgec;
        ClientSize = new Size(464, 472);
        panel.Controls.Add(lblAdSoyad);
        panel.Controls.Add(txtAdSoyad);
        panel.Controls.Add(lblKullaniciAdi);
        panel.Controls.Add(txtKullaniciAdi);
        panel.Controls.Add(lblParola);
        panel.Controls.Add(txtParola);
        panel.Controls.Add(lblParolaTekrar);
        panel.Controls.Add(txtParolaTekrar);
        panel.Controls.Add(btnKaydet);
        panel.Controls.Add(btnVazgec);
        Controls.Add(baslik);
        Controls.Add(panel);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UyeOlForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Üye Ol";
        ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtParola.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtParolaTekrar.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.LabelControl lblAdSoyad;
    private DevExpress.XtraEditors.TextEdit txtAdSoyad;
    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
    private DevExpress.XtraEditors.LabelControl lblParola;
    private DevExpress.XtraEditors.TextEdit txtParola;
    private DevExpress.XtraEditors.LabelControl lblParolaTekrar;
    private DevExpress.XtraEditors.TextEdit txtParolaTekrar;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnVazgec;
}
