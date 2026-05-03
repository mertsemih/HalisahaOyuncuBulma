# MatchUp - Halı Saha Oyuncu ve Takım Bulma Platformu
## Proje Sunum ve Geliştirme Raporu

Bu rapor, MatchUp projesinin teknik altyapısını, kullanılan teknolojileri, mimari kararları ve sistemin nasıl işlediğini hocaya sunmak ve ekip arkadaşlarıyla paylaşmak amacıyla hazırlanmıştır.

---

### 1. Genel Bakış ve Projenin Amacı
MatchUp, halı saha maçları için oyuncu veya takım arayan kişileri bir araya getiren web tabanlı bir platformdur. Kullanıcılar sisteme kayıt olup profil (BLOB resim) oluşturabilir, ilan verebilir, diğer kullanıcıların ilanlarını (şehir, ilçe, mevki vb.) kriterlere göre filtreleyebilirler.

---

### 2. Kullanılan Teknolojiler (Tech Stack)
*   **Back-End:** C# & .NET 8.0, ASP.NET Core MVC
*   **Veritabanı:** MySQL (Pomelo.EntityFrameworkCore.MySql)
*   **ORM (Object-Relational Mapping):** Entity Framework Core 8.0 (Code-First Yaklaşımı)
*   **Front-End:** HTML5, CSS3, Bootstrap 5, FontAwesome, JavaScript
*   **Mimari Yapı:** N-Katmanlı Mimari (N-Tier Architecture), Dependency Injection (Bağımlılık Enjeksiyonu)

---

### 3. Mimari Yapı: N-Katmanlı Mimari (N-Tier Architecture)
Proje, bağımlılıkları azaltmak (Loose Coupling), bakımı ve testi kolaylaştırmak için **4 temel katmana** ayrılmıştır:

1.  **MatchUp.Core (Çekirdek Katmanı):**
    *   *Görev:* Projenin merkezidir. Veritabanında tabloya dönüşecek varlık (Entity) sınıflarını (`Kullanici.cs`, `Ilan.cs`) barındırır.
    *   *Detay:* Hiçbir katmana bağımlı değildir (Referans almaz). `DataAnnotations` ile (Required, StringLength vb.) validasyon (doğrulama) kurallarını içerir.

2.  **MatchUp.DataAccess (Veri Erişim Katmanı):**
    *   *Görev:* Veritabanı ile doğrudan iletişim kuran katmandır (CRUD işlemleri).
    *   *Detay:* `AppDbContext` burada yer alır. Generic Repository Design Pattern (Tasarım Deseni) kullanılmıştır (`IRepository`, `IlanRepository`, `KullaniciRepository`). Bu sayede aynı veritabanı sorguları tekrar tekrar yazılmamıştır. EF Core Migrations bu katmandan yönetilmiştir.

3.  **MatchUp.Business (İş/Servis Katmanı):**
    *   *Görev:* Kullanıcıdan (arayüzden) gelen verilerin veritabanına gitmeden önce işlendiği, mantıksal kontrollerin yapıldığı katmandır.
    *   *Detay:* Controller'lar doğrudan DataAccess ile konuşmaz, Business katmanını arar. Örneğin; profil resmi yüklenirken resmin `IFormFile` (Dosya) formatından `byte[]` (Binary/BLOB) dizisine dönüştürülme işlemi burada `KullaniciService` içerisinde yapılır.

4.  **MatchUp.Web (Sunum Katmanı - MVC):**
    *   *Görev:* Kullanıcının gördüğü arayüz (UI) ve HTTP isteklerinin karşılandığı yerdir (Controllers, Views, wwwroot).
    *   *Detay:* `Program.cs` dosyasında Dependency Injection (Bağımlılık Enjeksiyonu) ve Session (Oturum) ayarları yapılmıştır. View katmanında Razor (cshtml) teknolojisi kullanılmıştır.

---

### 4. Öne Çıkan Gelişmiş Özellikler ve Algoritmalar

#### A. Veritabanı İlişkileri (One-to-Many)
*   `Kullanicilar` tablosu ile `Ilanlar` tablosu arasında **Bire-Çok (One-to-Many)** ilişki vardır.
*   Bir kullanıcının birden fazla ilanı olabilir. Kullanıcı silinirse (veya hesabı kapanırsa), ilanlarının da silinmesi için EF Core üzerinde `Cascade Delete` (Bağlantılı Silme) kullanılmıştır.

