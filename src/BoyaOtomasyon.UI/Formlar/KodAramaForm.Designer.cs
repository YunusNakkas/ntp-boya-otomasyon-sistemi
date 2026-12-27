using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

internal partial class KodAramaForm
{
    private readonly TextEdit txtArama = new TextEdit();
    private readonly LabelControl durum = new LabelControl();
    private readonly GridControl tablo = new GridControl();
    private readonly GridView gorunum = new GridView();
    private readonly ComboBoxEdit yil = new ComboBoxEdit();
    private readonly SimpleButton ac = new SimpleButton();

    private void InitializeComponent()
    {
        SuspendLayout();
        Text = "Boya koduyla ara";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(810, 510);
        MinimumSize = new Size(790, 430);
        ShowInTaskbar = false;
        LabelControl baslik = new LabelControl();
        baslik.Text = "Boya kodu";
        baslik.Location = new Point(20, 27);
        txtArama.Location = new Point(112, 20);
        txtArama.Size = new Size(205, 30);
        txtArama.Properties.NullValuePrompt = "Örn. 040 veya 356B";
        txtArama.Properties.MaxLength = 20;
        txtArama.TabIndex = 0;
        durum.Location = new Point(335, 27);
        tablo.Location = new Point(20, 66);
        tablo.Size = new Size(770, 368);
        tablo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tablo.TabIndex = 1;
        tablo.MainView = gorunum;
        gorunum.GridControl = tablo;
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsBehavior.AutoPopulateColumns = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.Columns.AddVisible("Kod", "Kod").Width = 85;
        gorunum.Columns.AddVisible("Renk", "Renk adı").Width = 275;
        gorunum.Columns.AddVisible("Marka", "Marka").Width = 115;
        gorunum.Columns.AddVisible("ModelEtiketi", "Model").Width = 160;
        gorunum.Columns.AddVisible("Yillar", "Katalog yılı").Width = 115;
        yil.Location = new Point(20, 454);
        yil.Size = new Size(170, 30);
        yil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        yil.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        yil.Properties.NullText = "Yıl seçin";
        yil.TabIndex = 2;
        ac.Text = "Seçimi aç";
        ac.Location = new Point(530, 451);
        ac.Size = new Size(136, 36);
        ac.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        ac.TabIndex = 3;
        SimpleButton kapat = new SimpleButton();
        kapat.Text = "Vazgeç";
        kapat.Location = new Point(678, 451);
        kapat.Size = new Size(112, 36);
        kapat.Anchor = ac.Anchor;
        kapat.TabIndex = 4;
        kapat.DialogResult = DialogResult.Cancel;
        AcceptButton = ac;
        CancelButton = kapat;
        Controls.AddRange(new Control[] { baslik, txtArama, durum, tablo, yil, ac, kapat });
        gorunum.FocusedRowChanged += SatirDegisti;
        txtArama.EditValueChanged += Ara;
        ac.Click += SecimiAc;
        ResumeLayout(false);
        PerformLayout();
    }
}
