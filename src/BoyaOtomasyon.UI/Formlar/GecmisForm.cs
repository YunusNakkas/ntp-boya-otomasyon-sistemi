using System.ComponentModel;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;

namespace BoyaOtomasyon.UI.Formlar;

public partial class GecmisForm : XtraForm, ISayfa
{
    public event EventHandler? KayitSecildi;
    private bool _sayfa;
    public void SayfaOlarakHazirla()
    {
        _sayfa = true;
        CancelButton = null;
        btnKapat.Visible = false;
        btnAc.Left = btnKapat.Right - btnAc.Width;
    }

    public bool Ayrilabilir()
    {
        return true;
    }

    public void Yenile()
    {
        int? secim = (gvwHesaplar.GetFocusedRow() as HesapKaydi)?.Id;
        GecmisForm_Load(null, EventArgs.Empty);
        if (secim.HasValue)
        {
            int satir = gvwHesaplar.LocateByValue(nameof(HesapKaydi.Id), secim.Value);
            if (satir >= 0)
            {
                gvwHesaplar.FocusedRowHandle = satir;
            }
        }
    }

    private readonly GecmisServisi _gecmisServisi;
    private readonly int _kullaniciId;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Profil? Profil { get; set; }

    /// <summary>"Karışımda aç" ile seçilen kayıt.</summary>
    public HesapKaydi? SecilenKayit { get; private set; }

    public GecmisForm(GecmisServisi gecmisServisi, int kullaniciId, Profil? profil = null)
    {
        _gecmisServisi = gecmisServisi;
        _kullaniciId = kullaniciId;
        Profil = profil;
        InitializeComponent();
        Tema.FormuHazirla(this);
        Tema.Tablo(gvwHesaplar);
        Tema.Tablo(gvwSatirlar);
    }

    private void GecmisForm_Load(object? sender, EventArgs e)
    {
        List<HesapKaydi> kayitlar = _gecmisServisi.Listele(_kullaniciId);
        grdHesaplar.DataSource = kayitlar;
        grdHesaplar.TabStop = kayitlar.Count > 0;
        SatirlariGoster();
    }

    private void gvwHesaplar_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e)
    {
        SatirlariGoster();
    }

    private void gvwHesaplar_CustomDrawEmptyForeground(object? sender, DevExpress.XtraGrid.Views.Base.CustomDrawEventArgs e)
    {
        Tema.BosTabloMesaji(e, "Kayıtlı hesap yok. Karışım sayfasında bir karışım hesapladığınızda burada görünür.");
    }

    private void SatirlariGoster()
    {
        bool secili = gvwHesaplar.GetFocusedRow() is HesapKaydi;
        btnAc.Enabled = secili;
        btnPdf.Enabled = secili;
        btnYazdir.Enabled = secili;
        if (gvwHesaplar.GetFocusedRow() is HesapKaydi kayit)
        {
            grdSatirlar.DataSource = _gecmisServisi.SatirlariGetir(_kullaniciId, kayit.Id);
        }
        else
        {
            grdSatirlar.DataSource = null;
        }
    }

    private void btnAc_Click(object? sender, EventArgs e)
    {
        if (gvwHesaplar.GetFocusedRow() is HesapKaydi kayit)
        {
            SecilenKayit = kayit;
            if (!_sayfa)
            {
                DialogResult = DialogResult.OK;
            }
            KayitSecildi?.Invoke(this, EventArgs.Empty);
        }
    }

    private void btnPdf_Click(object? sender, EventArgs e)
    {
        if (gvwHesaplar.GetFocusedRow() is not HesapKaydi kayit)
        {
            return;
        }

        using SaveFileDialog pencere = new SaveFileDialog();
        pencere.Filter = "PDF dosyası (*.pdf)|*.pdf";
        pencere.FileName = KarisimFisi.OnerilenDosyaAdi(kayit);
        if (pencere.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using KarisimFisi fis = new KarisimFisi(kayit, grdSatirlar, Profil);
            fis.PdfKaydet(pencere.FileName);
        }
        catch (Exception hata) when (hata is IOException || hata is UnauthorizedAccessException)
        {
            XtraMessageBox.Show(this, "PDF kaydedilemedi. Dosya başka bir programda açık olabilir.\n" + hata.Message,
                "PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        XtraMessageBox.Show(this, "Fiş kaydedildi:\n" + pencere.FileName, "PDF",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnYazdir_Click(object? sender, EventArgs e)
    {
        if (gvwHesaplar.GetFocusedRow() is HesapKaydi kayit)
        {
            // Yazıcı penceresinin ilk açılışı birkaç saniye sürebilir.
            Cursor.Current = Cursors.WaitCursor;
            using KarisimFisi fis = new KarisimFisi(kayit, grdSatirlar, Profil);
            fis.Yazdir();
        }
    }
}
