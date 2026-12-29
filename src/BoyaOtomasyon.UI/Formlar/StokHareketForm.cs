using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

/// <summary>Seçilen boyanın stokuna gram ekler veya stoktan çıkarır.</summary>
public partial class StokHareketForm : XtraForm
{
    private readonly StokServisi _stokServisi;
    private readonly bool _cikar;

    /// <summary>İşlem yapılan boyanın numarası.</summary>
    public string UrunNumarasi
    {
        get { return Secilen()?.UrunNumarasi ?? ""; }
    }

    public StokHareketForm(StokServisi stokServisi, List<StokKalemi> kalemler, string urunNumarasi, bool cikar)
    {
        _stokServisi = stokServisi;
        _cikar = cikar;
        InitializeComponent();
        Tema.FormuHazirla(this);
        Tema.Etiket(lblBaslik, Tema.Baslik, Tema.Murekkep);
        Tema.Etiket(lblBoya, Tema.Govde, Tema.Soluk);
        Tema.Etiket(lblGram, Tema.Govde, Tema.Soluk);
        Tema.BirincilDugme(btnTamam);

        string islem = cikar ? "Stoktan çıkar" : "Stoka ekle";
        Text = islem;
        lblBaslik.Text = islem;
        btnTamam.Text = islem;
        lblGram.Text = cikar ? "Çıkarılacak miktar (g)" : "Eklenecek miktar (g)";
        txtGram.EditValue = 0m;
        lkpBoya.Properties.DataSource = kalemler;
        lkpBoya.EditValue = urunNumarasi;
        SonucuGoster();
        // Boya çoğunlukla tabloda seçilmiştir; imleç doğrudan miktarda başlar.
        ActiveControl = txtGram;
    }

    private StokKalemi? Secilen()
    {
        return lkpBoya.GetSelectedDataRow() as StokKalemi;
    }

    private void SonucuGoster()
    {
        StokKalemi? kalem = Secilen();
        if (kalem == null)
        {
            Tema.Etiket(lblSonuc, Tema.Govde, Tema.Soluk);
            lblSonuc.Text = "Listeden bir boya seçin.";
            btnTamam.Enabled = false;
            return;
        }
        decimal gram = OndalikAlan.Sayi(txtGram);
        decimal yeni = _cikar ? kalem.Gram - gram : kalem.Gram + gram;
        bool yetersiz = yeni < 0;
        Tema.Etiket(lblSonuc, Tema.Govde, yetersiz ? Tema.Hata : Tema.Soluk);
        lblSonuc.Text = yetersiz
            ? "Stokta " + kalem.Gram.ToString("#,0.##") + " g var. Daha fazlası çıkarılamaz."
            : "Şu an " + kalem.Gram.ToString("#,0.##") + " g, işlemden sonra " + yeni.ToString("#,0.##") + " g";
        btnTamam.Enabled = gram > 0 && !yetersiz;
    }

    private void Alan_EditValueChanged(object? sender, EventArgs e)
    {
        SonucuGoster();
    }

    private void btnTamam_Click(object? sender, EventArgs e)
    {
        StokKalemi? kalem = Secilen();
        if (kalem == null)
        {
            return;
        }
        IslemSonucu sonuc = _stokServisi.Hareket(kalem.BoyaMarkasi, kalem.UrunNumarasi, OndalikAlan.Sayi(txtGram), _cikar);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
    }
}