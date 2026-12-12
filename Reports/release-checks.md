# v1.0.0 dağıtım kontrolü

- PASS: GitHub'dan yeni bir klasöre temiz klon alındı; `.NET Framework 4.7.2` Release derlemesi ve kilitli NuGet geri yüklemesi başarılı.
- PASS: Temiz klonda 28 servis/geçmiş davranış kontrolü geçti.
- PASS: Kaynak deposunda `bin`, `obj`, `.vs` veya dağıtım ZIP dosyası izlenmiyor.
- PASS: README'nin yerel bağlantıları, üç PNG ekran görüntüsü ve GIF dosyası mevcut.
- PASS: Windows x64 ZIP arşivi bütünlük kontrolünden geçti; çıkarılan 27 dosyanın içerikleri kaynak paket klasörüyle aynı.
- PASS: Dağıtım ZIP'i ayrı klasöre çıkarılıp `Translator.exe` çalıştırıldı. Gerçek API isteğinde `Good morning!` metni `Günaydın!` olarak çevrildi.
- PASS: Test başlatıcısı, hata simülasyonu ve PDB dosyaları kullanıcı dağıtımına dahil değil. Çalışma zamanı DLL'leri ve üçüncü taraf lisansları pakette bulunuyor.

Paket: `Translator-v1.0.0-Windows-x64.zip` (673668 bayt)

SHA-256: `254aff41a042ce893fd568c707e4ccc0cb365bd7f3c45d150fc6ba093d99c22e`

Bu kontroller aynı fiziksel bilgisayarda temiz kaynak ve farklı klasörlerden yapıldı. Farklı bilgisayarda deneme ve Classroom gönderimi yapılmış sayılmaz.
