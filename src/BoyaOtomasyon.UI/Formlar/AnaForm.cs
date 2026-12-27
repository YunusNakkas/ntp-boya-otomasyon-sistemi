using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

public partial class AnaForm : XtraForm
{
    private const int EnEskiYil = 1990;

    private readonly AracServisi _aracServisi;
    private readonly BoyaServisi _boyaServisi;

    private List<Marka> _markalar = new List<Marka>();
    private List<AracModeli> _modeller = new List<AracModeli>();
    private List<Renk> _renkler = new List<Renk>();
    private Marka? _marka;
    private Renk? _secilenRenk;

    // Kod, tabloyu değiştirirken tablonun olayı kod alanını geri değiştirmesin diye kullanılır.
    private bool _tabloGuncelleniyor;
    private bool _onerilerYukleniyor;

    public AnaForm(Veritabani veritabani, Kullanici kullanici)
    {
        _aracServisi = new AracServisi(veritabani);
        _boyaServisi = new BoyaServisi(veritabani);
        InitializeComponent();
        lblKarsilama.Text = "Hoş geldiniz, " + kullanici.AdSoyad;
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        _markalar = _aracServisi.MarkalariGetir();
        List<string> oneriler = new List<string>();
        foreach (Marka marka in _markalar)
        {
            oneriler.Add(marka.Ad);
        }
        OnerileriDoldur(mruMarka, oneriler);

        foreach (BoyaMarkasi boyaMarkasi in _boyaServisi.BoyaMarkalariniGetir())
        {
            cmbBoyaMarkasi.Properties.Items.Add(boyaMarkasi);
        }
        cmbBoyaMarkasi.SelectedIndex = 0;

        RenkleriYenile();
    }

    private void mruMarka_EditValueChanged(object? sender, EventArgs e)
    {
        Marka? yeniMarka = AracServisi.MarkaBul(_markalar, mruMarka.Text);
        int? eskiId = _marka?.Id;
        _marka = yeniMarka;

        if (yeniMarka?.Id != eskiId)
        {
            _modeller = new List<AracModeli>();
            if (yeniMarka != null)
            {
                _modeller = _aracServisi.ModelleriGetir(yeniMarka.Id);
            }

            List<string> oneriler = new List<string>();
            foreach (AracModeli model in _modeller)
            {
                oneriler.Add(model.Ad);
            }
            OnerileriDoldur(mruModel, oneriler);
            mruModel.Text = "";
            mruYil.Text = "";
        }
        RenkleriYenile();
    }

    private void mruModel_EditValueChanged(object? sender, EventArgs e)
    {
        List<string> oneriler = new List<string>();
        AracModeli? model = AracServisi.ModelBul(_modeller, mruModel.Text);
        if (model != null)
        {
            foreach (int yil in _aracServisi.YillariGetir(model))
            {
                oneriler.Add(yil.ToString());
            }
        }
        OnerileriDoldur(mruYil, oneriler);
        RenkleriYenile();
    }

    private void mruYil_EditValueChanged(object? sender, EventArgs e)
    {
        RenkleriYenile();
        if (YazilanYil() != null)
        {
            // Yıl tamamlanınca öneri listesi açık kalırsa renk tablosuna ilk tıklamayı yutar.
            BeginInvoke(new MethodInvoker(mruYil.ClosePopup));
        }
    }

    private void OnerileriDoldur(MRUEdit alan, List<string> oneriler)
    {
        _onerilerYukleniyor = true;
        alan.Properties.Items.Clear();
        alan.Properties.Items.AddRange(oneriler.ToArray());
        _onerilerYukleniyor = false;
    }

    /// <summary>Öneri listesi yalnızca katalogdan gelir; kullanıcının yazdıkları listeye eklenmez.</summary>
    private void OneriListesi_AddingMRUItem(object? sender, AddingMRUItemEventArgs e)
    {
        e.Cancel = !_onerilerYukleniyor;
    }

    private int? YazilanYil()
    {
        if (int.TryParse(mruYil.Text.Trim(), out int yil) && yil >= EnEskiYil && yil <= DateTime.Today.Year + 1)
        {
            return yil;
        }
        return null;
    }

    /// <summary>Araç bilgisi eksik veya hatalıysa ne yapılacağını, tamsa boş metin verir.</summary>
    private string AracEksigi()
    {
        if (mruMarka.Text.Trim().Length == 0)
        {
            return "Markayı yazın";
        }
        if (_marka == null)
        {
            return "Bu marka kayıtlı değil";
        }
        if (mruModel.Text.Trim().Length == 0)
        {
            return "Modeli yazın";
        }
        if (YazilanYil() == null)
        {
            return "Yılı yazın (" + EnEskiYil + "-" + (DateTime.Today.Year + 1) + ")";
        }
        return "";
    }

