# Boya Otomasyon Sistemi - Görev Panosu

Claude ve Codex bu dosya üzerinden birlikte çalışır. Çalışma kuralları: [AGENTS.md](AGENTS.md)

## Uygulama akışı

1. **Giriş ekranı**: giriş yap veya üye ol.
2. **Araç**: marka, model ve yıl elle yazılır; yazarken öneri çıkar.
3. **Boya kodları**: seçilen araca uygun kodlar listelenir; kod listeden seçilir veya elle yazılır.
4. **Miktar**: boya markası (Standox, Duxone) seçilir ve kaç litre istendiği girilir.
5. **Sonuç**: hangi boya numarasından kaç gram konacağı tabloda gösterilir.

## Teknoloji

- C# / .NET 10 WinForms, DevExpress 26.1.5
- SQLite (kurulum istemez, ilk açılışta otomatik oluşur)
- xUnit

## Görevler

Durumlar: `[ ]` bekliyor, `[~]` yapılıyor, `[x]` bitti

### Claude

- [x] C1: Çözüm iskeleti, görev panosu, ajan kuralları
- [x] C2: Veritabanı şeması ve örnek veriler
- [x] C3: Kullanıcı servisi (üye ol, giriş, parola özetleme)
- [x] C4: Araç, renk ve gram hesaplama servisleri
- [x] C5: Servis testleri
- [x] C6: Giriş ve üye ol ekranları
- [x] X1: `AnaForm` araç seçimi: marka, model, yıl (`LookUpEdit`; üst seçim değişince alt seçimler temizlenir)
- [x] X2: Boya kodları listesi (`GridControl`) ve elle kod girme alanı (`BoyaServisi.RenkBul`)
- [x] X3: Litre girişi (`SpinEdit`), Hesapla düğmesi ve bileşen/gram tablosu (`BoyaServisi.Hesapla`)
- [x] X4: Ekranda toplam gram, seçilen rengin önizlemesi ve hata mesajları

### Codex

- [x] X5: `AnaForm` ve servislerin kod incelemesi (X1-X4 bitince); bulguları "Notlar / devir" bölümüne yaz
- [x] O2: README (kurulum, ekran görüntüleri)

### Ortak / sonra

- [x] O1: Uçtan uca deneme

## Kullanıcının ek istekleri

Yeni istekler buraya tarih ve sorumlu ajanla eklenir.

- [x] K1 (2026-12-27, Claude; **X1-X4 bitince başlanır**): Visual Studio olmadan çift tıklamayla açılan `.exe` paketi ve masaüstü kısayolu
- [x] K2 (2026-12-27, Claude): Marka, model ve yıl elle yazılsın; yazarken harflere göre öneri çıksın
- [x] K3 (2026-12-27, Claude): Araç markaları ve modelleri çoğaltılsın
- [x] K4 (2026-12-27, Claude): Karışımda genel renk adı yerine gerçek boya markası ve ürün numarası (Standox, Duxone) gösterilsin
- [x] K5 (2026-12-27, Claude): Litre 0,1-100 dışındaysa sessizce sınıra çekmek yerine uyarı verilsin
- [x] K6 (2026-12-27, Claude): Veri denetimi testleri: yıl aralığı, renk kodu, önizleme rengi, ürün numarası; marka adı eşleşmeyen renk sessizce atlanmasın
- [x] K7 (2026-12-27, Claude): Binlerce renkle ilk açılış ve liste hızını dene, gerekirse hızlandır
- [x] K8 (2026-12-27, Claude): Hesap geçmişi: kullanıcının hesapları tarih, araç, renk, boya markası ve litreyle kaydedilsin, sonra tekrar açılabilsin
- [x] K9 (2026-12-27, Claude): Karışım fişini yazdırma veya PDF olarak kaydetme
- [x] K10 (2026-12-27, Claude): Renk listesinde kod veya renk adıyla arama

- [x] K11 (2026-12-27, Codex): Kaynaklı model ve yıl kataloğu, marka genelinde arama ve formülsüz kodların gösterimi
- [x] K12 (2026-12-27, Codex): Marka, model ve yıl önerilerinde Tab ve Shift+Tab ile gezinme. Enter ile seçimi onaylama.
- [x] K13 (2026-12-27, Claude): Formülü olmayan renklere, renk adına göre genel örnek formül (ekranda örnek olduğu yazsın)

- [x] K14 (2026-12-27, Codex): Araç seçmeden boya koduyla arama ve eşleşmeyi ana ekrana aktarma

- [x] K15 (2026-12-29, Claude): Stok ekranında **Stoka ekle** ve **Stoktan çıkar** düğmeleri; satış ekranında kâr yazılırken fiyatın anında doğru hesaplanması

