using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;

namespace BoyaOtomasyon.UI.Formlar;

public partial class AnaForm : XtraForm
{
    private readonly AracServisi _aracServisi;
    private readonly BoyaServisi _boyaServisi;

    private List<AracModeli> _modeller = new List<AracModeli>();
    private List<Renk> _renkler = new List<Renk>();
    private Renk? _secilenRenk;

    // Kod, tabloyu değiştirirken tablonun olayı kod alanını geri değiştirmesin diye kullanılır.
    private bool _tabloGuncelleniyor;

    public AnaForm(Veritabani veritabani, Kullanici kullanici)
    {
        _aracServisi = new AracServisi(veritabani);
        _boyaServisi = new BoyaServisi(veritabani);
        InitializeComponent();
        lblKarsilama.Text = "Hoş geldiniz, " + kullanici.AdSoyad;
        spnLitre.Properties.MaxValue = BoyaServisi.EnFazlaLitre;
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        lkpMarka.Properties.DataSource = _aracServisi.MarkalariGetir();
        RenkleriYenile();
    }

    private void lkpMarka_EditValueChanged(object? sender, EventArgs e)
    {
        _modeller = new List<AracModeli>();
        if (lkpMarka.EditValue is int markaId)
        {
            _modeller = _aracServisi.ModelleriGetir(markaId);
        }

        lkpModel.EditValue = null;
        lkpModel.Properties.DataSource = _modeller;
        lkpModel.Enabled = _modeller.Count > 0;
        YillariYenile();
    }

    private void lkpModel_EditValueChanged(object? sender, EventArgs e)
    {
        YillariYenile();
    }

    private void cmbYil_EditValueChanged(object? sender, EventArgs e)
    {
        RenkleriYenile();
    }

    private void YillariYenile()
    {
        cmbYil.EditValue = null;
        cmbYil.Properties.Items.Clear();

        AracModeli? model = SecilenModel();
        if (model != null)
        {
            cmbYil.Properties.Items.AddRange(_aracServisi.YillariGetir(model));
        }
        cmbYil.Enabled = model != null;
        RenkleriYenile();
    }

    private AracModeli? SecilenModel()
    {
        foreach (AracModeli model in _modeller)
        {
            if (lkpModel.EditValue is int modelId && model.Id == modelId)
            {
                return model;
            }
        }
        return null;
    }

    private void RenkleriYenile()
    {
        _renkler = new List<Renk>();
        if (lkpMarka.EditValue is int markaId && cmbYil.EditValue is int yil)
        {
            _renkler = _boyaServisi.RenkleriGetir(markaId, yil);
        }

        _tabloGuncelleniyor = true;
        grdRenkler.DataSource = _renkler;
        _tabloGuncelleniyor = false;

        bool aracSecildi = _renkler.Count > 0;
        txtKod.Text = "";
        txtKod.Enabled = aracSecildi;
        grdRenkler.Enabled = aracSecildi;
        RenkSeciminiGuncelle();
    }

    private void gvwRenkler_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e)
    {
        if (!_tabloGuncelleniyor && gvwRenkler.GetRow(e.FocusedRowHandle) is Renk renk)
        {
            txtKod.Text = renk.Kod;
        }
    }

    private void txtKod_EditValueChanged(object? sender, EventArgs e)
    {
        RenkSeciminiGuncelle();
    }

    /// <summary>Seçili rengi kod alanına göre bulur; tabloyu ve önizlemeyi buna uydurur.</summary>
    private void RenkSeciminiGuncelle()
    {
        _secilenRenk = null;
        if (lkpMarka.EditValue is int markaId && cmbYil.EditValue is int yil)
        {
            _secilenRenk = _boyaServisi.RenkBul(markaId, yil, txtKod.Text);
        }

        int satir = GridControl.InvalidRowHandle;
        for (int i = 0; i < _renkler.Count; i++)
        {
            if (_secilenRenk != null && _renkler[i].Id == _secilenRenk.Id)
            {
                satir = gvwRenkler.GetRowHandle(i);
            }
        }
        _tabloGuncelleniyor = true;
        gvwRenkler.FocusedRowHandle = satir;
        _tabloGuncelleniyor = false;

        if (_secilenRenk != null)
        {
            pnlOnizleme.BackColor = ColorTranslator.FromHtml(_secilenRenk.HexRenk);
            lblRenkAdi.Text = _secilenRenk.Ad;
        }
        else if (txtKod.Text.Trim().Length > 0)
        {
            lblRenkAdi.Text = "Bu araçta böyle bir kod yok";
        }
        else if (_renkler.Count > 0)
        {
            lblRenkAdi.Text = "Listeden seçin veya kod yazın";
        }
        else
        {
            lblRenkAdi.Text = "Önce aracı seçin";
        }
        pnlOnizleme.Visible = _secilenRenk != null;
        SonucuTemizle();
    }

    private void spnLitre_EditValueChanged(object? sender, EventArgs e)
    {
        SonucuTemizle();
    }

    private void SonucuTemizle()
    {
        grdKarisim.DataSource = null;
        lblToplam.Text = "";
    }

    private void btnHesapla_Click(object? sender, EventArgs e)
    {
        if (cmbYil.EditValue == null)
        {
            Uyar("Önce aracın markasını, modelini ve yılını seçin.");
            return;
        }
        if (_secilenRenk == null)
        {
            Uyar("Listeden bir boya kodu seçin veya geçerli bir kod yazın.");
            return;
        }
        if (!spnLitre.DoValidate())
        {
            return;
        }

        decimal litre = spnLitre.Value;
        List<KarisimSatiri> satirlar;
        try
        {
            satirlar = _boyaServisi.Hesapla(_secilenRenk.Id, litre);
        }
        catch (ArgumentOutOfRangeException)
        {
            Uyar("Litre 0'dan büyük, en fazla " + BoyaServisi.EnFazlaLitre + " olmalıdır.");
            return;
        }

        decimal toplam = 0;
        foreach (KarisimSatiri satir in satirlar)
        {
            toplam += satir.Gram;
        }

        grdKarisim.DataSource = satirlar;
        lblToplam.Text = _secilenRenk.Kod + " - " + litre.ToString("0.##") + " litre için toplam: "
            + toplam.ToString("N1") + " g";
    }

    private void Uyar(string mesaj)
    {
        XtraMessageBox.Show(this, mesaj, "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
