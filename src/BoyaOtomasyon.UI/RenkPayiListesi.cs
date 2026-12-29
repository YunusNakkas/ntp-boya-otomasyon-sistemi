using System.ComponentModel;
using System.Drawing.Drawing2D;
using BoyaOtomasyon.Core.Modeller;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI;

/// <summary>
/// En çok satılan renkler: her çubuk boyanın kendi rengiyle dolar. Beyaz ve gümüş gibi yakın renkler
/// karışmasın diye her çubuğun adı ve litresi üstünde yazar.
/// </summary>
[ToolboxItem(false)]
public class RenkPayiListesi : XtraUserControl
{
    private List<RenkPayi> _paylar = new List<RenkPayi>();

    public RenkPayiListesi()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint, true);
        TabStop = false;
    }

    public void Goster(List<RenkPayi> paylar)
    {
        _paylar = paylar;
        List<string> metinler = new List<string>();
        foreach (RenkPayi pay in paylar)
        {
            metinler.Add(pay.Renk + " " + pay.Litre.ToString("0.##") + " litre");
        }
        AccessibleName = "En çok satılan renkler: " + string.Join(", ", metinler);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Tema.Kagit);
        if (_paylar.Count == 0)
        {
            TextRenderer.DrawText(g, "Bu ay satılan renkler burada sıralanır", Tema.Govde, ClientRectangle, Tema.Soluk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        decimal enCok = 0;
        foreach (RenkPayi pay in _paylar)
        {
            enCok = Math.Max(enCok, pay.Litre);
        }
        int metin = TextRenderer.MeasureText(g, "0", Tema.Govde).Height;
        int kalinlik = LogicalToDeviceUnits(12);
        int satir = Math.Min(Height / _paylar.Count, metin + kalinlik + LogicalToDeviceUnits(18));
        int litreEni = LogicalToDeviceUnits(64);
        TextFormatFlags bicim = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        for (int i = 0; i < _paylar.Count; i++)
        {
            RenkPayi pay = _paylar[i];
            int y = i * satir;
            TextRenderer.DrawText(g, pay.Renk, Tema.Govde, new Rectangle(0, y, Width - litreEni, metin), Tema.Murekkep, bicim);
            TextRenderer.DrawText(g, pay.Litre.ToString("0.##") + " L", Tema.GovdeKalin,
                new Rectangle(Width - litreEni, y, litreEni, metin), Tema.Murekkep, bicim | TextFormatFlags.Right);
            int en = enCok > 0 ? (int)((Width - 1) * pay.Litre / enCok) : 0;
            Rectangle cubuk = new Rectangle(0, y + metin + LogicalToDeviceUnits(3), Math.Max(kalinlik, en), kalinlik);
            using Brush firca = Firca(pay);
            g.FillRectangle(firca, cubuk);
            // Beyaz boya beyaz kartta kaybolmasın.
            using Pen kalem = new Pen(Tema.Soluk);
            g.DrawRectangle(kalem, cubuk);
        }
    }

    /// <summary>Önizleme rengi bilinmeyen boya, kartelada olduğu gibi taralı görünür.</summary>
    private static Brush Firca(RenkPayi pay)
    {
        if (pay.HexRenk.Length > 0)
        {
            return new SolidBrush(ColorTranslator.FromHtml(pay.HexRenk));
        }
        return new HatchBrush(HatchStyle.WideUpwardDiagonal, Tema.Cizgi, Tema.Kagit);
    }
}