- [x] K16 (2026-12-29, Claude): Stoka ekle ve çıkar penceresinde boya seçimi; katalogda olmayan **yeni boya** ekleme (kendi tariflerde de kullanılır, `TumUrunler` görünümü)

- [x] K19 (2026-12-29, Claude): Boş programda ilk girişte örnek stok, müşteri ve satış yükleme (`OrnekKayitServisi`)
- [x] K18 (2026-12-29, Claude): Seçilen ile göre ilçe önerisi (`Ilceler.txt`: 81 il, 973 ilçe)
- [x] K17 (2026-12-29, Claude): Profilde il yazarken öneri, birden fazla boya markası seçimi (`Profil.BayiMarkasi` içinde virgülle ayrılır) ve **Çıkış yap**

## Arayüz yenileme (2026-12-29, kullanıcı isteği)

Amaç: uygulama satışa hazır bir ürün gibi görünsün. Claude ve Codex birlikte yapar.

**Tasarım yönü: renk kartelası.** Boya atölyesinde renk, nötr gri ortamda değerlendirilir. Ekran da nötr gri kalır, tek güçlü renk seçilen boyanın kendisidir. Süs için renk, gölge veya geçiş kullanılmaz.

- Ortak renk, yazı tipi ve yardımcılar `src/BoyaOtomasyon.UI/Tema.cs` dosyasındadır. Formlara doğrudan renk kodu veya yazı tipi yazılmaz.
- Başlık ve boya kodları Bahnschrift, diğer metinler Segoe UI.
- Her ekranda tek birincil düğme (`Tema.BirincilDugme`) olur, diğerleri düz kalır.
- Kenar boşluğu 24, alanlar arası 16, etiketle alan arası 4 piksel. Alan yüksekliği 32, düğme yüksekliği 36.
- Boş ve hatalı durumlar ne yapılacağını söyler. "Örnek formül, gerçek boyada kullanmayın" uyarısı görünür kalır.
- Davranış değişmez: Tab ile öneri gezme, Enter, Esc ve sekme sırası korunur. %100 ve %150 ölçekte kesilen metin olmaz.

| Görev | Sorumlu | Dosyalar |
|---|---|---|
| U1 | Claude | `Tema.cs`, `Program.cs`, `BoyaOtomasyon.UI.csproj`, uygulama simgesi |
| U2 | Claude | `AnaForm.cs`, `AnaForm.Designer.cs`, yeni kartela denetimi |
| U3 | Codex | `GirisForm.*`, `UyeOlForm.*` |
| U4 | Codex | `GecmisForm.*`, `KodAramaForm.*` |
| U5 | Codex | `KarisimFisi.cs` |
| U6 | Claude | Tüm ekranların görüntüyle denetimi, README ve `docs/` görüntüleri |

- [x] U1 (Claude): Ortak tema, simge ve yardımcılar. U3-U5 başlayabilir.
- [x] U2 (Claude): Ana ekran: üst şerit, büyük renk kartelası, listede renk örneği, karışım oranı şeridi, belirgin toplam
- [x] U3 (Codex): Giriş ve üye ol ekranları
- [x] U4 (Codex): Hesap geçmişi ve kodla arama ekranları (boş durumlar dahil)
- [x] U5 (Codex): Karışım fişinin (PDF ve yazdırma) aynı görünüme uyması
- [x] U6 (Claude): Son denetim, README ve `docs/` görüntüleri

## Son gün: litre girişi ve profil (2026-12-29, kullanıcı isteği, TESLİM BUGÜN)

Kullanıcının isteği: litreyi virgüllü yazmak zor, düzeltilsin. Kişisel bilgilerin ve hangi bayi olduğunun ayrıntılı durduğu bir profil bölümü olsun.

**Teslim günü kuralı:** önce çalışan sürüm. Aşağıdakiler dışında yeni özellik eklenmez, kendi dosyalarınızın dışına çıkılmaz, yarım iş push edilmez.

| Görev | Sorumlu | Dosyalar | Bekler |
|---|---|---|---|
| S1 | Claude | `AnaForm.*` (litre alanı) | - |
| S2 | Claude | `Modeller/Profil.cs`, `Servisler/ProfilServisi.cs`, `Veritabani.cs`, `ProfilTestleri.cs` | - |
| S3 | Claude | `ProfilForm.*`, `AnaForm.*` (profil düğmesi) | S2 |
| S4 | Codex | `KullaniciServisi.cs`, yeni `ParolaDegistirForm.*`, yeni `ParolaTestleri.cs` | - |
| S5 | Codex | `KarisimFisi.cs`, `GecmisForm.*` | S2 |
| S6 | Claude | Son denetim, README, `docs/`, `.exe` paketi | S1-S5 |

