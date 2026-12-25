# Köstebek Vurmaca (Refleks Testi)

C# Windows Forms (.NET 8) ile yazılmış, SQLite veritabanı kullanan refleks oyunu.

## Nasıl Çalıştırılır?

**Visual Studio ile:** `KostebekVurmaca.sln` dosyasını açın ve **F5** tuşuna basın.
(.NET 8 destekli Visual Studio 2022 ve ".NET masaüstü geliştirme" iş yükü gerekir.)

**Komut satırı ile:** Proje klasöründe `dotnet run --project KostebekVurmaca.csproj` yazın.

İlk derlemede NuGet paketleri indirileceği için internet bağlantısı gerekir.

**İlk kullanım:** Kullanıcı adı ve şifre yazın, **Kayıt Ol**'a, ardından **Giriş**'e basın.

## Puanlama

| Olay | Sonuç |
|---|---|
| Köstebeğe tıklamak | +10 puan |
| Köstebeği kaçırmak | -5 puan |
| Bombaya tıklamak | -10 puan ve -1 can |

Puan 0'ın altına düşmez. Bombaya tıklamamanın cezası yoktur.

## Klasör Düzeni

| Klasör / Dosya | İçerik |
|---|---|
| `Formlar` | 4 form ve tasarım (`Designer.cs`) dosyaları |
| `Veritabani` | `VeritabaniYardimcisi.cs` |
| `Dosyalar` | `kurallar.txt` |
| `Program.cs` | Programın başlangıç noktası |

## Oluşan Dosyalar

| Dosya | Yeri |
|---|---|
| `oyun_veritabani.db` | `bin\Debug\net8.0-windows` |
| `kurallar.txt` | `bin\Debug\net8.0-windows` |
| `skor_raporu.txt` | Proje klasörü |

## Teknik Özet

1. **SQLite:** `VeritabaniYardimcisi` sınıfında `Kullanicilar` ve `Skorlar` tabloları `CREATE TABLE IF NOT EXISTS` ile oluşturulur. SQL Injection'a karşı parametreli sorgu, bağlantının otomatik kapanması için `using` kullanılır.
2. **Timer:** `OyunFormu` içinde iki zamanlayıcı vardır. `oyunSuresiTimer` her saniye süreyi azaltır, `hedefTimer` Seviye 1'de 1000 ms, Seviye 2'de 600 ms aralıkla yeni hedef çıkarır.
3. **Random:** `rastgele.Next(0, 9)` ile 9 butondan biri seçilir. Seviye 2'de `rastgele.Next(0, 100) < 25` koşuluyla %25 ihtimalle bomba çıkar.
4. **Constructor ile veri aktarımı:** Kullanıcı adı `GirisFormu` → `AnaMenuFormu` → `OyunFormu` / `IstatistikFormu` yönünde constructor parametresiyle taşınır. Oyun formuna seviye bilgisi de gönderilir.
5. **StreamWriter ve Chart:** `IstatistikFormu` skorları `DataGridView` ve sütun grafiğinde gösterir, `StreamWriter` ile `skor_raporu.txt` dosyasına yazar. `kurallar.txt` ise `StreamReader` ile okunur.
