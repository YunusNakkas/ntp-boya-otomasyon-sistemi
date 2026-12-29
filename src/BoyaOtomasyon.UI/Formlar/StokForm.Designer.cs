using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

partial class StokForm
{
    private readonly LabelControl lblBaslik = new LabelControl();
    private readonly LabelControl lblBoyaMarkasi = new LabelControl();
    private readonly ComboBoxEdit cmbBoyaMarkasi = new ComboBoxEdit();
    private readonly PanelControl pnlStok = new PanelControl();
    private readonly GridControl grdStok = new GridControl();
    private readonly GridView gvwStok = new GridView();
    private readonly GridColumn colNumara = new GridColumn();
    private readonly GridColumn colAd = new GridColumn();
    private readonly GridColumn colGram = new GridColumn();
    private readonly GridColumn colFiyat = new GridColumn();
    private readonly GridColumn colUyari = new GridColumn();
    private readonly RepositoryItemTextEdit txtSayi = new RepositoryItemTextEdit();
    private readonly LabelControl lblOzet = new LabelControl();
    private readonly LabelControl lblIpucu = new LabelControl();
    private readonly SimpleButton btnEkle = new SimpleButton();
    private readonly SimpleButton btnCikar = new SimpleButton();
    private readonly SimpleButton btnYeni = new SimpleButton();
    private readonly SimpleButton btnSil = new SimpleButton();
    private readonly SimpleButton btnKaydet = new SimpleButton();
    private readonly SimpleButton btnKapat = new SimpleButton();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(860, 640);
        MinimumSize = new Size(760, 480);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        Text = "Stok";

        lblBaslik.Text = "Stok ve fiyatlar";
        lblBaslik.Location = new Point(24, 20);
        lblBoyaMarkasi.Text = "Boya markası";
        lblBoyaMarkasi.Location = new Point(596, 8);
        lblBoyaMarkasi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbBoyaMarkasi.Properties.AutoHeight = false;
        cmbBoyaMarkasi.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        cmbBoyaMarkasi.Location = new Point(596, 28);
        cmbBoyaMarkasi.Size = new Size(240, 32);
        cmbBoyaMarkasi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbBoyaMarkasi.TabIndex = 0;
        cmbBoyaMarkasi.SelectedIndexChanged += cmbBoyaMarkasi_SelectedIndexChanged;

        pnlStok.Location = new Point(24, 76);
        pnlStok.Size = new Size(812, 484);
        pnlStok.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlStok.TabIndex = 1;

        OndalikAlan.Hazirla(txtSayi, 8, 2);
        SutunHazirla(colNumara, "Boya no", "UrunNumarasi", 0, 100, false);
        SutunHazirla(colAd, "Boya adı", "UrunAdi", 1, 210, false);
        SutunHazirla(colGram, "Stok (g)", "Gram", 2, 110, true);
        SutunHazirla(colFiyat, "Kilo fiyatı (TL)", "KiloFiyati", 3, 130, true);
        SutunHazirla(colUyari, "Uyarı sınırı (g)", "UyariGram", 4, 130, true);
        colFiyat.ToolTip = "KDV hariç alış fiyatı";
        colUyari.ToolTip = "Stok bu miktara inince uyarılır. 0 ise uyarı yoktur.";

        gvwStok.GridControl = grdStok;
        gvwStok.Columns.AddRange(new GridColumn[] { colNumara, colAd, colGram, colFiyat, colUyari });
        gvwStok.OptionsMenu.EnableColumnMenu = false;
        gvwStok.OptionsCustomization.AllowSort = false;
        gvwStok.OptionsCustomization.AllowFilter = false;
        gvwStok.OptionsNavigation.EnterMoveNextColumn = true;
        gvwStok.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDown;
        gvwStok.CellValueChanged += gvwStok_CellValueChanged;
        gvwStok.FocusedRowChanged += gvwStok_FocusedRowChanged;
        gvwStok.RowCellStyle += gvwStok_RowCellStyle;
        grdStok.MainView = gvwStok;
        grdStok.ViewCollection.Add(gvwStok);
        grdStok.RepositoryItems.Add(txtSayi);
        grdStok.Location = new Point(16, 64);
        grdStok.Size = new Size(780, 372);
        grdStok.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnEkle.Text = "Stoka ekle";
        btnEkle.Location = new Point(16, 16);
        btnEkle.Size = new Size(128, 36);
        btnEkle.TabIndex = 0;
        btnEkle.Click += btnEkle_Click;
        btnCikar.Text = "Stoktan çıkar";
        btnCikar.Location = new Point(156, 16);
        btnCikar.Size = new Size(128, 36);
        btnCikar.TabIndex = 1;
        btnCikar.Click += btnCikar_Click;
        btnYeni.Text = "Yeni boya";
        btnYeni.ToolTip = "Listede olmayan bir boya ekler";
        btnYeni.Location = new Point(296, 16);
        btnYeni.Size = new Size(116, 36);
        btnYeni.TabIndex = 2;
        btnYeni.Click += btnYeni_Click;
        btnSil.Text = "Boyayı sil";
        btnSil.ToolTip = "Yalnızca sizin eklediğiniz boyalar silinebilir";
        btnSil.Location = new Point(680, 16);
        btnSil.Size = new Size(116, 36);
        btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSil.TabIndex = 3;
        btnSil.Click += btnSil_Click;
        grdStok.TabIndex = 4;
        lblIpucu.Text = "Fiyatı ve uyarı sınırını tabloya yazıp kaydedin.";
        lblIpucu.Location = new Point(192, 590);
        lblIpucu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblOzet.Location = new Point(16, 450);
        lblOzet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        btnKaydet.Text = "Tabloyu kaydet";
        btnKaydet.Location = new Point(24, 580);
        btnKaydet.Size = new Size(152, 36);
        btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnKaydet.TabIndex = 2;
        btnKaydet.Click += btnKaydet_Click;
        btnKapat.Text = "Kapat";
        btnKapat.Location = new Point(716, 580);
        btnKapat.Size = new Size(120, 36);
        btnKapat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnKapat.TabIndex = 3;
        btnKapat.DialogResult = DialogResult.Cancel;

        pnlStok.Controls.Add(grdStok);
        pnlStok.Controls.Add(lblOzet);
        pnlStok.Controls.Add(btnEkle);
        pnlStok.Controls.Add(btnCikar);
        pnlStok.Controls.Add(btnYeni);
        pnlStok.Controls.Add(btnSil);
        Controls.Add(lblIpucu);
        Controls.Add(lblBaslik);
        Controls.Add(lblBoyaMarkasi);
        Controls.Add(cmbBoyaMarkasi);
        Controls.Add(pnlStok);
        Controls.Add(btnKaydet);
        Controls.Add(btnKapat);
        CancelButton = btnKapat;
        FormClosing += StokForm_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }

    private void SutunHazirla(GridColumn sutun, string baslik, string alan, int sira, int en, bool sayi)
    {
        sutun.Caption = baslik;
        sutun.FieldName = alan;
        sutun.Visible = true;
        sutun.VisibleIndex = sira;
        sutun.Width = en;
        if (sayi)
        {
            sutun.ColumnEdit = txtSayi;
            sutun.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            sutun.DisplayFormat.FormatString = "#,0.##";
        }
        else
        {
            sutun.OptionsColumn.AllowEdit = false;
            sutun.OptionsColumn.AllowFocus = false;
        }
    }
}