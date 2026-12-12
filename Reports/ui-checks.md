# Arayüz denemeleri

Windows x64 üzerinde Release derlemesiyle kontrol edildi.

- PASS: Kaynak/hedef dil menüleri, metin alanları, özel ikon ve renk değiştiren imzalar görüntülendi.
- PASS: `Hello world! Learning a new language is fun.` metni gerçek MyMemory API isteğiyle `Merhaba dünya! Yeni bir dil öğrenmek eğlencelidir.` olarak çevrildi.
- PASS: İstek sürerken ilerleme/durum metni ve etkin İptal düğmesi gösterildi; form güncellenmeye devam etti.
- PASS: Değiştir düğmesi kaynak/hedef dilleri değiştirdi ve sonucu yeni kaynak alana taşıdı; önceki çıktı temizlendi.
- PASS: Türkçe metin gerçek API isteğiyle İngilizceye çevrildi; geçmişte iki kayıt görüntülendi.
- PASS: Gerçek Kaydet iletişim kutusundan TXT dosyası oluşturuldu; UTF-8 dosyası tekrar okunarak her iki kayıt ve Türkçe karakterler doğrulandı.
- PASS: Ayrı `UiProbe` başlatıcısının ürettiği bağlantı hatasında form kapanmadı; anlaşılır mesaj gösterildi ve kontroller yeniden etkinleşti.

Bağlantı hatası kontrollü bir `HttpMessageHandler` ile simüle edildi; sistemin fiziksel ağ bağlantısı kapatılmadı. Başlıkta simülasyon ibaresi bulunur. Zaman aşımı ve kullanıcı iptali, servis davranış kontrollerinde ayrıca sınandı.

README'deki ilk iki ekran görüntüsü ve 6 kare / 7.6 saniyelik GIF gerçek API çevirilerini gösterir. Üçüncü ekran görüntüsü kontrollü çevrimdışı hata yoludur. Tüm görseller yalnız uygulama formunu içerir; fare imleci bulunmaz.

Farklı bir fiziksel bilgisayarda çalıştırma ve Classroom teslimi bu kayıtlara dahil değildir.
