using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

public partial class AnaForm : XtraForm
{
    private readonly AracServisi _aracServisi;
    private readonly BoyaServisi _boyaServisi;

    public AnaForm(Veritabani veritabani, Kullanici kullanici)
    {
        _aracServisi = new AracServisi(veritabani);
        _boyaServisi = new BoyaServisi(veritabani);
        InitializeComponent();
        lblKarsilama.Text = "Hoş geldiniz, " + kullanici.AdSoyad;
    }
}
