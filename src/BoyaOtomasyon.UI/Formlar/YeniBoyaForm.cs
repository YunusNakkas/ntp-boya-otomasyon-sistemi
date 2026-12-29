using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

/// <summary>Katalogda olmayan bir boyayı stok listesine ekler.</summary>
public partial class YeniBoyaForm : XtraForm
{
    private readonly StokServisi _stokServisi;
    private readonly string _boyaMarkasi;

    /// <summary>Eklenen boyanın numarası.</summary>
    public string UrunNumarasi { get; private set; } = "";

    public YeniBoyaForm(StokServisi stokServisi, string boyaMarkasi)
    {
        _stokServisi = stokServisi;
        _boyaMarkasi = boyaMarkasi;
        InitializeComponent();
        Tema.FormuHazirla(this);
        Tema.Etiket(lblBaslik, Tema.Baslik, Tema.Murekkep);
        foreach (LabelControl etiket in new[] { lblMarka, lblNumara, lblAd, lblGram, lblFiyat, lblUyari })
        {
            Tema.Etiket(etiket, Tema.Govde, Tema.Soluk);
        }
        Tema.BirincilDugme(btnEkle);
        lblMarka.Text = boyaMarkasi + " listesine eklenecek";
        foreach (TextEdit alan in new[] { txtGram, txtFiyat, txtUyari })
        {
            alan.EditValue = 0m;
        }
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        StokKalemi kalem = new StokKalemi();
        kalem.BoyaMarkasi = _boyaMarkasi;
        kalem.UrunNumarasi = txtNumara.Text;
        kalem.UrunAdi = txtAd.Text;
        kalem.Gram = OndalikAlan.Sayi(txtGram);
        kalem.KiloFiyati = OndalikAlan.Sayi(txtFiyat);
        kalem.UyariGram = OndalikAlan.Sayi(txtUyari);
        IslemSonucu sonuc = _stokServisi.YeniUrun(kalem);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, "Boya eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        UrunNumarasi = kalem.UrunNumarasi;
        DialogResult = DialogResult.OK;
    }
}