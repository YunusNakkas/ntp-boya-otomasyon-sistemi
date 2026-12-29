using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

internal partial class KodAramaForm : XtraForm
{
    private readonly BoyaServisi _servis;
    public KodEslesmesi? Secim { get; private set; }
    public int Yil { get; private set; }

    public KodAramaForm(BoyaServisi servis, string kod)
    {
        _servis = servis;
        InitializeComponent();
        Tema.FormuHazirla(this);
        txtArama.Text = kod;
        if (kod.Length == 0)
        {
            Ara(null, EventArgs.Empty);
        }
    }

    private void Ara(object? sender, EventArgs e)
    {
        List<KodEslesmesi> liste = _servis.KoduAra(txtArama.Text);
        tablo.DataSource = liste;
        gorunum.FocusedRowHandle = 0;
        YillariDoldur();
        bool bos = string.IsNullOrWhiteSpace(txtArama.Text);
        bool bulunamadi = !bos && liste.Count == 0;
        Tema.Etiket(durum, Tema.Govde, bulunamadi ? Tema.Uyari : Tema.Soluk);
        durum.Text = bos ? "Baştaki sıfırlar dahil tam kodu yazın."
            : liste.Count == 0 ? "Eşleşme yok. Kodu ve baştaki sıfırları kontrol edin."
            : liste.Count + " eşleşme · Araç etiketinden doğrulayın.";
    }

    private void SatirDegisti(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
    {
        YillariDoldur();
    }

    private void YillariDoldur()
    {
        yil.SelectedIndex = -1;
        yil.Properties.Items.Clear();
        if (gorunum.GetFocusedRow() is KodEslesmesi kayit)
        {
            for (int i = kayit.SonYil; i >= kayit.IlkYil; i--)
            {
                yil.Properties.Items.Add(i);
            }
            if (kayit.SonYil == kayit.IlkYil)
            {
                yil.SelectedIndex = 0;
            }
        }
        yil.Enabled = yil.Properties.Items.Count > 0;
        ac.Enabled = yil.Enabled;
    }

    private void SecimiAc(object? sender, EventArgs e)
    {
        if (gorunum.GetFocusedRow() is not KodEslesmesi kayit)
        {
            return;
        }
        if (yil.SelectedItem is not int secilen || secilen < kayit.IlkYil || secilen > kayit.SonYil)
        {
            yil.Focus();
            yil.ShowPopup();
            return;
        }
        Secim = kayit;
        Yil = secilen;
        DialogResult = DialogResult.OK;
    }

    private void BosTabloyuCiz(object? sender, DevExpress.XtraGrid.Views.Base.CustomDrawEventArgs e)
    {
        string mesaj = "Bu kod hiçbir araçta bulunamadı";
        if (string.IsNullOrWhiteSpace(txtArama.Text))
        {
            mesaj = "Kodu yazınca uyan araçlar burada listelenir";
        }
        Tema.BosTabloMesaji(e, mesaj);
    }
}