#### B. BLOB (Binary Large Object) Formatında Profil Resmi
*   Sunumda Hoca sorabilir: *"Resimleri sunucuda bir klasörde mi tuttunuz?"*
*   **Cevabımız:** *"Hayır hocam, resimleri dosya sistemi yerine doğrudan MySQL veritabanında `LONGBLOB` (byte dizisi) formatında tuttuk. Business katmanında dosyayı `MemoryStream` ile okuyup byte dizisine çevirdik. Web katmanında ise `ImageController` üzerinden bu byte dizisini `FileResult` olarak anlık olarak render ederek (çizdirerek) ekrana yansıttık. Bu sayede sunucu klasörlerinde çöp dosya birikmesinin önüne geçtik."*

#### C. Session (Oturum) Yönetimi ve Güvenlik
*   Kullanıcı giriş yaptığında (Login), kimliği (KullaniciId) ve adı ASP.NET Core `Session` yapısında tutulur.
*   Her ilan silme veya düzenleme işleminde Controller içerisinde *"Bu ilanı silmeye çalışan kişi, ilanın gerçek sahibi mi?"* kontrolü yapılır. (Authorization ve güvenlik mantığı).

#### D. Soft-Delete (Mantıksal Silme) Mekanizması
*   Veritabanındaki verileri tamamen kaybetmemek için ilanlarda doğrudan veritabanı silmesi (`DELETE`) yapılmaz.
*   Bunun yerine `AktifMi` adında bir `bool` (TinyInt) bayrağı (flag) kullanılmıştır. Kullanıcı "Sil" dediğinde veri silinmez, sadece `AktifMi = false` olarak güncellenir. Arama listeleme ekranlarında sadece `AktifMi == true` olanlar getirilir.

#### E. Dinamik Arama (Dynamic Querying)
*   `IlanRepository` içerisinde IQueryable yapısı kullanılmıştır.
*   Kullanıcı Şehir, İlçe, Mevki veya İlan Türü kriterlerinin sadece birini veya hepsini aynı anda seçebilir. Sorgu, if bloklarıyla sadece girilen filtrelere göre zincirleme olarak `Where` sorgusunu birleştirir ve veritabanını gereksiz yormadan (optimizasyonlu) arama yapar.

#### F. Premium UI (Glassmorphism ve CSS)
*   Arayüz, sıradan Bootstrap görünümünden uzaklaştırılarak "Modern Web Tasarımı" standartlarına çekilmiştir.
*   Bunun için `site.css` dosyasında; *Glassmorphism (Buzlu cam)* efektleri, CSS değişkenleri (Variables), modern Google fontları (Inter) ve CSS animasyonları (@keyframes) kullanılmıştır.

---

### 5. Hocanın Sorabileceği Olası Sorular ve Cevapları

**Soru 1: Neden N-Tier (Çok Katmanlı) Mimari kullandınız, hepsini Web projesine yazsaydınız ne olurdu?**
> *Cevap:* Spagetti kod dediğimiz karmaşaya yol açardı hocam. N-Katmanlı mimari, projeyi modüler hale getirir. Yarın öbür gün bu projenin Mobil uygulamasını (API ile) yazmak istersek, Business ve DataAccess katmanlarına hiç dokunmadan, kodları tekrar yazmadan direkt kullanabiliriz. (Buna "Code Reusability" - Kodun Tekrar Kullanılabilirliği denir).

**Soru 2: Dependency Injection (Bağımlılık Enjeksiyonu) nedir, projede nerede kullandınız?**
> *Cevap:* Projede sınıfların birbirine sıkı sıkıya bağlanmasını (`new` anahtar kelimesiyle üretilmesini) engellemek için kullandık. `Program.cs` dosyasında `AddScoped<IKullaniciService, KullaniciService>()` diyerek servisimizi sisteme tanıttık. Controller'ların Constructor (Yapıcı) metotlarında arayüzleri (Interface) parametre olarak istedik. Bu sayede projenin esnekliğini artırdık.

**Soru 3: EF Core Migrations kullanmanın avantajı neydi?**
> *Cevap:* Veritabanı tablolarını SQL sorguları (CREATE TABLE...) yazarak elle oluşturmak yerine, sınıflarımızı C# ile tanımladık. EF Core bunu kendi algılayıp MySQL diline çevirerek tabloları otomatik oluşturdu. Eğer `Kullanici` tablosuna yeni bir kolon (örneğin Yaş) eklersek, sadece C# modelini güncelleyip Migration atarak saniyeler içinde veritabanını bozmadan güncelleyebiliriz.

---
*(Bu rapor ekibinizdeki herkesin projeye tamamen hakim olması ve savunmayı kolayca geçmeniz için tasarlanmıştır. Başarılar dileriz!)*
