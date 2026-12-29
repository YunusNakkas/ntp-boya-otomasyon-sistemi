using System.Drawing.Drawing2D;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace BoyaOtomasyon.UI.Formlar;

internal partial class RenkTanimaForm : XtraForm
{
    private readonly RenkTanimaServisi _servis;
    private readonly List<Renk> _renkler;
    private Bitmap? _fotograf;
    private Rectangle _secim;
    private Point? _baslangic;
    private bool _mesgul;
    public Renk? SecilenRenk { get; private set; }

    public RenkTanimaForm(RenkTanimaServisi servis, string arac, List<Renk> renkler)
    {
        _servis = servis;
        _renkler = renkler;
        InitializeComponent();
        Tema.FormuHazirla(this);
        Tema.Tablo(gvwGruplar);
        Tema.Tablo(gvwOneriler);
        lblArac.Text = arac;
        DugmeleriGuncelle();
    }

    private void DugmeleriGuncelle()
    {
        btnAc.Enabled = !_mesgul;
        btnOrtala.Enabled = btnBul.Enabled = !_mesgul && _fotograf != null;
        btnKullan.Enabled = !_mesgul && gvwOneriler.GetFocusedRow() is RenkOnerisi;
        onizleme.Cursor = btnBul.Enabled ? Cursors.Cross : Cursors.Default;
    }

