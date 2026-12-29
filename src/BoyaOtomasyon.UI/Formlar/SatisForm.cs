using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

/// <summary>Hesaplanan karışımın müşterisini ve fiyatını alıp satışı kaydeder.</summary>
public partial class SatisForm : XtraForm
{
    private readonly SatisServisi _satisServisi;
    private readonly MusteriServisi _musteriServisi;
    private readonly HesapKaydi _hesap;
    private readonly List<KarisimSatiri> _satirlar;
    private readonly MaliyetSonucu _maliyet;

    public SatisForm(SatisServisi satisServisi, StokServisi stokServisi, MusteriServisi musteriServisi,
        HesapKaydi hesap, List<KarisimSatiri> satirlar, int? aracId)
    {
        _satisServisi = satisServisi;
        _musteriServisi = musteriServisi;
        _hesap = hesap;
        _satirlar = satirlar;
        _maliyet = stokServisi.MaliyetHesapla(hesap.BoyaMarkasi, satirlar);
        InitializeComponent();
        GorunumuUygula();

        lblBilgi.Text = hesap.Renk + "  ·  " + hesap.Litre.ToString("0.##") + " litre" + Environment.NewLine + hesap.Arac;
        lblMaliyetTutar.Text = _maliyet.Tutar.ToString("N2") + " TL";
        MusterileriDoldur(aracId);
        SatisOranlari oranlar = satisServisi.OranlariGetir();
        txtKar.EditValue = oranlar.Kar;
        txtKdv.EditValue = oranlar.Kdv;
        FiyatiOner();

        chkStok.Checked = _maliyet.StokuYetersiz.Count == 0;
        chkStok.Enabled = chkStok.Checked;
        lblUyari.Text = Uyarilar();
    }

    private void GorunumuUygula()
    {
        Tema.FormuHazirla(this);
        Tema.Etiket(lblBaslik, Tema.Baslik, Tema.Murekkep);
        Tema.Etiket(lblBilgi, Tema.Govde, Tema.Soluk);
        Tema.Etiket(lblUyari, Tema.Govde, Tema.Uyari);
        Tema.Etiket(lblMaliyetTutar, Tema.Bolum, Tema.Murekkep);
        foreach (LabelControl etiket in new[] { lblMusteri, lblMaliyet, lblKar, lblKdv, lblFiyat })
        {
            Tema.Etiket(etiket, Tema.Govde, Tema.Soluk);
        }
        Tema.Yuzey(pnlSatis);
        Tema.BirincilDugme(btnKaydet);
    }

    private string Uyarilar()
    {
        List<string> uyarilar = new List<string>();
        if (!_hesap.KendiTarifi)
        {
            uyarilar.Add("Örnek formülle hesaplandı. Gerçek boyada kullanmayın.");
        }
        if (_maliyet.FiyatiEksik.Count > 0)
        {
            uyarilar.Add("Kilo fiyatı girilmemiş, maliyet eksik: " + string.Join(", ", _maliyet.FiyatiEksik));
        }
        if (_maliyet.StokuYetersiz.Count > 0)
        {
            uyarilar.Add("Stok yetmiyor, stoktan düşülmeyecek: " + string.Join(", ", _maliyet.StokuYetersiz));
        }
        return string.Join(Environment.NewLine, uyarilar);
    }

    private void MusterileriDoldur(int? secilecek)
    {
        lkpMusteri.Properties.DataSource = _musteriServisi.Ara("");
        lkpMusteri.EditValue = secilecek;
    }

    private void Oran_EditValueChanged(object? sender, EventArgs e)
    {
        FiyatiOner();
    }

    private void FiyatiOner()
    {
        txtFiyat.EditValue = SatisServisi.FiyatOner(_maliyet.Tutar, Sayi(txtKar), Sayi(txtKdv));
    }

    private static decimal Sayi(TextEdit alan)
    {
        return alan.EditValue is decimal sayi ? sayi : 0;
    }

    private void btnMusteriler_Click(object? sender, EventArgs e)
    {
        using MusterilerForm form = new MusterilerForm(_musteriServisi, _satisServisi);
        form.ShowDialog(this);
        MusterileriDoldur(form.SecilenArac?.Id ?? lkpMusteri.EditValue as int?);
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (!Validate())
        {
            return;
        }
        SatisOranlari oranlar = new SatisOranlari();
        oranlar.Kar = Sayi(txtKar);
        oranlar.Kdv = Sayi(txtKdv);

        Satis satis = new Satis();
        satis.HesapId = _hesap.Id;
        satis.AracId = (lkpMusteri.GetSelectedDataRow() as MusteriAraci)?.Id;
        satis.Tarih = DateTime.Now;
        satis.Maliyet = _maliyet.Tutar;
        satis.KdvOrani = oranlar.Kdv;
        satis.Fiyat = Sayi(txtFiyat);
        satis.StokDustu = chkStok.Checked;
        if (satis.Fiyat == 0 && XtraMessageBox.Show(this, "Satış fiyatı 0 TL. Yine de kaydedilsin mi?", "Satış",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }

        IslemSonucu sonuc = _satisServisi.OranlariKaydet(oranlar);
        if (sonuc.Basarili)
        {
            sonuc = _satisServisi.Kaydet(satis, _satirlar);
        }
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, "Satış kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
    }
}