using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI;

/// <summary>Seçilen boyayı fiziksel bir kartela gibi gösterir: solda geniş renk alanı, sağda kod ve ad.</summary>
[ToolboxItem(false)]
public class RenkKartelasi : XtraUserControl
{
    private Color? _renk;
    private string _kod = "";
    private string _metin = "";
    private string _altMetin = "";

    public RenkKartelasi()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint, true);
        TabStop = false;
    }

    /// <param name="renk">Önizleme rengi kayıtlı değilse null.</param>
    public void Goster(Color? renk, string kod, string ad, string altMetin)
    {
        _renk = renk;
        _kod = kod;
        _metin = ad;
        _altMetin = altMetin;
        AccessibleName = kod + " " + ad;
        Invalidate();
    }

    /// <summary>Renk seçili değilken ne yapılacağını yazar.</summary>
    public void Bos(string mesaj)
    {
        Goster(null, "", mesaj, "");
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Tema.Kagit);
        Rectangle cerceve = new Rectangle(0, 0, Width - 1, Height - 1);
        int bosluk = LogicalToDeviceUnits(20);
        Rectangle alan = new Rectangle(0, 0, Width / 2, Height);

        if (_renk != null)
        {
            using SolidBrush firca = new SolidBrush(_renk.Value);
            g.FillRectangle(firca, alan);
        }
        else
        {
            using HatchBrush firca = new HatchBrush(HatchStyle.WideUpwardDiagonal, Color.FromArgb(226, 228, 229), Tema.Zemin);
            g.FillRectangle(firca, alan);
            if (_kod.Length > 0)
            {
                TextRenderer.DrawText(g, "Renk önizlemesi yok", Tema.Govde, alan, Tema.Soluk, Tema.Zemin,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        using Pen kalem = new Pen(Tema.Cizgi);
        g.DrawLine(kalem, alan.Right, 0, alan.Right, Height);
        g.DrawRectangle(kalem, cerceve);
        MetniCiz(g, new Rectangle(alan.Right + bosluk, bosluk / 2, Width - alan.Right - 2 * bosluk, Height - bosluk));
    }

    private void MetniCiz(Graphics g, Rectangle alan)
    {
        TextFormatFlags bicim = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        if (_kod.Length == 0)
        {
            TextRenderer.DrawText(g, _metin, Tema.Bolum, alan, Tema.Soluk,
                bicim | TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter);
            return;
        }

        int kodYuksekligi = TextRenderer.MeasureText(g, "0", Tema.BuyukKod).Height;
        int adYuksekligi = TextRenderer.MeasureText(g, "0", Tema.Bolum).Height;
        int altYuksekligi = TextRenderer.MeasureText(g, "0", Tema.Govde).Height;
        int y = alan.Top + Math.Max(0, (alan.Height - kodYuksekligi - adYuksekligi - altYuksekligi) / 2);

        TextRenderer.DrawText(g, _kod, Tema.BuyukKod, new Rectangle(alan.X, y, alan.Width, kodYuksekligi), Tema.Murekkep, bicim);
        y += kodYuksekligi;
        TextRenderer.DrawText(g, _metin, Tema.Bolum, new Rectangle(alan.X, y, alan.Width, adYuksekligi), Tema.Murekkep, bicim);
        y += adYuksekligi;
        TextRenderer.DrawText(g, _altMetin, Tema.Govde, new Rectangle(alan.X, y, alan.Width, altYuksekligi), Tema.Soluk, bicim);
    }
}