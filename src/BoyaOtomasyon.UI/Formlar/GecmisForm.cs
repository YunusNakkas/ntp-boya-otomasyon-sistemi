using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;

namespace BoyaOtomasyon.UI.Formlar;

public partial class GecmisForm : XtraForm
{
    private readonly GecmisServisi _gecmisServisi;
    private readonly int _kullaniciId;

    /// <summary>"Ana ekranda aç" ile seçilen kayıt.</summary>
    public HesapKaydi? SecilenKayit { get; private set; }

    public GecmisForm(GecmisServisi gecmisServisi, int kullaniciId)
    {
        _gecmisServisi = gecmisServisi;
        _kullaniciId = kullaniciId;
        InitializeComponent();
    }

    private void GecmisForm_Load(object? sender, EventArgs e)
    {
        List<HesapKaydi> kayitlar = _gecmisServisi.Listele(_kullaniciId);
        grdHesaplar.DataSource = kayitlar;
        lblBos.Visible = kayitlar.Count == 0;
        btnAc.Enabled = kayitlar.Count > 0;
        SatirlariGoster();
    }

    private void gvwHesaplar_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e)
    {
        SatirlariGoster();
    }

    private void SatirlariGoster()
    {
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
            DialogResult = DialogResult.OK;
        }
    }
}