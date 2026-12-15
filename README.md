# Akıllı Ev Simülatörü

Bu proje, nesne yönelimli programlama (OOP) mantığı ve SOLID prensiplerini adım adım uygulamak için geliştirdiğim konsol tabanlı bir akıllı ev simülatörüdür. Cihazların açılıp kapanması, parlaklık ve sıcaklık sınırlarının kontrol edilmesi, senaryolarla toplu otomasyon yapılması ve yapılan işlemlerin kalıcı olarak kayıt altına alınması üzerine kurgulandı.

## Projenin Amacı
Amacım tek bir devasa sınıf ya da karmaşık `if/else` yığınları yazmak yerine; cihaz davranışlarını, bildirimleri, senaryoları ve dosya kayıtlarını birbirinden ayrılmış, okunabilir ve genişletilebilir parçalara bölmekti. Her hafta eklenen yeni özelliklerle projenin önceki haftalardaki yapıyı bozmadan büyümesini sağladım.

## Haftalara Göre Yapılanlar ve Yenilikler
- **Cihaz Altyapısı ve Durum Yönetimi:** Temel cihaz yapısı, lamba, klima ve güvenlik sistemi gibi farklı cihaz tipleri ile ayarlanabilir davranışlar ayrıldı. Parlaklık ve sıcaklık değerlerinde geçersiz aralık girildiğinde mevcut değerin korunması sağlandı.
- **Yönetim ve Bildirim Katmanı:** Cihaz ekleme, listeleme, açma/kapatma ve ayarlama işlemleri merkezi bir yönetici üzerinden toplandı; bildirim gönderimi arayüz üzerinden soyutlanarak esnek hale getirildi.
- **Otomasyon Senaryoları (Yeni):** Mevcut senaryoların listelenip seçilebildiği yapı eklendi. Örneğin **Evden Çıkış** senaryosu çalıştırıldığında lambalar ve klimalar kapatılıp güvenlik sistemi devreye alınıyor.
- **Kalıcı İşlem Geçmişi ve Ayırık Kayıt Servisi (Yeni):** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri `islem_gecmisi.txt` dosyasına sonuna eklenerek (`append`) kaydediliyor. Program kapatılıp açıldığında eski kayıtlar silinmiyor ve dosya henüz yoksa uygulama hata verip kapanmadan kullanıcıyı bilgilendiriyor. Dosya okuma/yazma sorumluluğu cihaz sınıflarının dışında tutularak ayrı bir kayıt servisine verildi.
- **Hata Dayanıklılığı ve Final Menüsü (Yeni):** Olmayan veya tekrarlanan cihaz kimliği, geçersiz parlaklık/sıcaklık, kapalı ya da ayarlanamayan cihaz müdahalesi, geçersiz menü/senaryo seçimi ve sayı beklenen yere metin girilmesi gibi durumlarda program çökmeden çalışmaya devam ediyor. Menü de final gereksinimlerine uygun olarak senaryo çalıştırma ve işlem geçmişini görüntüleme seçenekleriyle güncellendi.

## Kullanılan OOP Kavramları
- **Kalıtım ve Soyutlama:** Ortak cihaz özellikleri ve davranışları temel sınıflar ve arayüzler üzerinden tanımlandı.
- **Kapsülleme:** Cihazların açık/kapalı durumları ile parlaklık ve sıcaklık değerleri doğrudan dışarıdan rastgele bozulmayacak şekilde kontrollü metotlarla yönetildi.
- **Çok Biçimlilik:** Farklı cihaz türleri ve otomasyon senaryoları ortak arayüz ve temel tipler üzerinden tek tip şekilde çalıştırıldı.
- **Sorumluluk Ayrımı:** Dosya kayıt ve okuma işlemleri cihaz sınıflarından ayrı bir sınıfa taşınarak tek bir yerde toplandı.

## Kullanılan SOLID Prensipleri
- **Single Responsibility Principle (SRP):** Cihaz yönetimi, bildirim gönderimi, senaryo yürütme ve dosya kayıt işlemleri ayrı sınıflara bölündü.
- **Open/Closed Principle (OCP):** Yeni bir otomasyon senaryosu veya cihaz türü eklendiğinde var olan çekirdek yapıyı baştan yazmak yerine yeni sınıflarla genişletilebilecek şekilde tasarlandı.
- **Liskov Substitution Principle (LSP):** Türetilen cihaz ve senaryo sınıfları beklenen davranışı bozmadan temel tipler veya arayüzler yerine kullanılabilecek biçimde kurgulandı.
- **Interface Segregation Principle (ISP):** Ayarlanabilirlik, bildirim ve senaryo gibi farklı yetenekler ayrı arayüzlerle ayrıştırıldı.
- **Dependency Inversion Principle (DIP):** Üst seviye yönetim ve senaryo akışları somut detaylara sıkı sıkıya bağlanmak yerine soyutlamalar ve servisler üzerinden kurgulandı.

## Nasıl Çalıştırılır?
1. Repoyu bilgisayarına indir veya klonla.
2. Proje klasöründe bir terminal aç.
3. Uygulamayı derleyip başlatmak için şu komutu çalıştır:
   ```bash
   dotnet run