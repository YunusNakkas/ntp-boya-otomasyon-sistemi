using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

partial class StokHareketForm
{
    private readonly LabelControl lblBaslik = new LabelControl();
    private readonly LabelControl lblBoya = new LabelControl();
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
        ClientSize = new Size(400, 260);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;

        lblBaslik.Location = new Point(24, 20);
        lblBoya.Location = new Point(24, 62);
        lblGram.Location = new Point(24, 96);
        OndalikAlan.Hazirla(txtGram.Properties, 8, 2);
        txtGram.Properties.AutoHeight = false;
        txtGram.Location = new Point(24, 118);
        txtGram.Size = new Size(352, 32);
        txtGram.TabIndex = 0;
        txtGram.EditValueChanged += txtGram_EditValueChanged;
        lblSonuc.AutoSizeMode = LabelAutoSizeMode.None;
        lblSonuc.Location = new Point(24, 160);
        lblSonuc.Size = new Size(352, 22);

        btnTamam.Location = new Point(24, 200);
        btnTamam.Size = new Size(152, 36);
        btnTamam.TabIndex = 1;
        btnTamam.Click += btnTamam_Click;
        btnVazgec.Text = "Vazgeç";
        btnVazgec.Location = new Point(256, 200);
        btnVazgec.Size = new Size(120, 36);
        btnVazgec.TabIndex = 2;
        btnVazgec.DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[] { lblBaslik, lblBoya, lblGram, txtGram, lblSonuc, btnTamam, btnVazgec });
        AcceptButton = btnTamam;
        CancelButton = btnVazgec;
        ResumeLayout(false);
        PerformLayout();
    }
}