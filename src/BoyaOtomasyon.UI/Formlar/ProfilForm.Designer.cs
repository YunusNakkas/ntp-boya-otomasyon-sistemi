namespace BoyaOtomasyon.UI.Formlar;

partial class ProfilForm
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
        pnlKisisel = new DevExpress.XtraEditors.PanelControl();
        lblKisisel = new DevExpress.XtraEditors.LabelControl();
        pnlBayi = new DevExpress.XtraEditors.PanelControl();
        lblBayi = new DevExpress.XtraEditors.LabelControl();
        btnParola = new DevExpress.XtraEditors.SimpleButton();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnVazgec = new DevExpress.XtraEditors.SimpleButton();
        btnCikis = new DevExpress.XtraEditors.SimpleButton();
        lblAdSoyad = new DevExpress.XtraEditors.LabelControl();
        txtAdSoyad = new DevExpress.XtraEditors.TextEdit();
        lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        lblGorev = new DevExpress.XtraEditors.LabelControl();
        txtGorev = new DevExpress.XtraEditors.TextEdit();
        lblTelefon = new DevExpress.XtraEditors.LabelControl();
        txtTelefon = new DevExpress.XtraEditors.TextEdit();
        lblEposta = new DevExpress.XtraEditors.LabelControl();
        txtEposta = new DevExpress.XtraEditors.TextEdit();
        lblBayiAdi = new DevExpress.XtraEditors.LabelControl();
        txtBayiAdi = new DevExpress.XtraEditors.TextEdit();
        lblBayiKodu = new DevExpress.XtraEditors.LabelControl();
        txtBayiKodu = new DevExpress.XtraEditors.TextEdit();
        lblBayiMarkasi = new DevExpress.XtraEditors.LabelControl();
        txtDigerMarka = new DevExpress.XtraEditors.TextEdit();
        lblVergiDairesi = new DevExpress.XtraEditors.LabelControl();
        txtVergiDairesi = new DevExpress.XtraEditors.TextEdit();
        lblVergiNo = new DevExpress.XtraEditors.LabelControl();
        txtVergiNo = new DevExpress.XtraEditors.TextEdit();
        lblIl = new DevExpress.XtraEditors.LabelControl();
        mruIl = new DevExpress.XtraEditors.MRUEdit();
        lblIlce = new DevExpress.XtraEditors.LabelControl();
        mruIlce = new DevExpress.XtraEditors.MRUEdit();
        lblAdres = new DevExpress.XtraEditors.LabelControl();
        memAdres = new DevExpress.XtraEditors.MemoEdit();
        ((System.ComponentModel.ISupportInitialize)pnlKisisel).BeginInit();
        pnlKisisel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlBayi).BeginInit();
        pnlBayi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtGorev.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtBayiAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtBayiKodu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtDigerMarka.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtVergiDairesi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtVergiNo.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)mruIl.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)mruIlce.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memAdres.Properties).BeginInit();
        SuspendLayout();
        //
        // lblBaslik
        //
        lblBaslik.Location = new System.Drawing.Point(24, 24);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Text = "Profilim";
        //
        // pnlKisisel
        //
        lblKisisel.Location = new System.Drawing.Point(24, 18);
        lblKisisel.Name = "lblKisisel";
        lblKisisel.Text = "Kişisel bilgiler";
        pnlKisisel.Controls.Add(lblKisisel);
        pnlKisisel.Location = new System.Drawing.Point(24, 76);
        pnlKisisel.Name = "pnlKisisel";
        pnlKisisel.Size = new System.Drawing.Size(352, 428);
        pnlKisisel.TabIndex = 0;
        //
        // pnlBayi
        //
        lblBayi.Location = new System.Drawing.Point(24, 18);
        lblBayi.Name = "lblBayi";
        lblBayi.Text = "Bayi bilgileri";
        pnlBayi.Controls.Add(lblBayi);
        pnlBayi.Location = new System.Drawing.Point(392, 76);
        pnlBayi.Name = "pnlBayi";
        pnlBayi.Size = new System.Drawing.Size(520, 428);
        pnlBayi.TabIndex = 1;
        //
        // txtAdSoyad
        //
        lblAdSoyad.Location = new System.Drawing.Point(24, 56);
        lblAdSoyad.Name = "lblAdSoyad";
        lblAdSoyad.Text = "Ad soyad";
        txtAdSoyad.Properties.AutoHeight = false;
        txtAdSoyad.Location = new System.Drawing.Point(24, 78);
        txtAdSoyad.Name = "txtAdSoyad";
        txtAdSoyad.Properties.MaxLength = 100;
        txtAdSoyad.Size = new System.Drawing.Size(304, 32);
        txtAdSoyad.TabIndex = 1;
        //
        // txtKullaniciAdi
        //
        lblKullaniciAdi.Location = new System.Drawing.Point(24, 124);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.Text = "Kullanıcı adı (değiştirilemez)";
        txtKullaniciAdi.Properties.AutoHeight = false;
        txtKullaniciAdi.Location = new System.Drawing.Point(24, 146);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Properties.MaxLength = 50;
        txtKullaniciAdi.Size = new System.Drawing.Size(304, 32);
        txtKullaniciAdi.TabIndex = 2;
        txtKullaniciAdi.Enabled = false;
        //
        // txtGorev
        //
        lblGorev.Location = new System.Drawing.Point(24, 192);
        lblGorev.Name = "lblGorev";
        lblGorev.Text = "Görev";
        txtGorev.Properties.AutoHeight = false;
        txtGorev.Location = new System.Drawing.Point(24, 214);
        txtGorev.Name = "txtGorev";
        txtGorev.Properties.MaxLength = 60;
        txtGorev.Size = new System.Drawing.Size(304, 32);
        txtGorev.TabIndex = 3;
        //
        // txtTelefon
        //
        lblTelefon.Location = new System.Drawing.Point(24, 260);
        lblTelefon.Name = "lblTelefon";
        lblTelefon.Text = "Telefon";
        txtTelefon.Properties.AutoHeight = false;
        txtTelefon.Location = new System.Drawing.Point(24, 282);
        txtTelefon.Name = "txtTelefon";
        txtTelefon.Properties.MaxLength = 20;
        txtTelefon.Size = new System.Drawing.Size(304, 32);
        txtTelefon.TabIndex = 4;
        //
        // txtEposta
        //
        lblEposta.Location = new System.Drawing.Point(24, 328);
        lblEposta.Name = "lblEposta";
        lblEposta.Text = "E-posta";
        txtEposta.Properties.AutoHeight = false;
        txtEposta.Location = new System.Drawing.Point(24, 350);
        txtEposta.Name = "txtEposta";
        txtEposta.Properties.MaxLength = 100;
        txtEposta.Size = new System.Drawing.Size(304, 32);
        txtEposta.TabIndex = 5;
        //
        // txtBayiAdi
        //
        lblBayiAdi.Location = new System.Drawing.Point(24, 56);
        lblBayiAdi.Name = "lblBayiAdi";
        lblBayiAdi.Text = "Bayi adı";
        txtBayiAdi.Properties.AutoHeight = false;
        txtBayiAdi.Location = new System.Drawing.Point(24, 78);
        txtBayiAdi.Name = "txtBayiAdi";
        txtBayiAdi.Properties.MaxLength = 100;
        txtBayiAdi.Size = new System.Drawing.Size(304, 32);
        txtBayiAdi.TabIndex = 6;
        //
        // txtBayiKodu
        //
        lblBayiKodu.Location = new System.Drawing.Point(344, 56);
        lblBayiKodu.Name = "lblBayiKodu";
        lblBayiKodu.Text = "Bayi kodu";
        txtBayiKodu.Properties.AutoHeight = false;
        txtBayiKodu.Location = new System.Drawing.Point(344, 78);
        txtBayiKodu.Name = "txtBayiKodu";
        txtBayiKodu.Properties.MaxLength = 30;
        txtBayiKodu.Size = new System.Drawing.Size(152, 32);
        txtBayiKodu.TabIndex = 7;
        //
        // txtDigerMarka
        //
        lblBayiMarkasi.Location = new System.Drawing.Point(24, 124);
        lblBayiMarkasi.Name = "lblBayiMarkasi";
        lblBayiMarkasi.Text = "Bayisi olduğunuz boya markaları (birden fazla seçebilirsiniz)";
        txtDigerMarka.Properties.AutoHeight = false;
        txtDigerMarka.Location = new System.Drawing.Point(344, 146);
        txtDigerMarka.Name = "txtDigerMarka";
        txtDigerMarka.Properties.MaxLength = 60;
        txtDigerMarka.Size = new System.Drawing.Size(152, 32);
        txtDigerMarka.Properties.NullValuePrompt = "Başka marka";
        txtDigerMarka.TabIndex = 9;
        //
        // txtVergiDairesi
        //
        lblVergiDairesi.Location = new System.Drawing.Point(24, 192);
        lblVergiDairesi.Name = "lblVergiDairesi";
        lblVergiDairesi.Text = "Vergi dairesi";
        txtVergiDairesi.Properties.AutoHeight = false;
        txtVergiDairesi.Location = new System.Drawing.Point(24, 214);
        txtVergiDairesi.Name = "txtVergiDairesi";
        txtVergiDairesi.Properties.MaxLength = 60;
        txtVergiDairesi.Size = new System.Drawing.Size(228, 32);
        txtVergiDairesi.TabIndex = 10;
        //
        // txtVergiNo
        //
        lblVergiNo.Location = new System.Drawing.Point(268, 192);
        lblVergiNo.Name = "lblVergiNo";
        lblVergiNo.Text = "Vergi no";
        txtVergiNo.Properties.AutoHeight = false;
        txtVergiNo.Location = new System.Drawing.Point(268, 214);
        txtVergiNo.Name = "txtVergiNo";
        txtVergiNo.Properties.MaxLength = 11;
        txtVergiNo.Size = new System.Drawing.Size(228, 32);
        txtVergiNo.TabIndex = 11;
        //
        // mruIl
        //
        lblIl.Location = new System.Drawing.Point(24, 260);
        lblIl.Name = "lblIl";
        lblIl.Text = "İl";
        mruIl.Properties.AutoHeight = false;
        mruIl.Location = new System.Drawing.Point(24, 282);
        mruIl.Name = "mruIl";
        mruIl.Properties.MaxLength = 40;
        mruIl.Size = new System.Drawing.Size(228, 32);
        mruIl.TabIndex = 12;
        mruIl.Properties.ImmediatePopup = true;
        mruIl.Properties.AllowRemoveMRUItems = false;
        mruIl.Properties.MaxItemCount = 100;
        mruIl.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        //
        // mruIlce
        //
        lblIlce.Location = new System.Drawing.Point(268, 260);
        lblIlce.Name = "lblIlce";
        lblIlce.Text = "İlçe";
        mruIlce.Properties.AutoHeight = false;
        mruIlce.Location = new System.Drawing.Point(268, 282);
        mruIlce.Name = "mruIlce";
        mruIlce.Properties.MaxLength = 40;
        mruIlce.Size = new System.Drawing.Size(228, 32);
        mruIlce.TabIndex = 13;
        mruIlce.ToolTip = "Önce ili seçin; o ilin ilçeleri önerilir";
        mruIlce.Properties.ImmediatePopup = true;
        mruIlce.Properties.AllowRemoveMRUItems = false;
        mruIlce.Properties.MaxItemCount = 100;
        mruIlce.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        //
        // memAdres
        //
        lblAdres.Location = new System.Drawing.Point(24, 328);
        lblAdres.Name = "lblAdres";
        lblAdres.Text = "Adres";
        memAdres.Location = new System.Drawing.Point(24, 350);
        memAdres.Name = "memAdres";
        memAdres.Properties.MaxLength = 250;
        memAdres.Size = new System.Drawing.Size(472, 56);
        memAdres.TabIndex = 14;
        pnlKisisel.Controls.Add(lblAdSoyad);
        pnlKisisel.Controls.Add(txtAdSoyad);
        pnlKisisel.Controls.Add(lblKullaniciAdi);
        pnlKisisel.Controls.Add(txtKullaniciAdi);
        pnlKisisel.Controls.Add(lblGorev);
        pnlKisisel.Controls.Add(txtGorev);
        pnlKisisel.Controls.Add(lblTelefon);
        pnlKisisel.Controls.Add(txtTelefon);
        pnlKisisel.Controls.Add(lblEposta);
        pnlKisisel.Controls.Add(txtEposta);
        pnlBayi.Controls.Add(lblBayiAdi);
        pnlBayi.Controls.Add(txtBayiAdi);
        pnlBayi.Controls.Add(lblBayiKodu);
        pnlBayi.Controls.Add(txtBayiKodu);
        pnlBayi.Controls.Add(lblBayiMarkasi);
        pnlBayi.Controls.Add(txtDigerMarka);
        pnlBayi.Controls.Add(lblVergiDairesi);
        pnlBayi.Controls.Add(txtVergiDairesi);
        pnlBayi.Controls.Add(lblVergiNo);
        pnlBayi.Controls.Add(txtVergiNo);
        pnlBayi.Controls.Add(lblIl);
        pnlBayi.Controls.Add(mruIl);
        pnlBayi.Controls.Add(lblIlce);
        pnlBayi.Controls.Add(mruIlce);
        pnlBayi.Controls.Add(lblAdres);
        pnlBayi.Controls.Add(memAdres);
        //
        // btnParola
        //
        btnParola.Location = new System.Drawing.Point(24, 520);
        btnParola.Name = "btnParola";
        btnParola.Size = new System.Drawing.Size(150, 36);
        btnParola.TabIndex = 4;
        btnParola.Text = "Parola değiştir";
        btnParola.Click += btnParola_Click;
        //
        // btnKaydet
        //
        btnKaydet.Location = new System.Drawing.Point(636, 520);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new System.Drawing.Size(150, 36);
        btnKaydet.TabIndex = 2;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnVazgec
        //
        btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnVazgec.Location = new System.Drawing.Point(802, 520);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new System.Drawing.Size(110, 36);
        btnVazgec.TabIndex = 3;
        btnVazgec.Text = "Vazgeç";
        //
        // btnCikis
        //
        btnCikis.Location = new System.Drawing.Point(802, 24);
        btnCikis.Name = "btnCikis";
        btnCikis.Size = new System.Drawing.Size(110, 36);
        btnCikis.TabIndex = 8;
        btnCikis.Text = "Çıkış yap";
        btnCikis.ToolTip = "Oturumu kapatır ve giriş ekranına döner";
        btnCikis.Click += btnCikis_Click;
        Controls.Add(btnCikis);
        //
        // ProfilForm
        //
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        CancelButton = btnVazgec;
        ClientSize = new System.Drawing.Size(936, 580);
        Controls.Add(lblBaslik);
        Controls.Add(pnlKisisel);
        Controls.Add(pnlBayi);
        var btnYedek = new DevExpress.XtraEditors.SimpleButton();
        btnYedek.Text = "Yedekle";
        btnYedek.Name = "btnYedek";
        btnYedek.Location = new Point(190, 520);
        btnYedek.Size = new Size(124, 36);
        btnYedek.TabIndex = 5;
        btnYedek.Click += btnYedek_Click;
        Controls.Add(btnYedek);
        var btnYukle = new DevExpress.XtraEditors.SimpleButton();
        btnYukle.Text = "Geri yükle";
        btnYukle.Name = "btnYukle";
        btnYukle.Location = new Point(330, 520);
        btnYukle.Size = new Size(124, 36);
        btnYukle.TabIndex = 6;
        btnYukle.Click += btnYukle_Click;
        Controls.Add(btnYukle);
        var btnHakkinda = new DevExpress.XtraEditors.SimpleButton();
        btnHakkinda.Text = "Hakkında";
        btnHakkinda.Name = "btnHakkinda";
        btnHakkinda.Location = new Point(470, 520);
        btnHakkinda.Size = new Size(124, 36);
        btnHakkinda.TabIndex = 7;
        btnHakkinda.Click += btnHakkinda_Click;
        Controls.Add(btnHakkinda);
        Controls.Add(btnParola);
        Controls.Add(btnKaydet);
        Controls.Add(btnVazgec);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ProfilForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Profilim";
        ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtGorev.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtBayiAdi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtBayiKodu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtDigerMarka.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtVergiDairesi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtVergiNo.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)mruIl.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)mruIlce.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memAdres.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlKisisel).EndInit();
        pnlKisisel.ResumeLayout(false);
        pnlKisisel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlBayi).EndInit();
        pnlBayi.ResumeLayout(false);
        pnlBayi.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.PanelControl pnlKisisel;
    private DevExpress.XtraEditors.LabelControl lblKisisel;
    private DevExpress.XtraEditors.PanelControl pnlBayi;
    private DevExpress.XtraEditors.LabelControl lblBayi;
    private DevExpress.XtraEditors.SimpleButton btnParola;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnVazgec;
    private DevExpress.XtraEditors.LabelControl lblAdSoyad;
    private DevExpress.XtraEditors.TextEdit txtAdSoyad;
    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
    private DevExpress.XtraEditors.LabelControl lblGorev;
    private DevExpress.XtraEditors.TextEdit txtGorev;
    private DevExpress.XtraEditors.LabelControl lblTelefon;
    private DevExpress.XtraEditors.TextEdit txtTelefon;
    private DevExpress.XtraEditors.LabelControl lblEposta;
    private DevExpress.XtraEditors.TextEdit txtEposta;
    private DevExpress.XtraEditors.LabelControl lblBayiAdi;
    private DevExpress.XtraEditors.TextEdit txtBayiAdi;
    private DevExpress.XtraEditors.LabelControl lblBayiKodu;
    private DevExpress.XtraEditors.TextEdit txtBayiKodu;
    private DevExpress.XtraEditors.LabelControl lblBayiMarkasi;
    private DevExpress.XtraEditors.TextEdit txtDigerMarka;
    private DevExpress.XtraEditors.SimpleButton btnCikis;
    private DevExpress.XtraEditors.LabelControl lblVergiDairesi;
    private DevExpress.XtraEditors.TextEdit txtVergiDairesi;
    private DevExpress.XtraEditors.LabelControl lblVergiNo;
    private DevExpress.XtraEditors.TextEdit txtVergiNo;
    private DevExpress.XtraEditors.LabelControl lblIl;
    private DevExpress.XtraEditors.MRUEdit mruIl;
    private DevExpress.XtraEditors.LabelControl lblIlce;
    private DevExpress.XtraEditors.MRUEdit mruIlce;
    private DevExpress.XtraEditors.LabelControl lblAdres;
    private DevExpress.XtraEditors.MemoEdit memAdres;
}