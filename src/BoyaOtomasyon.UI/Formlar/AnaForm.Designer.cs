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
        pnlUst = new DevExpress.XtraEditors.PanelControl();
        lblUygulama = new DevExpress.XtraEditors.LabelControl();
        lblKarsilama = new DevExpress.XtraEditors.LabelControl();
        btnKodAra = new DevExpress.XtraEditors.SimpleButton();
        btnProfil = new DevExpress.XtraEditors.SimpleButton();
        lblRenkBaslik = new DevExpress.XtraEditors.LabelControl();
        kartela = new BoyaOtomasyon.UI.RenkKartelasi();
        colOnizleme = new DevExpress.XtraGrid.Columns.GridColumn();
        colOran = new DevExpress.XtraGrid.Columns.GridColumn();
        lblToplamGram = new DevExpress.XtraEditors.LabelControl();
        lblOrnekUyari = new DevExpress.XtraEditors.LabelControl();
        btnGecmis = new DevExpress.XtraEditors.SimpleButton();
        btnStok = new DevExpress.XtraEditors.SimpleButton();
        btnSatislar = new DevExpress.XtraEditors.SimpleButton();
        btnMusteriler = new DevExpress.XtraEditors.SimpleButton();
        pnlArac = new DevExpress.XtraEditors.PanelControl();
        lblMarka = new DevExpress.XtraEditors.LabelControl();
        mruMarka = new DevExpress.XtraEditors.MRUEdit();
        lblModel = new DevExpress.XtraEditors.LabelControl();
        mruModel = new DevExpress.XtraEditors.MRUEdit();
        lblYil = new DevExpress.XtraEditors.LabelControl();
        mruYil = new DevExpress.XtraEditors.MRUEdit();
        chkMarkaGeneli = new DevExpress.XtraEditors.CheckEdit();
        lblAracDurum = new DevExpress.XtraEditors.LabelControl();
        pnlRenk = new DevExpress.XtraEditors.PanelControl();
        lblKod = new DevExpress.XtraEditors.LabelControl();
        txtKod = new DevExpress.XtraEditors.TextEdit();
        grdRenkler = new DevExpress.XtraGrid.GridControl();
        gvwRenkler = new DevExpress.XtraGrid.Views.Grid.GridView();
        colRenkKod = new DevExpress.XtraGrid.Columns.GridColumn();
        colRenkAd = new DevExpress.XtraGrid.Columns.GridColumn();
        pnlKarisim = new DevExpress.XtraEditors.PanelControl();
        lblBoyaMarkasi = new DevExpress.XtraEditors.LabelControl();
        cmbBoyaMarkasi = new DevExpress.XtraEditors.ComboBoxEdit();
        lblLitre = new DevExpress.XtraEditors.LabelControl();
        spnLitre = new DevExpress.XtraEditors.SpinEdit();
        btnHesapla = new DevExpress.XtraEditors.SimpleButton();
        btnTarif = new DevExpress.XtraEditors.SimpleButton();
        btnSatis = new DevExpress.XtraEditors.SimpleButton();
        grdKarisim = new DevExpress.XtraGrid.GridControl();
        gvwKarisim = new DevExpress.XtraGrid.Views.Grid.GridView();
        colUrunNumarasi = new DevExpress.XtraGrid.Columns.GridColumn();
        colUrunAdi = new DevExpress.XtraGrid.Columns.GridColumn();
        colGram = new DevExpress.XtraGrid.Columns.GridColumn();
        lblToplam = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        pnlUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlArac).BeginInit();
        pnlArac.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mruMarka.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)mruModel.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)mruYil.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlRenk).BeginInit();
        pnlRenk.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdRenkler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvwRenkler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlKarisim).BeginInit();
        pnlKarisim.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cmbBoyaMarkasi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnLitre.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdKarisim).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvwKarisim).BeginInit();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblUygulama);
        pnlUst.Controls.Add(lblKarsilama);
        pnlUst.Controls.Add(btnKodAra);
        pnlUst.Controls.Add(btnProfil);
        pnlUst.Controls.Add(btnGecmis);
        pnlUst.Controls.Add(btnStok);
        pnlUst.Controls.Add(btnSatislar);
        pnlUst.Controls.Add(btnMusteriler);
        pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new System.Drawing.Size(1180, 56);
        pnlUst.TabIndex = 4;
        //
        // lblUygulama
        //
        lblUygulama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblUygulama.ImageAlignToText = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
        lblUygulama.Location = new System.Drawing.Point(24, 8);
        lblUygulama.Name = "lblUygulama";
        lblUygulama.Size = new System.Drawing.Size(260, 40);
        lblUygulama.TabIndex = 0;
        lblUygulama.Text = "Boya Otomasyon Sistemi";
        //
        // lblKarsilama
        //
        lblKarsilama.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblKarsilama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblKarsilama.Location = new System.Drawing.Point(292, 8);
        lblKarsilama.Name = "lblKarsilama";
        lblKarsilama.Size = new System.Drawing.Size(260, 40);
        lblKarsilama.TabIndex = 1;
        //
        // btnProfil
        //
        btnProfil.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnProfil.Location = new System.Drawing.Point(1076, 10);
        btnProfil.Name = "btnProfil";
        btnProfil.Size = new System.Drawing.Size(88, 36);
        btnProfil.TabIndex = 7;
        btnProfil.Text = "Profilim";
        btnProfil.Click += btnProfil_Click;
        //
        // btnKodAra
        //
        btnKodAra.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnKodAra.Location = new System.Drawing.Point(868, 10);
        btnKodAra.Name = "btnKodAra";
        btnKodAra.Size = new System.Drawing.Size(104, 36);
        btnKodAra.TabIndex = 5;
        btnKodAra.Text = "Kodla ara";
        btnKodAra.Click += btnKodAra_Click;
        //
        // btnGecmis
        //
        btnGecmis.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnGecmis.Location = new System.Drawing.Point(980, 10);
        btnGecmis.Name = "btnGecmis";
        btnGecmis.Size = new System.Drawing.Size(88, 36);
        btnGecmis.TabIndex = 6;
        btnGecmis.Text = "Geçmiş";
        btnGecmis.Click += btnGecmis_Click;
        //
        // btnMusteriler
        //
        btnMusteriler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnMusteriler.Location = new System.Drawing.Point(564, 10);
        btnMusteriler.Name = "btnMusteriler";
        btnMusteriler.Size = new System.Drawing.Size(104, 36);
        btnMusteriler.TabIndex = 2;
        btnMusteriler.Text = "Müşteriler";
        btnMusteriler.Click += btnMusteriler_Click;
        //
        // btnSatislar
        //
        btnSatislar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnSatislar.Location = new System.Drawing.Point(676, 10);
        btnSatislar.Name = "btnSatislar";
        btnSatislar.Size = new System.Drawing.Size(92, 36);
        btnSatislar.TabIndex = 3;
        btnSatislar.Text = "Satışlar";
        btnSatislar.Click += btnSatislar_Click;
        //
        // btnStok
        //
        btnStok.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnStok.Location = new System.Drawing.Point(776, 10);
        btnStok.Name = "btnStok";
        btnStok.Size = new System.Drawing.Size(84, 36);
        btnStok.TabIndex = 4;
        btnStok.Text = "Stok";
        btnStok.Click += btnStok_Click;
        //
        // pnlArac
        //
        pnlArac.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        pnlArac.Controls.Add(lblMarka);
        pnlArac.Controls.Add(mruMarka);
        pnlArac.Controls.Add(lblModel);
        pnlArac.Controls.Add(mruModel);
        pnlArac.Controls.Add(lblYil);
        pnlArac.Controls.Add(mruYil);
        pnlArac.Controls.Add(chkMarkaGeneli);
        pnlArac.Controls.Add(lblAracDurum);
        chkMarkaGeneli.TabIndex = 6;
        chkMarkaGeneli.Location = new System.Drawing.Point(706, 36);
        chkMarkaGeneli.Size = new System.Drawing.Size(245, 24);
        chkMarkaGeneli.Properties.Caption = "Tüm modellerde ara";
        chkMarkaGeneli.CheckedChanged += chkMarkaGeneli_CheckedChanged;
        pnlArac.Location = new System.Drawing.Point(24, 72);
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new System.Drawing.Size(1132, 84);
        pnlArac.TabIndex = 1;
        //
        // lblMarka
        //
        lblMarka.Location = new System.Drawing.Point(16, 12);
        lblMarka.Name = "lblMarka";
        lblMarka.TabIndex = 0;
        lblMarka.Text = "Marka";
        //
        // mruMarka
        //
        mruMarka.Location = new System.Drawing.Point(16, 34);
        mruMarka.Name = "mruMarka";
        mruMarka.Properties.AllowRemoveMRUItems = false;
        mruMarka.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        mruMarka.Properties.ImmediatePopup = true;
        mruMarka.ToolTip = "Önerilerde Tab ve Shift+Tab ile gezinin. Enter ile seçin.";
        mruMarka.Properties.MaxItemCount = 100;
        mruMarka.Properties.MaxLength = 50;
        mruMarka.Size = new System.Drawing.Size(260, 32);
        mruMarka.TabIndex = 1;
        mruMarka.AddingMRUItem += OneriListesi_AddingMRUItem;
        mruMarka.EditValueChanged += mruMarka_EditValueChanged;
        //
        // lblModel
        //
        lblModel.Location = new System.Drawing.Point(292, 12);
        lblModel.Name = "lblModel";
        lblModel.TabIndex = 2;
        lblModel.Text = "Model";
        //
        // mruModel
        //
        mruModel.Location = new System.Drawing.Point(292, 34);
        mruModel.Name = "mruModel";
        mruModel.Properties.AllowRemoveMRUItems = false;
        mruModel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        mruModel.Properties.ImmediatePopup = true;
        mruModel.ToolTip = "Önerilerde Tab ve Shift+Tab ile gezinin. Enter ile seçin.";
        mruModel.Properties.MaxItemCount = 100;
        mruModel.Properties.MaxLength = 50;
        mruModel.Size = new System.Drawing.Size(260, 32);
        mruModel.TabIndex = 3;
        mruModel.AddingMRUItem += OneriListesi_AddingMRUItem;
        mruModel.EditValueChanged += mruModel_EditValueChanged;
        //
        // lblYil
        //
        lblYil.Location = new System.Drawing.Point(568, 12);
        lblYil.Name = "lblYil";
        lblYil.TabIndex = 4;
        lblYil.Text = "Yıl";
        //
        // mruYil
        //
        mruYil.Location = new System.Drawing.Point(568, 34);
        mruYil.Name = "mruYil";
        mruYil.Properties.AllowRemoveMRUItems = false;
        mruYil.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        mruYil.Properties.ImmediatePopup = true;
        mruYil.ToolTip = "Önerilerde Tab ve Shift+Tab ile gezinin. Enter ile seçin.";
        mruYil.Properties.MaxItemCount = 100;
        mruYil.Properties.MaxLength = 4;
        mruYil.Size = new System.Drawing.Size(120, 32);
        mruYil.TabIndex = 5;
        mruYil.AddingMRUItem += OneriListesi_AddingMRUItem;
        mruYil.EditValueChanged += mruYil_EditValueChanged;
        //
        // lblAracDurum
        //
        lblAracDurum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblAracDurum.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblAracDurum.Location = new System.Drawing.Point(710, 12);
        lblAracDurum.Name = "lblAracDurum";
        lblAracDurum.Size = new System.Drawing.Size(406, 18);
        lblAracDurum.TabIndex = 6;
        //
        // pnlRenk
        //
        pnlRenk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        pnlRenk.Controls.Add(lblKod);
        pnlRenk.Controls.Add(txtKod);
        pnlRenk.Controls.Add(lblRenkBaslik);
        pnlRenk.Controls.Add(grdRenkler);
        pnlRenk.Location = new System.Drawing.Point(24, 172);
        pnlRenk.Name = "pnlRenk";
        pnlRenk.Size = new System.Drawing.Size(440, 564);
        pnlRenk.TabIndex = 2;
        //
        // lblKod
        //
        lblKod.Location = new System.Drawing.Point(16, 42);
        lblKod.Name = "lblKod";
        lblKod.TabIndex = 0;
        lblKod.Text = "Araç etiketindeki kodu yazın veya listeden seçin";
        //
        // txtKod
        //
        txtKod.Location = new System.Drawing.Point(16, 64);
        txtKod.Name = "txtKod";
        txtKod.Properties.MaxLength = 20;
        txtKod.Size = new System.Drawing.Size(408, 32);
        txtKod.TabIndex = 1;
        txtKod.EditValueChanged += txtKod_EditValueChanged;
        //
        // lblRenkBaslik
        //
        lblRenkBaslik.Location = new System.Drawing.Point(16, 14);
        lblRenkBaslik.Name = "lblRenkBaslik";
        lblRenkBaslik.TabIndex = 5;
        lblRenkBaslik.Text = "Boya kodu";
        //
        // kartela
        //
        kartela.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        kartela.Location = new System.Drawing.Point(16, 16);
        kartela.Name = "kartela";
        kartela.Size = new System.Drawing.Size(644, 136);
        kartela.TabIndex = 6;
        //
        // lblToplamGram
        //
        lblToplamGram.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        lblToplamGram.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblToplamGram.Location = new System.Drawing.Point(400, 482);
        lblToplamGram.Name = "lblToplamGram";
        lblToplamGram.Size = new System.Drawing.Size(260, 40);
        lblToplamGram.TabIndex = 7;
        //
        // lblOrnekUyari
        //
        lblOrnekUyari.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        lblOrnekUyari.Location = new System.Drawing.Point(16, 530);
        lblOrnekUyari.Name = "lblOrnekUyari";
        lblOrnekUyari.TabIndex = 8;
        lblOrnekUyari.Text = "Örnek formül. Gerçek boyada kullanmayın.";
        //
        // grdRenkler
        //
        grdRenkler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        grdRenkler.Location = new System.Drawing.Point(16, 108);
        grdRenkler.MainView = gvwRenkler;
        grdRenkler.Name = "grdRenkler";
        grdRenkler.Size = new System.Drawing.Size(408, 440);
        grdRenkler.TabIndex = 4;
        grdRenkler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvwRenkler });
        //
        // gvwRenkler
        //
        gvwRenkler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colOnizleme, colRenkKod, colRenkAd });
        gvwRenkler.GridControl = grdRenkler;
        gvwRenkler.Name = "gvwRenkler";
        gvwRenkler.OptionsBehavior.Editable = false;
        gvwRenkler.OptionsFind.AlwaysVisible = true;
        gvwRenkler.OptionsFind.FindDelay = 200;
        gvwRenkler.OptionsFind.FindFilterColumns = "Kod;Ad";
        gvwRenkler.CustomDrawCell += gvwRenkler_CustomDrawCell;
        gvwRenkler.CustomDrawEmptyForeground += gvwRenkler_CustomDrawEmptyForeground;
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
        // colOnizleme
        //
        colOnizleme.Caption = " ";
        colOnizleme.FieldName = "HexRenk";
        colOnizleme.Name = "colOnizleme";
        colOnizleme.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
        colOnizleme.OptionsColumn.FixedWidth = true;
        colOnizleme.Visible = true;
        colOnizleme.VisibleIndex = 0;
        colOnizleme.Width = 48;
        //
        // colRenkKod
        //
        colRenkKod.Caption = "Boya kodu";
        colRenkKod.FieldName = "Kod";
        colRenkKod.Name = "colRenkKod";
        colRenkKod.Visible = true;
        colRenkKod.VisibleIndex = 1;
        colRenkKod.Width = 110;
        //
        // colRenkAd
        //
        colRenkAd.Caption = "Renk";
        colRenkAd.FieldName = "Ad";
        colRenkAd.Name = "colRenkAd";
        colRenkAd.Visible = true;
        colRenkAd.VisibleIndex = 2;
        colRenkAd.Width = 250;
        //
        // pnlKarisim
        //
        pnlKarisim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        pnlKarisim.Controls.Add(lblBoyaMarkasi);
        pnlKarisim.Controls.Add(cmbBoyaMarkasi);
        pnlKarisim.Controls.Add(lblLitre);
        pnlKarisim.Controls.Add(spnLitre);
        pnlKarisim.Controls.Add(btnHesapla);
        pnlKarisim.Controls.Add(btnTarif);
        pnlKarisim.Controls.Add(btnSatis);
        pnlKarisim.Controls.Add(grdKarisim);
        pnlKarisim.Controls.Add(lblToplam);
        pnlKarisim.Controls.Add(kartela);
        pnlKarisim.Controls.Add(lblToplamGram);
        pnlKarisim.Controls.Add(lblOrnekUyari);
        pnlKarisim.Location = new System.Drawing.Point(480, 172);
        pnlKarisim.Name = "pnlKarisim";
        pnlKarisim.Size = new System.Drawing.Size(676, 564);
        pnlKarisim.TabIndex = 3;
        //
        // lblBoyaMarkasi
        //
        lblBoyaMarkasi.Location = new System.Drawing.Point(16, 164);
        lblBoyaMarkasi.Name = "lblBoyaMarkasi";
        lblBoyaMarkasi.TabIndex = 5;
        lblBoyaMarkasi.Text = "Boya markası";
        //
        // cmbBoyaMarkasi
        //
        cmbBoyaMarkasi.Location = new System.Drawing.Point(16, 186);
        cmbBoyaMarkasi.Name = "cmbBoyaMarkasi";
        cmbBoyaMarkasi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbBoyaMarkasi.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbBoyaMarkasi.Size = new System.Drawing.Size(170, 32);
        cmbBoyaMarkasi.TabIndex = 0;
        cmbBoyaMarkasi.EditValueChanged += cmbBoyaMarkasi_EditValueChanged;
        //
        // lblLitre
        //
        lblLitre.Location = new System.Drawing.Point(198, 164);
        lblLitre.Name = "lblLitre";
        lblLitre.TabIndex = 0;
        lblLitre.Text = "Kaç litre?";
        //
        // spnLitre
        //
        spnLitre.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
        spnLitre.Location = new System.Drawing.Point(198, 186);
        spnLitre.Name = "spnLitre";
        spnLitre.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spnLitre.Properties.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        spnLitre.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
        spnLitre.Properties.Mask.EditMask = @"\d{0,3}(\R.\d{0,2})?";
        spnLitre.Properties.Mask.ShowPlaceHolders = false;
        spnLitre.Properties.Mask.UseMaskAsDisplayFormat = false;
        spnLitre.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnLitre.Properties.DisplayFormat.FormatString = "0.##";
        spnLitre.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnLitre.Properties.EditFormat.FormatString = "0.##";
        spnLitre.KeyPress += spnLitre_KeyPress;
        spnLitre.Enter += spnLitre_Enter;
        spnLitre.Size = new System.Drawing.Size(90, 32);
        spnLitre.TabIndex = 1;
        spnLitre.Spin += spnLitre_Spin;
        spnLitre.EditValueChanged += Karisim_EditValueChanged;
        //
        // btnHesapla
        //
        btnHesapla.Location = new System.Drawing.Point(300, 184);
        btnHesapla.Name = "btnHesapla";
        btnHesapla.Size = new System.Drawing.Size(92, 36);
        btnHesapla.TabIndex = 2;
        btnHesapla.Text = "Hesapla";
        btnHesapla.Click += btnHesapla_Click;
        //
        // btnSatis
        //
        btnSatis.Location = new System.Drawing.Point(404, 184);
        btnSatis.Name = "btnSatis";
        btnSatis.Size = new System.Drawing.Size(116, 36);
        btnSatis.TabIndex = 3;
        btnSatis.Text = "Satışı kaydet";
        btnSatis.Click += btnSatis_Click;
        //
        // btnTarif
        //
        btnTarif.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        btnTarif.Location = new System.Drawing.Point(520, 522);
        btnTarif.Name = "btnTarif";
        btnTarif.Size = new System.Drawing.Size(140, 32);
        btnTarif.TabIndex = 5;
        btnTarif.Text = "Tarifimi gir";
        btnTarif.Click += btnTarif_Click;
        //
        // grdKarisim
        //
        grdKarisim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        grdKarisim.Location = new System.Drawing.Point(16, 232);
        grdKarisim.MainView = gvwKarisim;
        grdKarisim.Name = "grdKarisim";
        grdKarisim.Size = new System.Drawing.Size(644, 244);
        grdKarisim.TabIndex = 4;
        grdKarisim.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvwKarisim });
        //
        // gvwKarisim
        //
        gvwKarisim.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colUrunNumarasi, colUrunAdi, colOran, colGram });
        gvwKarisim.GridControl = grdKarisim;
        gvwKarisim.Name = "gvwKarisim";
        gvwKarisim.OptionsBehavior.Editable = false;
        gvwKarisim.CustomDrawCell += gvwKarisim_CustomDrawCell;
        gvwKarisim.CustomDrawEmptyForeground += gvwKarisim_CustomDrawEmptyForeground;
        gvwKarisim.CustomUnboundColumnData += gvwKarisim_CustomUnboundColumnData;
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
        colUrunNumarasi.Width = 110;
        //
        // colUrunAdi
        //
        colUrunAdi.Caption = "Boya adı";
        colUrunAdi.FieldName = "UrunAdi";
        colUrunAdi.Name = "colUrunAdi";
        colUrunAdi.Visible = true;
        colUrunAdi.VisibleIndex = 1;
        colUrunAdi.Width = 190;
        //
        // colOran
        //
        colOran.Caption = "Oran";
        colOran.FieldName = "Oran";
        colOran.Name = "colOran";
        colOran.UnboundDataType = typeof(decimal);
        colOran.Visible = true;
        colOran.VisibleIndex = 2;
        colOran.Width = 210;
        //
        // colGram
        //
        colGram.Caption = "Gram";
        colGram.DisplayFormat.FormatString = "n1";
        colGram.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colGram.FieldName = "Gram";
        colGram.Name = "colGram";
        colGram.Visible = true;
        colGram.VisibleIndex = 3;
        colGram.Width = 110;
        //
        // lblToplam
        //
        lblToplam.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        lblToplam.Location = new System.Drawing.Point(16, 494);
        lblToplam.Name = "lblToplam";
        lblToplam.TabIndex = 4;
        //
        // AnaForm
        //
        AcceptButton = btnHesapla;
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        ClientSize = new System.Drawing.Size(1180, 752);
        Controls.Add(pnlArac);
        Controls.Add(pnlRenk);
        Controls.Add(pnlKarisim);
        Controls.Add(pnlUst);
        MinimumSize = new System.Drawing.Size(1040, 640);
        Name = "AnaForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Boya Otomasyon Sistemi";
        Load += AnaForm_Load;
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlArac).EndInit();
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)mruMarka.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)mruModel.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)mruYil.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlRenk).EndInit();
        pnlRenk.ResumeLayout(false);
        pnlRenk.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdRenkler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvwRenkler).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlKarisim).EndInit();
        pnlKarisim.ResumeLayout(false);
        pnlKarisim.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cmbBoyaMarkasi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnLitre.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdKarisim).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvwKarisim).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.PanelControl pnlUst;
    private DevExpress.XtraEditors.LabelControl lblUygulama;
    private DevExpress.XtraEditors.LabelControl lblKarsilama;
    private DevExpress.XtraEditors.LabelControl lblRenkBaslik;
    private BoyaOtomasyon.UI.RenkKartelasi kartela;
    private DevExpress.XtraGrid.Columns.GridColumn colOnizleme;
    private DevExpress.XtraGrid.Columns.GridColumn colOran;
    private DevExpress.XtraEditors.LabelControl lblToplamGram;
    private DevExpress.XtraEditors.LabelControl lblOrnekUyari;
    private DevExpress.XtraEditors.SimpleButton btnKodAra;
    private DevExpress.XtraEditors.SimpleButton btnProfil;
    private DevExpress.XtraEditors.SimpleButton btnGecmis;
    private DevExpress.XtraEditors.SimpleButton btnStok;
    private DevExpress.XtraEditors.SimpleButton btnSatislar;
    private DevExpress.XtraEditors.SimpleButton btnMusteriler;
    private DevExpress.XtraEditors.PanelControl pnlArac;
    private DevExpress.XtraEditors.LabelControl lblMarka;
    private DevExpress.XtraEditors.MRUEdit mruMarka;
    private DevExpress.XtraEditors.LabelControl lblModel;
    private DevExpress.XtraEditors.MRUEdit mruModel;
    private DevExpress.XtraEditors.LabelControl lblYil;
    private DevExpress.XtraEditors.MRUEdit mruYil;
    private DevExpress.XtraEditors.CheckEdit chkMarkaGeneli;
    private DevExpress.XtraEditors.LabelControl lblAracDurum;
    private DevExpress.XtraEditors.PanelControl pnlRenk;
    private DevExpress.XtraEditors.LabelControl lblKod;
    private DevExpress.XtraEditors.TextEdit txtKod;
    private DevExpress.XtraGrid.GridControl grdRenkler;
    private DevExpress.XtraGrid.Views.Grid.GridView gvwRenkler;
    private DevExpress.XtraGrid.Columns.GridColumn colRenkKod;
    private DevExpress.XtraGrid.Columns.GridColumn colRenkAd;
    private DevExpress.XtraEditors.PanelControl pnlKarisim;
    private DevExpress.XtraEditors.LabelControl lblBoyaMarkasi;
    private DevExpress.XtraEditors.ComboBoxEdit cmbBoyaMarkasi;
    private DevExpress.XtraEditors.LabelControl lblLitre;
    private DevExpress.XtraEditors.SpinEdit spnLitre;
    private DevExpress.XtraEditors.SimpleButton btnHesapla;
    private DevExpress.XtraEditors.SimpleButton btnTarif;
    private DevExpress.XtraEditors.SimpleButton btnSatis;
    private DevExpress.XtraGrid.GridControl grdKarisim;
    private DevExpress.XtraGrid.Views.Grid.GridView gvwKarisim;
    private DevExpress.XtraGrid.Columns.GridColumn colUrunNumarasi;
    private DevExpress.XtraGrid.Columns.GridColumn colUrunAdi;
    private DevExpress.XtraGrid.Columns.GridColumn colGram;
    private DevExpress.XtraEditors.LabelControl lblToplam;
}
