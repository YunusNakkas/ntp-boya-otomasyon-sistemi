using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

/// <summary>Boyaların stokunu, alış fiyatını ve uyarı sınırını düzenler.</summary>
public partial class StokForm : XtraForm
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
        return yanit == DialogResult.No;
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
        gvwStok.FocusedRowHandle = gvwStok.LocateByValue("UrunNumarasi", numara);
        if (gvwStok.GetFocusedRow() is not StokKalemi kalem)
        {
            return;
        }
        using StokHareketForm form = new StokHareketForm(_stokServisi, kalem, cikar);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            Yukle();
            gvwStok.FocusedRowHandle = gvwStok.LocateByValue("UrunNumarasi", numara);
        }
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