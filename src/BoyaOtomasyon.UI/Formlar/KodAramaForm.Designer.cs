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
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Boya koduyla ara";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(810, 510);
        MinimumSize = new Size(790, 430);
        ShowInTaskbar = false;
        LabelControl baslik = new LabelControl();
        baslik.Text = "Boya koduyla ara";
        Tema.Etiket(baslik, Tema.Baslik, Tema.Murekkep);
        baslik.Location = new Point(24, 24);
        txtArama.Properties.AutoHeight = false;
        txtArama.Location = new Point(24, 76);
        txtArama.Size = new Size(224, 32);
        txtArama.Properties.Appearance.Font = Tema.Kod;
        txtArama.Properties.Appearance.Options.UseFont = true;
        txtArama.Properties.NullValuePrompt = "Örn. 040 veya 356B";
        txtArama.Properties.MaxLength = 20;
        txtArama.TabIndex = 0;
        durum.Location = new Point(264, 82);
        tablo.Location = new Point(24, 124);
        tablo.Size = new Size(762, 310);
        tablo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tablo.TabIndex = 1;
        tablo.MainView = gorunum;
        gorunum.GridControl = tablo;
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsBehavior.AutoPopulateColumns = false;
        var kod = gorunum.Columns.AddVisible("Kod", "Kod");
        kod.Width = 85;
        kod.AppearanceCell.Font = Tema.Kod;
        kod.AppearanceCell.Options.UseFont = true;
        gorunum.Columns.AddVisible("Renk", "Renk adı").Width = 275;
        gorunum.Columns.AddVisible("Marka", "Marka").Width = 115;
        gorunum.Columns.AddVisible("ModelEtiketi", "Model").Width = 160;
        gorunum.Columns.AddVisible("Yillar", "Katalog yılı").Width = 115;
        Tema.Tablo(gorunum);
        Tema.BirincilDugme(ac);
        var yilEtiketi = new LabelControl();
        yilEtiketi.Text = "Araç yılı";
        yilEtiketi.Location = new Point(24, 458);
        yilEtiketi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Tema.Etiket(yilEtiketi, Tema.GovdeKalin, Tema.Murekkep);
        yil.Properties.AutoHeight = false;
        yil.Location = new Point(104, 452);
        yil.Size = new Size(170, 32);
        yil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        yil.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        yil.Properties.NullText = "Yıl seçin";
        yil.TabIndex = 2;
        ac.Text = "Seçimi aç";
        ac.Location = new Point(522, 450);
        ac.Size = new Size(136, 36);
        ac.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        ac.TabIndex = 3;
        SimpleButton kapat = new SimpleButton();
        kapat.Text = "Vazgeç";
        kapat.Location = new Point(674, 450);
        kapat.Size = new Size(112, 36);
        kapat.Anchor = ac.Anchor;
        kapat.TabIndex = 4;
        kapat.DialogResult = DialogResult.Cancel;
        AcceptButton = ac;
        CancelButton = kapat;
        Controls.AddRange(new Control[] { baslik, yilEtiketi, txtArama, durum, tablo, yil, ac, kapat });
        gorunum.FocusedRowChanged += SatirDegisti;
        gorunum.CustomDrawEmptyForeground += BosTabloyuCiz;
        txtArama.EditValueChanged += Ara;
        ac.Click += SecimiAc;
        ResumeLayout(false);
        PerformLayout();
    }
}
