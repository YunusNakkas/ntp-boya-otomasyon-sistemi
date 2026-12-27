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
        grpArac = new DevExpress.XtraEditors.GroupControl();
        lblMarka = new DevExpress.XtraEditors.LabelControl();
        lkpMarka = new DevExpress.XtraEditors.LookUpEdit();
        lblModel = new DevExpress.XtraEditors.LabelControl();
        lkpModel = new DevExpress.XtraEditors.LookUpEdit();
        lblYil = new DevExpress.XtraEditors.LabelControl();
        cmbYil = new DevExpress.XtraEditors.ComboBoxEdit();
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
        lblLitre = new DevExpress.XtraEditors.LabelControl();
        spnLitre = new DevExpress.XtraEditors.SpinEdit();
        btnHesapla = new DevExpress.XtraEditors.SimpleButton();
        grdKarisim = new DevExpress.XtraGrid.GridControl();
        gvwKarisim = new DevExpress.XtraGrid.Views.Grid.GridView();
        colBilesenKodu = new DevExpress.XtraGrid.Columns.GridColumn();
        colBilesenAdi = new DevExpress.XtraGrid.Columns.GridColumn();
        colGram = new DevExpress.XtraGrid.Columns.GridColumn();
        lblToplam = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)grpArac).BeginInit();
        grpArac.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)lkpMarka.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lkpModel.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbYil.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpRenk).BeginInit();
        grpRenk.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdRenkler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvwRenkler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grpKarisim).BeginInit();
        grpKarisim.SuspendLayout();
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
        // grpArac
        //
        grpArac.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        grpArac.Controls.Add(lblMarka);
        grpArac.Controls.Add(lkpMarka);
        grpArac.Controls.Add(lblModel);
        grpArac.Controls.Add(lkpModel);
        grpArac.Controls.Add(lblYil);
        grpArac.Controls.Add(cmbYil);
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
        // lkpMarka
        //
        lkpMarka.Location = new System.Drawing.Point(16, 60);
        lkpMarka.Name = "lkpMarka";
        lkpMarka.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        lkpMarka.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Marka") });
        lkpMarka.Properties.DisplayMember = "Ad";
        lkpMarka.Properties.NullText = "Seçiniz";
        lkpMarka.Properties.ShowFooter = false;
        lkpMarka.Properties.ShowHeader = false;
        lkpMarka.Properties.ValueMember = "Id";
        lkpMarka.Size = new System.Drawing.Size(290, 30);
        lkpMarka.TabIndex = 1;
        lkpMarka.EditValueChanged += lkpMarka_EditValueChanged;
        //
        // lblModel
        //
        lblModel.Location = new System.Drawing.Point(330, 40);
        lblModel.Name = "lblModel";
        lblModel.TabIndex = 2;
        lblModel.Text = "Model";
        //
        // lkpModel
        //
        lkpModel.Enabled = false;
        lkpModel.Location = new System.Drawing.Point(330, 60);
        lkpModel.Name = "lkpModel";
        lkpModel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        lkpModel.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Model") });
        lkpModel.Properties.DisplayMember = "Ad";
        lkpModel.Properties.NullText = "Seçiniz";
        lkpModel.Properties.ShowFooter = false;
        lkpModel.Properties.ShowHeader = false;
        lkpModel.Properties.ValueMember = "Id";
        lkpModel.Size = new System.Drawing.Size(290, 30);
        lkpModel.TabIndex = 3;
        lkpModel.EditValueChanged += lkpModel_EditValueChanged;
        //
        // lblYil
        //
        lblYil.Location = new System.Drawing.Point(644, 40);
        lblYil.Name = "lblYil";
        lblYil.TabIndex = 4;
        lblYil.Text = "Yıl";
        //
        // cmbYil
        //
        cmbYil.Enabled = false;
        cmbYil.Location = new System.Drawing.Point(644, 60);
        cmbYil.Name = "cmbYil";
        cmbYil.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbYil.Properties.NullText = "Seçiniz";
        cmbYil.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbYil.Size = new System.Drawing.Size(160, 30);
        cmbYil.TabIndex = 5;
        cmbYil.EditValueChanged += cmbYil_EditValueChanged;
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
        grpRenk.Text = "2. Boya kodu";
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
        lblRenkAdi.Location = new System.Drawing.Point(242, 66);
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
        gvwRenkler.OptionsMenu.EnableColumnMenu = false;
        gvwRenkler.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvwRenkler.OptionsView.ShowGroupPanel = false;
        gvwRenkler.OptionsView.ShowIndicator = false;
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
        grpKarisim.Controls.Add(lblLitre);
        grpKarisim.Controls.Add(spnLitre);
        grpKarisim.Controls.Add(btnHesapla);
        grpKarisim.Controls.Add(grdKarisim);
        grpKarisim.Controls.Add(lblToplam);
        grpKarisim.Location = new System.Drawing.Point(500, 180);
        grpKarisim.Name = "grpKarisim";
        grpKarisim.Size = new System.Drawing.Size(476, 436);
        grpKarisim.TabIndex = 3;
        grpKarisim.Text = "3. Miktar ve karışım";
        //
        // lblLitre
        //
        lblLitre.Location = new System.Drawing.Point(16, 40);
        lblLitre.Name = "lblLitre";
        lblLitre.TabIndex = 0;
        lblLitre.Text = "Kaç litre?";
        //
        // spnLitre
        //
        spnLitre.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
        spnLitre.Location = new System.Drawing.Point(16, 60);
        spnLitre.Name = "spnLitre";
        spnLitre.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spnLitre.Properties.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        spnLitre.Properties.MaskSettings.Set("mask", "n2");
        spnLitre.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
        spnLitre.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 65536 });
        spnLitre.Size = new System.Drawing.Size(150, 30);
        spnLitre.TabIndex = 1;
        spnLitre.EditValueChanged += spnLitre_EditValueChanged;
        //
        // btnHesapla
        //
        btnHesapla.Location = new System.Drawing.Point(182, 57);
        btnHesapla.Name = "btnHesapla";
        btnHesapla.Size = new System.Drawing.Size(140, 32);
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
        gvwKarisim.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colBilesenKodu, colBilesenAdi, colGram });
        gvwKarisim.GridControl = grdKarisim;
        gvwKarisim.Name = "gvwKarisim";
        gvwKarisim.OptionsBehavior.Editable = false;
        gvwKarisim.OptionsMenu.EnableColumnMenu = false;
        gvwKarisim.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvwKarisim.OptionsView.ShowGroupPanel = false;
        gvwKarisim.OptionsView.ShowIndicator = false;
        //
        // colBilesenKodu
        //
        colBilesenKodu.Caption = "Kod";
        colBilesenKodu.FieldName = "BilesenKodu";
        colBilesenKodu.Name = "colBilesenKodu";
        colBilesenKodu.Visible = true;
        colBilesenKodu.VisibleIndex = 0;
        colBilesenKodu.Width = 90;
        //
        // colBilesenAdi
        //
        colBilesenAdi.Caption = "Boya";
        colBilesenAdi.FieldName = "BilesenAdi";
        colBilesenAdi.Name = "colBilesenAdi";
        colBilesenAdi.Visible = true;
        colBilesenAdi.VisibleIndex = 1;
        colBilesenAdi.Width = 210;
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
        ((System.ComponentModel.ISupportInitialize)lkpMarka.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lkpModel.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbYil.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpRenk).EndInit();
        grpRenk.ResumeLayout(false);
        grpRenk.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdRenkler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvwRenkler).EndInit();
        ((System.ComponentModel.ISupportInitialize)grpKarisim).EndInit();
        grpKarisim.ResumeLayout(false);
        grpKarisim.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)spnLitre.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdKarisim).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvwKarisim).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.LabelControl lblKarsilama;
    private DevExpress.XtraEditors.GroupControl grpArac;
    private DevExpress.XtraEditors.LabelControl lblMarka;
    private DevExpress.XtraEditors.LookUpEdit lkpMarka;
    private DevExpress.XtraEditors.LabelControl lblModel;
    private DevExpress.XtraEditors.LookUpEdit lkpModel;
    private DevExpress.XtraEditors.LabelControl lblYil;
    private DevExpress.XtraEditors.ComboBoxEdit cmbYil;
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
    private DevExpress.XtraEditors.LabelControl lblLitre;
    private DevExpress.XtraEditors.SpinEdit spnLitre;
    private DevExpress.XtraEditors.SimpleButton btnHesapla;
    private DevExpress.XtraGrid.GridControl grdKarisim;
    private DevExpress.XtraGrid.Views.Grid.GridView gvwKarisim;
    private DevExpress.XtraGrid.Columns.GridColumn colBilesenKodu;
    private DevExpress.XtraGrid.Columns.GridColumn colBilesenAdi;
    private DevExpress.XtraGrid.Columns.GridColumn colGram;
    private DevExpress.XtraEditors.LabelControl lblToplam;
}
