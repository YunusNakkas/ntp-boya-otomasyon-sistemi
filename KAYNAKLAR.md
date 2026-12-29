# Veri kaynakları

Son kontrol: 2026-12-27

## Model kataloğu (sürüm 4)

32 marka, model bazlı kaydı olan 597 model ve 7.574 farklı kod metni yüklenir. `Katalog.txt` içindeki 29.650 kaydın 1.603'ü yüklenmez: çift renk kombinasyonları ve STARDUST gibi rengi anlaşılmayan adlar için tarif üretilemez. Bir kod birden fazla araçta veya yılda görülebilir. Aynı kod farklı markalarda farklı renkleri gösterebilir.

- [PaintColourChart](https://www.paintcolourchart.com/cars/060/clio.html) ve [NuancierPeinture](https://www.nuancierpeinture.fr/voiture/120/duster.html) model sayfalarındaki renklerin katalog yılları, model için tanımlı yaklaşık yıl aralığıyla kesiştirilmiştir. Bu tarihler o modelin her pazarda o renkle satıldığını kanıtlamaz. Jant ve tampon olarak işaretlenen kayıtlar mümkün olduğunca elenmiştir.
- [AutomotiveTouchup](https://www.automotivetouchup.com/touch-up-paint/fiat/2020/egea/) ve [VerniciSpray](https://carpaintcode.vernicispray.co.uk/2-en-578-2020-skoda-octavia-2020.jsp) yıl sayfaları yalnızca belirtilen yıl için kullanılmıştır. Kataloglar kısmi olup ülkeye ve donanıma göre farklılık gösterebilir. Kod yazarak ararken araç etiketindeki numarayı kullanın.
- [Kaynak adresleri ve kayıtlar](src/BoyaOtomasyon.Core/Veri/Katalog.txt) dosyasında her @ satırı marka, model, öneri aralığının sınırları ve bağlantıyı içerir. Sonraki satırlar kod, renk adı, ilk ve son yıl alanlarını taşır. Aralık uçları dahildir. Tekrarlanan model, yıl ve kodlarda tek satır gösterilir. Bazı alternatif adlar ve kodlar alınmamıştır. Renault kodlarında başlangıç yılını tekrarlayan /YY eki kaldırılmış, Volkswagen'in bazı üç karakterli kodları baştaki L ile eşleştirilmiştir.
- Volkswagen Tungsten Silver için [Sherwin-Williams 2011–12](https://industrial.sherwin-williams.com/content/dam/pcg/sherwin-williams/automotive/na/us/en-us/pdfs/marketing-uploads/swaf-2011-2012_import_colorboo.pdf#page=76) belgesindeki LB7W kullanılmıştır. Toyota 8T7 için [2008 renk tablosu](https://industrial.sherwin-williams.com/content/dam/pcg/sherwin-williams/automotive/na/us/en-us/pdfs/marketing-uploads/swaf-2008_toyota_ccg.pdf#page=2) esas alınarak mavi örneğin eski gümüş kayıtlarıyla karışması önlenmiştir.

## Renk adına göre genel örnek formüller

Katalogdaki renklerin çoğu için kayıtlı formül yoktur. Uygulama bunlarda renk adındaki kelimelere (beyaz, gri, metalik, sedefli, koyu gibi) bakarak genel bir örnek üretir. Renk kelimesi yoksa tek bir rengi anlatan adlar (caviar siyah, espresso kahverengi gibi) kullanılır; bu eşleme bir tahmindir. Bu gramların **kaynağı yoktur**; koda özgü değildir ve gerçek boya karışımında kullanılamaz. Kurallar `AdaGoreFormul.cs` dosyasındadır.

## Eski 63 örnek renk ve formüller

| Veri | Durum |
|---|---|
| Standox ve Duxone ürün numaraları ve adları | Üretici belgesinden alındı |
| Araç renk kodları ve adları | Rötuş boyası katalogları ve forumlardan alındı, resmi liste değildir |
| Renk kodlarının yılları | Çoğunda kaynak yıl vermiyor; bu kodlar 1990-2026 olarak bırakıldı |
| Model yılları | Yaklaşık, resmi kaynaktan doğrulanmadı |
| Ekrandaki renk önizlemesi | Yaklaşık |
| **Formül gramları** | **Örnek.** Üreticilerin formülleri herkese açık değildir. İki boya markasında da aynı örnek oranlar kullanılır |

Gerçek karışım için Standox veya Duxone'un kendi formül yazılımı kullanılmalıdır.

## Boya ürünleri

- Standox Standoblue: [Axalta, Standoblue Movement Chart (5/2025)](https://www.axalta.com/content/dam/NA/HQ/Public/Standox/Documents/product/SX-Standoblue-Toner-Movement-Chart.PDF)
- Duxone Basecoat: [Axalta, National Rule Basecoat Tint Chart (05/2019)](https://www.axalta.com/content/dam/NA/HQ/Public/duxone/documents/E-R6006-Duxone-NR-Basecoat__Color-Movement.pdf). ABD ürün gamıdır; Türkiye'de satılan numaralar farklı olabilir.

## Araç renk kodları

- Fiat: [AutomotiveTouchup, Tipo](https://www.automotivetouchup.com/touch-up-paint/fiat/2017/tipo), [Egea](https://automotivetouchup.com/touch-up-paint/fiat/2023/egea), [Doblo](https://www.automotivetouchup.com/touch-up-paint/fiat/2023/doblo)
- Renault: [Paintnuts](https://www.paintnuts.co.uk/paint-by-type/brands/renault), [Renault kod rehberi](https://cartipsdaily.com/renault-paint-code-location)
- Dacia: [Sandero broşürü](https://cdn.group.renault.com/dac/ie/transversal-assets/brochures/model-brochures/sandero-brochure-oct.pdf), [Carross 369](https://www.carross.eu/en/paint-dacia-arktisweiss-369-9786c)
- Volkswagen: [Paintscratch, Golf Sportswagen](https://www.paintscratch.com/touch_up_paint/Volkswagen/2019-Volkswagen-Golf-Sportswagen.html), [VAG kodları](https://t6forum.com/threads/vag-paint-codes.1322)
- Skoda: [Octavia kılavuzu](https://www.manualslib.com/manual/375258/Skoda-Octavia.html?page=15), [Halfords](https://www.halfords.ie/motoring/paints-body-repair/car-spray-paints/halfords-skoda-brilliant-silver-metallic-car-spray-paint--300ml-341781.html)
- Toyota: [AutomotiveTouchup, Yaris](https://www.automotivetouchup.com/touch-up-paint/toyota/2021/yaris), [Paintscratch, Yaris](https://www.paintscratch.com/touch_up_paint/Toyota/Yaris.html)
- Ford: [Carross Frozen White](https://www.carross.eu/en/paint-ford-frozen-white-7vta-z2-16786c), [Chipex](https://chipex.co.uk/blog/how-to-guides/ford-touch-up-paint/), [Focus](https://touchuppaint.co.uk/pages/ford-focus-coupecabriolet)
- Opel: [Central Paints](https://www.centralpaints.co.uk/collections/vauxhall?page=3), [Drive2](https://www.drive2.ru/l/453085103380236755/)
- Peugeot ve Citroen: [Forum Peugeot, renk kodları](https://www.forum-peugeot.com/modeles/codes-peinture-peugeot-nomenclature/)
- Hyundai: [AutomotiveTouchup, Accent](https://www.automotivetouchup.com/touch-up-paint/hyundai/2024/accent)
- Kia: [AutomotiveTouchup, Ceed](https://automotivetouchup.com/touch-up-paint/kia/2019/ceed), [Chipex, Rio](https://chipex.co.uk/pages/kia-rio)
- Honda: [AutomotiveTouchup, Civic](https://automotivetouchup.com/touch-up-paint/honda/2024/civic), [Autobarn NH578](https://www.autobarn.net/taffeta-white-nh578.html)

Nissan ve Seat kayıtları model kataloğunda yer alır. Bunlara karışım formülü eklenmedi.

## İl ve ilçe listesi

Profil ekranındaki 81 il ve 973 ilçe adı 29 Aralık 2026'da [TurkiyeAPI](https://api.turkiyeapi.dev/v1/provinces) üzerinden alınmıştır.
