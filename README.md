# Boya Otomasyon Sistemi

Windows için geliştirilen bu uygulama, seçtiğiniz araç ve boya koduna göre karışımın her bileşeninden kaç gram gerektiğini hesaplar.

> Boya ürün numaraları üretici belgelerinden alınmıştır, ancak **formül gramları eğitim amaçlı örnektir**. Bu değerlerle gerçek boya hazırlamayın. Kaynaklar: [KAYNAKLAR.md](KAYNAKLAR.md)

## Kurulum: indirip .exe oluşturma

Windows (x64) ve internet bağlantısı gerekir. Hazır `.exe` depoda yoktur; aşağıdaki komut onu bilgisayarınızda oluşturur.

1. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) kurun.
2. Bu sayfada **Code > Download ZIP** ile projeyi indirin ve ZIP dosyasını bir klasöre çıkarın.
3. `paketle.ps1` dosyasının bulunduğu klasörde PowerShell açıp şunu çalıştırın. İlk seferde paketler indiği için birkaç dakika sürebilir.

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\paketle.ps1
   ```

4. Masaüstüne gelen **Boya Otomasyon** kısayolunu açın. **Üye Ol** ile hesap oluşturup giriş yapın.
5. **Örnek veriler yüklensin mi?** sorusuna **Evet** deyin. Sayfalar uydurma stok, müşteri ve satışlarla dolar.

Visual Studio ile çalıştırmak için .NET 10 destekleyen bir sürümde `BoyaOtomasyon.slnx` dosyasını açın, başlangıç projesi olarak `BoyaOtomasyon.UI` seçin ve **F5** tuşuna basın.

DevExpress paketleri nuget.org üzerinden kendiliğinden iner. Lisans yoksa deneme penceresi veya uyarısı görünebilir.

## Özet sayfası

![Özet sayfası: aylık satış, kâr, günlük grafik ve azalan boyalar](docs/ozet.png)

Girişten sonra **Özet** sayfası açılır: ayın satışı ve kârı, günlük satış grafiği, en çok satılan renkler, son satışlar ve azalan boyalar. Diğer sayfalara soldaki menüden geçilir.

## Boya kodu sorgulama

Araç seçmeden aramak için **Karışım** sayfasında **Boya koduyla ara** düğmesine basın. Kodu baştaki sıfırlarla birlikte tam yazın. Örneğin **356B** için **Fiat Doblo** satırını ve **2020** yılını seçin. **Seçimi aç** ile bilgileri Karışım sayfasına aktarın.

Katalogda 32 marka ve 611 model var. 597 modelde toplam 7.574 farklı kod metni aranabilir. Model ve yıl kapsamı kaynağa göre değişir. İlk açılışta uygulama kataloğu yeniler ve kullanıcı hesaplarını korur.

1. Marka ve modeli girin. Önerilerden kayıt bulunan bir yıl seçin. Liste açıkken **Tab** sonraki öneriye, **Shift+Tab** önceki öneriye gider. **Enter** seçimi onaylar. Liste kapalıyken **Tab** sonraki alana geçer.
2. Kodu yazın veya satıra tıklayın. Örneğin 2020 Fiat Doblo için 356B kaydı vardır. Seçilen kod, büyük renk kartelasında adı ve kaynağıyla görünür. Kartelanın üzerinde bekleyerek kaynağın tam adresini görebilirsiniz.
3. Marka ve yıl genelindeki sonuçlar için **Tüm modellerde ara** kutusunu işaretleyin. Bu liste eski örnek renkleri de içerir. Araç üzerindeki etiketi kontrol edin.
4. **Hesapla** iki tür örnek formül kullanır. Eski 63 rengin kendi örnek formülü vardır. Diğerlerinde yalnızca renk adına bakılarak **genel bir örnek** üretilir ve ekranda "Renk adına göre genel örnek" yazar; aynı ada benzeyen renkler aynı sonucu verir. Adından rengi anlaşılmayan kodlar listeye alınmaz. Ekran rengi tahmin edilmez.

## Yapay zeka: fotoğraftan renk bulma

1. **Karışım** sayfasında aracın marka, model ve yılını girip **Fotoğraftan renk bul** düğmesine basın.
2. **Fotoğraf aç** ile aracın fotoğrafını seçin ve fareyle kaportada düz bir alan işaretleyin. Parlama, gölge, cam ve lastikten kaçının.
3. Bulunan renklerden birini, ardından önerilen kodlardan birini seçin. **Kodu kullan** kodu Karışım sayfasına aktarır.

![Fotoğraftan renk bulma ekranı](docs/renk-tanima.png)

**Nasıl çalışır?** Pikseller, göze göre renk farkını ölçmeye uygun CIE Lab uzayına çevrilir. Microsoft'un **ML.NET** kütüphanesindeki **K-Means** (gözetimsiz makine öğrenmesi) pikselleri en çok 4 renk grubuna ayırır. Model her fotoğrafta bilgisayarınızda eğitilir. Seçilen grubun rengi, o aracın boya kodlarıyla renk farkına (Delta E) göre karşılaştırılır.

**Ek kurulum gerekmez.** ML.NET diğer paketlerle birlikte iner. API anahtarı gerekmez, fotoğraf bilgisayarınızdan çıkmaz ve paketler indikten sonra internet olmadan çalışır.

**Sınırları:** Sonuç tahmindir; ışık ve kamera rengi değiştirir. Gölgedeki beyaz ile gümüş fotoğrafta aynı görünebilir; bu durumda "Gümüş veya beyaz" yazar ve ikisinin kodları birlikte önerilir. Katalogdaki kodların çoğunda ekran rengi yoktur; bunlar yalnızca adlarındaki renk ailesine göre önerilir ve **Dayanak** sütununda "Renk adı" yazar. Kodu araç etiketinden doğrulayın.

## Kaynak koddan çalıştırma

Windows üzerinde .NET 10 SDK ve x64 .NET 10 Desktop Runtime gerekir. Proje win-x64 hedefler. DevExpress.Win.Grid ve DevExpress.Win.Charts 26.1.5 paketleri nuget.org üzerinden iner. DevExpress lisansınız varsa yapılandırın; lisans anahtarlarını depoya eklemeyin.

Depoyu indirip çözümün bulunduğu klasörde PowerShell açın.

```powershell
dotnet restore BoyaOtomasyon.slnx
dotnet build BoyaOtomasyon.slnx --no-restore
dotnet run --project src/BoyaOtomasyon.UI --no-build
```

İlk açılışta uygulama SQLite veritabanını ve boya kataloğunu otomatik oluşturur. İlk girişte **Örnek veriler yüklensin mi?** sorusuna **Evet** derseniz uydurma stok, müşteri ve satışlar eklenir; Özet, Stok, Müşteriler, Satışlar ve Geçmiş sayfaları dolu gelir. Kullanıcı hesapları da aynı bilgisayardaki `%LOCALAPPDATA%\BoyaOtomasyon\boya.db` dosyasında saklanır.

## İlk hesaplama

1. **Üye Ol** ile hesap oluşturun. Kullanıcı adı en az 3, parola en az 6 karakter olmalıdır. Ardından **Giriş Yap** ile oturum açın.

![Giriş ve üyelik seçenekleri](docs/giris.png)

2. Soldaki menüden **Karışım** sayfasını açın. Marka alanına **Toyota**, model alanına **Corolla**, yıl alanına **2020** yazın. Yazdıkça uygun öneriler açılır.
3. Listeden **040 – Super White** seçin veya kod alanına baştaki sıfırı koruyarak **040** yazın.
4. Boya markasını (**Standox Standoblue** veya **Duxone Basecoat**) seçin, miktarı **2 litre** yapıp **Hesapla** düğmesine basın. Ondalık miktarı virgülle veya noktayla yazabilirsiniz: `1,5` ve `1.5` aynıdır.

![İki litre Super White için bileşenler ve toplam gram](docs/karisim.png)

Örnekte 1.670 g MIX 151 White, 524 g MIX 191 Transparent ve 6 g MIX 172 Blue kullanılır. Toplam **2.200 g** olur. Her bileşenin litre başına gram değeri miktarla çarpılır ve 0,1 grama yuvarlanır. Toplam, ekrandaki yuvarlanmış değerlerin toplamıdır.

## .exe paketi ve masaüstü kısayolu

```powershell
powershell -ExecutionPolicy Bypass -File .\paketle.ps1
```

Betik `publish\BoyaOtomasyon.UI.exe` dosyasını üretir ve masaüstüne **Boya Otomasyon** kısayolunu koyar. .NET paketin içindedir; çalıştırmak için Visual Studio veya .NET kurulumu gerekmez. Kod değişince betiği yeniden çalıştırın.

DevExpress deneme lisansıyla üretilen paket bazı açılışlarda deneme penceresi gösterir ve başkalarına dağıtılamaz. Bu yüzden `.exe` depoya eklenmez.

## Kendi tarifiniz

Elinizde gerçek bir tarif varsa **Tarifimi gir** ile boya koduna 1 litrelik gramlarını yazın. O kod ve boya markası için artık örnek formül yerine sizin tarifiniz kullanılır; ekranda "Kendi tarifiniz kullanılıyor" yazar ve fişteki örnek uyarısı kalkar. Listede olmayan bir kodu da ekleyebilirsiniz. Tarifler bu bilgisayardaki bütün kullanıcılar için ortaktır ve katalog yenilenince silinmez. Tarifin doğruluğundan giren kişi sorumludur.

![Kendi tarifini girme ekranı](docs/tarif.png)

## Stok, müşteri ve satış

1. **Stok** ekranında her boyanın elinizdeki gramını, KDV hariç kilo fiyatını ve uyarı sınırını yazın. Yeni aldığınız boya için **Stoka ekle**, dökülen veya satış dışı kullanılan boya için **Stoktan çıkar** düğmesine basıp boyayı listeden seçin. Listede olmayan boyayı **Yeni boya** ile ekleyin; kendi tariflerinizde de kullanabilirsiniz. Azalan boya kırmızı görünür ve menüde sayısı yazar: `Stok (2)`.
2. **Müşteriler** ekranında müşteriyi plakası, telefonu ve araç rengiyle kaydedin. **Karışımda aç** aracı ve boya kodunu Karışım sayfasına taşır.
3. Karışımı hesaplayıp **Satışı kaydet** düğmesine basın. Maliyet stok fiyatlarından gelir; kâr ve KDV oranıyla fiyat önerilir, fiyatı elle de değiştirebilirsiniz. Boyalar yalnızca satış kaydedilince stoktan düşer.
4. **Satışlar** ekranı seçilen tarihler için satış, maliyet ve kârı gösterir. İptal edilen satışın boyaları stoka geri eklenir.

![Satış kaydetme ekranı](docs/satis.png)

Stok, müşteri ve satışlar bu bilgisayardaki bütün kullanıcılar için ortaktır. KDV oranını ve yasal faturayı kendiniz doğrulayın; bu ekran fatura kesmez.

## Hesap geçmişi ve karışım fişi

Her yeni hesap, oturum açan kullanıcının geçmişine kaydedilir. Menüdeki **Geçmiş** ile eski hesapları görebilir, birini **Karışımda aç** ile yeniden açabilir, **PDF kaydet** veya **Yazdır** ile fişini alabilirsiniz.

## Profil

Menünün altındaki **Profilim** ile görev, telefon ve e-posta gibi kişisel bilgilerinizi; bayi adı, bayi kodu, bayisi olduğunuz markalar (birden fazla seçilebilir), vergi ve adres bilgilerinizi kaydedebilirsiniz. İl ve ilçe yazarken öneri çıkar. Bayi adı menüde; bayi adı, telefon, il/ilçe ve hazırlayanın adı karışım fişinde görünür. **Parola değiştir** ve giriş ekranına dönen **Çıkış yap** düğmeleri de bu ekrandadır. Bilgiler yalnızca bu bilgisayardaki veritabanında saklanır.

![Profil ekranı](docs/profil.png)

## Yedekleme ve destek

**Profilim** ekranındaki **Yedekle** bütün kullanıcıları, geçmişi ve tarifleri tek dosyaya yazar. **Geri yükle** seçilen yedeği denetler, mevcut verilerin yedeğini alır ve uygulamayı yeniden başlatır. Uygulama ayrıca her gün ilk açılışta `%LOCALAPPDATA%\BoyaOtomasyon\yedekler` klasörüne otomatik yedek alır ve son 7 yedeği tutar. Yedekler kişisel bilgi içerir; güvenli yerde saklayın. Sildiğiniz bir müşteri eski yedeklerde kalmaya devam eder.

Beklenmeyen hatalar `%LOCALAPPDATA%\BoyaOtomasyon\hata.log` dosyasına kişisel bilgi olmadan yazılır. **Hakkında** ekranında sürüm numarası ve veri klasörünü açan düğme vardır.

## Testler

```powershell
dotnet test tests/BoyaOtomasyon.Tests
```

Servis testleri geçici SQLite dosyalarıyla çalışır. Üyelik, giriş, araç ve renk filtreleme, formüller, kendi tarifleriniz, stok, satış, müşteri, yedekleme ve geçersiz miktarlar sınanır.
