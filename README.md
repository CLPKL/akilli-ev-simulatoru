# Akıllı Ev Simülatörü

Hafta 1'den Hafta 2'ye geçerken üzerine yazamadım hocam, ancak bundan sonra klasörlere bölerek `Main` metotlarını yorum satırına alarak farklı `namespace`lerle ilerleyeceğim ki karışıklık olmasın.

## 3. Hafta – Bildirim Sistemi ve Cihaz Yönetimi

### CihazYoneticisi neden oluşturuldu?
Hafta 2'de cihaz listesini tutma, cihaz arama, ekleme, listeleme, açma, kapatma ve ayarlama işlerinin tamamı `Program` sınıfı içindeydi. Her şey tek yerde toplanmasın ve sorumluluklar ayrılsın diye bu işleri `CihazYoneticisi` sınıfına aldık; böylece `Program` sadece menü ve kullanıcı girdisiyle ilgileniyor, cihaz yönetimi ve bildirim gönderme işleri `CihazYoneticisi` üzerinden yürüyor.

### CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?
Bugün bildirimler konsola yazılıyor ama yarın SMS, e-posta veya başka bir bildirim yöntemi eklemek istersek `CihazYoneticisi` içindeki kodu değiştirmek zorunda kalmayalım diye doğrudan `KonsolBildirimServisi` sınıfına bağlamadık. Onun yerine `IBildirimServisi` arayüzüne bağladık; böylece yeni bir bildirim servisi eklendiğinde `CihazYoneticisi` bozulmadan çalışmaya devam eder.

### Bildirim servisi neden constructor üzerinden verilmektedir?
`CihazYoneticisi` kendi içinde `new KonsolBildirimServisi()` diyerek servisi kendisi oluşturmasın, hangi bildirim servisinin kullanılacağına dışarıdan (`Program` tarafında) karar verilip içeri verilsin diye constructor üzerinden aldık. Bu sayede bağımlılık dışarıdan verilmiş oluyor ve farklı servislere geçiş kolaylaşıyor.

### Kullanılan SOLID prensipleri nelerdir? Kullanım amaçlarını yazınız.
- **Single Responsibility Principle (SRP - Tek Sorumluluk Prensibi):** Her sınıfın tek bir işi olsun diye kullandık. `Cihaz` ve alt sınıfları (`Lamba`, `Klima`, `GuvenlikSistemi`) kendi durumlarını tutuyor, `CihazYoneticisi` cihaz işlemlerini yönetiyor, `KonsolBildirimServisi` bildirim yazdırıyor, `Program` da menüyü yönetiyor.
- **Open/Closed Principle (OCP - Açık/Kapalı Prensibi):** Yeni bir bildirim yöntemi eklendiğinde mevcut `CihazYoneticisi` kodunu değiştirmeden `IBildirimServisi` üzerinden yeni sınıf ekleyerek sistemi genişletebilelim diye kullandık.
- **Dependency Inversion Principle (DIP - Bağımlılığın Tersine Çevrilmesi Prensibi):** Üst seviyedeki `CihazYoneticisi` sınıfının, somut `KonsolBildirimServisi` sınıfına değil `IBildirimServisi` soyutlamasına bağlı olması için kullandık.