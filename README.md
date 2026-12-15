# Akıllı Ev Simülatörü

Bu proje, nesne yönelimli programlama (OOP) mantığı ve SOLID prensiplerini uygulamak için geliştirdiğim konsol tabanlı bir akıllı ev simülatörüdür. Cihazların açılıp kapanması, parlaklık ve sıcaklık sınırlarının kontrol edilmesi, senaryolarla toplu otomasyon yapılması ve yapılan işlemlerin kalıcı olarak kayıt altına alınması üzerine kurgulandı.

## Projenin Amacı
Amacım tüm mantığı tek bir yere yığmak yerine; cihazları, yönetimi, bildirimleri, senaryoları ve dosya kayıt işlemlerini birbirinden ayrılmış sınıflarla düzenli ve sürdürülebilir bir yapıda kurgulamaktı. Çalışmanın final sürümü tüm bileşenleri `FINAL` klasörü ve `FINAL` namespace'i altında bir araya getirir. Repoda ayrı bir `Hafta1` klasörü bulunmamaktadır; önceki `Hafta2` yapısının üzerine güncellenip genişletilerek ilerlenmiştir. Her ödev adımı kendi zamanında yapılmıştır; ancak dosyalar ve klasörler üzerinde yapılan düzenlemeler nedeniyle commit veya dosya tarihlerinde yanlışlık/karışıklık görünmesi gibi durumlar kargaşayı önlemek amacıyla yapılan toparlama ve düzenleme işlemlerinden kaynaklanmaktadır.

## Temel Özellikler ve Yenilikler
- **FINAL Klasörü ve Yapı Düzeni:** Tüm final sınıfları, arayüzler, otomasyon senaryoları, kayıt servisi ve giriş noktası tek bir yerde toplanarak `FINAL` klasörü ve `FINAL` namespace'i altında birleştirildi. Repoda `Hafta1` yer almıyor, `Hafta2` üzerine inşa edilen yapı final sürümde bütünleştirildi.
- **Düzenleme ve Tarih Notu:** Tüm haftalık ödevler zamanında tamamlanmıştır; klasör birleştirme ve dosya düzenlemeleri sırasında tarihlerde görülebilecek yanlışlıklar kargaşayı önlemek için yapılan düzenlemelerin sonucudur.
- **Cihaz Yönetimi:** Cihaz listeleme, yeni cihaz ekleme, açma ve kapatma işlemlerinin merkezi yönetici üzerinden yapılması.
- **Değer Doğrulama:** Lamba parlaklığı ve klima sıcaklığı gibi ayarlanabilir değerlerin geçerli aralıkta kontrol edilmesi ve hatalı değerlerde mevcut değerin korunması.
- **Otomasyon Senaryoları:** Mevcut senaryoların listelenip seçilebildiği yapı ile **Evden Çıkış** ve **Eve Geliş** gibi senaryoların uygulanması.
- **Kalıcı İşlem Geçmişi ve Ayırık Kayıt Servisi:** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemlerinin `islem_gecmisi.txt` dosyasına sonuna eklenerek kaydedilmesi; program kapatılıp açıldığında eski kayıtların silinmemesi ve dosya yokken program kapanmadan kullanıcıya bilgi verilmesi. Dosya işlemleri cihaz sınıflarından ayrı tutularak `DosyaKayitServisi` içinde toplandı.
- **Hata Dayanıklılığı ve Final Menü:** Olmayan veya tekrarlanan cihaz kimliği, geçersiz parlaklık/sıcaklık, kapalı ya da ayarlanamayan cihaz müdahalesi, geçersiz menü/senaryo seçimi ve sayısal olmayan girişlerde programın çalışmaya devam etmesi.

## Kullanılan OOP Kavramları
- **Kalıtım ve Soyutlama:** Ortak cihaz özellikleri ve davranışları temel sınıf ve arayüzlerle tanımlandı.
- **Kapsülleme:** Cihaz durumları, parlaklık/sıcaklık değerleri ve iç listeler kontrollü yapı ve metotlarla korundu.
- **Çok Biçimlilik:** Farklı cihaz türleri ve otomasyon senaryoları ortak arayüz ve temel tipler üzerinden tek biçimde çalıştırıldı.
- **Sorumluluk Ayrımı:** Dosya okuma ve yazma işlemleri cihaz sınıflarından ayrı bir sınıfa verildi.

## Kullanılan SOLID Prensipleri
- **Single Responsibility Principle (SRP):** Cihaz yönetimi, bildirim gönderimi, senaryo yürütme ve dosya kayıt işlemleri ayrı sınıflara bölündü.
- **Open/Closed Principle (OCP):** Yeni cihaz türleri veya otomasyon senaryoları mevcut akışı bozmadan yeni sınıflarla eklenebilecek şekilde yapılandırıldı.
- **Liskov Substitution Principle (LSP):** Türetilen cihaz ve senaryo sınıfları temel tip ve arayüz sözleşmelerini bozmadan kullanılabilir biçimde kurgulandı.
- **Interface Segregation Principle (ISP):** Ayarlanabilirlik, bildirim ve senaryo yetenekleri ayrı arayüzlerle ayrıştırıldı.
- **Dependency Inversion Principle (DIP):** Yönetim ve senaryo sınıfları somut detaylar yerine arayüzler ve servisler üzerinden çalışacak şekilde düzenlendi.

## Nasıl Çalıştırılır?
1. Repoyu bilgisayarına indir veya klonla.
2. Proje klasöründe terminal aç.
3. Uygulamayı derleyip çalıştırmak için şu komutu gir:
   ```bash
   dotnet run
   