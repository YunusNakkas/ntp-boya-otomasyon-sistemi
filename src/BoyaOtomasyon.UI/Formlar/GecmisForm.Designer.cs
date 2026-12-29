namespace BoyaOtomasyon.UI.Formlar;

partial class GecmisForm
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
        lblBos = new DevExpress.XtraEditors.LabelControl();
        grdHesaplar = new DevExpress.XtraGrid.GridControl();
        gvwHesaplar = new DevExpress.XtraGrid.Views.Grid.GridView();
        grdSatirlar = new DevExpress.XtraGrid.GridControl();
        gvwSatirlar = new DevExpress.XtraGrid.Views.Grid.GridView();
        colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
        colArac = new DevExpress.XtraGrid.Columns.GridColumn();
        colRenk = new DevExpress.XtraGrid.Columns.GridColumn();
        colBoya = new DevExpress.XtraGrid.Columns.GridColumn();
        colLitre = new DevExpress.XtraGrid.Columns.GridColumn();
        colToplam = new DevExpress.XtraGrid.Columns.GridColumn();
        colUrunNumarasi = new DevExpress.XtraGrid.Columns.GridColumn();
        colUrunAdi = new DevExpress.XtraGrid.Columns.GridColumn();
        colGram = new DevExpress.XtraGrid.Columns.GridColumn();
        btnPdf = new DevExpress.XtraEditors.SimpleButton();
        btnYazdir = new DevExpress.XtraEditors.SimpleButton();
        btnAc = new DevExpress.XtraEditors.SimpleButton();
        btnKapat = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)grdHesaplar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvwHesaplar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdSatirlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvwSatirlar).BeginInit();
        SuspendLayout();
        //
        // lblBos
        //
        var baslik = new DevExpress.XtraEditors.LabelControl();
        baslik.Text = "Hesap geçmişi";
        baslik.Location = new Point(24, 24);
        Tema.Etiket(baslik, Tema.Baslik, Tema.Murekkep);
        var uyari = new DevExpress.XtraEditors.LabelControl();
        uyari.Text = "Örnek formül, gerçek boyada kullanmayın.";
        uyari.Location = new Point(540, 36);
        uyari.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Tema.Etiket(uyari, Tema.GovdeKalin, Tema.Uyari);
        var ayrinti = new DevExpress.XtraEditors.LabelControl();
        ayrinti.Text = "Karışım bileşenleri";
        ayrinti.Location = new Point(24, 302);
        ayrinti.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Tema.Etiket(ayrinti, Tema.Bolum, Tema.Murekkep);
        Tema.Etiket(lblBos, Tema.Govde, Tema.Soluk);
        lblBos.Location = new Point(48, 128);
        lblBos.Name = "lblBos";
        lblBos.TabIndex = 0;
        lblBos.Text = "Kayıtlı hesap yok. Ana ekranda bir karışım hesapladığınızda burada görünür.";
        lblBos.Visible = false;
        //
        // grdHesaplar
        //
        grdHesaplar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        grdHesaplar.Location = new System.Drawing.Point(24, 76);
        grdHesaplar.MainView = gvwHesaplar;
        grdHesaplar.Name = "grdHesaplar";
        grdHesaplar.Size = new System.Drawing.Size(852, 210);
        grdHesaplar.TabIndex = 1;
        grdHesaplar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvwHesaplar });
        //
        // gvwHesaplar
        //
        gvwHesaplar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colTarih, colArac, colRenk, colBoya, colLitre, colToplam });
        gvwHesaplar.GridControl = grdHesaplar;
        gvwHesaplar.Name = "gvwHesaplar";
        gvwHesaplar.OptionsBehavior.Editable = false;
        gvwHesaplar.OptionsMenu.EnableColumnMenu = false;
        gvwHesaplar.FocusedRowChanged += gvwHesaplar_FocusedRowChanged;
        //
        // grdSatirlar
        //
        grdSatirlar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        grdSatirlar.Location = new System.Drawing.Point(24, 342);
        grdSatirlar.MainView = gvwSatirlar;
        grdSatirlar.Name = "grdSatirlar";
        grdSatirlar.Size = new System.Drawing.Size(852, 178);
        grdSatirlar.TabIndex = 2;
        grdSatirlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvwSatirlar });
        //
        // gvwSatirlar
        //
        gvwSatirlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colUrunNumarasi, colUrunAdi, colGram });
        gvwSatirlar.GridControl = grdSatirlar;
        gvwSatirlar.Name = "gvwSatirlar";
        gvwSatirlar.OptionsBehavior.Editable = false;
        gvwSatirlar.OptionsMenu.EnableColumnMenu = false;
        //
        // colTarih
        //
        colTarih.Caption = "Tarih";
        colTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colTarih.FieldName = "Tarih";
        colTarih.Name = "colTarih";
        colTarih.Visible = true;
        colTarih.VisibleIndex = 0;
        colTarih.Width = 130;
        //
        // colArac
        //
        colArac.Caption = "Araç";
        colArac.FieldName = "Arac";
        colArac.Name = "colArac";
        colArac.Visible = true;
        colArac.VisibleIndex = 1;
        colArac.Width = 190;
        //
        // colRenk
        //
        colRenk.Caption = "Renk";
        colRenk.FieldName = "Renk";
        colRenk.Name = "colRenk";
        colRenk.Visible = true;
        colRenk.VisibleIndex = 2;
        colRenk.Width = 210;
        //
        // colBoya
        //
        colBoya.Caption = "Boya markası";
        colBoya.FieldName = "BoyaMarkasi";
        colBoya.Name = "colBoya";
        colBoya.Visible = true;
        colBoya.VisibleIndex = 3;
        colBoya.Width = 150;
        //
        // colLitre
        //
        colLitre.Caption = "Litre";
        colLitre.DisplayFormat.FormatString = "0.##";
        colLitre.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colLitre.FieldName = "Litre";
        colLitre.Name = "colLitre";
        colLitre.Visible = true;
        colLitre.VisibleIndex = 4;
        colLitre.Width = 60;
        //
        // colToplam
        //
        colToplam.Caption = "Toplam (g)";
        colToplam.DisplayFormat.FormatString = "n1";
        colToplam.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colToplam.FieldName = "ToplamGram";
        colToplam.Name = "colToplam";
        colToplam.Visible = true;
        colToplam.VisibleIndex = 5;
        colToplam.Width = 90;
        //
        // colUrunNumarasi
        //
        colUrunNumarasi.Caption = "Boya no";
        colUrunNumarasi.FieldName = "UrunNumarasi";
        colUrunNumarasi.Name = "colUrunNumarasi";
        colUrunNumarasi.Visible = true;
        colUrunNumarasi.VisibleIndex = 0;
        colUrunNumarasi.Width = 130;
        //
        // colUrunAdi
        //
        colUrunAdi.Caption = "Boya adı";
        colUrunAdi.FieldName = "UrunAdi";
        colUrunAdi.Name = "colUrunAdi";
        colUrunAdi.Visible = true;
        colUrunAdi.VisibleIndex = 1;
        colUrunAdi.Width = 400;
        //
        // colGram
        //
        colGram.Caption = "Gram";
        colGram.DisplayFormat.FormatString = "n1";
        colGram.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colGram.FieldName = "Gram";
        colGram.Name = "colGram";
        colGram.Visible = true;
        colGram.VisibleIndex = 2;
        colGram.Width = 130;
        //
        // btnPdf
        //
        btnPdf.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        btnPdf.Location = new System.Drawing.Point(24, 536);
        btnPdf.Name = "btnPdf";
        btnPdf.Size = new System.Drawing.Size(150, 36);
        btnPdf.TabIndex = 3;
        btnPdf.Text = "PDF kaydet";
        btnPdf.Click += btnPdf_Click;
        //
        // btnYazdir
        //
        btnYazdir.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        btnYazdir.Location = new System.Drawing.Point(190, 536);
        btnYazdir.Name = "btnYazdir";
        btnYazdir.Size = new System.Drawing.Size(110, 36);
        btnYazdir.TabIndex = 4;
        btnYazdir.Text = "Yazdır";
        btnYazdir.Click += btnYazdir_Click;
        //
        // btnAc
        //
        btnAc.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        btnAc.Location = new System.Drawing.Point(600, 536);
        btnAc.Name = "btnAc";
        btnAc.Size = new System.Drawing.Size(150, 36);
        btnAc.TabIndex = 5;
        btnAc.Text = "Ana ekranda aç";
        btnAc.Click += btnAc_Click;
        //
        // btnKapat
        //
        btnKapat.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnKapat.Location = new System.Drawing.Point(766, 536);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new System.Drawing.Size(110, 36);
        btnKapat.TabIndex = 6;
        btnKapat.Text = "Kapat";
        //
        // GecmisForm
        //
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        CancelButton = btnKapat;
        ClientSize = new System.Drawing.Size(900, 596);
        Tema.Tablo(gvwHesaplar);
        Tema.Tablo(gvwSatirlar);
        Tema.BirincilDugme(btnAc);
        colUrunNumarasi.AppearanceCell.Font = Tema.Kod;
        colUrunNumarasi.AppearanceCell.Options.UseFont = true;
        Controls.Add(baslik);
        Controls.Add(uyari);
        Controls.Add(ayrinti);
        Controls.Add(lblBos);
        Controls.Add(grdHesaplar);
        Controls.Add(grdSatirlar);
        Controls.Add(btnPdf);
        Controls.Add(btnYazdir);
        Controls.Add(btnAc);
        Controls.Add(btnKapat);
        MinimizeBox = false;
        MinimumSize = new System.Drawing.Size(760, 548);
        Name = "GecmisForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Hesap Geçmişi";
        Load += GecmisForm_Load;
        ((System.ComponentModel.ISupportInitialize)grdHesaplar).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvwHesaplar).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdSatirlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvwSatirlar).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.LabelControl lblBos;
    private DevExpress.XtraGrid.GridControl grdHesaplar;
    private DevExpress.XtraGrid.Views.Grid.GridView gvwHesaplar;
    private DevExpress.XtraGrid.GridControl grdSatirlar;
    private DevExpress.XtraGrid.Views.Grid.GridView gvwSatirlar;
    private DevExpress.XtraGrid.Columns.GridColumn colTarih;
    private DevExpress.XtraGrid.Columns.GridColumn colArac;
    private DevExpress.XtraGrid.Columns.GridColumn colRenk;
    private DevExpress.XtraGrid.Columns.GridColumn colBoya;
    private DevExpress.XtraGrid.Columns.GridColumn colLitre;
    private DevExpress.XtraGrid.Columns.GridColumn colToplam;
    private DevExpress.XtraGrid.Columns.GridColumn colUrunNumarasi;
    private DevExpress.XtraGrid.Columns.GridColumn colUrunAdi;
    private DevExpress.XtraGrid.Columns.GridColumn colGram;
    private DevExpress.XtraEditors.SimpleButton btnPdf;
    private DevExpress.XtraEditors.SimpleButton btnYazdir;
    private DevExpress.XtraEditors.SimpleButton btnAc;
    private DevExpress.XtraEditors.SimpleButton btnKapat;
}
