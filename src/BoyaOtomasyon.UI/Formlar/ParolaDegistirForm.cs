using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

public partial class ParolaDegistirForm : XtraForm
{
    private readonly KullaniciServisi _servis;
    private readonly int _kullaniciId;

    public ParolaDegistirForm(KullaniciServisi servis, int kullaniciId)
    {
        _servis = servis;
        _kullaniciId = kullaniciId;
        InitializeComponent();
        Tema.FormuHazirla(this);
    }

    private void Kaydet(object? sender, EventArgs e)
    {
        if (yeni.Text != tekrar.Text)
        {
            XtraMessageBox.Show(this, "Yeni parolalar eşleşmiyor. İki alana da aynı parolayı girin.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            tekrar.Focus();
            tekrar.SelectAll();
            return;
        }

        IslemSonucu sonuc = _servis.ParolaDegistir(_kullaniciId, mevcut.Text, yeni.Text);
        XtraMessageBox.Show(this, sonuc.Mesaj, Text, MessageBoxButtons.OK,
            sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (sonuc.Basarili)
        {
            DialogResult = DialogResult.OK;
            return;
        }

        TextEdit alan = yeni.Text.Length < KullaniciServisi.EnAzParolaUzunlugu ? yeni : mevcut;
        alan.Focus();
        alan.SelectAll();
    }
}
