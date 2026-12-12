# MTK Translator

MyMemory API ile kelimeleri ve kısa metinleri farklı dillere çeviren C# Windows Forms uygulaması. `HttpClient`, `async/await` ve `System.Text.Json` kullanır.

**Mehmet Talha Kaya · 250542009**

[GitHub](https://github.com/mehmettalhakaya) · [mtkaya.me](https://mtkaya.me)

![Uygulama kullanımı](docs/images/kullanim.gif)

## İndir ve çalıştır

1. [Windows x64 ZIP paketini indir](https://github.com/mehmettalhakaya/YMH219-Translator/releases/download/v1.0.0/Translator-v1.0.0-Windows-x64.zip).
2. ZIP'in tamamını bir klasöre çıkar.
3. DLL dosyalarıyla aynı klasördeki `Translator.exe` dosyasını çalıştır.

64 bit Windows ve **.NET Framework 4.7.2 veya üstü** gerekir. Kullanmak için Visual Studio kurulması gerekmez. Çeviri için internet bağlantısı gerekir.

## Kullanılan teknolojiler / NuGet paketleri

| Bileşen | Kullanım |
| --- | --- |
| C# 7.3 / .NET Framework 4.7.2, x64 | Uygulama |
| Windows Forms | TextBox, ComboBox, Button, ListView, Timer, ProgressBar |
| System.Net.Http / HttpClient | HTTPS üzerinden asenkron API isteği |
| System.Text.Json **10.0.16** | JSON cevabının alanlarını okuma ve doğrulama |
| MyMemory API | Anahtarsız çeviri servisi |

Doğrudan NuGet bağımlılığı `System.Text.Json` paketidir. Geçişli bağımlılıklar ve kesin sürümleri [packages.lock.json](packages.lock.json), lisans ve bildirimler [ThirdParty](ThirdParty) klasöründedir.

## Kaynak koddan kurulum ve çalıştırma

1. Visual Studio'da **.NET masaüstü geliştirme** iş yükünü ve **.NET Framework 4.7.2 targeting pack** bileşenini kur.
2. `git clone https://github.com/mehmettalhakaya/YMH219-Translator.git` ile depoyu klonla.
3. `Translator.csproj` dosyasını Visual Studio'da aç; NuGet paketlerini geri yükle.
4. Release yapılandırmasıyla derle ve çalıştır. Proje x64 hedefler.

Developer PowerShell for Visual Studio içinde, depo kökünden alternatif çalıştırma:

```powershell
msbuild Translator.csproj /restore /p:Configuration=Release /p:RestoreLockedMode=true
.\bin\Release\Translator.exe
```

## Temel özellikler ve kullanım

- Kaynak ve hedef dili seç, soldaki alana kısa metnini yaz, **Çevir** veya **Ctrl+Enter** kullan. Sonuç sağda görünür.
- Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Portekizce, Hollandaca, Rusça, Arapça, Japonca ve Korece seçilebilir.
- **Değiştir**, dilleri yer değiştirir. Bir çeviri varsa sonucu yeni kaynak metne taşır.
- İstek sırasında pencere donmaz; ilerleme çubuğu ve renkli durum mesajı gösterilir. Çift istek engellenir. **İptal** veya **Esc** isteği iptal eder.
- **Sonucu Kopyala**, son başarılı çeviriyi panoya alır. **Temizle**, metin alanlarını temizler.
- Son **50 başarılı çeviri** oturum belleğinde tutulur. Bir geçmiş kaydını çift tıklamak, yeni API isteği göndermeden yeniden gösterir.
- **Geçmişi Kaydet** / **Alt+G**, geçmişi kullanıcı seçtiği konuma UTF-8 TXT olarak kaydeder.
- Boş metin, aynı kaynak/hedef dil, uzun metin, çevrimdışı bağlantı, zaman aşımı, servis kotası ve geçersiz JSON için anlaşılır mesaj gösterilir.
- Özel çeviri ikonu ile renk değiştiren GitHub ve `mtkaya.me` imzaları bulunur.

## API tercihi, sınırlar ve veri akışı

Ücretsiz ve **anahtarsız MyMemory** tercih edildi. API anahtarı veya e-posta ayarlaman gerekmez; kaynak kodda gizli bilgi yoktur. Uygulama yalnız `GET /get` çeviri uç noktasını kullanır.

```text
https://api.mymemory.translated.net/get?q=<URL-kodlanmış-metin>&langpair=en%7Ctr
```

[Resmî teknik belge](https://mymemory.translated.net/doc/spec.php), tek sorguda en fazla **500 UTF-8 bayt** metin kabul edildiğini belirtir. Uygulama bayt sayısını gösterir ve sınır aşılırsa isteği göndermez. Örneğin `ğ`, UTF-8'de iki bayttır.

[Resmî kullanım sınırına](https://mymemory.translated.net/doc/usagelimits.php) göre anonim kullanım günlük **5000 karakter** ile sınırlıdır. Servis politikası ve kota değişebilir; uygulama kota hatasını gösterir ve otomatik tekrar isteği göndermez. [Servis koşulları](https://mymemory.translated.net/terms-and-conditions) geçerlidir.

Çevir'e basıldığında metin HTTPS üzerinden **üçüncü taraf MyMemory servisine** gönderilir. Geçmiş otomatik olarak diske kaydedilmez; uygulama kapanınca silinir. TXT kaydı yalnız kullanıcı istediğinde yapılır.

## Nesne tabanlı tasarım ve akış

| Sınıf | Sorumluluk |
| --- | --- |
| `Language` | Kod ve görünen adları içeren hazır dil listesi |
| `TranslationRequest` | Metin, dil ve UTF-8 boyutu doğrulaması |
| `ITranslationService` | Formun kullanacağı asenkron servis sözleşmesi |
| `CeviriServisi` | Yeniden kullanılan HttpClient, zaman aşımı/iptal, JSON ve servis hata yönetimi |
| `TranslationResult` | Kaynak istek, çeviri metni ve zaman |
| `TranslationHistory` | Sınırlı oturum geçmişi ve dosyayı atomik yenileyen TXT kaydı |
| `Form1` / `Form1.Designer.cs` | Olaylar, kullanıcı geri bildirimi ve görsel tasarım |

Akış: **girdi → doğrulama → URL kodlama → await HTTP → JSON çözümleme → sonuç ve geçmiş → arayüz**.

Form servis arayüzüne bağımlıdır. Böylece gerçek çeviri kodunu değiştirmeden kontrollü hata denemeleri yapılabilir. Başarısız veya iptal edilmiş istek geçmişe eklenmez. Metin/dil değişince eski sonuç temizlenir.

## Kontroller

```powershell
msbuild Checks\Checks.csproj /restore /p:Configuration=Release /p:RestoreLockedMode=true
.\Checks\bin\Release\Translator.Checks.exe Reports\service-checks.md
```

**28 davranış kontrolü**; girdi sınırlarını, URL kodlamasını, JSON cevabını, HTTP/API kotasını, çevrimdışı hatayı, zaman aşımını, kullanıcı iptalini ve geçmiş kaydını kapsar. İsteğe bağlı `--live`, kısa bir gerçek API çağrısı yapar ve kotadan kullanır.

[Servis kontrol raporu](Reports/service-checks.md) · [Kontrollerin çalıştırılması](Checks/README.md) · [Arayüz denemeleri](Reports/ui-checks.md)

## Ekran görüntüleri

### İngilizceden Türkçeye

![İngilizce Türkçe çeviri](docs/images/ingilizce-turkce.png)

### Türkçeden İngilizceye ve çeviri geçmişi

![Türkçe İngilizce çeviri](docs/images/turkce-ingilizce.png)

### Bağlantı hatası (kontrollü simülasyon)

![Çevrimdışı hata denemesi](docs/images/cevrimdisi-hata.png)

İlk iki görüntü ve GIF, gerçek MyMemory çevirileriyle çalışan formdan alınmıştır. Üçüncü görüntü ayrı deneme başlatıcısının ürettiği bağlantı hatasını gösterir; başlıkta simülasyon olduğu belirtilir. Sistem internet ayarları değiştirilmemiştir. Görsellerde fare imleci bulunmaz.

## Bilinen sınırlamalar / geliştirme notları

- Servis ve internet erişimine bağımlıdır. Çeviri kalitesi, dil çiftine ve servis verisine göre değişir; sözlük anlamları/örnek cümleleri için ayrı bir sözlük API'si bulunmaz.
- Uzun belgeler yerine 500 bayta kadar kısa metinler içindir. Otomatik parçalara bölme ve otomatik dil tespiti yoktur.
- İstek zaman aşımı **25 saniye**; servis cevabı en fazla **128 KiB** ve JSON derinliği 16 olacak şekilde sınırlandırılır.
- Geçmiş oturumluk tutulur; TXT dışa aktarma vardır, geçmişi dosyadan içe aktarma ve sesli okuma yoktur.
- Çevrimdışı hata kontrollü taşıyıcıyla sınanmıştır. Farklı bir fiziksel bilgisayarda çalıştırma ayrıca denenmelidir.

Geliştirme aşamaları [commit geçmişinde](https://github.com/mehmettalhakaya/YMH219-Translator/commits/main/) ayrı ayrı tutulur; her aşama tamamlandığında push edilir. Classroom teslimi için [GitHub profil bağlantısı](https://github.com/mehmettalhakaya) kullanılabilir.
