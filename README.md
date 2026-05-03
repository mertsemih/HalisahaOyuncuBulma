# MatchUp - Halı Saha Oyuncu ve Takım Bulma Platformu ⚽️

MatchUp, halı saha maçları için oyuncu veya takım arayan kişileri bir araya getiren modern ve dinamik bir web platformudur. Bu proje, kullanıcıların profil oluşturmasına, ilan vermesine ve detaylı filtreleme (şehir, ilçe, mevki vb.) ile aradıkları maçlara/oyunculara kolayca ulaşmalarına olanak tanır.

## 🚀 Proje Özellikleri

- **Kullanıcı Yönetimi:** Güvenli kayıt ve giriş sistemi, profil (BLOB resim) oluşturma ve düzenleme.
- **İlan Yönetimi:** Halı saha maçı veya oyuncu arayışı için ilan oluşturma, güncelleme ve Soft-Delete (mantıksal silme) ile güvenli veri yönetimi.
- **Dinamik Filtreleme:** İlanları şehre, ilçeye, mevkiye veya ilan türüne göre anlık ve performanslı bir şekilde filtreleme.
- **Modern Arayüz:** Kullanıcı dostu, "Glassmorphism" tasarım diliyle hazırlanmış, modern ve duyarlı (responsive) premium bir arayüz (UI).
- **Güvenlik & Yetkilendirme:** ASP.NET Core Session yönetimi ile kullanıcı oturum ve yetki kontrolleri (yalnızca kendi ilanını düzenleyebilme/silebilme).
- **Veritabanı Optimizasyonu:** Profil resimlerinin sunucu klasörlerinde çöp oluşturmasını önlemek amacıyla `LONGBLOB` olarak doğrudan veritabanında saklanması.

## 💻 Kullanılan Teknolojiler (Tech Stack)

- **Back-End:** C# & .NET 8.0, ASP.NET Core MVC
- **Veritabanı:** MySQL
- **ORM:** Entity Framework Core 8.0 (Code-First Yaklaşımı)
- **Front-End:** HTML5, CSS3, Bootstrap 5, FontAwesome, JavaScript
- **Mimari:** N-Katmanlı Mimari (N-Tier Architecture), Dependency Injection, Generic Repository Design Pattern

## 🏗 Mimari Yapı

Proje, sürdürülebilirliği, modülerliği ve test edilebilirliği artırmak amacıyla **4 temel katmana** ayrılmıştır:

1. **MatchUp.Core (Çekirdek Katmanı):** Varlık (Entity) sınıflarını ve veri doğrulama (Validation) kurallarını barındırır.
2. **MatchUp.DataAccess (Veri Erişim Katmanı):** Veritabanı iletişiminden (CRUD işlemleri) sorumludur. Entity Framework ve Generic Repository Pattern bu katmanda yer alır.
3. **MatchUp.Business (İş/Servis Katmanı):** İş mantığının (Business Logic) yürütüldüğü, kullanıcıdan gelen verilerin işlendiği katmandır.
4. **MatchUp.Web (Sunum Katmanı - MVC):** Kullanıcı arayüzünün (UI) bulunduğu ve HTTP isteklerinin karşılandığı ana katmandır.

## 👨‍💻 Geliştirici Ekip

Bu proje aşağıdaki ekip üyeleri tarafından geliştirilmiştir:

- **Mert Semih Sarıyerli**
- **Ramazan Kanat**
- **Ali Akpınar**
- **Enes Furkan Yılmaz**
