using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using BoyaOtomasyon.UI.Formlar;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        UserLookAndFeel.Default.SetSkinStyle("WXI");

        Veritabani veritabani = new Veritabani(Veritabani.VarsayilanDosyaYolu());
        try
        {
            veritabani.Hazirla();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show("Veritabanı açılamadı:\n" + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Kullanici? kullanici;
        using (GirisForm giris = new GirisForm(new KullaniciServisi(veritabani)))
        {
            if (giris.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            kullanici = giris.GirisYapan;
        }

        if (kullanici != null)
        {
            Application.Run(new AnaForm(veritabani, kullanici));
        }
    }
}
