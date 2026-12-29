using BoyaOtomasyon.Core.Veri;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BoyaOtomasyon.UI.Formlar;

public partial class ProfilForm : XtraForm
{
    private readonly ProfilServisi _profilServisi;
    private readonly KullaniciServisi _kullaniciServisi;
    private readonly int _kullaniciId;
    private readonly Dictionary<string, string[]> _iller = IlceleriOku();
    private string[] _ilceler = Array.Empty<string>();
    private bool _onerilerYukleniyor;
    private readonly List<CheckEdit> _markalar = new List<CheckEdit>();

    /// <summary>Kullanıcı oturumu kapatmak istedi.</summary>
    public bool CikisIstendi { get; private set; }

    public ProfilForm(ProfilServisi profilServisi, KullaniciServisi kullaniciServisi, int kullaniciId, List<string> boyaMarkalari)
    {
        _profilServisi = profilServisi;
        _kullaniciServisi = kullaniciServisi;
        _kullaniciId = kullaniciId;
        InitializeComponent();
        MarkaKutulariniEkle(boyaMarkalari);
        OnerileriDoldur(mruIl, _iller.Keys.ToArray());
        mruIl.AddingMRUItem += OneriListesi_AddingMRUItem;
        mruIlce.AddingMRUItem += OneriListesi_AddingMRUItem;
        mruIl.EditValueChanged += mruIl_EditValueChanged;
        GorunumuUygula();
        Doldur(_profilServisi.Getir(_kullaniciId));
    }

    /// <summary>Uygulamadaki her boya markası için bir kutu koyar; böylece birden fazlası seçilebilir.</summary>
    private void MarkaKutulariniEkle(List<string> boyaMarkalari)
    {
        int en = (txtDigerMarka.Left - lblBayiMarkasi.Left) / Math.Max(1, boyaMarkalari.Count);
        foreach (string marka in boyaMarkalari)
        {
            CheckEdit kutu = new CheckEdit();
            kutu.Text = marka;
            kutu.Properties.AutoHeight = false;
            kutu.Location = new Point(lblBayiMarkasi.Left + _markalar.Count * en, txtDigerMarka.Top);
            kutu.Size = new Size(en, txtDigerMarka.Height);
            kutu.TabIndex = 8;
            pnlBayi.Controls.Add(kutu);
            _markalar.Add(kutu);
        }
    }

    /// <summary>Kayıtlı markaları işaretler; uygulamada olmayanlar "Başka marka" alanında kalır.</summary>
    private void MarkalariGoster(string kayitli)
    {
        List<string> diger = new List<string>();
        foreach (string parca in kayitli.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            bool bulundu = false;
            foreach (CheckEdit kutu in _markalar)
            {
                // Eski kayıtlarda yalnızca "Standox" yazılmış olabilir.
                if ((kutu.Text + " ").StartsWith(parca + " ", StringComparison.OrdinalIgnoreCase))
                {
                    kutu.Checked = true;
                    bulundu = true;
                }
            }
            if (!bulundu)
            {
                diger.Add(parca);
            }
        }
        txtDigerMarka.Text = string.Join(", ", diger);
    }

    private string SecilenMarkalar()
    {
        List<string> secilen = new List<string>();
        foreach (CheckEdit kutu in _markalar)
        {
            if (kutu.Checked)
            {
                secilen.Add(kutu.Text);
            }
        }
        if (txtDigerMarka.Text.Trim().Length > 0)
        {
            secilen.Add(txtDigerMarka.Text.Trim());
        }
        return string.Join(", ", secilen);
    }

    private void OnerileriDoldur(MRUEdit alan, string[] oneriler)
    {
        _onerilerYukleniyor = true;
        alan.Properties.Items.Clear();
        alan.Properties.Items.AddRange(oneriler);
        _onerilerYukleniyor = false;
    }

    /// <summary>Öneriler yalnızca hazır listeden gelir; yazılanlar listeye eklenmez.</summary>
    private void OneriListesi_AddingMRUItem(object? sender, AddingMRUItemEventArgs e)
    {
        e.Cancel = !_onerilerYukleniyor;
    }

    /// <summary>Seçilen ilin ilçelerini önerir; il değişince eski ilin ilçesini temizler.</summary>
    private void mruIl_EditValueChanged(object? sender, EventArgs e)
    {
        if (!_iller.TryGetValue(mruIl.Text.Trim(), out string[]? ilceler))
        {
            OnerileriDoldur(mruIlce, Array.Empty<string>());
            return;
        }
        OnerileriDoldur(mruIlce, ilceler);
        string yazili = mruIlce.Text.Trim();
        if (_ilceler.Contains(yazili, StringComparer.CurrentCultureIgnoreCase)
            && !ilceler.Contains(yazili, StringComparer.CurrentCultureIgnoreCase))
        {
            mruIlce.Text = "";
        }
        _ilceler = ilceler;
    }

