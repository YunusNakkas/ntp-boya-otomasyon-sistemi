using System.Text;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using BoyaOtomasyon.UI.Formlar;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += ArayuzHatasi;
        AppDomain.CurrentDomain.UnhandledException += UygulamaHatasi;
        ApplicationConfiguration.Initialize();
        Tema.Uygula();

        string dosya = Veritabani.VarsayilanDosyaYolu();
        OtomatikYedek.Alin(dosya, DateTime.Today);
        Veritabani veritabani = new Veritabani(dosya);
        try
        {
            veritabani.Hazirla();
        }
        catch (Exception hata)
        {
            Kaydet(hata);
            XtraMessageBox.Show("Veritabanı açılamadı. Veri klasörünün erişim izinlerini kontrol edin.", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // "Çıkış yap" denince giriş ekranına dönülür; pencere kapatılınca uygulama biter.
        while (OturumAc(veritabani))
        {
        }
    }

    /// <summary>Giriş yaptırıp ana pencereyi açar; kullanıcı oturumu kapattıysa true döner.</summary>
    private static bool OturumAc(Veritabani veritabani)
    {
        Kullanici? kullanici;
        using (GirisForm giris = new GirisForm(new KullaniciServisi(veritabani)))
        {
            if (giris.ShowDialog() != DialogResult.OK)
            {
                return false;
            }
            kullanici = giris.GirisYapan;
        }

        if (kullanici == null)
        {
            return false;
        }
        using AnaForm ana = new AnaForm(veritabani, kullanici);
        Application.Run(ana);
        return ana.CikisIstendi;
    }

    private static readonly object GunlukKilidi = new object();

    private static void ArayuzHatasi(object sender, ThreadExceptionEventArgs e)
    {
        HataBildir(e.Exception);
        Application.Exit();
    }

    private static void UygulamaHatasi(object sender, UnhandledExceptionEventArgs e)
    {
        HataBildir(e.ExceptionObject as Exception);
    }

    private static void HataBildir(Exception? hata)
    {
        Kaydet(hata);
        MessageBox.Show("Beklenmeyen bir hata oluştu. Uygulamayı yeniden açın. Sorun sürerse destek alın.",
            "Boya Otomasyon", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private static void Kaydet(Exception? hata)
    {
        try
        {
            lock (GunlukKilidi)
            {
                string klasor = Path.GetDirectoryName(Veritabani.VarsayilanDosyaYolu())!;
                GunlugeYaz(klasor, hata);
            }
        }
        catch (Exception)
        {
            // Günlük yazılamasa bile kullanıcıya hata mesajı gösterilir.
        }
    }

    private static void GunlugeYaz(string klasor, Exception? hata)
    {
        string yol = Path.Combine(klasor, "hata.log");
        // Hata mesajı, dosya yolu ve kullanıcı girdileri kişisel bilgi içerebilir.
        string satir = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " +
            hata?.GetType().Name + " " + hata?.HResult.ToString("X8") + " " +
            hata?.TargetSite?.DeclaringType?.Name + "." + hata?.TargetSite?.Name + Environment.NewLine;
        var dosya = new FileInfo(yol);
        if (dosya.Exists && dosya.Length + Encoding.UTF8.GetByteCount(satir) > 1024 * 1024)
        {
            File.Move(yol, yol + ".1", true);
        }
        File.AppendAllText(yol, satir);
    }
}