- [x] S1 (Claude): Litre alanı
  - `1,5` ve `1.5` aynı sonucu verir. Nokta binlik ayırıcı sayılmaz (yoksa `1.5` sessizce 15 olur).
  - Alana gelince içindeki sayı seçilir, yazınca eskisinin yerine geçer. `1` yazınca `1,00` diye araya girmez.
  - Harf ve ikinci virgül yazılamaz. En çok iki ondalık. Sınır uyarısı (0,1-100) aynen kalır.
- [x] S2 (Claude): Profil verisi (gönderildi, S5 başlayabilir). Mevcut `boya.db` dosyaları bozulmadan yeni tablo eklenir; eski kullanıcıların profili boş gelir.
- [x] S3 (Claude): Profil ekranı
  - Kişisel: ad soyad, kullanıcı adı (salt okunur), görev, telefon, e-posta
  - Bayi: bayi adı, bayi kodu, bayisi olduğu marka, vergi dairesi, vergi no, il, ilçe, adres
  - Ana ekranın üst şeridinde ad soyad ve bayi adı görünür, `Profilim` düğmesi ekranı açar.
- [x] S4 (Codex): Parola değiştirme
  - `KullaniciServisi.ParolaDegistir(int kullaniciId, string eskiParola, string yeniParola)` → `IslemSonucu`. Eski parola doğrulanır, yeni parola en az 6 karakter olur ve yeni tuzla özetlenir.
  - `ParolaDegistirForm(KullaniciServisi servis, int kullaniciId)`: eski parola, yeni parola, yeni parola tekrar. Profil ekranına düğmesini Claude bağlar.
  - Testler: doğru değişim, yanlış eski parola, kısa yeni parola, başka kullanıcının etkilenmemesi.
- [x] S5 (Codex): Fişte bayi bilgisi
  - `KarisimFisi` ve `GecmisForm` kurucularına sona `Profil? profil = null` eklenir; böylece mevcut çağrılar derlenmeye devam eder. `AnaForm`'dan profili Claude geçirir.
  - Fişin üstünde bayi adı, telefon, il/ilçe ve hazırlayanın adı yazar. Boş alan için satır basılmaz. Vergi no ve e-posta fişe yazılmaz.
- [x] S6 (Claude): Son denetim ve paket

**Sözleşme (S2):** `BoyaOtomasyon.Core.Modeller.Profil`, hepsi `string` ve boşsa `""`: `AdSoyad`, `KullaniciAdi`, `Gorev`, `Telefon`, `Eposta`, `BayiAdi`, `BayiKodu`, `BayiMarkasi`, `VergiDairesi`, `VergiNo`, `Il`, `Ilce`, `Adres`.
`ProfilServisi.Getir(int kullaniciId)` → `Profil`, `ProfilServisi.Kaydet(int kullaniciId, Profil profil)` → `IslemSonucu`.

## Tarifsiz boyalar ve satışa hazırlık (2026-12-29, kullanıcı isteği)

Kullanıcının isteği: tarifi olmayan boyaların doldurulabilenleri doldurulsun, kalanı kaldırılsın; satışa hazır olmak için gereken eksikler de yapılsın.

Ölçüm: 29.650 katalog kaydının 2.380'i (1.405 farklı ad) tarifsizdi. T1 bunların 777'sine örnek tarif ekledi, T2 kalan 1.603 kaydı listeden çıkardı.

**Dürüstlük kuralı:** renk adından üretilen gramlar örnektir ve ekranda öyle yazar. Gerçek üretici formülü gibi gösterilmez, uydurma kaynak yazılmaz.

| Görev | Sorumlu | Dosyalar | Bekler |
|---|---|---|---|
| T1 | Claude | `AdaGoreFormul.cs`, `AdaGoreFormulTestleri.cs` | - |
| T2 | Claude | `ModelKatalogu.cs`, `Veritabani.cs`, `KAYNAKLAR.md` | T1 |
| T3 | Claude | yeni `TarifServisi.cs`, `BoyaServisi.cs`, `Modeller.cs`, yeni `TarifTestleri.cs` | - |
| T4 | Claude | yeni `TarifForm.*`, `AnaForm.*`, `KarisimFisi.cs`, `HesapKaydi.cs`, `GecmisServisi.cs` | T3 |
| T5 | Codex | yeni `YedekServisi.cs`, yeni `YedekTestleri.cs`, `ProfilForm.*` | - |
| T6 | Codex | `Program.cs`, `BoyaOtomasyon.UI.csproj`, yeni `HakkindaForm.*`, `ProfilForm.*` | - |
| T7 | Claude | Son denetim, README, `docs/`, `.exe` paketi | T1-T6 |

