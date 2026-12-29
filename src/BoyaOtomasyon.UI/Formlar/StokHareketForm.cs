using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

/// <summary>Seçilen boyanın stokuna gram ekler veya stoktan çıkarır.</summary>
public partial class StokHareketForm : XtraForm
{
    private readonly StokServisi _stokServisi;
    private readonly StokKalemi _kalem;
    private readonly bool _cikar;

    public StokHareketForm(StokServisi stokServisi, StokKalemi kalem, bool cikar)
    {
        _stokServisi = stokServisi;
        _kalem = kalem;
        _cikar = cikar;
        InitializeComponent();
        Tema.FormuHazirla(this);
        Tema.Etiket(lblBaslik, Tema.Baslik, Tema.Murekkep);
        Tema.Etiket(lblBoya, Tema.GovdeKalin, Tema.Murekkep);
        Tema.Etiket(lblGram, Tema.Govde, Tema.Soluk);
        Tema.BirincilDugme(btnTamam);

        string islem = cikar ? "Stoktan çıkar" : "Stoka ekle";
        Text = islem;
        lblBaslik.Text = islem;
        btnTamam.Text = islem;
        lblGram.Text = cikar ? "Çıkarılacak miktar (g)" : "Eklenecek miktar (g)";
        lblBoya.Text = kalem.UrunNumarasi + "  " + kalem.UrunAdi;
        txtGram.EditValue = 0m;
        SonucuGoster();
    }

    private void SonucuGoster()
    {
        decimal gram = OndalikAlan.Sayi(txtGram);
        decimal yeni = _cikar ? _kalem.Gram - gram : _kalem.Gram + gram;
        bool yetersiz = yeni < 0;
        Tema.Etiket(lblSonuc, Tema.Govde, yetersiz ? Tema.Hata : Tema.Soluk);
        lblSonuc.Text = yetersiz
            ? "Stokta " + _kalem.Gram.ToString("#,0.##") + " g var. Daha fazlası çıkarılamaz."
            : "Şu an " + _kalem.Gram.ToString("#,0.##") + " g, işlemden sonra " + yeni.ToString("#,0.##") + " g";
        btnTamam.Enabled = gram > 0 && !yetersiz;
    }

    private void txtGram_EditValueChanged(object? sender, EventArgs e)
    {
        SonucuGoster();
    }

    private void btnTamam_Click(object? sender, EventArgs e)
    {
        IslemSonucu sonuc = _stokServisi.Hareket(_kalem.BoyaMarkasi, _kalem.UrunNumarasi, OndalikAlan.Sayi(txtGram), _cikar);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
    }
}