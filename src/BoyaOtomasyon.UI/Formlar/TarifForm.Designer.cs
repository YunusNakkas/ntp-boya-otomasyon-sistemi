using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

partial class TarifForm
{
    private readonly LabelControl lblBaslik = new LabelControl();
    private readonly LabelControl lblBilgi = new LabelControl();
    private readonly PanelControl pnlTarif = new PanelControl();
    private readonly LabelControl lblKod = new LabelControl();
    private readonly TextEdit txtKod = new TextEdit();
    private readonly LabelControl lblAd = new LabelControl();
    private readonly TextEdit txtAd = new TextEdit();
    private readonly GridControl grdUrunler = new GridControl();
    private readonly GridView gvwUrunler = new GridView();
    private readonly GridColumn colNumara = new GridColumn();
    private readonly GridColumn colAd = new GridColumn();
    private readonly GridColumn colGram = new GridColumn();
    private readonly RepositoryItemTextEdit txtGram = new RepositoryItemTextEdit();
    private readonly LabelControl lblToplam = new LabelControl();
    private readonly SimpleButton btnKaydet = new SimpleButton();
    private readonly SimpleButton btnSil = new SimpleButton();
    private readonly SimpleButton btnVazgec = new SimpleButton();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(600, 640);
        MinimumSize = new Size(560, 520);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        Text = "Kendi tarifim";

        lblBaslik.Text = "Kendi tarifim";
        lblBaslik.Location = new Point(24, 20);
        lblBilgi.Location = new Point(24, 60);

        pnlTarif.Location = new Point(24, 92);
        pnlTarif.Size = new Size(552, 464);
        pnlTarif.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlTarif.TabIndex = 0;

        lblKod.Text = "Boya kodu";
        lblKod.Location = new Point(16, 12);
        txtKod.Location = new Point(16, 34);
        txtKod.Properties.AutoHeight = false;
        txtKod.Properties.MaxLength = 20;
        txtKod.Size = new Size(160, 32);
        txtKod.TabIndex = 0;

        lblAd.Text = "Renk adı";
        lblAd.Location = new Point(192, 12);
        txtAd.Location = new Point(192, 34);
        txtAd.Properties.AutoHeight = false;
        txtAd.Properties.MaxLength = 60;
        txtAd.Size = new Size(344, 32);
        txtAd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtAd.TabIndex = 1;

        txtGram.Mask.MaskType = MaskType.RegEx;
        txtGram.Mask.EditMask = @"\d{0,4}(\R.\d?)?";
        txtGram.Mask.ShowPlaceHolders = false;
        txtGram.KeyPress += txtGram_KeyPress;
        txtGram.ParseEditValue += txtGram_ParseEditValue;

        colNumara.Caption = "Boya no";
        colNumara.FieldName = "UrunNumarasi";
        colNumara.OptionsColumn.AllowEdit = false;
        colNumara.OptionsColumn.AllowFocus = false;
        colNumara.Visible = true;
        colNumara.VisibleIndex = 0;
        colNumara.Width = 120;
        colAd.Caption = "Boya adı";
        colAd.FieldName = "UrunAdi";
        colAd.OptionsColumn.AllowEdit = false;
        colAd.OptionsColumn.AllowFocus = false;
        colAd.Visible = true;
        colAd.VisibleIndex = 1;
        colAd.Width = 260;
        colGram.Caption = "Gram";
        colGram.FieldName = "Gram";
        colGram.ColumnEdit = txtGram;
        colGram.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colGram.DisplayFormat.FormatString = "0.#;;";
        colGram.Visible = true;
        colGram.VisibleIndex = 2;
        colGram.Width = 120;

        gvwUrunler.GridControl = grdUrunler;
        gvwUrunler.Columns.AddRange(new GridColumn[] { colNumara, colAd, colGram });
        gvwUrunler.OptionsMenu.EnableColumnMenu = false;
        gvwUrunler.OptionsCustomization.AllowSort = false;
        gvwUrunler.OptionsCustomization.AllowFilter = false;
        gvwUrunler.OptionsNavigation.EnterMoveNextColumn = true;
        gvwUrunler.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDown;
        gvwUrunler.CellValueChanged += gvwUrunler_CellValueChanged;
        grdUrunler.MainView = gvwUrunler;
        grdUrunler.ViewCollection.Add(gvwUrunler);
        grdUrunler.RepositoryItems.Add(txtGram);
        grdUrunler.Location = new Point(16, 80);
        grdUrunler.Size = new Size(520, 336);
        grdUrunler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grdUrunler.TabIndex = 2;

        lblToplam.Location = new Point(16, 428);
        lblToplam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        btnKaydet.Text = "Tarifi kaydet";
        btnKaydet.Location = new Point(24, 580);
        btnKaydet.Size = new Size(152, 36);
        btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnKaydet.TabIndex = 1;
        btnKaydet.Click += btnKaydet_Click;
        btnVazgec.Text = "Vazgeç";
        btnVazgec.Location = new Point(192, 580);
        btnVazgec.Size = new Size(120, 36);
        btnVazgec.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnVazgec.TabIndex = 2;
        btnVazgec.DialogResult = DialogResult.Cancel;
        btnSil.Text = "Tarifi sil";
        btnSil.Location = new Point(456, 580);
        btnSil.Size = new Size(120, 36);
        btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSil.TabIndex = 3;
        btnSil.Click += btnSil_Click;

        pnlTarif.Controls.Add(lblKod);
        pnlTarif.Controls.Add(txtKod);
        pnlTarif.Controls.Add(lblAd);
        pnlTarif.Controls.Add(txtAd);
        pnlTarif.Controls.Add(grdUrunler);
        pnlTarif.Controls.Add(lblToplam);
        Controls.Add(lblBaslik);
        Controls.Add(lblBilgi);
        Controls.Add(pnlTarif);
        Controls.Add(btnKaydet);
        Controls.Add(btnVazgec);
        Controls.Add(btnSil);
        CancelButton = btnVazgec;
        ResumeLayout(false);
        PerformLayout();
    }
}