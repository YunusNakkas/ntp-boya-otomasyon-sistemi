using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

public partial class GirisForm : XtraForm
{
    private readonly KullaniciServisi _kullaniciServisi;

    public Kullanici? GirisYapan { get; private set; }

    public GirisForm(KullaniciServisi kullaniciServisi)
    {
        _kullaniciServisi = kullaniciServisi;
        InitializeComponent();
        Tema.FormuHazirla(this);
    }

    private void btnGiris_Click(object? sender, EventArgs e)
    {
        GirisYapan = _kullaniciServisi.GirisYap(txtKullaniciAdi.Text, txtParola.Text);
        if (GirisYapan == null)
        {
            XtraMessageBox.Show(this, "Kullanıcı adı veya parola hatalı. Bilgilerinizi kontrol edip tekrar deneyin.", "Giriş yapılamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtParola.Text = "";
            txtParola.Focus();
            return;
        }

        DialogResult = DialogResult.OK;
    }

    private void btnUyeOl_Click(object? sender, EventArgs e)
    {
        using UyeOlForm form = new UyeOlForm(_kullaniciServisi);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            txtKullaniciAdi.Text = form.KullaniciAdi;
            txtParola.Text = "";
            txtParola.Focus();
        }
    }
}
