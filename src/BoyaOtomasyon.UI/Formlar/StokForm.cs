using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

/// <summary>Boyaların stokunu, alış fiyatını ve uyarı sınırını düzenler.</summary>
public partial class StokForm : XtraForm, ISayfa
{
    private readonly StokServisi _stokServisi;
    private List<StokKalemi> _kalemler = new List<StokKalemi>();
    private string _boyaMarkasi = "";
    private bool _degisti;

    public StokForm(StokServisi stokServisi, List<string> boyaMarkalari, string boyaMarkasi)
    {
        _stokServisi = stokServisi;
        InitializeComponent();
        GorunumuUygula();
        cmbBoyaMarkasi.Properties.Items.AddRange(boyaMarkalari.ToArray());
        cmbBoyaMarkasi.SelectedItem = boyaMarkasi;
    }

    private void GorunumuUygula()
    {
        Tema.FormuHazirla(this);
        Tema.Etiket(lblBaslik, Tema.Baslik, Tema.Murekkep);
        Tema.Etiket(lblBoyaMarkasi, Tema.Govde, Tema.Soluk);
        Tema.Etiket(lblIpucu, Tema.Govde, Tema.Soluk);
        Tema.Etiket(lblOzet, Tema.GovdeKalin, Tema.Murekkep);
        Tema.Yuzey(pnlStok);
        Tema.BirincilDugme(btnKaydet);
        Tema.Tablo(gvwStok);
        colNumara.AppearanceCell.Font = Tema.Kod;
        colNumara.AppearanceCell.Options.UseFont = true;
    }

    private void cmbBoyaMarkasi_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string secilen = cmbBoyaMarkasi.Text;
        if (secilen == _boyaMarkasi)
        {
            return;
        }
        if (!DegisiklikSorusu())
        {
            cmbBoyaMarkasi.SelectedItem = _boyaMarkasi;
            return;
        }
        _boyaMarkasi = secilen;
        Yukle();
    }

    private void Yukle()
    {
        _kalemler = _stokServisi.Listele(_boyaMarkasi);
        grdStok.DataSource = _kalemler;
        _degisti = false;
        SilmeyiGuncelle();
        OzetiYenile();
    }

    private void OzetiYenile()
    {
        decimal deger = 0;
        int azalan = 0;
        foreach (StokKalemi kalem in _kalemler)
        {
            deger += kalem.Gram * kalem.KiloFiyati / 1000;
            azalan += kalem.Azaldi ? 1 : 0;
        }
        string ozet = "Stok değeri  " + deger.ToString("N2") + " TL";
        if (azalan > 0)
        {
            ozet += "  ·  " + azalan + " boya azaldı";
        }
        lblOzet.Text = ozet;
    }

    /// <summary>Kaydedilmemiş değişiklik varsa sorar; devam edilebilirse true döner.</summary>
    private bool DegisiklikSorusu()
    {
        if (!TabloyuBitir())
        {
            return false;
        }
        if (!_degisti)
        {
            return true;
        }
        DialogResult yanit = XtraMessageBox.Show(this, "Stoktaki değişiklikler kaydedilsin mi?", "Stok",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (yanit == DialogResult.Yes)
        {
            return Kaydet();
        }
        if (yanit == DialogResult.No)
        {
            Yukle();
            return true;
        }
        return false;
    }

    public void SayfaOlarakHazirla()
    {
        btnKapat.Visible = false;
    }

    public void Yenile()
    {
        int satir = gvwStok.FocusedRowHandle;
        Yukle();
        gvwStok.FocusedRowHandle = satir;
    }

    public bool Ayrilabilir()
    {
        return DegisiklikSorusu();
    }

    private bool TabloyuBitir()
    {
        return gvwStok.PostEditor() && gvwStok.UpdateCurrentRow();
    }

    private bool Kaydet()
    {
        IslemSonucu sonuc = _stokServisi.Kaydet(_kalemler);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, "Stok kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        _degisti = false;
        return true;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (TabloyuBitir() && Kaydet())
        {
            OzetiYenile();
        }
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        HareketAc(false);
    }

    private void btnCikar_Click(object? sender, EventArgs e)
    {
        HareketAc(true);
    }

    private void HareketAc(bool cikar)
    {
        // Ekleme ve çıkarma hemen kaydedilir; tablodaki yarım değişiklikler önce sorulur.
        if (!DegisiklikSorusu() || gvwStok.GetFocusedRow() is not StokKalemi secilen)
        {
            return;
        }
        string numara = secilen.UrunNumarasi;
        Yukle();
        SatiraGit(numara);
        using StokHareketForm form = new StokHareketForm(_stokServisi, _kalemler, numara, cikar);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            numara = form.UrunNumarasi;
            Yukle();
            SatiraGit(numara);
        }
    }

    private void btnYeni_Click(object? sender, EventArgs e)
    {
        if (!DegisiklikSorusu())
        {
            return;
        }
        using YeniBoyaForm form = new YeniBoyaForm(_stokServisi, _boyaMarkasi);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            Yukle();
            SatiraGit(form.UrunNumarasi);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (!DegisiklikSorusu() || gvwStok.GetFocusedRow() is not StokKalemi kalem)
        {
            return;
        }
        if (XtraMessageBox.Show(this, kalem.Baslik + " ve " + kalem.Gram.ToString("#,0.##") + " g stoku silinsin mi?",
            "Boyayı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }
        IslemSonucu sonuc = _stokServisi.UrunSil(kalem.BoyaMarkasi, kalem.UrunNumarasi);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, "Boya silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        Yukle();
    }

    private void SatiraGit(string urunNumarasi)
    {
        gvwStok.FocusedRowHandle = gvwStok.LocateByValue("UrunNumarasi", urunNumarasi);
    }

    private void SilmeyiGuncelle()
    {
        btnSil.Enabled = gvwStok.GetFocusedRow() is StokKalemi { KendiUrunu: true };
    }

    private void gvwStok_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e)
    {
        SilmeyiGuncelle();
    }

    private void gvwStok_CellValueChanged(object? sender, CellValueChangedEventArgs e)
    {
        _degisti = true;
        OzetiYenile();
    }

    private void gvwStok_RowCellStyle(object? sender, RowCellStyleEventArgs e)
    {
        if (e.Column == colGram && gvwStok.GetRow(e.RowHandle) is StokKalemi kalem && kalem.Azaldi)
        {
            e.Appearance.ForeColor = Tema.Hata;
            e.Appearance.Font = Tema.GovdeKalin;
        }
    }

    private void StokForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = !DegisiklikSorusu();
    }
}