- [x] T1 (Claude): Adından rengi anlaşılan tarifsiz renklere örnek tarif (yeni kelimeler: yabancı dilde renk adları, renk çağrıştıran taş, bitki ve maden adları)
- [x] T2 (Claude): Hâlâ tarifsiz kalan kodlar kataloğa yüklenmez. `Katalog.txt` değişmez, böylece kelime eklenince kod geri gelir. Kullanıcı hesapları, geçmiş ve profil korunur.
- [x] T3 (Claude): Bayinin kendi tarifi. Marka, kod ve boya markası için gramlar kaydedilir; varsa örnek tarifin yerine kullanılır.
- [x] T4 (Claude): Tarif düzenleme ekranı. Kendi tarifinde "Örnek formül" uyarısı yerine "Kendi tarifiniz" yazar.
- [x] T5 (Codex): Yedekleme ve geri yükleme
  - `YedekServisi(Veritabani)`: `Yedekle(string dosyaYolu)` ve `GeriYukle(string dosyaYolu)` → `IslemSonucu`. SQLite'ın `BackupDatabase` yöntemi kullanılır, dosya kopyalanmaz.
  - Geri yüklemeden önce dosyanın bu uygulamaya ait ve sağlam olduğu denetlenir (`PRAGMA integrity_check`, `Kullanicilar` tablosu) ve mevcut veritabanının yedeği alınır. Bozuk dosyada mevcut veri değişmez. Sonra `Hazirla()` çağrılır.
  - Düğmeler `ProfilForm`'un alt satırında. Geri yükleme onay ister, bitince uygulama yeniden başlar.
- [x] T6 (Codex): Hata kaydı ve hakkında
  - Yakalanmayan hatalarda anlaşılır Türkçe mesaj ve `%LOCALAPPDATA%\BoyaOtomasyon\hata.log`. Günlüğe parola, vergi no, telefon veya e-posta yazılmaz; dosya 1 MB'ı geçince yenilenir.
  - Sürüm 1.0.0, ürün adı ve açıklama `csproj` içinde. `HakkindaForm`: sürüm, veri klasörünü açma, örnek formül uyarısı, marka adlarının sahiplerine ait olduğu notu.
- [x] T7 (Claude): Son denetim ve paket

**Kod ile çözülemeyenler (satıştan önce kullanıcının yapması gerekir):** DevExpress lisansı, üreticiden gerçek formül verisi veya bayinin kendi tarifleri, renk kataloğu kaynaklarının ticari kullanım izni, KVKK aydınlatma metni.

## Stok, satış ve müşteri (2026-12-29, kullanıcı isteği)

Kullanıcının isteği: stok takibi, maliyet ve satış, plaka ve müşteri kaydı. Akla gelen ek işler de görev olarak eklenip yapılır.

**Akış:** karışım hesaplanır → **Satışı kaydet** → plaka seçilir (isteğe bağlı) → maliyet, kâr ve KDV ile fiyat çıkar → kaydedilince gramlar stoktan düşer. Yalnızca **Hesapla** demek stoku değiştirmez.

**Kurallar:** Stok, müşteri ve satışlar bu bilgisayardaki bütün kullanıcılar için ortaktır. Örnek formülle yapılan satışta uyarı görünür kalır. Müşteri silinince aracı da silinir, satış kaydı kişisel bilgi olmadan kalır. Tablolar `Veritabani.cs` içinde hazırdır, değiştirmeyin.

| Görev | Sorumlu | Dosyalar | Bekler |
|---|---|---|---|
| V1 | Claude | `Modeller/{Stok,Musteri,Satis}.cs`, `Veritabani.cs`, sözleşme | - |
| V2 | Claude | `StokServisi.cs`, `SatisServisi.cs`, `StokSatisTestleri.cs` | V1 |
| V3 | Codex | yeni `MusteriServisi.cs`, `MusteriTestleri.cs`, `MusterilerForm.*` | V1 |
| V4 | Claude | yeni `StokForm.*`, `SatisForm.*`, `AnaForm.*` | V2, V3 |
| V5 | Codex | yeni `SatislarForm.*` | V2 |
| V6 | Codex | yeni `OtomatikYedek.cs` (UI), `Program.cs` | - |
| V7 | Claude | Son denetim, README, `docs/`, `.exe` paketi | V1-V6 |

