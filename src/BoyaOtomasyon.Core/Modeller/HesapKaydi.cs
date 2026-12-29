namespace BoyaOtomasyon.Core.Modeller;

/// <summary>
/// Yapılmış bir hesabın o anki hali. Katalog sonradan değişse de aynı kalması için
/// kimlik yerine adları ve gramları saklar.
/// </summary>
public class HesapKaydi
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public string Marka { get; set; } = "";
    /// <summary>Tüm modellerde arama yapıldıysa boştur.</summary>
    public string Model { get; set; } = "";
    public int Yil { get; set; }
    public string RenkKodu { get; set; } = "";
    public string RenkAdi { get; set; } = "";
    public string BoyaMarkasi { get; set; } = "";
    public decimal Litre { get; set; }
    public decimal ToplamGram { get; set; }
    /// <summary>Örnek formülle değil, bayinin kendi tarifiyle hesaplandı.</summary>
    public bool KendiTarifi { get; set; }

    public string Arac
    {
        get
        {
            if (Model.Length == 0)
            {
                return Marka + " (tüm modeller) " + Yil;
            }
            return Marka + " " + Model + " " + Yil;
        }
    }

    public string Renk
    {
        get { return RenkKodu + " - " + RenkAdi; }
    }
}