    private void FotografAc(object? sender, EventArgs e)
    {
        using OpenFileDialog pencere = new OpenFileDialog();
        pencere.Title = "Araç fotoğrafını aç";
        pencere.Filter = "Fotoğraflar (*.jpg, *.jpeg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
        if (pencere.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        Bitmap yeni;
        try
        {
            yeni = FotografiOku(pencere.FileName);
        }
        catch (Exception)
        {
            XtraMessageBox.Show(this, "Fotoğraf açılamadı. Okunabilir bir JPG, PNG veya BMP dosyası seçin.",
                "Fotoğraf aç", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _fotograf?.Dispose();
        _fotograf = yeni;
        OrtayiSec(sender, e);
        btnBul.Focus();
    }

    private static Bitmap FotografiOku(string yol)
    {
        using FileStream akis = File.OpenRead(yol);
        using Image resim = Image.FromStream(akis, true, true);
        const int exifYon = 0x0112;
        if (resim.PropertyIdList.Contains(exifYon) && resim.GetPropertyItem(exifYon)?.Value is { Length: >= 2 } veri)
        {
            RotateFlipType yon = RotateFlipType.RotateNoneFlipNone;
            switch (BitConverter.ToUInt16(veri, 0))
            {
                case 2: yon = RotateFlipType.RotateNoneFlipX; break;
                case 3: yon = RotateFlipType.Rotate180FlipNone; break;
                case 4: yon = RotateFlipType.RotateNoneFlipY; break;
                case 5: yon = RotateFlipType.Rotate90FlipX; break;
                case 6: yon = RotateFlipType.Rotate90FlipNone; break;
                case 7: yon = RotateFlipType.Rotate270FlipX; break;
                case 8: yon = RotateFlipType.Rotate270FlipNone; break;
            }
            resim.RotateFlip(yon);
        }
        // Kaynak akış kapanınca da kullanılabilen bağımsız bir kopya.
        return new Bitmap(resim);
    }

    private void OrtayiSec(object? sender, EventArgs e)
    {
        if (_fotograf == null)
        {
            return;
        }
        int en = Math.Max(1, _fotograf.Width / 2);
        int boy = Math.Max(1, _fotograf.Height / 2);
        SecimiAyarla(new Rectangle((_fotograf.Width - en) / 2, (_fotograf.Height - boy) / 2, en, boy));
    }

    private void SecimiAyarla(Rectangle alan)
    {
        _secim = alan;
        onizleme.Invalidate();
        // Sürükleme sırasında sonuçları yalnızca ilk harekette temizle.
        if (_baslangic == null || grdGruplar.DataSource != null)
        {
            SonuclariTemizle();
        }
    }

    private void SonuclariTemizle()
    {
        grdGruplar.DataSource = null;
        grdOneriler.DataSource = null;
        grdGruplar.Invalidate();
        DugmeleriGuncelle();
    }

    private static Rectangle Sigdir(Size resim, Size alan)
    {
        double oran = Math.Min((double)alan.Width / resim.Width, (double)alan.Height / resim.Height);
        int en = Math.Max(1, (int)Math.Round(resim.Width * oran));
        int boy = Math.Max(1, (int)Math.Round(resim.Height * oran));
        return new Rectangle((alan.Width - en) / 2, (alan.Height - boy) / 2, en, boy);
    }

    private void OnizlemeBoyutuDegisti(object? sender, EventArgs e)
    {
        onizleme.Invalidate();
    }

    private void FotografiCiz(object? sender, PaintEventArgs e)
    {
        if (_fotograf == null)
        {
            TextRenderer.DrawText(e.Graphics, "Başlamak için bir araç fotoğrafı açın.", Tema.Govde,
                onizleme.ClientRectangle, Tema.Soluk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }
        Rectangle resim = Sigdir(_fotograf.Size, onizleme.ClientSize);
        e.Graphics.DrawImage(_fotograf, resim);
        // Seçim fotoğrafın piksel koordinatlarında kalır, pencereyle birlikte yalnızca çerçeve ölçeklenir.
        double x = (double)resim.Width / _fotograf.Width;
        double y = (double)resim.Height / _fotograf.Height;
        Rectangle cerceve = new Rectangle(resim.Left + (int)(_secim.X * x), resim.Top + (int)(_secim.Y * y),
            Math.Max(1, (int)Math.Round(_secim.Width * x)), Math.Max(1, (int)Math.Round(_secim.Height * y)));
        using Pen koyu = new Pen(Tema.Murekkep, LogicalToDeviceUnits(3));
        using Pen acik = new Pen(Tema.Kagit, LogicalToDeviceUnits(2));
        acik.DashStyle = DashStyle.Dash;
        e.Graphics.DrawRectangle(koyu, cerceve);
        e.Graphics.DrawRectangle(acik, cerceve);
    }

    private void SecimeBasla(object? sender, MouseEventArgs e)
    {
        if (_mesgul || _fotograf == null || e.Button != MouseButtons.Left)
        {
            return;
        }
        if (Sigdir(_fotograf.Size, onizleme.ClientSize).Contains(e.Location))
        {
            _baslangic = e.Location;
            onizleme.Capture = true;
        }
    }

    private void SecimiSurukle(object? sender, MouseEventArgs e)
    {
        if (_baslangic is not Point ilk || ilk == e.Location || _fotograf == null || _mesgul)
        {
            return;
        }
        Rectangle resim = Sigdir(_fotograf.Size, onizleme.ClientSize);
        Rectangle alan = Rectangle.FromLTRB(Math.Min(ilk.X, e.X), Math.Min(ilk.Y, e.Y),
            Math.Max(ilk.X, e.X) + 1, Math.Max(ilk.Y, e.Y) + 1);
        alan.Intersect(resim);
        if (alan.Width <= 0 || alan.Height <= 0)
        {
            return;
        }
        double x = (double)_fotograf.Width / resim.Width;
        double y = (double)_fotograf.Height / resim.Height;
        SecimiAyarla(Rectangle.FromLTRB((int)((alan.Left - resim.Left) * x), (int)((alan.Top - resim.Top) * y),
            Math.Min(_fotograf.Width, (int)Math.Ceiling((alan.Right - resim.Left) * x)),
            Math.Min(_fotograf.Height, (int)Math.Ceiling((alan.Bottom - resim.Top) * y))));
    }

    private void SecimiBitir(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            SecimiSurukle(sender, e);
            onizleme.Capture = false;
        }
    }

    private void YakalamaDegisti(object? sender, EventArgs e)
    {
        if (!onizleme.Capture)
        {
            _baslangic = null;
        }
    }

    private static byte[] PikselleriAl(Bitmap fotograf, Rectangle alan)
    {
        Size boyut = alan.Size;
        if (alan.Width > 120 || alan.Height > 120)
        {
            boyut = Sigdir(alan.Size, new Size(120, 120)).Size;
        }
        using Bitmap ornek = new Bitmap(boyut.Width, boyut.Height);
        using (Graphics cizim = Graphics.FromImage(ornek))
        {
            cizim.Clear(Tema.Kagit);
            // Sınırda komşu pikselleri karıştırmadan gerçek fotoğraf renklerini örnekle.
            cizim.InterpolationMode = InterpolationMode.NearestNeighbor;
            cizim.PixelOffsetMode = PixelOffsetMode.Half;
            cizim.DrawImage(fotograf, new Rectangle(Point.Empty, boyut), alan, GraphicsUnit.Pixel);
        }
        byte[] pikseller = new byte[boyut.Width * boyut.Height * 3];
        int i = 0;
        for (int y = 0; y < boyut.Height; y++)
        {
            for (int x = 0; x < boyut.Width; x++)
            {
                Color renk = ornek.GetPixel(x, y);
                pikseller[i++] = renk.R;
                pikseller[i++] = renk.G;
                pikseller[i++] = renk.B;
            }
        }
        return pikseller;
    }

    private async void RenkleriBul(object? sender, EventArgs e)
    {
        if (_mesgul || _fotograf == null)
        {
            return;
        }
        _mesgul = true;
        SonuclariTemizle();
        try
        {
            // Arka planda yalnızca piksel dizisi kullanılır. Form kapanınca fotoğraf serbest bırakılabilir.
            byte[] pikseller = PikselleriAl(_fotograf, _secim);
            List<BaskinRenk> GruplariBul()
            {
                return _servis.BaskinRenkleriBul(pikseller);
            }

            List<BaskinRenk> gruplar = await Task.Run(GruplariBul);
            if (IsDisposed || Disposing || !Visible)
            {
                return;
            }
            grdGruplar.DataSource = gruplar;
            gvwGruplar.FocusedRowHandle = 0;
            OnerileriGoster();
        }
        catch (Exception)
        {
            if (!IsDisposed && !Disposing && Visible)
            {
                XtraMessageBox.Show(this, "Renkler belirlenemedi. Başka bir alan seçip tekrar deneyin.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        finally
        {
            _mesgul = false;
            if (!IsDisposed && !Disposing)
            {
                grdGruplar.Invalidate();
                DugmeleriGuncelle();
            }
        }
    }

    private void GrupDegisti(object? sender, FocusedRowChangedEventArgs e)
    {
        if (!_mesgul && !Disposing && !IsDisposed)
        {
            OnerileriGoster();
        }
    }

    private void OnerileriGoster()
    {
        grdOneriler.DataSource = null;
        btnKullan.Enabled = false;
        if (gvwGruplar.GetFocusedRow() is not BaskinRenk grup)
        {
            return;
        }
        try
        {
            grdOneriler.DataSource = _servis.Oner(grup.HexRenk, _renkler);
            gvwOneriler.FocusedRowHandle = 0;
            // Grid odağı veri bağlandıktan sonra kesinleşebilir.
            BeginInvoke(new Action(DugmeleriGuncelle));
        }
        catch (Exception)
        {
            XtraMessageBox.Show(this, "Boya kodları önerilemedi. Başka bir renk seçin veya renkleri yeniden bulun.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void KoduKullan(object? sender, EventArgs e)
    {
        if (btnKullan.Enabled && gvwOneriler.GetFocusedRow() is RenkOnerisi oneri)
        {
            SecilenRenk = oneri.Renk;
            DialogResult = DialogResult.OK;
        }
    }

    private void OneriyeCiftTiklandi(object? sender, EventArgs e)
    {
        if (e is MouseEventArgs fare && fare.Button == MouseButtons.Left && gvwOneriler.CalcHitInfo(fare.Location).InRow)
        {
            KoduKullan(sender, e);
        }
    }

    private void BosGruplariCiz(object? sender, CustomDrawEventArgs e)
    {
        string mesaj = _mesgul ? "Renkler belirleniyor…"
            : _fotograf == null ? "Bir fotoğraf açın ve kaportadan bir alan seçin."
            : grdGruplar.DataSource == null ? "Seçili alan için “Renkleri bul” düğmesine basın."
            : "Renk bulunamadı. Başka bir alan seçin.";
        Tema.BosTabloMesaji(e, mesaj);
    }

    private void BosOnerileriCiz(object? sender, CustomDrawEventArgs e)
    {
        Tema.BosTabloMesaji(e, grdOneriler.DataSource == null
            ? "Seçilen renge yakın kodlar burada listelenir."
            : "Uygun kod bulunamadı. Başka bir renk seçin.");
    }

    private void RenkKutusunuCiz(object? sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column.FieldName != "HexRenk")
        {
            return;
        }
        e.Appearance.FillRectangle(e.Cache, e.Bounds);
        int kenar = LogicalToDeviceUnits(20);
        Rectangle kutu = new Rectangle(e.Bounds.X + (e.Bounds.Width - kenar) / 2,
            e.Bounds.Y + (e.Bounds.Height - kenar) / 2, kenar, kenar);
        if (e.CellValue is string hex && !string.IsNullOrWhiteSpace(hex))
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
}
