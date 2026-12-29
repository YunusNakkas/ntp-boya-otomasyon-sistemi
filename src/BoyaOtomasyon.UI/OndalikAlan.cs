using System.Globalization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraEditors.Repository;

namespace BoyaOtomasyon.UI;

/// <summary>Ondalık sayı alanlarının ortak davranışı: nokta ve virgül aynıdır, boş alan 0 sayılır.</summary>
public static class OndalikAlan
{
    public static void Hazirla(RepositoryItemTextEdit alan, int tamBasamak, int ondalikBasamak)
    {
        alan.Mask.MaskType = MaskType.RegEx;
        alan.Mask.EditMask = @"\d{0," + tamBasamak + @"}(\R.\d{0," + ondalikBasamak + "})?";
        alan.Mask.ShowPlaceHolders = false;
        alan.Mask.UseMaskAsDisplayFormat = false;
        alan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        alan.DisplayFormat.FormatString = "#,0.##";
        alan.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        alan.EditFormat.FormatString = "0.##";
        alan.KeyPress += Alan_KeyPress;
        alan.ParseEditValue += Alan_ParseEditValue;
    }

    private static void Alan_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == '.' || e.KeyChar == ',')
        {
            e.KeyChar = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];
        }
    }

    private static void Alan_ParseEditValue(object? sender, ConvertEditValueEventArgs e)
    {
        if (e.Value is string || e.Value == null)
        {
            decimal.TryParse(e.Value as string, NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out decimal sayi);
            e.Value = sayi;
            e.Handled = true;
        }
    }
}