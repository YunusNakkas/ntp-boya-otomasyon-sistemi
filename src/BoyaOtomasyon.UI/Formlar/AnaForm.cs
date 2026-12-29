using System.Data.Common;
using System.Globalization;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

public partial class AnaForm : XtraForm
{
    private const int EnEskiYil = 1990;

    private readonly AracServisi _aracServisi;
    private readonly BoyaServisi _boyaServisi;
    private readonly GecmisServisi _gecmisServisi;
    private readonly KullaniciServisi _kullaniciServisi;
    private readonly ProfilServisi _profilServisi;
    private readonly TarifServisi _tarifServisi;
    private readonly StokServisi _stokServisi;
    private readonly SatisServisi _satisServisi;
    private readonly MusteriServisi _musteriServisi;
    private readonly OzetServisi _ozetServisi;
    private readonly OrnekKayitServisi _ornekKayitlar;
    private readonly Dictionary<SimpleButton, XtraForm> _sayfalar = new Dictionary<SimpleButton, XtraForm>();
    private readonly int _kullaniciId;

    private List<Marka> _markalar = new List<Marka>();
    private List<AracModeli> _modeller = new List<AracModeli>();
    private List<Renk> _renkler = new List<Renk>();
    private Marka? _marka;
    private Renk? _secilenRenk;
    private Tarif? _tarif;
    private HesapKaydi? _sonHesap;
    private SimpleButton? _acikMenu;
    private MusteriAraci? _musteriAraci;
    private Profil _profil = new Profil();

    // Kod, tabloyu değiştirirken tablonun olayı kod alanını geri değiştirmesin diye kullanılır.
    private bool _tabloGuncelleniyor;
    private bool _onerilerYukleniyor;
    private bool _onerideGeziliyor;
    private decimal _toplamGram;

    /// <summary>Pencere kapanınca giriş ekranına dönülecek.</summary>
    public bool CikisIstendi { get; private set; }

    public AnaForm(Veritabani veritabani, Kullanici kullanici)
    {
        _aracServisi = new AracServisi(veritabani);
        _boyaServisi = new BoyaServisi(veritabani);
        _gecmisServisi = new GecmisServisi(veritabani);
        _kullaniciId = kullanici.Id;
        _tarifServisi = new TarifServisi(veritabani);
        _stokServisi = new StokServisi(veritabani);
        _satisServisi = new SatisServisi(veritabani);
        _musteriServisi = new MusteriServisi(veritabani);
        _ozetServisi = new OzetServisi(veritabani);
        _ornekKayitlar = new OrnekKayitServisi(veritabani);
        InitializeComponent();
        _kullaniciServisi = new KullaniciServisi(veritabani);
        _profilServisi = new ProfilServisi(veritabani);
        GorunumuUygula();
        ProfiliYenile();
    }

