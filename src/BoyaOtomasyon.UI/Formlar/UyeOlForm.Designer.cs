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
        //
        // lblAdSoyad
        //
        lblAdSoyad.Location = new System.Drawing.Point(40, 25);
        lblAdSoyad.Name = "lblAdSoyad";
        lblAdSoyad.TabIndex = 0;
        lblAdSoyad.Text = "Ad soyad";
        //
        // txtAdSoyad
        //
        txtAdSoyad.Location = new System.Drawing.Point(40, 45);
        txtAdSoyad.Name = "txtAdSoyad";
        txtAdSoyad.Properties.MaxLength = 100;
        txtAdSoyad.Size = new System.Drawing.Size(320, 30);
        txtAdSoyad.TabIndex = 1;
        //
        // lblKullaniciAdi
        //
        lblKullaniciAdi.Location = new System.Drawing.Point(40, 90);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.TabIndex = 2;
        lblKullaniciAdi.Text = "Kullanıcı adı";
        //
        // txtKullaniciAdi
        //
        txtKullaniciAdi.Location = new System.Drawing.Point(40, 110);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Properties.MaxLength = 50;
        txtKullaniciAdi.Size = new System.Drawing.Size(320, 30);
        txtKullaniciAdi.TabIndex = 3;
        //
        // lblParola
        //
        lblParola.Location = new System.Drawing.Point(40, 155);
        lblParola.Name = "lblParola";
        lblParola.TabIndex = 4;
        lblParola.Text = "Parola (en az 6 karakter)";
        //
        // txtParola
        //
        txtParola.Location = new System.Drawing.Point(40, 175);
        txtParola.Name = "txtParola";
        txtParola.Properties.MaxLength = 100;
        txtParola.Properties.UseSystemPasswordChar = true;
        txtParola.Size = new System.Drawing.Size(320, 30);
        txtParola.TabIndex = 5;
        //
        // lblParolaTekrar
        //
        lblParolaTekrar.Location = new System.Drawing.Point(40, 220);
        lblParolaTekrar.Name = "lblParolaTekrar";
        lblParolaTekrar.TabIndex = 6;
        lblParolaTekrar.Text = "Parola (tekrar)";
        //
        // txtParolaTekrar
        //
        txtParolaTekrar.Location = new System.Drawing.Point(40, 240);
        txtParolaTekrar.Name = "txtParolaTekrar";
        txtParolaTekrar.Properties.MaxLength = 100;
        txtParolaTekrar.Properties.UseSystemPasswordChar = true;
        txtParolaTekrar.Size = new System.Drawing.Size(320, 30);
        txtParolaTekrar.TabIndex = 7;
        //
        // btnKaydet
        //
        btnKaydet.Location = new System.Drawing.Point(40, 295);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new System.Drawing.Size(152, 36);
        btnKaydet.TabIndex = 8;
        btnKaydet.Text = "Üye Ol";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnVazgec
        //
        btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnVazgec.Location = new System.Drawing.Point(208, 295);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new System.Drawing.Size(152, 36);
        btnVazgec.TabIndex = 9;
        btnVazgec.Text = "Vazgeç";
        //
        // UyeOlForm
        //
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        CancelButton = btnVazgec;
        ClientSize = new System.Drawing.Size(400, 360);
        Controls.Add(lblAdSoyad);
        Controls.Add(txtAdSoyad);
        Controls.Add(lblKullaniciAdi);
        Controls.Add(txtKullaniciAdi);
        Controls.Add(lblParola);
        Controls.Add(txtParola);
        Controls.Add(lblParolaTekrar);
        Controls.Add(txtParolaTekrar);
        Controls.Add(btnKaydet);
        Controls.Add(btnVazgec);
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