    private void btnCikis_Click(object? sender, EventArgs e)
    {
        if (XtraMessageBox.Show(this, "Oturum kapatılıp giriş ekranına dönülsün mü? Kaydetmediğiniz değişiklikler kaybolur.",
            "Çıkış yap", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
        {
            CikisIstendi = true;
            DialogResult = DialogResult.Cancel;
        }
    }

    private void GorunumuUygula()
    {
        Tema.FormuHazirla(this);
        Tema.Etiket(lblBaslik, Tema.Baslik, Tema.Murekkep);
        Tema.Yuzey(pnlKisisel);
        Tema.Yuzey(pnlBayi);
        Tema.Etiket(lblKisisel, Tema.Bolum, Tema.Murekkep);
        Tema.Etiket(lblBayi, Tema.Bolum, Tema.Murekkep);
        foreach (LabelControl etiket in new[] { lblAdSoyad, lblKullaniciAdi, lblGorev, lblTelefon, lblEposta,
            lblBayiAdi, lblBayiKodu, lblBayiMarkasi, lblVergiDairesi, lblVergiNo, lblIl, lblIlce, lblAdres })
        {
            Tema.Etiket(etiket, Tema.Govde, Tema.Soluk);
        }
        Tema.BirincilDugme(btnKaydet);
    }

    private void Doldur(Profil profil)
    {
        txtAdSoyad.Text = profil.AdSoyad;
        txtKullaniciAdi.Text = profil.KullaniciAdi;
        txtGorev.Text = profil.Gorev;
        txtTelefon.Text = profil.Telefon;
        txtEposta.Text = profil.Eposta;
        txtBayiAdi.Text = profil.BayiAdi;
        txtBayiKodu.Text = profil.BayiKodu;
        MarkalariGoster(profil.BayiMarkasi);
        txtVergiDairesi.Text = profil.VergiDairesi;
        txtVergiNo.Text = profil.VergiNo;
        mruIl.Text = profil.Il;
        mruIlce.Text = profil.Ilce;
        memAdres.Text = profil.Adres;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        Profil profil = new Profil();
        profil.AdSoyad = txtAdSoyad.Text;
        profil.Gorev = txtGorev.Text;
        profil.Telefon = txtTelefon.Text;
        profil.Eposta = txtEposta.Text;
        profil.BayiAdi = txtBayiAdi.Text;
        profil.BayiKodu = txtBayiKodu.Text;
        profil.BayiMarkasi = SecilenMarkalar();
        profil.VergiDairesi = txtVergiDairesi.Text;
        profil.VergiNo = txtVergiNo.Text;
        profil.Il = mruIl.Text;
        profil.Ilce = mruIlce.Text;
        profil.Adres = memAdres.Text;

        IslemSonucu sonuc = _profilServisi.Kaydet(_kullaniciId, profil);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, "Profil kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
    }

    private void btnParola_Click(object? sender, EventArgs e)
    {
        using ParolaDegistirForm form = new ParolaDegistirForm(_kullaniciServisi, _kullaniciId);
        form.ShowDialog(this);
    }

    private static YedekServisi YedekServisiniAc()
    {
        return new YedekServisi(new Veritabani(Veritabani.VarsayilanDosyaYolu()));
    }

    private void btnYedek_Click(object? sender, EventArgs e)
    {
        using var sec = new SaveFileDialog();
        sec.Filter = "Boya Otomasyon yedeği (*.db)|*.db";
        sec.FileName = "Boya-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".db";
        if (sec.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }
        IslemSonucu sonuc = YedekServisiniAc().Yedekle(sec.FileName);
        XtraMessageBox.Show(this, sonuc.Mesaj, "Yedekle", MessageBoxButtons.OK,
            sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private void btnYukle_Click(object? sender, EventArgs e)
    {
        using var sec = new OpenFileDialog();
        sec.Filter = "Boya Otomasyon yedeği (*.db)|*.db|Tüm dosyalar (*.*)|*.*";
        if (sec.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }
        string mesaj = "Tüm kullanıcıların verileri seçilen yedekle değiştirilecek. Önce mevcut veriler yedeklenecek. " +
            "Kaydedilmemiş değişiklikler kaybolacak ve uygulama yeniden başlayacak. Devam edilsin mi?";
        if (XtraMessageBox.Show(this, mesaj, "Geri yükle", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }
        IslemSonucu sonuc = YedekServisiniAc().GeriYukle(sec.FileName);
        XtraMessageBox.Show(this, sonuc.Mesaj, "Geri yükle", MessageBoxButtons.OK,
            sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (sonuc.Basarili)
        {
            Application.Restart();
        }
    }

    private void btnHakkinda_Click(object? sender, EventArgs e)
    {
        using var form = new HakkindaForm();
        form.ShowDialog(this);
    }

    /// <summary>İl adlarını ve ilçelerini gömülü listeden okur.</summary>
    private static Dictionary<string, string[]> IlceleriOku()
    {
        Dictionary<string, string[]> iller = new Dictionary<string, string[]>(StringComparer.CurrentCultureIgnoreCase);
        using Stream kaynak = typeof(ProfilForm).Assembly.GetManifestResourceStream("Ilceler.txt")!;
        using StreamReader okuyucu = new StreamReader(kaynak);
        while (okuyucu.ReadLine() is string satir)
        {
            int ayirac = satir.IndexOf(':');
            iller.Add(satir.Substring(0, ayirac), satir.Substring(ayirac + 1).Split(','));
        }
        return iller;
    }
}