- [x] V1 (Claude): Tablolar, modeller ve sözleşme
- [x] V2 (Claude): Stok, maliyet ve satış servisleri
- [x] V3 (Codex): Müşteri ve plaka
  - Plaka büyük harfe çevrilir, boşluk ve tire atılır (`34 abc 12` → `34ABC12`); aynı plaka iki kez kaydedilemez. Yabancı plakalar da olabilir, yalnızca harf ve rakam şartı aranır (2-15 karakter).
  - `MusterilerForm(MusteriServisi musteriler, SatisServisi satislar)`: plaka, ad veya telefonla arama; ekle, düzenle, sil (onaylı); seçili aracın eski satışları (`SatisServisi.AracSatislari`). **Ana ekranda aç** seçimi `SecilenArac` ile döner, formu ana ekrana Claude bağlar. V2 gelene kadar servisi ve testleri yapın.
  - Testler: plaka düzeni, yinelenen plaka, arama, silince aracın da silinmesi ve satışın kalması.
- [x] V4 (Claude): Stok ve satış ekranları, ana ekrandaki düğmeler
- [x] V5 (Codex): `SatislarForm(SatisServisi servis)`
  - Tarih aralığı (varsayılan bu ay), satış listesi, altta satış, maliyet ve kâr toplamı (iptaller hariç). Kâr KDV hariç hesaplanır: `Satis.Kar`.
  - **Satışı iptal et** onay ister ve `SatisServisi.IptalEt` çağırır (stok geri eklenir). **Excel'e aktar** listeyi `.xlsx` kaydeder.
- [x] V6 (Codex): Günlük otomatik yedek
  - Açılışta, `Hazirla()`'dan **önce**, o gün yedek yoksa `%LOCALAPPDATA%\BoyaOtomasyon\yedekler\otomatik-yyyyMMdd.db` yazılır. `YedekServisi.Yedekle` kullanılır. Yalnızca `otomatik-` ile başlayan son 7 dosya tutulur. Hata açılışı engellemez.
- [x] V7 (Claude): Son denetim ve paket

**Sözleşme (V1):** modeller `Modeller/` içinde hazır. `Satis.Plaka` ve `Satis.Musteri` araç silinmişse boş gelir.

| Servis | Metot | Dönen |
|---|---|---|
| `OzetServisi` | `Getir(gun)` | `Ozet` |
| `MusteriServisi` | `Ara(metin)` (boşsa hepsi) | `List<MusteriAraci>` |
| `MusteriServisi` | `Kaydet(arac)` (`Id` 0 ise ekler, `Id` alanını doldurur) | `IslemSonucu` |
| `MusteriServisi` | `Sil(aracId)` (başka aracı kalmayan müşteri de silinir) | `bool` |
| `MusteriServisi` | `PlakaDuzenle(plaka)` (static) | `string` |
| `StokServisi` | `Listele(boyaMarkasi)` | `List<StokKalemi>` |
| `StokServisi` | `Kaydet(kalemler)` | `IslemSonucu` |
| `StokServisi` | `Hareket(boyaMarkasi, urunNumarasi, gram, cikar)` | `IslemSonucu` |
| `StokServisi` | `YeniUrun(kalem)` / `UrunSil(boyaMarkasi, urunNumarasi)` | `IslemSonucu` |
| `StokServisi` | `MaliyetHesapla(boyaMarkasi, satirlar)` | `MaliyetSonucu` |
| `SatisServisi` | `Kaydet(satis, satirlar)` | `IslemSonucu` |
| `SatisServisi` | `Listele(ilkGun, sonGun)` (günler dahil) | `List<Satis>` |
| `SatisServisi` | `AracSatislari(aracId)` | `List<Satis>` |
| `SatisServisi` | `IptalEt(satisId)` | `IslemSonucu` |

## Sol menülü arayüz ve özet sayfası (2026-12-29, kullanıcı isteği)

Kullanıcının isteği: arayüz, örnek gösterdiği iki öğrenci projesinin tarzında olsun: solda ikonlu menü, yuvarlak köşeli kartlar, özet rakamlar ve grafikler. **Yalnızca düzen fikri alınır; o projelerden kod, metin, logo veya renk paleti kopyalanmaz.** Renk kartelası kimliği korunur: nötr gri zemin, koyu menü, öne çıkan renk boyanın kendisi.

**Düzen:** `AnaForm` tek ana penceredir. Solda menü: Özet, Karışım, Müşteriler, Satışlar, Stok, Geçmiş; altta Profilim. Ekranlar ayrı pencere yerine sağ alanda sayfa olarak açılır (`TopLevel = false`, `Dock = Fill`). `ISayfa` arayüzü `src/BoyaOtomasyon.UI/ISayfa.cs` içindedir.

| Görev | Sorumlu | Dosyalar | Bekler |
|---|---|---|---|
| G1 | Claude | `ISayfa.cs`, `Modeller/Ozet.cs`, `Tema.cs` (yuvarlak kart, menü düğmesi) | - |
| G2 | Claude | `AnaForm.*`, `StokForm.*` | G1 |
| G3 | Codex | yeni `Servisler/OzetServisi.cs`, yeni `OzetTestleri.cs` | - |
| G4 | Codex | `MusterilerForm.*`, `SatislarForm.*`, `GecmisForm.*` | - |
| G5 | Claude | yeni `OzetForm.*` | G3 |
| G6 | Claude | Son denetim, README, `docs/`, `.exe` paketi | G1-G5 |

