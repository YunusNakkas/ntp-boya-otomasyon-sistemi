namespace BoyaOtomasyon.UI;

/// <summary>Ana pencerenin içinde, sol menüden açılan ekran. Aynı form ayrı pencere olarak da açılabilir.</summary>
public interface ISayfa
{
    /// <summary>Bir kez çağrılır: Kapat düğmesi gibi yalnızca ayrı pencerede gereken denetimleri gizler.</summary>
    void SayfaOlarakHazirla();

    /// <summary>Sayfa her gösterildiğinde verileri yeniden okur; seçili satırı mümkünse korur.</summary>
    void Yenile();

    /// <summary>Kaydedilmemiş değişiklik varsa sorar; başka sayfaya geçilebilirse true döner.</summary>
    bool Ayrilabilir();
}