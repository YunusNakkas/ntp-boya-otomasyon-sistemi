using System.Globalization;
using DevExpress.XtraEditors;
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
        alan.Enter += Alan_Enter;
    }

    /// <summary>Alandaki sayı. Yazarken değer henüz metindir; o da okunur.</summary>
    public static decimal Sayi(TextEdit alan)
    {
        if (alan.EditValue is decimal sayi)
        {
            return sayi;
        }
        decimal.TryParse(alan.EditValue as string, NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out sayi);
        return sayi;
    }

    /// <summary>Alana gelince sayı seçilir; yazılan yenisi eskisinin yerine geçer.</summary>
    private static void Alan_Enter(object? sender, EventArgs e)
    {
        if (sender is TextEdit alan && alan.IsHandleCreated)
        {
            // Fare tıklaması imleci sonradan yerleştirir; seçim ondan sonra yapılmalı.
            alan.BeginInvoke(new MethodInvoker(alan.SelectAll));
        }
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