using System.Globalization;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;

namespace BoyaOtomasyon.UI.Formlar;

/// <summary>Bayinin kendi tarifini girdiği ekran. Örnek gramlar bilerek önerilmez; kaydedilince gerçek tarif sanılırdı.</summary>
public partial class TarifForm : XtraForm
{
    private readonly TarifServisi _tarifServisi;
    private readonly string _marka;
    private readonly string _boyaMarkasi;
    private readonly string _acilanKod = "";
    private readonly List<KarisimSatiri> _satirlar;

    /// <summary>Kaydedilen veya silinen tarifin kodu.</summary>
    public string Kod { get; private set; } = "";

    public TarifForm(TarifServisi tarifServisi, string marka, string boyaMarkasi, string kod, string renkAdi)
    {
        _tarifServisi = tarifServisi;
        _marka = marka;
        _boyaMarkasi = boyaMarkasi;
        _satirlar = tarifServisi.UrunleriGetir(boyaMarkasi);
        InitializeComponent();

        txtKod.Text = kod;
        txtAd.Text = renkAdi;
        Tarif? kayitli = tarifServisi.Getir(marka, kod, boyaMarkasi);
        if (kayitli != null)
        {
            _acilanKod = kayitli.Kod;
            txtAd.Text = kayitli.Ad;
            foreach (KarisimSatiri satir in _satirlar)
            {
                foreach (KarisimSatiri eski in kayitli.Satirlar)
                {
                    if (eski.UrunNumarasi == satir.UrunNumarasi)
                    {
                        satir.Gram = eski.Gram;
                    }
                }
            }
        }
        btnSil.Visible = kayitli != null;
        lblBilgi.Text = marka + "  ·  " + boyaMarkasi + "  ·  1 litre için gram yazın";
        grdUrunler.DataSource = _satirlar;
        GorunumuUygula();
        ToplamiYenile();
    }

    private void GorunumuUygula()
    {
        Tema.FormuHazirla(this);
        Tema.Etiket(lblBaslik, Tema.Baslik, Tema.Murekkep);
        Tema.Etiket(lblBilgi, Tema.Govde, Tema.Soluk);
        Tema.Etiket(lblKod, Tema.Govde, Tema.Soluk);
        Tema.Etiket(lblAd, Tema.Govde, Tema.Soluk);
        Tema.Etiket(lblToplam, Tema.Bolum, Tema.Murekkep);
        Tema.Yuzey(pnlTarif);
        Tema.BirincilDugme(btnKaydet);
        Tema.Tablo(gvwUrunler);
        colNumara.AppearanceCell.Font = Tema.Kod;
        colNumara.AppearanceCell.Options.UseFont = true;
        colGram.AppearanceCell.Font = Tema.Kod;
        colGram.AppearanceCell.Options.UseFont = true;
    }

    private void ToplamiYenile()
    {
        decimal toplam = 0;
        foreach (KarisimSatiri satir in _satirlar)
        {
            toplam += satir.Gram;
        }
        lblToplam.Text = "1 litre toplamı  " + toplam.ToString("N1") + " g";
    }

    private void gvwUrunler_CellValueChanged(object? sender, CellValueChangedEventArgs e)
    {
        ToplamiYenile();
    }

    /// <summary>Nokta da ondalık ayırıcı sayılır; ana ekrandaki litre alanıyla aynı davranır.</summary>
    private void txtGram_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == '.' || e.KeyChar == ',')
        {
            e.KeyChar = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];
        }
    }

    /// <summary>Silinip boş bırakılan gram 0 sayılır.</summary>
    private void txtGram_ParseEditValue(object? sender, ConvertEditValueEventArgs e)
    {
        if (e.Value is string || e.Value == null)
        {
            decimal.TryParse(e.Value as string, NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out decimal gram);
            e.Value = gram;
            e.Handled = true;
        }
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (!gvwUrunler.PostEditor() || !gvwUrunler.UpdateCurrentRow())
        {
            return;
        }

        string kod = txtKod.Text.Trim();
        bool baskaKod = !string.Equals(kod, _acilanKod, StringComparison.OrdinalIgnoreCase);
        if (baskaKod && _tarifServisi.Getir(_marka, kod, _boyaMarkasi) != null
            && XtraMessageBox.Show(this, kod + " için kayıtlı bir tarifiniz var. Üzerine yazılsın mı?", "Tarif",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }

        Tarif tarif = new Tarif();
        tarif.Marka = _marka;
        tarif.BoyaMarkasi = _boyaMarkasi;
        tarif.Kod = kod;
        tarif.Ad = txtAd.Text;
        tarif.Satirlar = _satirlar;
        IslemSonucu sonuc = _tarifServisi.Kaydet(tarif);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, "Tarif kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Kod = kod;
        DialogResult = DialogResult.OK;
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (XtraMessageBox.Show(this, _acilanKod + " için girdiğiniz tarif silinsin mi?", "Tarifi sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }
        _tarifServisi.Sil(_marka, _acilanKod, _boyaMarkasi);
        Kod = _acilanKod;
        DialogResult = DialogResult.OK;
    }
}