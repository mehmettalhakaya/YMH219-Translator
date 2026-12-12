# Kontroller

Developer PowerShell for Visual Studio içinde depo kökünden:

```powershell
msbuild Checks\Checks.csproj /restore /p:Configuration=Release /p:RestoreLockedMode=true
.\Checks\bin\Release\Translator.Checks.exe Reports\service-checks.md
```

28 kontrol, sahte HTTP taşıyıcısı kullanarak uygulamanın gerçek servis kodunu çalıştırır. Boş/geçersiz girdi, UTF-8 sınırı, JSON alanları, HTTP ve API hataları, kota, bağlantı kesintisi, zaman aşımı, iptal ve geçmiş dosyası kontrol edilir. Gerçek servise istek göndermek için komuta `--live` eklenir; bu deneme servis kotasından kullanır.

## Çevrimdışı hata ve iptal arayüzü

```powershell
msbuild Checks\UiProbe.csproj /restore /p:Configuration=Release /p:RestoreLockedMode=true
.\Checks\bin\UiProbe\Translator.UiProbe.exe
.\Checks\bin\UiProbe\Translator.UiProbe.exe slow
```

İlk komutun açtığı formda metin girip Çevir'e basıldığında bağlantı yokmuş gibi gerçek `HttpRequestException` hata yolu çalışır. İkinci başlatma (`slow`) iptal ve istek sürerken pencereyi kapatma denemeleri içindir. Form başlığında **simülasyon** yazısı görünür. Ürün arayüzü ve `CeviriServisi` aynıdır; yalnız HTTP taşıyıcısı değiştirilir. Sistem internet/proxy ayarlarına dokunulmaz ve bir API isteği gönderilmez.

Bu başlatıcı normal uygulama veya Release ZIP paketine dahil değildir. Ağ kesintisi kontrollü olarak üretilir; fiziksel ağ bağlantısı kapatılmış gibi sunulmaz.
