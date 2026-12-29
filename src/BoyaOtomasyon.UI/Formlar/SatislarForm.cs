using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;

namespace BoyaOtomasyon.UI.Formlar;

public partial class SatislarForm : XtraForm, ISayfa
{
    public void SayfaOlarakHazirla()
    {
        CancelButton = null;
        kapat.Visible = false;
        excel.Left = kapat.Right - excel.Width;
    }

    public bool Ayrilabilir()
    {
        return true;
    }

    public void Yenile()
    {
        int? secim = (liste.GetFocusedRow() as Satis)?.Id;
        TarihDegisti(null, EventArgs.Empty);
        if (secim.HasValue)
        {
            int satir = liste.LocateByValue(nameof(Satis.Id), secim.Value);
            if (satir >= 0)
            {
                liste.FocusedRowHandle = satir;
            }
        }
    }

    private readonly SatisServisi _servis;

    public SatislarForm(SatisServisi servis)
    {
        _servis = servis;
        InitializeComponent();
        Tema.FormuHazirla(this);
        Tema.Tablo(liste);
        DateTime bugun = DateTime.Today;
        ilk.DateTime = new DateTime(bugun.Year, bugun.Month, 1);
        son.DateTime = ilk.DateTime.AddMonths(1).AddDays(-1);
        ilk.EditValueChanged += TarihDegisti;
        son.EditValueChanged += TarihDegisti;
    }

    private void TarihDegisti(object? sender, EventArgs e)
    {
        if (ilk.EditValue is not DateTime baslangic || son.EditValue is not DateTime bitis ||
            bitis.Date < baslangic.Date || bitis.Date == DateTime.MaxValue.Date)
        {
            Goster(new List<Satis>());
            durum.Text = "Geçerli bir başlangıç ve bitiş tarihi seçin.";
            return;
        }
        Goster(_servis.Listele(baslangic, bitis));
    }

    private void Goster(List<Satis> satislar)
    {
        decimal gelir = 0;
        decimal gider = 0;
        decimal kazanc = 0;
        int adet = 0;
        foreach (Satis satis in satislar)
        {
            if (satis.Iptal)
            {
                continue;
            }
            adet++;
            gelir += satis.Fiyat;
            gider += satis.Maliyet;
            kazanc += satis.Kar;
        }
        tablo.DataSource = satislar;
        durum.Text = adet + " satış  ·  " + (satislar.Count - adet) + " iptal";
        toplam.Text = gelir.ToString("N2") + " TL";
        maliyet.Text = gider.ToString("N2") + " TL";
        kar.Text = kazanc.ToString("N2") + " TL";
        excel.Enabled = satislar.Count > 0;
        SecimDegisti(null, EventArgs.Empty);
    }

    private void SecimDegisti(object? sender, EventArgs e)
    {
        iptal.Enabled = liste.GetFocusedRow() is Satis { Iptal: false };
    }

    private void ListeBos(object? sender, CustomDrawEventArgs e)
    {
        Tema.BosTabloMesaji(e, "Gösterilecek satış yok. Tarih aralığını kontrol edin.");
    }

    private void IptalEt(object? sender, EventArgs e)
    {
        if (liste.GetFocusedRow() is not Satis satis || satis.Iptal)
        {
            return;
        }
        string soru = satis.Tarih.ToString("dd.MM.yyyy HH:mm") + " tarihli " +
            satis.Fiyat.ToString("N2") + " TL tutarındaki satış iptal edilsin mi?";
        if (satis.StokDustu)
        {
            soru += "\nKullanılan boya miktarları stoğa geri eklenecek.";
        }
        if (XtraMessageBox.Show(this, soru, "Satışı iptal et", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }
        IslemSonucu sonuc = _servis.IptalEt(satis.Id);
        if (!sonuc.Basarili)
        {
            XtraMessageBox.Show(this, sonuc.Mesaj, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        TarihDegisti(null, EventArgs.Empty);
        liste.FocusedRowHandle = liste.LocateByValue(nameof(Satis.Id), satis.Id);
    }

    private void Aktar(object? sender, EventArgs e)
    {
        using var pencere = new SaveFileDialog
        {
            Filter = "Excel çalışma kitabı (*.xlsx)|*.xlsx",
            FileName = "Satislar-" + ilk.DateTime.ToString("yyyyMMdd") + "-" + son.DateTime.ToString("yyyyMMdd") + ".xlsx"
        };
        if (pencere.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }
        try
        {
            tablo.ExportToXlsx(pencere.FileName);
            XtraMessageBox.Show(this, "Satış listesi kaydedildi.", Text);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            XtraMessageBox.Show(this, "Dosya kaydedilemedi. Açık dosyayı kapatın veya farklı bir klasör seçin.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
