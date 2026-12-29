using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BoyaOtomasyon.UI.Formlar;

partial class StokHareketForm
{
    private readonly LabelControl lblBaslik = new LabelControl();
    private readonly LabelControl lblBoya = new LabelControl();
    private readonly LookUpEdit lkpBoya = new LookUpEdit();
    private readonly LabelControl lblGram = new LabelControl();
    private readonly TextEdit txtGram = new TextEdit();
    private readonly LabelControl lblSonuc = new LabelControl();
    private readonly SimpleButton btnTamam = new SimpleButton();
    private readonly SimpleButton btnVazgec = new SimpleButton();

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(400, 304);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;

        lblBaslik.Location = new Point(24, 20);
        lblBoya.Location = new Point(24, 62);
        lblBoya.Text = "Boya";
        lkpBoya.Properties.AutoHeight = false;
        lkpBoya.Properties.Columns.Add(new LookUpColumnInfo("UrunNumarasi", 90, "Boya no"));
        lkpBoya.Properties.Columns.Add(new LookUpColumnInfo("UrunAdi", 170, "Boya adı"));
        lkpBoya.Properties.Columns.Add(new LookUpColumnInfo("Gram", 80, "Stok (g)"));
        lkpBoya.Properties.Columns.Add(new LookUpColumnInfo("Baslik", 0, "") { Visible = false });
        lkpBoya.Properties.ValueMember = "UrunNumarasi";
        lkpBoya.Properties.DisplayMember = "Baslik";
        lkpBoya.Properties.NullText = "Boya seçin";
        lkpBoya.Properties.TextEditStyle = TextEditStyles.Standard;
        lkpBoya.Properties.SearchMode = SearchMode.AutoFilter;
        lkpBoya.Properties.PopupFilterMode = PopupFilterMode.Contains;
        lkpBoya.Properties.DropDownRows = 12;
        lkpBoya.Location = new Point(24, 84);
        lkpBoya.Size = new Size(352, 32);
        lkpBoya.TabIndex = 0;
        lkpBoya.EditValueChanged += Alan_EditValueChanged;
        lblGram.Location = new Point(24, 140);
        OndalikAlan.Hazirla(txtGram.Properties, 8, 2);
        txtGram.Properties.AutoHeight = false;
        txtGram.Location = new Point(24, 162);
        txtGram.Size = new Size(352, 32);
        txtGram.TabIndex = 1;
        txtGram.EditValueChanged += Alan_EditValueChanged;
        lblSonuc.AutoSizeMode = LabelAutoSizeMode.None;
        lblSonuc.Location = new Point(24, 204);
        lblSonuc.Size = new Size(352, 22);

        btnTamam.Location = new Point(24, 244);
        btnTamam.Size = new Size(152, 36);
        btnTamam.TabIndex = 2;
        btnTamam.Click += btnTamam_Click;
        btnVazgec.Text = "Vazgeç";
        btnVazgec.Location = new Point(256, 244);
        btnVazgec.Size = new Size(120, 36);
        btnVazgec.TabIndex = 3;
        btnVazgec.DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[] { lblBaslik, lblBoya, lkpBoya, lblGram, txtGram, lblSonuc, btnTamam, btnVazgec });
        AcceptButton = btnTamam;
        CancelButton = btnVazgec;
        ResumeLayout(false);
        PerformLayout();
    }
}