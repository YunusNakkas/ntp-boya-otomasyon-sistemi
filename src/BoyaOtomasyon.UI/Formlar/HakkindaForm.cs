using System.ComponentModel;
using System.Diagnostics;
using BoyaOtomasyon.Core.Veri;
using DevExpress.XtraEditors;

namespace BoyaOtomasyon.UI.Formlar;

public partial class HakkindaForm : XtraForm
{
    public HakkindaForm()
    {
        InitializeComponent();
        Tema.FormuHazirla(this);
    }

    private void KlasoruAc(object? sender, EventArgs e)
    {
        try
        {
            string klasor = Path.GetDirectoryName(Veritabani.VarsayilanDosyaYolu())!;
            Process.Start(new ProcessStartInfo(klasor) { UseShellExecute = true });
        }
        catch (Exception hata) when (hata is Win32Exception or IOException or UnauthorizedAccessException)
        {
            XtraMessageBox.Show(this, "Veri klasörü açılamadı. Klasör izinlerini kontrol edin.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