    /// <summary>Hesabı engellemeyen, yalnızca kullanıcıyı uyaran model/yıl notu.</summary>
    private string AracNotu()
    {
        AracModeli? model = AracServisi.ModelBul(_modeller, mruModel.Text);
        if (model == null)
        {
            return "Model kayıtlı değil, markanın kodları gösteriliyor";
        }
        int? yil = YazilanYil();
        if (yil < model.BaslangicYili || yil > model.BitisYili)
        {
            return "Kayıtlarda " + model.Ad + " " + model.BaslangicYili + "-" + model.BitisYili + " arası";
        }
        return "";
    }

    private void RenkleriYenile()
    {
        string eksik = AracEksigi();
        int? yil = YazilanYil();
        _renkler = new List<Renk>();
        if (eksik.Length == 0 && _marka != null && yil != null)
        {
            _renkler = _boyaServisi.RenkleriGetir(_marka.Id, yil.Value);
            lblAracDurum.Text = AracNotu();
        }
        else
        {
            lblAracDurum.Text = eksik;
        }

        _tabloGuncelleniyor = true;
        grdRenkler.DataSource = _renkler;
        gvwRenkler.FindFilterText = "";
        _tabloGuncelleniyor = false;

        bool renkVar = _renkler.Count > 0;
        txtKod.Text = "";
        txtKod.Enabled = renkVar;
        grdRenkler.Enabled = renkVar;
        RenkSeciminiGuncelle();
    }

    private void gvwRenkler_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e)
    {
        if (_tabloGuncelleniyor)
        {
            return;
        }

        Renk? renk = gvwRenkler.GetRow(e.FocusedRowHandle) as Renk;
        if (!grdRenkler.Focused)
        {
            // Arama kutusuna yazmak odaktaki satırı değiştirir; kullanıcı seçmedikçe renk değişmesin.
            gvwRenkler.OptionsSelection.EnableAppearanceFocusedRow =
                renk != null && renk.Kod == _secilenRenk?.Kod;
            return;
        }
        if (renk != null)
        {
            txtKod.Text = renk.Kod;
        }
    }

    /// <summary>Zaten odakta olan satıra tıklanınca FocusedRowChanged oluşmadığı için gereklidir.</summary>
    private void gvwRenkler_RowClick(object? sender, RowClickEventArgs e)
    {
        if (gvwRenkler.GetRow(e.RowHandle) is Renk renk)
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
        int? yil = YazilanYil();
        if (_renkler.Count > 0 && _marka != null && yil != null)
        {
            _secilenRenk = _boyaServisi.RenkBul(_marka.Id, yil.Value, txtKod.Text);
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
        gvwRenkler.OptionsSelection.EnableAppearanceFocusedRow = _secilenRenk != null;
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
        else if (AracEksigi().Length == 0)
        {
            lblRenkAdi.Text = "Bu yıl için kayıtlı renk yok";
        }
        else
        {
            lblRenkAdi.Text = "Önce aracı yazın";
        }
        pnlOnizleme.Visible = _secilenRenk != null;
        SonucuTemizle();
    }

    private void Karisim_EditValueChanged(object? sender, EventArgs e)
    {
        SonucuTemizle();
    }

    /// <summary>
    /// Oklar sınırda durur. MinValue/MaxValue kullanılmaz; elle yazılan değeri uyarmadan değiştirirler.
    /// </summary>
    private void spnLitre_Spin(object? sender, SpinEventArgs e)
    {
        decimal adim = spnLitre.Properties.Increment;
        if (!e.IsSpinUp)
        {
            adim = -adim;
        }
        spnLitre.Value = Math.Clamp(spnLitre.Value + adim, BoyaServisi.EnAzLitre, BoyaServisi.EnFazlaLitre);
        e.Handled = true;
    }

    private void SonucuTemizle()
    {
        grdKarisim.DataSource = null;
        lblToplam.Text = "";
    }

    private void btnHesapla_Click(object? sender, EventArgs e)
    {
        string eksik = AracEksigi();
        if (eksik.Length > 0)
        {
            Uyar(eksik + ".");
            return;
        }
        if (_renkler.Count == 0)
        {
            Uyar("Bu yıl için kayıtlı renk yok.");
            return;
        }
        if (_secilenRenk == null)
        {
            Uyar("Listeden bir boya kodu seçin veya geçerli bir kod yazın.");
            return;
        }
        if (cmbBoyaMarkasi.SelectedItem is not BoyaMarkasi boyaMarkasi || !spnLitre.DoValidate())
        {
            return;
        }

        decimal litre = spnLitre.Value;
        List<KarisimSatiri> satirlar;
        try
        {
            satirlar = _boyaServisi.Hesapla(_secilenRenk.Id, boyaMarkasi.Id, litre);
        }
        catch (ArgumentOutOfRangeException)
        {
            Uyar("Litre " + BoyaServisi.EnAzLitre + " ile " + BoyaServisi.EnFazlaLitre + " arasında olmalıdır.");
            return;
        }
        if (satirlar.Count == 0)
        {
            SonucuTemizle();
            Uyar("Bu renk için " + boyaMarkasi.Ad + " formülü kayıtlı değil.");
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