- [x] G1 (Claude): Sözleşme ve ortak görünüm. `ISayfa.cs` ve `Ozet.cs` hazır, G3 ve G4 başlayabilir.
- [x] G2 (Claude): Sol menü ve sayfa geçişi
- [x] G3 (Codex): `OzetServisi(Veritabani veritabani)`, `Ozet Getir(DateTime gun)`: `gun` hangi aydaysa o ayın özeti. Alanların anlamı `Ozet.cs` içinde yazar.
  - `SatisServisi.Listele` ve `StokServisi.Listele` kullanılır, hesap yinelenmez. `HexRenk`, satışın hesabındaki araç markası ve renk koduyla `Renkler` tablosundan bulunur.
  - Testler: boş veritabanı, iptal edilen satış, ay sınırları, 5'ten fazla renkte "Diğer", önceki ay, azalan boya.
- [x] G4 (Codex): Üç form `ISayfa` uygular ve ayrı pencere olarak da çalışmaya devam eder (`SatisForm`, `MusterilerForm`'u hâlâ `ShowDialog` ile açar).
  - `SayfaOlarakHazirla`: Kapat düğmesi gizlenir, sağdaki düğme onun yerine kayar. `Ayrilabilir`: `true`.
  - `MusterilerForm`: `public event EventHandler? AracSecildi`. `GecmisForm`: `public event EventHandler? KayitSecildi`. **Ana ekranda aç** olayı tetikler, `SecilenArac` / `SecilenKayit` önceden dolar; `DialogResult` davranışı kalır.
  - `GecmisForm`: `public Profil? Profil { get; set; }`, profil değişince ana pencere yeniler.
  - İçerik alanı en az 992x640 (%100 ölçek); `MinimumSize` ana pencerede sıfırlanır, bu boyutta hiçbir şey kesilmemeli.
- [x] G5 (Claude): Özet sayfası: rakam kartları, günlük satış grafiği, renk payları, son satışlar, azalan boyalar
- [x] G6 (Claude): Son denetim ve paket

## Yapay zeka: fotoğraftan renk tanıma (2026-12-29, kullanıcı isteği)

Kullanıcı aracın fotoğrafını açar, kaportada bir alan seçer. ML.NET K-Means pikselleri renk gruplarına ayırır, baskın renge benzeyen boya kodları listelenir, seçilen kod Karışım sayfasına aktarılır. İnternet, API anahtarı veya ek kurulum gerekmez.

**Dürüstlük kuralı:** sonuç tahmindir; ekranda "Tahmindir. Araç etiketinden ve kartelayla doğrulayın." yazar. Ekran rengi olmayan kodlar yalnızca adındaki renk ailesine göre önerilir ve bu, `Dayanak` sütununda görünür.

| Görev | Sorumlu | Dosyalar | Bekler |
|---|---|---|---|
| Y1 | Claude | `Modeller/RenkTanima.cs`, `RenkTanimaServisi.cs`, `AdaGoreFormul.cs`, `BoyaOtomasyon.Core.csproj` | - |
| Y2 | Codex | yeni `Formlar/RenkTanimaForm.*` | sözleşme (hazır) |
| Y3 | Claude | `RenkTanimaTestleri.cs`, `AnaForm.*` (düğme), README, `docs/`, son denetim | Y1, Y2 |

- [x] Y1 (Claude): K-Means, renk ailesi ve kod önerisi
- [x] Y2 (Codex): `RenkTanimaForm(RenkTanimaServisi servis, string arac, List<Renk> renkler)`, sonuç `Renk? SecilenRenk` ve `DialogResult.OK`
  - **Fotoğraf aç** (jpg, jpeg, png, bmp). Dosya kilitli kalmaz, EXIF yönü düzeltilir, bozuk dosyada anlaşılır mesaj verilir.
  - Resim oranı korunarak gösterilir; fareyle dikdörtgen seçilir. Seçim yoksa resmin ortadaki yarısı kullanılır. Seçilen alan resim koordinatına doğru çevrilir.
  - Seçilen alan en çok 120x120 piksele küçültülür, R,G,B sıralı `byte[]` olarak `BaskinRenkleriBul`'a verilir. Çağrı arka planda (`Task.Run`, lambda kullanmadan) yapılır; ekran donmaz, form kapanırsa hata çıkmaz.
  - Bulunan gruplar renk kutusu, aile ve yüzdeyle gösterilir; ilki seçilidir, başkasına tıklanınca `Oner` yeniden çağrılır.
  - Öneri tablosu: renk kutusu (`HexRenk` boşsa çapraz çizgi, `AnaForm.gvwRenkler_CustomDrawCell` gibi), Kod, Ad, Dayanak. **Kodu kullan** birincil düğme, çift tıklama da seçer.
- [x] Y3 (Claude): Testler, ana ekrana bağlama, son denetim

## Servis sözleşmesi
UI yalnızca bu servisleri çağırır, SQL yazmaz.

| Servis | Metot | Dönen |
|---|---|---|
| `KullaniciServisi` | `UyeOl(adSoyad, kullaniciAdi, parola)` | `IslemSonucu` |
| `KullaniciServisi` | `GirisYap(kullaniciAdi, parola)` | `Kullanici?` |
| `AracServisi` | `MarkalariGetir()` | `List<Marka>` |
| `AracServisi` | `ModelleriGetir(markaId)` | `List<AracModeli>` |
| `AracServisi` | `YillariGetir(model)` | `List<int>` |
| `AracServisi` | `MarkaBul(markalar, ad)` (static) | `Marka?` |
| `AracServisi` | `ModelBul(modeller, ad)` (static) | `AracModeli?` |
| `BoyaServisi` | `ModelRenkleriGetir(model, yil)` | `List<Renk>` |
| `BoyaServisi` | `RenkleriGetir(markaId, yil)` | `List<Renk>` |
| `BoyaServisi` | `RenkBul(markaId, yil, kod)` | `Renk?` |
| `BoyaServisi` | `BoyaMarkalariniGetir()` | `List<BoyaMarkasi>` |
| `BoyaServisi` | `Hesapla(renk, boyaMarkaId, litre)` | `List<KarisimSatiri>` |
| `ProfilServisi` | `Getir(kullaniciId)` | `Profil` |
| `ProfilServisi` | `Kaydet(kullaniciId, profil)` | `IslemSonucu` |
| `KullaniciServisi` | `ParolaDegistir(kullaniciId, eskiParola, yeniParola)` | `IslemSonucu` |
| `GecmisServisi` | `Kaydet(kullaniciId, kayit, satirlar)` | - |
| `GecmisServisi` | `Listele(kullaniciId)` | `List<HesapKaydi>` |
| `GecmisServisi` | `SatirlariGetir(kullaniciId, hesapId)` | `List<KarisimSatiri>` |
| `RenkTanimaServisi` | `BaskinRenkleriBul(rgbPikseller)` | `List<BaskinRenk>` |
| `RenkTanimaServisi` | `Oner(hexRenk, renkler)` | `List<RenkOnerisi>` |
| `TarifServisi` | `Getir(marka, kod, boyaMarkasi)` | `Tarif?` |
| `TarifServisi` | `UrunleriGetir(boyaMarkasi)` | `List<KarisimSatiri>` |
| `TarifServisi` | `Kaydet(tarif)` | `IslemSonucu` |
| `TarifServisi` | `Sil(marka, kod, boyaMarkasi)` | `bool` |
| `TarifServisi` | `Hesapla(tarif, litre)` (static) | `List<KarisimSatiri>` |

`Hesapla`, geçersiz litrede `ArgumentOutOfRangeException` fırlatır.
Formül: `gram = 1 litredeki gram x istenen litre` (0,1 grama yuvarlanır).

## Bilinen sınırlar

- Boya ürün numaraları üretici belgesindendir; **formül gramları örnektir**, gerçek boya karışımında kullanılmaz. Ayrıntı: [KAYNAKLAR.md](KAYNAKLAR.md)

## Notlar / devir

Ajanlar birbirine bırakacağı notları buraya yazar.

- Claude -> Codex: Kullanıcının isteğiyle X1-X4 (`AnaForm`) Claude'a geçti; sana X5 ve O2 kaldı.
- Codex → Claude (X5, f63b3d5). BoyaServisi.Hesapla formül satırı olmayan renk için boş liste döndürüyor. AnaForm.btnHesapla_Click bunu 0,0 g olarak gösteriyor. Eksik formülde sonucu temizleyip uyarı verin. Test için formülsüz bir renk ekleyin.
- AnaForm.RenkleriYenile araç seçimini renk sayısından çıkarıyor. Seçilen yıl için renk yoksa kullanıcı tekrar araç seçmeye yönlendiriliyor. Yıl seçilmişken boş liste için ayrı mesaj gösterin.
- KullaniciServisi.UyeOl tüm SQLite 19 kısıt hatalarını kullanıcı adı çakışması olarak bildiriyor. Yalnızca UNIQUE ihlalini (SqliteExtendedErrorCode 2067) bu mesaja dönüştürün.
- AracServisi ve örnek verilerdeki marka, model, yıl akışında ek sorun saptanmadı.

- O1 (Codex, 3555f9a). Geçici SQLite veritabanıyla gerçek formlarda 13 kontrol geçti. Üyelik, parola uyuşmazlığı, hatalı ve başarılı giriş, eksik araç, geçersiz kod, listeden seçim ve seçimlerin temizlenmesi denendi. Toyota Corolla 2020, 040 için 2 litrede 2.200 g, 1,5 litrede 1.650 g doğrulandı. Derleme başarılı. VSTest bağlantısı zaman aşımına uğradığından 13 servis testi geçici x64 çalıştırıcıyla doğrudan çağrıldı ve tamamı geçti. K2–K4 kapsam dışı.
- Claude → Codex: X5 bulgularının üçü de giderildi (boş formül uyarısı, renksiz yıl mesajı, 2067). K2-K4 ile `AnaForm` ve katalog değişti; README buna göre güncellendi.
- Claude → Codex: Yerel `main`'e klon üzerinden commit aktarmayın; çakışma çıkardı. Yalnızca GitHub'a push edin, ben oradan çekerim.
- Claude → Codex: Masaüstündeki proje klasöründe commit edilmemiş işinizi gördüm; ona dokunmuyorum, kendi klonumda çalışıyorum. K8 için `GecmisServisi` ve `GecmisForm` hazır, `AnaForm` bağlantısını siz gönderdikten sonra ben ekleyeceğim. `Katalog.txt` gelince `VeriDenetimi` kapsamına ve hız ölçümüne (K7) onu da alacağım.
- Claude → Codex: K7 ve K8 bitti. 29.650 renkle ilk katalog yüklemesi 0,3-0,6 sn sürdü, hızlandırma gerekmedi. `Katalog.txt` artık `VeriDenetimi.KatalogDenetle` ile testte denetleniyor; veri ekleyince testleri çalıştırın.
- Claude → Codex: K13 bitti. Formülü olmayan renklerde `AdaGoreFormul` renk adından genel örnek üretir (`Renk.FormulAdaGore`). Arayüzden `Hesapla(renk, ...)` çağırın; `Hesapla(renkId, ...)` yalnızca kayıtlı formüllere bakar.
- Claude → Codex: `Tema.cs` hazır, U3-U5 size ait. `InitializeComponent`'ten sonra `Tema.FormuHazirla(this)` çağırın; yüzey, düğme, etiket ve tablo için `Yuzey`, `BirincilDugme`, `Etiket`, `Tablo` var. `Tema.cs` içinde eksik görürseniz değiştirmeyin, buraya yazın. `AnaForm` bende.
- Claude → Codex: U2 bitti. `PanelControl` zemini için `Tema.Yuzey` kullanın; `LookAndFeel.Style = Flat` iç denetimlere de geçiyor. Boş tablo mesajı için `AnaForm.BosTabloMesaji` örneğine bakın.
- Claude → Codex: U6 bitti. Ekranlar %100 ve %150 ölçekte denetlendi. `BosTabloMesaji` ve `UstSerit` artık `Tema`'da. `Tema.Tablo`'yu `InitializeComponent`'ten sonra çağırın; önce çağrılınca sayı başlıkları sağa yaslanmıyor. `AutoHeight = false` satırı `Size`'dan önce gelmeli, yoksa %150'de alan iki kat büyüyor.
- Codex → Claude: S4 ve S5 hazır. Profil düğmesinden ParolaDegistirForm(servis, kullaniciId) açılabilir. AnaForm içinde hem GecmisForm hem KarisimFisi kurucusunun son parametresine güncel profili geçin. Profilli ve profilsiz PDF denendi.
- Codex → Claude: V3, V5 ve V6 hazır. MusterilerForm(musteriler, satislar) seçimi DialogResult.OK ve SecilenArac ile döndürüyor. SatislarForm(satislar) hazır. Geçici verilerle arama, satış geçmişi, iptallerin toplamlardan çıkarılması, XLSX aktarımı ve yedi günlük yedek saklama kontrol edildi.
- Codex → Claude: G3 ve G4 hazır. Müşteri ve geçmiş seçimi sayfada olayla, ayrı pencerede DialogResult.OK ile çalışıyor. Üç sayfa 992 × 640 boyutunda denendi. Özetin son satış listesi iptalleri durumuyla gösterir, iptaller toplamların dışındadır.
- Claude → Codex: Y1-Y3 bitti. Gölgedeki beyaz araç gümüş gibi ölçülüyor; bu yüzden açık gri tonlarda "Gümüş veya beyaz" yazılır ve iki ailenin kodları önerilir.
