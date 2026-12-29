using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;

namespace BoyaOtomasyon.UI.Formlar;

public partial class MusterilerForm : XtraForm, ISayfa
{
    public event EventHandler? AracSecildi;
    private bool _sayfa;
    public void SayfaOlarakHazirla()
    {
        _sayfa = true;
        CancelButton = null;
        kapat.Visible = false;
        ac.Left = kapat.Right - ac.Width;
    }

    public bool Ayrilabilir()
    {
        return true;
    }

    public void Yenile()
    {
        int? secim = (araclar.GetFocusedRow() as MusteriAraci)?.Id;
        Ara(null, EventArgs.Empty);
        if (secim.HasValue)
        {
            int satir = araclar.LocateByValue(nameof(MusteriAraci.Id), secim.Value);
            if (satir >= 0)
            {
                araclar.FocusedRowHandle = satir;
            }
        }
    }

    private readonly MusteriServisi _musteriler;
    private readonly SatisServisi _satislar;
    public MusteriAraci? SecilenArac { get; private set; }

    public MusterilerForm(MusteriServisi musteriler, SatisServisi satislar)
    {
        _musteriler = musteriler;
        _satislar = satislar;
        InitializeComponent();
        Tema.FormuHazirla(this);
        Tema.Tablo(araclar);
        Tema.Tablo(gecmis);
    }

    private void Ara(object? sender, EventArgs e)
    {
        aracTablosu.DataSource = _musteriler.Ara(arama.Text);
        araclar.FocusedRowHandle = 0;
        SecimiGoster();
    }

    private void SecimDegisti(object? sender, FocusedRowChangedEventArgs e)
    {
        SecimiGoster();
    }

    private void SecimiGoster()
    {
        var arac = araclar.GetFocusedRow() as MusteriAraci;
        ac.Enabled = duzenle.Enabled = sil.Enabled = ekArac.Enabled = arac != null;
        satisTablosu.DataSource = arac == null ? null : _satislar.AracSatislari(arac.Id);
        gecmisBasligi.Text = arac == null ? "Satış geçmişi" : "Satış geçmişi  ·  " + arac.Plaka;
    }

    private void AracBos(object? sender, CustomDrawEventArgs e)
    {
        Tema.BosTabloMesaji(e, string.IsNullOrWhiteSpace(arama.Text)
            ? "Kayıt yok. Yeni müşteri ile ilk aracı ekleyin."
            : "Eşleşme yok. Plaka, ad veya telefon bilgisini kontrol edin.");
    }

    private void SatisBos(object? sender, CustomDrawEventArgs e)
    {
        Tema.BosTabloMesaji(e, araclar.GetFocusedRow() == null
            ? "Satışlarını görmek için bir araç seçin." : "Bu araca ait satış yok.");
    }

    private void AracAc(object? sender, EventArgs e)
    {
        if (araclar.GetFocusedRow() is MusteriAraci arac)
        {
            SecilenArac = arac;
            if (!_sayfa)
            {
                DialogResult = DialogResult.OK;
            }
            AracSecildi?.Invoke(this, EventArgs.Empty);
        }
    }

    private void Sil(object? sender, EventArgs e)
    {
        if (araclar.GetFocusedRow() is not MusteriAraci arac)
        {
            return;
        }
        string soru = arac.Plaka + " plakalı araç silinsin mi? Müşterinin başka aracı yoksa müşteri de " +
            "silinir. Satışlar müşteri ve plaka bilgisi olmadan kalır.";
        if (XtraMessageBox.Show(this, soru, "Aracı sil", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }
        _musteriler.Sil(arac.Id);
        Ara(null, EventArgs.Empty);
    }

    private void Duzenle(object? sender, EventArgs e)
    {
        var arac = new MusteriAraci();
        if (sender != yeni)
        {
            if (araclar.GetFocusedRow() is not MusteriAraci secim)
            {
                return;
            }
            arac = sender == duzenle ? secim : new MusteriAraci
            {
                MusteriId = secim.MusteriId, AdSoyad = secim.AdSoyad, Telefon = secim.Telefon
            };
        }
        using var form = new AracKaydiForm(_musteriler, arac);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            arama.Text = "";
            Ara(null, EventArgs.Empty);
            araclar.FocusedRowHandle = araclar.LocateByValue(nameof(MusteriAraci.Id), form.KayitId);
            SecimiGoster();
        }
    }
}

internal partial class AracKaydiForm : XtraForm
{
    private readonly MusteriServisi _servis;
    private readonly MusteriAraci _arac;
    public int KayitId { get; private set; }

    public AracKaydiForm(MusteriServisi servis, MusteriAraci arac)
    {
        _servis = servis;
        _arac = arac;
        InitializeComponent();
        Tema.FormuHazirla(this);
        ad.Text = arac.AdSoyad;
        telefon.Text = arac.Telefon;
        plaka.Text = arac.Plaka;
        marka.Text = arac.Marka;
        model.Text = arac.Model;
        yil.Text = arac.Yil == 0 ? "" : arac.Yil.ToString();
        kod.Text = arac.RenkKodu;
        notlar.Text = arac.Aciklama;
        ad.Properties.ReadOnly = telefon.Properties.ReadOnly = arac.Id == 0 && arac.MusteriId != 0;
    }

    private void Kaydet(object? sender, EventArgs e)
    {
        int deger = 0;
        if (yil.Text.Trim().Length > 0 && (!int.TryParse(yil.Text, out deger) || deger < 1000 || deger > 9999))
        {
            XtraMessageBox.Show(this, "Yılı dört rakamla girin veya boş bırakın.", Text);
            yil.Focus();
            return;
        }
        var kayit = new MusteriAraci
        {
            Id = _arac.Id, MusteriId = _arac.MusteriId, AdSoyad = ad.Text, Telefon = telefon.Text,
            Plaka = plaka.Text, Marka = marka.Text, Model = model.Text, Yil = deger,
            RenkKodu = kod.Text, Aciklama = notlar.Text
        };
        IslemSonucu sonuc = _servis.Kaydet(kayit);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        KayitId = kayit.Id;
        DialogResult = DialogResult.OK;
    }
}
