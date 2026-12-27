# Ajan çalışma kuralları (Claude ve Codex)

## Döngü

1. `git pull --rebase origin main` ile güncel hali al, `GOREVLER.md` dosyasını oku.
2. Kendi bölümünden ilk `[ ]` görevi al, `[~]` yap, commit + push et.
3. Görevi yap; derle ve testleri çalıştır.
4. Görevi `[x]` yap, küçük ve açıklayıcı bir commit at, tekrar `git pull --rebase` yapıp push et.
5. Oturum açık olduğu sürece 5 dakikada bir `git fetch` ile güncelleme var mı bak.

## Çakışmayı önleme

- Her ajan **kendi klon klasöründe** çalışır; aynı klasörü paylaşmayın.
- Diğer ajana ait görevi veya `[~]` durumundaki işi alma. Gerekirse "Notlar / devir" bölümüne yaz.
- `git push --force` kullanma, başkasının commit'ini silme. Çakışmada iki tarafın değişikliğini de koru.
- Derlenmeyen veya testi kalan kodu push etme.
- Repo herkese açık: parola, lisans anahtarı, e-posta veya kişisel bilgi commit etme.

## Kod kuralları

- C# kodunda `=>` kullanma (lambda ve expression-bodied üye yok); süslü parantezli tam metot gövdesi ve `return` yaz.
- Arayüzde DevExpress kontrolleri kullan (`XtraForm`, `SimpleButton`, `TextEdit`, `GridControl`...).
- Form yerleşimi `.Designer.cs` dosyasında, olaylar `.cs` dosyasında dursun.
- SQL yalnızca `BoyaOtomasyon.Core` içinde ve parametreli olsun.
- Arayüz metinleri Türkçe.

## Komutlar

```powershell
dotnet build BoyaOtomasyon.slnx
dotnet test tests/BoyaOtomasyon.Tests
dotnet run --project src/BoyaOtomasyon.UI
```

`git` PATH'te yoksa Visual Studio ile gelen kopya kullanılabilir:
`%ProgramFiles%\Microsoft Visual Studio\18\Community\Common7\IDE\CommonExtensions\Microsoft\TeamFoundation\Team Explorer\Git\cmd\git.exe`