    private void GorunumuUygula()
    {
        Tema.FormuHazirla(this);
        Tema.UstSerit(pnlMenu, lblUygulama);
        lblUygulama.Text = "Boya Otomasyon";
        Tema.Etiket(lblKarsilama, Tema.Govde, Tema.Cizgi);
        lblKarsilama.Appearance.TextOptions.WordWrap = WordWrap.NoWrap;
        lblKarsilama.Appearance.TextOptions.Trimming = Trimming.EllipsisCharacter;
        Tema.MenuDugmesi(btnOzet, "\uE80F");
        Tema.MenuDugmesi(btnKarisim, "\uE790");
        Tema.MenuDugmesi(btnMusteriler, "\uE716");
        Tema.MenuDugmesi(btnSatislar, "\uE7BF");
        Tema.MenuDugmesi(btnStok, "\uE7B8");
        Tema.MenuDugmesi(btnGecmis, "\uE81C");
        Tema.MenuDugmesi(btnProfil, "\uE77B");
        foreach (PanelControl alan in new[] { pnlIcerik, pnlSayfa })
        {
            alan.Appearance.BackColor = Tema.Zemin;
            alan.Appearance.Options.UseBackColor = true;
        }
        Tema.Etiket(lblSayfaBaslik, Tema.Baslik, Tema.Murekkep);

        Tema.Yuzey(pnlArac);
        Tema.Yuzey(pnlRenk);
        Tema.Yuzey(pnlKarisim);
        foreach (LabelControl etiket in new[] { lblMarka, lblModel, lblYil, lblKod, lblBoyaMarkasi, lblLitre, lblAracDurum })
        {
            Tema.Etiket(etiket, Tema.Govde, Tema.Soluk);
        }
        Tema.Etiket(lblRenkBaslik, Tema.Bolum, Tema.Murekkep);
        Tema.Etiket(lblToplam, Tema.Govde, Tema.Murekkep);
        Tema.Etiket(lblToplamGram, Tema.Baslik, Tema.Murekkep);
        lblToplamGram.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
        Tema.Etiket(lblOrnekUyari, Tema.GovdeKalin, Tema.Uyari);
        Tema.BirincilDugme(btnHesapla);

        Tema.Tablo(gvwRenkler);
        Tema.Tablo(gvwKarisim);
        foreach (GridColumn sutun in new[] { colRenkKod, colUrunNumarasi, colGram })
        {
            sutun.AppearanceCell.Font = Tema.Kod;
            sutun.AppearanceCell.Options.UseFont = true;
        }
    }

    /// <summary>Yüksek ölçekli küçük ekranlarda pencere görev çubuğunun altına taşmasın.</summary>
    private void EkranaSigdir()
    {
        Rectangle alan = Screen.FromControl(this).WorkingArea;
        if (Width > alan.Width || Height > alan.Height)
        {
            MinimumSize = new Size(Math.Min(MinimumSize.Width, alan.Width), Math.Min(MinimumSize.Height, alan.Height));
            Size = new Size(Math.Min(Width, alan.Width), Math.Min(Height, alan.Height));
            Location = new Point(alan.Left + (alan.Width - Width) / 2, alan.Top + (alan.Height - Height) / 2);
        }
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        EkranaSigdir();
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
        SayfaAc(btnOzet);
    }

