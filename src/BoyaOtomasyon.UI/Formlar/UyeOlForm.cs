using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

public partial class UyeOlForm : XtraForm
{
    private readonly KullaniciServisi _kullaniciServisi;

    public string KullaniciAdi { get; private set; } = "";

    public UyeOlForm(KullaniciServisi kullaniciServisi)
    {
        _kullaniciServisi = kullaniciServisi;
        InitializeComponent();
        Tema.FormuHazirla(this);
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (txtParola.Text != txtParolaTekrar.Text)
        {
            XtraMessageBox.Show(this, "Parolalar eşleşmiyor. İki alana da aynı parolayı girin.", "Üye olunamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        IslemSonucu sonuc = _kullaniciServisi.UyeOl(txtAdSoyad.Text, txtKullaniciAdi.Text, txtParola.Text);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, "Üye olunamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        XtraMessageBox.Show(this, sonuc.Mesaj, "Üye ol", MessageBoxButtons.OK, MessageBoxIcon.Information);
        KullaniciAdi = txtKullaniciAdi.Text.Trim();
        DialogResult = DialogResult.OK;
    }
}
