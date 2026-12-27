namespace BoyaOtomasyon.UI.Formlar;

partial class AnaForm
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
        lblKarsilama = new DevExpress.XtraEditors.LabelControl();
        btnGecmis = new DevExpress.XtraEditors.SimpleButton();
        grpArac = new DevExpress.XtraEditors.GroupControl();
        lblMarka = new DevExpress.XtraEditors.LabelControl();
        mruMarka = new DevExpress.XtraEditors.MRUEdit();
        lblModel = new DevExpress.XtraEditors.LabelControl();
        mruModel = new DevExpress.XtraEditors.MRUEdit();
        lblYil = new DevExpress.XtraEditors.LabelControl();
        mruYil = new DevExpress.XtraEditors.MRUEdit();
        chkMarkaGeneli = new DevExpress.XtraEditors.CheckEdit();
        lblAracDurum = new DevExpress.XtraEditors.LabelControl();
        grpRenk = new DevExpress.XtraEditors.GroupControl();
        lblKod = new DevExpress.XtraEditors.LabelControl();
        txtKod = new DevExpress.XtraEditors.TextEdit();
        pnlOnizleme = new System.Windows.Forms.Panel();
        lblRenkAdi = new DevExpress.XtraEditors.LabelControl();
        grdRenkler = new DevExpress.XtraGrid.GridControl();
        gvwRenkler = new DevExpress.XtraGrid.Views.Grid.GridView();
        colRenkKod = new DevExpress.XtraGrid.Columns.GridColumn();
        colRenkAd = new DevExpress.XtraGrid.Columns.GridColumn();
        grpKarisim = new DevExpress.XtraEditors.GroupControl();
        lblBoyaMarkasi = new DevExpress.XtraEditors.LabelControl();
        cmbBoyaMarkasi = new DevExpress.XtraEditors.ComboBoxEdit();
        lblLitre = new DevExpress.XtraEditors.LabelControl();
        spnLitre = new DevExpress.XtraEditors.SpinEdit();
        btnHesapla = new DevExpress.XtraEditors.SimpleButton();
        grdKarisim = new DevExpress.XtraGrid.GridControl();
        gvwKarisim = new DevExpress.XtraGrid.Views.Grid.GridView();
        colUrunNumarasi = new DevExpress.XtraGrid.Columns.GridColumn();
        colUrunAdi = new DevExpress.XtraGrid.Columns.GridColumn();
        colGram = new DevExpress.XtraGrid.Columns.GridColumn();
        lblToplam = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)grpArac).BeginInit();
        grpArac.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mruMarka.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)mruModel.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)mruYil.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpRenk).BeginInit();
        grpRenk.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdRenkler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvwRenkler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpKarisim).BeginInit();
        grpKarisim.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cmbBoyaMarkasi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnLitre.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdKarisim).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvwKarisim).BeginInit();
        SuspendLayout();
        //
        // lblKarsilama
        //
        lblKarsilama.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
        lblKarsilama.Appearance.Options.UseFont = true;
        lblKarsilama.Location = new System.Drawing.Point(24, 16);
        lblKarsilama.Name = "lblKarsilama";
        lblKarsilama.TabIndex = 0;
        lblKarsilama.Text = "Hoş geldiniz";
        //
        btnKodAra = new DevExpress.XtraEditors.SimpleButton();
        btnKodAra.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKodAra.Location = new Point(658, 12);
        btnKodAra.Size = new Size(168, 34);
        btnKodAra.Text = "Boya koduyla ara";
        btnKodAra.TabIndex = 4;
        btnKodAra.Click += btnKodAra_Click;
        Controls.Add(btnKodAra);
        // btnGecmis
        //
        btnGecmis.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnGecmis.Location = new System.Drawing.Point(836, 12);
        btnGecmis.Name = "btnGecmis";
        btnGecmis.Size = new System.Drawing.Size(140, 34);
        btnGecmis.TabIndex = 5;
        btnGecmis.Text = "Hesap geçmişi";
        btnGecmis.Click += btnGecmis_Click;
        //
        // grpArac
        //
        grpArac.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        grpArac.Controls.Add(lblMarka);
        grpArac.Controls.Add(mruMarka);
        grpArac.Controls.Add(lblModel);
        grpArac.Controls.Add(mruModel);
        grpArac.Controls.Add(lblYil);
        grpArac.Controls.Add(mruYil);
        grpArac.Controls.Add(chkMarkaGeneli);
        grpArac.Controls.Add(lblAracDurum);
        chkMarkaGeneli.TabIndex = 6;
        chkMarkaGeneli.Location = new System.Drawing.Point(682, 36);
        chkMarkaGeneli.Size = new System.Drawing.Size(245, 24);
        chkMarkaGeneli.Properties.Caption = "Tüm modellerde ara";
        chkMarkaGeneli.CheckedChanged += chkMarkaGeneli_CheckedChanged;
        grpArac.Location = new System.Drawing.Point(24, 56);
        grpArac.Name = "grpArac";
        grpArac.Size = new System.Drawing.Size(952, 108);
        grpArac.TabIndex = 1;
        grpArac.Text = "1. Araç";
        //
        // lblMarka
        //
        lblMarka.Location = new System.Drawing.Point(16, 40);
        lblMarka.Name = "lblMarka";
        lblMarka.TabIndex = 0;
        lblMarka.Text = "Marka";
        //
        // mruMarka
        //
        mruMarka.Location = new System.Drawing.Point(16, 60);
        mruMarka.Name = "mruMarka";
        mruMarka.Properties.AllowRemoveMRUItems = false;
        mruMarka.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        mruMarka.Properties.ImmediatePopup = true;
        mruMarka.ToolTip = "Önerilerde Tab ve Shift+Tab ile gezinin. Enter ile seçin.";
        mruMarka.Properties.MaxItemCount = 100;
        mruMarka.Properties.MaxLength = 50;
        mruMarka.Size = new System.Drawing.Size(250, 30);
        mruMarka.TabIndex = 1;
        mruMarka.AddingMRUItem += OneriListesi_AddingMRUItem;
        mruMarka.EditValueChanged += mruMarka_EditValueChanged;
        //
        // lblModel
        //
        lblModel.Location = new System.Drawing.Point(282, 40);
        lblModel.Name = "lblModel";
        lblModel.TabIndex = 2;
        lblModel.Text = "Model";
        //
        // mruModel
        //
        mruModel.Location = new System.Drawing.Point(282, 60);
        mruModel.Name = "mruModel";
        mruModel.Properties.AllowRemoveMRUItems = false;
        mruModel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        mruModel.Properties.ImmediatePopup = true;
        mruModel.ToolTip = "Önerilerde Tab ve Shift+Tab ile gezinin. Enter ile seçin.";
        mruModel.Properties.MaxItemCount = 100;
        mruModel.Properties.MaxLength = 50;
        mruModel.Size = new System.Drawing.Size(250, 30);
        mruModel.TabIndex = 3;
        mruModel.AddingMRUItem += OneriListesi_AddingMRUItem;
        mruModel.EditValueChanged += mruModel_EditValueChanged;
        //
        // lblYil
        //
        lblYil.Location = new System.Drawing.Point(548, 40);
        lblYil.Name = "lblYil";
        lblYil.TabIndex = 4;
        lblYil.Text = "Yıl";
        //
        // mruYil
        //
        mruYil.Location = new System.Drawing.Point(548, 60);
        mruYil.Name = "mruYil";
        mruYil.Properties.AllowRemoveMRUItems = false;
        mruYil.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        mruYil.Properties.ImmediatePopup = true;
        mruYil.ToolTip = "Önerilerde Tab ve Shift+Tab ile gezinin. Enter ile seçin.";
        mruYil.Properties.MaxItemCount = 100;
        mruYil.Properties.MaxLength = 4;
        mruYil.Size = new System.Drawing.Size(120, 30);
        mruYil.TabIndex = 5;
        mruYil.AddingMRUItem += OneriListesi_AddingMRUItem;
        mruYil.EditValueChanged += mruYil_EditValueChanged;
        //
        // lblAracDurum
        //
        lblAracDurum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblAracDurum.Location = new System.Drawing.Point(684, 67);
        lblAracDurum.Name = "lblAracDurum";
        lblAracDurum.Size = new System.Drawing.Size(220, 16);
        lblAracDurum.TabIndex = 6;
        //
        // grpRenk
        //
        grpRenk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        grpRenk.Controls.Add(lblKod);
        grpRenk.Controls.Add(txtKod);
        grpRenk.Controls.Add(pnlOnizleme);
        grpRenk.Controls.Add(lblRenkAdi);
        grpRenk.Controls.Add(grdRenkler);
        grpRenk.Location = new System.Drawing.Point(24, 180);
        grpRenk.Name = "grpRenk";
        grpRenk.Size = new System.Drawing.Size(460, 436);
        grpRenk.TabIndex = 2;
        grpRenk.Text = "2. Boya kodu · Araç etiketinden kontrol edin";
        //
        // lblKod
        //
        lblKod.Location = new System.Drawing.Point(16, 40);
        lblKod.Name = "lblKod";
        lblKod.TabIndex = 0;
        lblKod.Text = "Kod";
        //
        // txtKod
        //
        txtKod.Location = new System.Drawing.Point(16, 60);
        txtKod.Name = "txtKod";
        txtKod.Properties.MaxLength = 20;
        txtKod.Size = new System.Drawing.Size(150, 30);
        txtKod.TabIndex = 1;
        txtKod.EditValueChanged += txtKod_EditValueChanged;
        //
        // pnlOnizleme
        //
        pnlOnizleme.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlOnizleme.Location = new System.Drawing.Point(182, 60);
        pnlOnizleme.Name = "pnlOnizleme";
        pnlOnizleme.Size = new System.Drawing.Size(48, 26);
        pnlOnizleme.TabIndex = 2;
        pnlOnizleme.Visible = false;
        //
        // lblRenkAdi
        //
        lblRenkAdi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblRenkAdi.Size = new System.Drawing.Size(205, 25);
        lblRenkAdi.Location = new System.Drawing.Point(242, 62);
        lblRenkAdi.Name = "lblRenkAdi";
        lblRenkAdi.TabIndex = 3;
        lblRenkAdi.Text = "Önce aracı seçin";
        //
        // grdRenkler
        //
        grdRenkler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        grdRenkler.Location = new System.Drawing.Point(16, 106);
        grdRenkler.MainView = gvwRenkler;
        grdRenkler.Name = "grdRenkler";
        grdRenkler.Size = new System.Drawing.Size(428, 314);
        grdRenkler.TabIndex = 4;
        grdRenkler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvwRenkler });
        //
        // gvwRenkler
        //
        gvwRenkler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colRenkKod, colRenkAd });
        gvwRenkler.GridControl = grdRenkler;
        gvwRenkler.Name = "gvwRenkler";
        gvwRenkler.OptionsBehavior.Editable = false;
        gvwRenkler.OptionsFind.AlwaysVisible = true;
        gvwRenkler.OptionsFind.FindDelay = 200;
        gvwRenkler.OptionsFind.FindNullPrompt = "Kod veya renk adı ara";
        gvwRenkler.OptionsFind.ShowClearButton = false;
        gvwRenkler.OptionsFind.ShowCloseButton = false;
        gvwRenkler.OptionsFind.ShowFindButton = false;
        gvwRenkler.OptionsMenu.EnableColumnMenu = false;
        gvwRenkler.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvwRenkler.OptionsView.ShowGroupPanel = false;
        gvwRenkler.OptionsView.ShowIndicator = false;
        gvwRenkler.RowClick += gvwRenkler_RowClick;
        gvwRenkler.FocusedRowChanged += gvwRenkler_FocusedRowChanged;
        //
        // colRenkKod
        //
        colRenkKod.Caption = "Boya kodu";
        colRenkKod.FieldName = "Kod";
        colRenkKod.Name = "colRenkKod";
        colRenkKod.Visible = true;
        colRenkKod.VisibleIndex = 0;
        colRenkKod.Width = 130;
        //
        // colRenkAd
        //
        colRenkAd.Caption = "Renk";
        colRenkAd.FieldName = "Ad";
        colRenkAd.Name = "colRenkAd";
        colRenkAd.Visible = true;
        colRenkAd.VisibleIndex = 1;
        colRenkAd.Width = 290;
        //
        // grpKarisim
        //
        grpKarisim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        grpKarisim.Controls.Add(lblBoyaMarkasi);
        grpKarisim.Controls.Add(cmbBoyaMarkasi);
        grpKarisim.Controls.Add(lblLitre);
        grpKarisim.Controls.Add(spnLitre);
        grpKarisim.Controls.Add(btnHesapla);
        grpKarisim.Controls.Add(grdKarisim);
        grpKarisim.Controls.Add(lblToplam);
        grpKarisim.Location = new System.Drawing.Point(500, 180);
        grpKarisim.Name = "grpKarisim";
        grpKarisim.Size = new System.Drawing.Size(476, 436);
        grpKarisim.TabIndex = 3;
        grpKarisim.Text = "3. Örnek karışım · Gerçek boyada kullanmayın";
        //
        // lblBoyaMarkasi
        //
        lblBoyaMarkasi.Location = new System.Drawing.Point(16, 40);
        lblBoyaMarkasi.Name = "lblBoyaMarkasi";
        lblBoyaMarkasi.TabIndex = 5;
        lblBoyaMarkasi.Text = "Boya markası";
        //
        // cmbBoyaMarkasi
        //
        cmbBoyaMarkasi.Location = new System.Drawing.Point(16, 60);
        cmbBoyaMarkasi.Name = "cmbBoyaMarkasi";
        cmbBoyaMarkasi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbBoyaMarkasi.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbBoyaMarkasi.Size = new System.Drawing.Size(180, 30);
        cmbBoyaMarkasi.TabIndex = 0;
        cmbBoyaMarkasi.EditValueChanged += Karisim_EditValueChanged;
        //
        // lblLitre
        //
        lblLitre.Location = new System.Drawing.Point(208, 40);
        lblLitre.Name = "lblLitre";
        lblLitre.TabIndex = 0;
        lblLitre.Text = "Kaç litre?";
        //
        // spnLitre
        //
        spnLitre.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
        spnLitre.Location = new System.Drawing.Point(208, 60);
        spnLitre.Name = "spnLitre";
        spnLitre.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spnLitre.Properties.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        spnLitre.Properties.MaskSettings.Set("mask", "n2");
        spnLitre.Size = new System.Drawing.Size(90, 30);
        spnLitre.TabIndex = 1;
        spnLitre.Spin += spnLitre_Spin;
        spnLitre.EditValueChanged += Karisim_EditValueChanged;
        //
        // btnHesapla
        //
        btnHesapla.Location = new System.Drawing.Point(310, 57);
        btnHesapla.Name = "btnHesapla";
        btnHesapla.Size = new System.Drawing.Size(110, 32);
        btnHesapla.TabIndex = 2;
        btnHesapla.Text = "Hesapla";
        btnHesapla.Click += btnHesapla_Click;
        //
        // grdKarisim
        //
        grdKarisim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        grdKarisim.Location = new System.Drawing.Point(16, 106);
        grdKarisim.MainView = gvwKarisim;
        grdKarisim.Name = "grdKarisim";
        grdKarisim.Size = new System.Drawing.Size(444, 278);
        grdKarisim.TabIndex = 3;
        grdKarisim.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvwKarisim });
        //
        // gvwKarisim
        //
        gvwKarisim.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colUrunNumarasi, colUrunAdi, colGram });
        gvwKarisim.GridControl = grdKarisim;
        gvwKarisim.Name = "gvwKarisim";
        gvwKarisim.OptionsBehavior.Editable = false;
        gvwKarisim.OptionsMenu.EnableColumnMenu = false;
        gvwKarisim.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvwKarisim.OptionsView.ShowGroupPanel = false;
        gvwKarisim.OptionsView.ShowIndicator = false;
        //
        // colUrunNumarasi
        //
        colUrunNumarasi.Caption = "Boya no";
        colUrunNumarasi.FieldName = "UrunNumarasi";
        colUrunNumarasi.Name = "colUrunNumarasi";
        colUrunNumarasi.Visible = true;
        colUrunNumarasi.VisibleIndex = 0;
        colUrunNumarasi.Width = 90;
        //
        // colUrunAdi
        //
        colUrunAdi.Caption = "Boya adı";
        colUrunAdi.FieldName = "UrunAdi";
        colUrunAdi.Name = "colUrunAdi";
        colUrunAdi.Visible = true;
        colUrunAdi.VisibleIndex = 1;
        colUrunAdi.Width = 210;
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
        // lblToplam
        //
        lblToplam.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        lblToplam.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
        lblToplam.Appearance.Options.UseFont = true;
        lblToplam.Location = new System.Drawing.Point(16, 396);
        lblToplam.Name = "lblToplam";
        lblToplam.TabIndex = 4;
        //
        // AnaForm
        //
        AcceptButton = btnHesapla;
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(1000, 640);
        Controls.Add(lblKarsilama);
        Controls.Add(btnGecmis);
        Controls.Add(grpArac);
        Controls.Add(grpRenk);
        Controls.Add(grpKarisim);
        MinimumSize = new System.Drawing.Size(960, 600);
        Name = "AnaForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Boya Otomasyon Sistemi";
        Load += AnaForm_Load;
        ((System.ComponentModel.ISupportInitialize)grpArac).EndInit();
        grpArac.ResumeLayout(false);
        grpArac.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)mruMarka.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)mruModel.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)mruYil.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpRenk).EndInit();
        grpRenk.ResumeLayout(false);
        grpRenk.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdRenkler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvwRenkler).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpKarisim).EndInit();
        grpKarisim.ResumeLayout(false);
        grpKarisim.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cmbBoyaMarkasi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnLitre.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdKarisim).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvwKarisim).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.LabelControl lblKarsilama;
    private DevExpress.XtraEditors.SimpleButton btnKodAra;
    private DevExpress.XtraEditors.SimpleButton btnGecmis;
    private DevExpress.XtraEditors.GroupControl grpArac;
    private DevExpress.XtraEditors.LabelControl lblMarka;
    private DevExpress.XtraEditors.MRUEdit mruMarka;
    private DevExpress.XtraEditors.LabelControl lblModel;
    private DevExpress.XtraEditors.MRUEdit mruModel;
    private DevExpress.XtraEditors.LabelControl lblYil;
    private DevExpress.XtraEditors.MRUEdit mruYil;
    private DevExpress.XtraEditors.CheckEdit chkMarkaGeneli;
    private DevExpress.XtraEditors.LabelControl lblAracDurum;
    private DevExpress.XtraEditors.GroupControl grpRenk;
    private DevExpress.XtraEditors.LabelControl lblKod;
    private DevExpress.XtraEditors.TextEdit txtKod;
    private System.Windows.Forms.Panel pnlOnizleme;
    private DevExpress.XtraEditors.LabelControl lblRenkAdi;
    private DevExpress.XtraGrid.GridControl grdRenkler;
    private DevExpress.XtraGrid.Views.Grid.GridView gvwRenkler;
    private DevExpress.XtraGrid.Columns.GridColumn colRenkKod;
    private DevExpress.XtraGrid.Columns.GridColumn colRenkAd;
    private DevExpress.XtraEditors.GroupControl grpKarisim;
    private DevExpress.XtraEditors.LabelControl lblBoyaMarkasi;
    private DevExpress.XtraEditors.ComboBoxEdit cmbBoyaMarkasi;
    private DevExpress.XtraEditors.LabelControl lblLitre;
    private DevExpress.XtraEditors.SpinEdit spnLitre;
    private DevExpress.XtraEditors.SimpleButton btnHesapla;
    private DevExpress.XtraGrid.GridControl grdKarisim;
    private DevExpress.XtraGrid.Views.Grid.GridView gvwKarisim;
    private DevExpress.XtraGrid.Columns.GridColumn colUrunNumarasi;
    private DevExpress.XtraGrid.Columns.GridColumn colUrunAdi;
    private DevExpress.XtraGrid.Columns.GridColumn colGram;
    private DevExpress.XtraEditors.LabelControl lblToplam;
}