    /// <summary>Program boşsa örnek verileri önerir; kayıt girildikten sonra bir daha sormaz.</summary>
    private void AnaForm_Shown(object? sender, EventArgs e)
    {
        if (!_ornekKayitlar.Bos())
        {
            return;
        }
        string soru = "Stok, müşteri ve satış kaydı yok. Programı tanımak için örnek veriler yüklensin mi?" +
            Environment.NewLine + Environment.NewLine +
            "Örneklerin hepsi uydurmadır. Programı gerçek işinizde kullanacaksanız Hayır deyin.";
        if (XtraMessageBox.Show(this, soru, "Örnek veriler", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }
        Cursor = Cursors.WaitCursor;
        IslemSonucu sonuc;
        try
        {
            sonuc = _ornekKayitlar.Yukle(_kullaniciId, DateTime.Now);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, "Örnek veriler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        ((ISayfa)_sayfalar[btnOzet]).Yenile();
        StokUyarisiniYenile();
    }

    private void Menu_Click(object? sender, EventArgs e)
    {
        if (sender is SimpleButton dugme)
        {
            SayfaAc(dugme);
        }
    }

    /// <summary>Menü düğmesinin sayfasını sağ alanda gösterir. Karışım sayfası ana formun kendi panelidir.</summary>
    private void SayfaAc(SimpleButton dugme)
    {
        if (dugme == _acikMenu || !AcikSayfaBirakilabilir())
        {
            return;
        }

        Control yeni = pnlSayfa;
        if (dugme != btnKarisim)
        {
            if (!_sayfalar.TryGetValue(dugme, out XtraForm? form))
            {
                form = SayfaOlustur(dugme);
                _sayfalar.Add(dugme, form);
            }
            ((ISayfa)form).Yenile();
            yeni = form;
        }
        yeni.Show();
        yeni.BringToFront();
        foreach (Control sayfa in pnlIcerik.Controls)
        {
            sayfa.Visible = sayfa == yeni;
        }

        if (_acikMenu != null)
        {
            Tema.MenuSecimi(_acikMenu, false);
        }
        Tema.MenuSecimi(dugme, true);
        _acikMenu = dugme;
        // Enter yalnızca Karışım sayfasında hesaplama başlatır.
        AcceptButton = dugme == btnKarisim ? btnHesapla : null;
        StokUyarisiniYenile();
        yeni.SelectNextControl(null, true, true, true, false);
    }

    private bool AcikSayfaBirakilabilir()
    {
        return _acikMenu == null || !_sayfalar.TryGetValue(_acikMenu, out XtraForm? form) || ((ISayfa)form).Ayrilabilir();
    }

    private XtraForm SayfaOlustur(SimpleButton dugme)
    {
        XtraForm form;
        if (dugme == btnMusteriler)
        {
            MusterilerForm musteriler = new MusterilerForm(_musteriServisi, _satisServisi);
            musteriler.AracSecildi += Musteriler_AracSecildi;
            form = musteriler;
        }
        else if (dugme == btnSatislar)
        {
            form = new SatislarForm(_satisServisi);
        }
        else if (dugme == btnStok)
        {
            form = new StokForm(_stokServisi, BoyaMarkaAdlari(), cmbBoyaMarkasi.Text);
        }
        else if (dugme == btnGecmis)
        {
            GecmisForm gecmis = new GecmisForm(_gecmisServisi, _kullaniciId, _profil);
            gecmis.KayitSecildi += Gecmis_KayitSecildi;
            form = gecmis;
        }
        else
        {
            OzetForm ozet = new OzetForm(_ozetServisi);
            ozet.KarisimIstendi += Ozet_KarisimIstendi;
            ozet.StokIstendi += Ozet_StokIstendi;
            form = ozet;
        }
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.StartPosition = FormStartPosition.Manual;
        form.MinimumSize = Size.Empty;
        form.Dock = DockStyle.Fill;
        ((ISayfa)form).SayfaOlarakHazirla();
        pnlIcerik.Controls.Add(form);
        return form;
    }

    private void Ozet_KarisimIstendi(object? sender, EventArgs e)
    {
        SayfaAc(btnKarisim);
    }

    private void Ozet_StokIstendi(object? sender, EventArgs e)
    {
        SayfaAc(btnStok);
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = !AcikSayfaBirakilabilir();
        if (e.Cancel)
        {
            CikisIstendi = false;
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Tab || keyData == (Keys.Shift | Keys.Tab))
        {
            foreach (MRUEdit alan in new[] { mruMarka, mruModel, mruYil })
            {
                if (!alan.IsPopupOpen || !alan.ContainsFocus)
                {
                    continue;
                }

                var liste = alan.GetPopupEditForm().ListBox;
                int adet = liste.ItemCount;
                if (adet > 0)
                {
                    int satir = liste.SelectedIndex;
                    int sonraki = (satir + 1) % adet;
                    if (keyData != Keys.Tab)
                    {
                        sonraki = satir <= 0 ? adet - 1 : satir - 1;
                    }
                    _onerideGeziliyor = true;
                    try
                    {
                        liste.SelectedIndex = sonraki;
                    }
                    finally
                    {
                        _onerideGeziliyor = false;
                    }
                    return true;
                }
            }
        }
        return base.ProcessCmdKey(ref msg, keyData);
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
            YilOnerileriniYenile();
        }
        RenkleriYenile();
    }

    private void mruModel_EditValueChanged(object? sender, EventArgs e)
    {
        YilOnerileriniYenile();
        RenkleriYenile();
    }

    private void YilOnerileriniYenile()
    {
        List<string> oneriler = new List<string>();
        AracModeli? model = AracServisi.ModelBul(_modeller, mruModel.Text);
        if (_marka != null && (model != null || chkMarkaGeneli.Checked))
        {
            int? modelId = chkMarkaGeneli.Checked ? null : model?.Id;
            foreach (int yil in _aracServisi.KatalogYillari(_marka.Id, modelId))
            {
                oneriler.Add(yil.ToString());
            }
        }
        OnerileriDoldur(mruYil, oneriler);
    }

    private void mruYil_EditValueChanged(object? sender, EventArgs e)
    {
        RenkleriYenile();
        if (!_onerideGeziliyor && YazilanYil() != null)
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
        if (!chkMarkaGeneli.Checked && mruModel.Text.Trim().Length == 0)
        {
            return "Modeli yazın";
        }
        if (!chkMarkaGeneli.Checked && AracServisi.ModelBul(_modeller, mruModel.Text) == null)
        {
            return "Model kayıtlı değil";
        }
        if (!chkMarkaGeneli.Checked && mruYil.Properties.Items.Count == 0)
        {
            return "Model için kod yok. Tüm modellerde arayın.";
        }
        if (YazilanYil() == null)
        {
            return "Yılı yazın (" + EnEskiYil + "-" + (DateTime.Today.Year + 1) + ")";
        }
        return "";
    }

    private void chkMarkaGeneli_CheckedChanged(object? sender, EventArgs e)
    {
        mruModel.Enabled = !chkMarkaGeneli.Checked;
        YilOnerileriniYenile();
        RenkleriYenile();
    }

    private void RenkleriYenile()
    {
        string eksik = AracEksigi();
        int? yil = YazilanYil();
        _renkler = new List<Renk>();
        if (eksik.Length == 0 && _marka != null && yil != null)
        {
            AracModeli? model = AracServisi.ModelBul(_modeller, mruModel.Text);
            if (chkMarkaGeneli.Checked)
            {
                _renkler = _boyaServisi.RenkleriGetir(_marka.Id, yil.Value);
                lblAracDurum.Text = "Marka geneli · " + _renkler.Count + " kod";
            }
            else if (model == null)
            {
                lblAracDurum.Text = "Model kayıtlı değil";
            }
            else if (yil < model.BaslangicYili || yil > model.BitisYili)
            {
                lblAracDurum.Text = "Katalog yılları " + model.BaslangicYili + "–" + model.BitisYili;
            }
            else
            {
                _renkler = _boyaServisi.ModelRenkleriGetir(model, yil.Value);
                lblAracDurum.Text = _renkler.Count + " katalog kodu";
            }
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
        _secilenRenk = BoyaServisi.RenkBul(_renkler, txtKod.Text);

        int satir = GridControl.InvalidRowHandle;
        for (int i = 0; i < _renkler.Count; i++)
        {
            if (_secilenRenk != null && _renkler[i] == _secilenRenk)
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
            Color? onizleme = null;
            if (_secilenRenk.HexRenk.Length > 0)
            {
                onizleme = ColorTranslator.FromHtml(_secilenRenk.HexRenk);
            }
            kartela.Goster(onizleme, _secilenRenk.Kod, _secilenRenk.Ad, KisaKaynak(_secilenRenk.Kaynak));
        }
        else if (txtKod.Text.Trim().Length > 0)
        {
            kartela.Bos("Kod listede bulunamadı");
        }
        else if (_renkler.Count > 0)
        {
            kartela.Bos("Listeden bir renk seçin veya kodu yazın");
        }
        else if (AracEksigi().Length == 0)
        {
            kartela.Bos("Bu araç ve yıl için kayıtlı renk yok");
        }
        else
        {
            kartela.Bos("Önce aracın marka, model ve yılını yazın");
        }
        ToolTipController.DefaultController.SetToolTip(kartela, _secilenRenk?.Kaynak ?? "");
        TarifiYenile();
    }

    /// <summary>Seçili kod ve boya markası için bayinin kendi tarifi varsa örnek formülün yerine onu kullanır.</summary>
    private void TarifiYenile()
    {
        _tarif = null;
        if (_marka != null && _secilenRenk != null && cmbBoyaMarkasi.SelectedItem is BoyaMarkasi boyaMarkasi)
        {
            _tarif = _tarifServisi.Getir(_marka.Ad, _secilenRenk.Kod, boyaMarkasi.Ad);
        }
        btnTarif.Enabled = _marka != null;
        btnTarif.Text = _tarif == null ? "Tarifimi gir" : "Tarifimi düzenle";
        btnHesapla.Enabled = _tarif != null || _secilenRenk?.OrnekFormulVar == true;

        string aciklama = "Örnek formül. Gerçek boyada kullanmayın.";
        if (_tarif != null)
        {
            aciklama = "Kendi tarifiniz kullanılıyor.";
        }
        else if (_secilenRenk?.FormulAdaGore == true)
        {
            aciklama = "Renk adına göre genel örnek. Gerçek boyada kullanmayın.";
        }
        else if (_secilenRenk != null && !_secilenRenk.OrnekFormulVar)
        {
            aciklama = "";
        }
        Tema.Etiket(lblOrnekUyari, Tema.GovdeKalin, _tarif == null ? Tema.Uyari : Tema.Vurgu);
        lblOrnekUyari.Text = aciklama;
        SonucuTemizle();
    }

    private void cmbBoyaMarkasi_EditValueChanged(object? sender, EventArgs e)
    {
        TarifiYenile();
    }

    private void btnTarif_Click(object? sender, EventArgs e)
    {
        if (_marka == null || cmbBoyaMarkasi.SelectedItem is not BoyaMarkasi boyaMarkasi)
        {
            return;
        }
        using TarifForm form = new TarifForm(
            _tarifServisi, _marka.Ad, boyaMarkasi.Ad, _secilenRenk?.Kod ?? txtKod.Text.Trim(), _secilenRenk?.Ad ?? "");
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            RenkleriYenile();
            txtKod.Text = form.Kod;
        }
    }

    /// <summary>Kaynak bir adresse yalnızca site adını verir; tamamı ipucunda görünür.</summary>
    private static string KisaKaynak(string kaynak)
    {
        if (Uri.TryCreate(kaynak, UriKind.Absolute, out Uri? adres) && adres.Host.Length > 0)
        {
            string site = adres.Host;
            if (site.StartsWith("www."))
            {
                site = site.Substring(4);
            }
            return "Kaynak: " + site;
        }
        return kaynak;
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

    /// <summary>Nokta, yazılırken ondalık ayırıcıya çevrilir; Türkçe ayarda 1.5 yoksa 15 okunurdu.</summary>
    private void spnLitre_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == '.' || e.KeyChar == ',')
        {
            e.KeyChar = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];
        }
    }

    /// <summary>Alana gelince sayı seçilir; tıklama imleci yerleştirdikten sonra çalışması için ertelenir.</summary>
    private void spnLitre_Enter(object? sender, EventArgs e)
    {
        BeginInvoke(new MethodInvoker(spnLitre.SelectAll));
    }

    private void SonucuTemizle()
    {
        grdKarisim.DataSource = null;
        _sonHesap = null;
        btnSatis.Enabled = false;
        btnSatis.Text = "Satışı kaydet";
        _toplamGram = 0;
        lblToplamGram.Text = "";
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
            satirlar = _tarif != null
                ? TarifServisi.Hesapla(_tarif, litre)
                : _boyaServisi.Hesapla(_secilenRenk, boyaMarkasi.Id, litre);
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

        // Girdiler değişince sonuç temizlenir; tablo doluysa bu hesap zaten kaydedilmiştir.
        bool yeniHesap = grdKarisim.DataSource == null;
        _toplamGram = toplam;
        grdKarisim.DataSource = satirlar;
        lblToplam.Text = _secilenRenk.Kod + " kodundan " + litre.ToString("0.##") + " litre için toplam";
        lblToplamGram.Text = toplam.ToString("N1") + " g";
        if (yeniHesap)
        {
            GecmiseKaydet(_secilenRenk, boyaMarkasi, litre, satirlar);
        }
    }

    private void GecmiseKaydet(Renk renk, BoyaMarkasi boyaMarkasi, decimal litre, List<KarisimSatiri> satirlar)
    {
        HesapKaydi kayit = new HesapKaydi();
        kayit.Tarih = DateTime.Now;
        kayit.Marka = _marka?.Ad ?? "";
        if (!chkMarkaGeneli.Checked)
        {
            kayit.Model = AracServisi.ModelBul(_modeller, mruModel.Text)?.Ad ?? "";
        }
        kayit.Yil = YazilanYil() ?? 0;
        kayit.RenkKodu = renk.Kod;
        kayit.RenkAdi = renk.Ad;
        kayit.BoyaMarkasi = boyaMarkasi.Ad;
        kayit.Litre = litre;
        kayit.KendiTarifi = _tarif != null;

        try
        {
            _gecmisServisi.Kaydet(_kullaniciId, kayit, satirlar);
            _sonHesap = kayit;
            btnSatis.Enabled = true;
        }
        catch (DbException hata)
        {
            XtraMessageBox.Show(this, "Hesap yapıldı ama geçmişe kaydedilemedi.\n" + hata.Message, "Geçmiş",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnSatis_Click(object? sender, EventArgs e)
    {
        if (_sonHesap == null || grdKarisim.DataSource is not List<KarisimSatiri> satirlar)
        {
            return;
        }
        // Müşteri seçildikten sonra başka araca geçildiyse yanlış plakaya satış önerilmesin.
        int? aracId = null;
        if (_musteriAraci != null && _musteriAraci.Marka == _sonHesap.Marka
            && (_sonHesap.Model.Length == 0 || _musteriAraci.Model == _sonHesap.Model))
        {
            aracId = _musteriAraci.Id;
        }
        using SatisForm form = new SatisForm(_satisServisi, _stokServisi, _musteriServisi, _sonHesap, satirlar, aracId);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            btnSatis.Enabled = false;
            btnSatis.Text = "Kaydedildi";
            StokUyarisiniYenile();
        }
    }

    /// <summary>Stok düğmesinde uyarı sınırının altına inen boya sayısını gösterir.</summary>
    private void StokUyarisiniYenile()
    {
        int azalan = 0;
        foreach (string marka in BoyaMarkaAdlari())
        {
            foreach (StokKalemi kalem in _stokServisi.Listele(marka))
            {
                azalan += kalem.Azaldi ? 1 : 0;
            }
        }
        btnStok.Text = azalan > 0 ? "Stok (" + azalan + ")" : "Stok";
        btnStok.ToolTip = azalan > 0 ? azalan + " boya uyarı sınırının altında" : "";
    }

    private List<string> BoyaMarkaAdlari()
    {
        List<string> adlar = new List<string>();
        foreach (BoyaMarkasi marka in _boyaServisi.BoyaMarkalariniGetir())
        {
            adlar.Add(marka.Ad);
        }
        return adlar;
    }

    private void Musteriler_AracSecildi(object? sender, EventArgs e)
    {
        if (sender is not MusterilerForm form || form.SecilenArac == null)
        {
            return;
        }
        _musteriAraci = form.SecilenArac;
        chkMarkaGeneli.Checked = _musteriAraci.Model.Length == 0;
        mruMarka.Text = _musteriAraci.Marka;
        mruModel.Text = _musteriAraci.Model;
        mruYil.Text = _musteriAraci.Yil > 0 ? _musteriAraci.Yil.ToString() : "";
        txtKod.Text = _musteriAraci.RenkKodu;
        SayfaAc(btnKarisim);
    }

    private void ProfiliYenile()
    {
        _profil = _profilServisi.Getir(_kullaniciId);
        lblKarsilama.Text = _profil.AdSoyad;
        if (_profil.BayiAdi.Length > 0)
        {
            lblKarsilama.Text = _profil.AdSoyad + Environment.NewLine + _profil.BayiAdi;
        }
    }

    private void btnProfil_Click(object? sender, EventArgs e)
    {
        using ProfilForm form = new ProfilForm(_profilServisi, _kullaniciServisi, _kullaniciId, BoyaMarkaAdlari());
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            ProfiliYenile();
            if (_sayfalar.TryGetValue(btnGecmis, out XtraForm? sayfa) && sayfa is GecmisForm gecmis)
            {
                gecmis.Profil = _profil;
            }
        }
        else if (form.CikisIstendi)
        {
            CikisIstendi = true;
            Close();
        }
    }

    private void btnKodAra_Click(object? sender, EventArgs e)
    {
        using KodAramaForm form = new KodAramaForm(_boyaServisi, txtKod.Text);
        if (form.ShowDialog(this) == DialogResult.OK && form.Secim != null)
        {
            chkMarkaGeneli.Checked = form.Secim.Model.Length == 0;
            mruMarka.Text = form.Secim.Marka;
            mruModel.Text = form.Secim.Model;
            mruYil.Text = form.Yil.ToString();
            gvwRenkler.FindFilterText = "";
            txtKod.Text = form.Secim.Kod;
        }
    }

    /// <summary>Fotoğraftaki renge benzeyen kodları, listedeki araç renkleri arasından önerir.</summary>
    private void btnFotografRenk_Click(object? sender, EventArgs e)
    {
        string eksik = AracEksigi();
        if (eksik.Length > 0)
        {
            Uyar("Fotoğraftan renk bulmak için önce aracı seçin. " + eksik + ".");
            return;
        }
        if (_renkler.Count == 0)
        {
            Uyar("Bu yıl için kayıtlı renk yok.");
            return;
        }
        string arac = _marka?.Ad + " " + (chkMarkaGeneli.Checked ? "(tüm modeller)" : mruModel.Text.Trim()) + " " + mruYil.Text.Trim();
        using RenkTanimaForm form = new RenkTanimaForm(new RenkTanimaServisi(), arac, _renkler);
        if (form.ShowDialog(this) == DialogResult.OK && form.SecilenRenk != null)
        {
            gvwRenkler.FindFilterText = "";
            txtKod.Text = form.SecilenRenk.Kod;
        }
    }

    private void Gecmis_KayitSecildi(object? sender, EventArgs e)
    {
        if (sender is GecmisForm form && form.SecilenKayit != null)
        {
            KaydiAc(form.SecilenKayit);
            SayfaAc(btnKarisim);
        }
    }

    /// <summary>Geçmişteki hesabın girdilerini ekrana yazar; hesabı kullanıcı başlatır.</summary>
    private void KaydiAc(HesapKaydi kayit)
    {
        // Modeli olmayan kayıt "Tüm modellerde ara" ile yapılmıştır.
        chkMarkaGeneli.Checked = kayit.Model.Length == 0;
        mruMarka.Text = kayit.Marka;
        mruModel.Text = kayit.Model;
        mruYil.Text = kayit.Yil.ToString();
        txtKod.Text = kayit.RenkKodu;
        foreach (object secenek in cmbBoyaMarkasi.Properties.Items)
        {
            if (secenek is BoyaMarkasi boyaMarkasi && boyaMarkasi.Ad == kayit.BoyaMarkasi)
            {
                cmbBoyaMarkasi.SelectedItem = boyaMarkasi;
            }
        }
        spnLitre.Value = kayit.Litre;
    }

    private void gvwRenkler_CustomDrawCell(object? sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column != colOnizleme)
        {
            return;
        }
        e.Appearance.FillRectangle(e.Cache, e.Bounds);
        int kenar = LogicalToDeviceUnits(20);
        Rectangle kutu = new Rectangle(e.Bounds.X + (e.Bounds.Width - kenar) / 2,
            e.Bounds.Y + (e.Bounds.Height - kenar) / 2, kenar, kenar);
        string hex = e.CellValue as string ?? "";
        if (hex.Length > 0)
        {
            e.Cache.FillRectangle(ColorTranslator.FromHtml(hex), kutu);
        }
        else
        {
            e.Cache.DrawLine(new Point(kutu.Left, kutu.Bottom), new Point(kutu.Right, kutu.Top), Tema.Cizgi, 1);
        }
        e.Cache.DrawRectangle(kutu, Tema.Cizgi, 1);
        e.Handled = true;
    }

    private void gvwRenkler_CustomDrawEmptyForeground(object? sender, CustomDrawEventArgs e)
    {
        string mesaj = "Araç seçilince renkler burada listelenir";
        if (_renkler.Count > 0)
        {
            mesaj = "Aramayla eşleşen renk yok";
        }
        else if (AracEksigi().Length == 0)
        {
            mesaj = "Bu araç ve yıl için kayıtlı renk yok";
        }
        Tema.BosTabloMesaji(e, mesaj);
    }

    private void gvwKarisim_CustomDrawEmptyForeground(object? sender, CustomDrawEventArgs e)
    {
        string mesaj = "Renk seçilince karışım burada hesaplanır";
        if (_secilenRenk != null && _tarif == null && !_secilenRenk.OrnekFormulVar)
        {
            mesaj = "Bu boya markası için tarifiniz yok. Tarifimi gir düğmesiyle ekleyin.";
        }
        else if (_secilenRenk != null)
        {
            mesaj = "Boya markasını ve litreyi seçip Hesapla düğmesine basın";
        }
        Tema.BosTabloMesaji(e, mesaj);
    }

    private void gvwKarisim_CustomUnboundColumnData(object? sender, CustomColumnDataEventArgs e)
    {
        if (e.IsGetData && e.Column == colOran && e.Row is KarisimSatiri satir && _toplamGram > 0)
        {
            e.Value = satir.Gram / _toplamGram;
        }
    }

    /// <summary>Oranı çubuk ve yüzde olarak çizer.</summary>
    private void gvwKarisim_CustomDrawCell(object? sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column != colOran || e.CellValue is not decimal oran)
        {
            return;
        }
        e.Appearance.FillRectangle(e.Cache, e.Bounds);
        int bosluk = LogicalToDeviceUnits(8);
        int metinEni = LogicalToDeviceUnits(56);
        int kalinlik = LogicalToDeviceUnits(8);
        Rectangle yol = new Rectangle(e.Bounds.X + bosluk, e.Bounds.Y + (e.Bounds.Height - kalinlik) / 2,
            Math.Max(0, e.Bounds.Width - metinEni - 2 * bosluk), kalinlik);
        e.Cache.FillRectangle(Tema.Zemin, yol);
        yol.Width = Math.Max(1, (int)(yol.Width * oran));
        e.Cache.FillRectangle(Tema.Soluk, yol);

        using StringFormat bicim = new StringFormat();
        bicim.Alignment = StringAlignment.Far;
        bicim.LineAlignment = StringAlignment.Center;
        Rectangle metin = new Rectangle(e.Bounds.Right - metinEni - bosluk, e.Bounds.Y, metinEni, e.Bounds.Height);
        e.Cache.DrawString("%" + (oran * 100).ToString("0.0"), Tema.Govde, e.Cache.GetSolidBrush(Tema.Murekkep), metin, bicim);
        e.Handled = true;
    }

    private void Uyar(string mesaj)
    {
        XtraMessageBox.Show(this, mesaj, "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
