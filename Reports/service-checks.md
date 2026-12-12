# Servis davranış kontrolleri

28 kontrol geçti.

- PASS: Boş metin reddediliyor
- PASS: Aynı dil reddediliyor
- PASS: Bilinmeyen dil reddediliyor
- PASS: 500 ASCII bayt kabul ediliyor
- PASS: Çok baytlı UTF-8 sınırı uygulanıyor
- PASS: Geçersiz Unicode reddediliyor
- PASS: Türkçe JSON yanıtı çözümleniyor
- PASS: HTML karakterleri bir kez çözülüyor
- PASS: Unicode, soru işareti ve dil çifti URL kodlanıyor
- PASS: Bozuk JSON
- PASS: Yanlış JSON kökü
- PASS: Eksik durum alanı
- PASS: Eksik çeviri alanı
- PASS: Boş çeviri
- PASS: API kota bayrağı
- PASS: API durum kotası
- PASS: Desteklenmeyen dil çifti yanıtı
- PASS: HTTP 429 kotası
- PASS: HTTP 503 servis hatası
- PASS: Aşırı büyük yanıt reddediliyor
- PASS: Çevrimdışı bağlantı hatası açıklanıyor
- PASS: Zaman aşımı kullanıcıya açıklanıyor
- PASS: Kullanıcı iptali zaman aşımından ayrılıyor
- PASS: Kapatılmış servis çağrısı reddediliyor
- PASS: Geçmiş en son 50 kayıtla sınırlı
- PASS: Geçmiş görüntüsü sonraki eklemelerden bağımsız
- PASS: Boş geçmiş dosyaya yazılmıyor
- PASS: UTF-8 geçmiş kaydı ve mevcut dosyayı yenileme

Hata senaryoları kontrollü HttpMessageHandler ile internetten bağımsız üretilir. Canlı API denemesi `--live` ile ayrıca çalıştırılır. Sistem ağ ayarları değiştirilmez.
