# Taşınmaz Yönetim Sistemi - Backend (API)

Kullanıcıların arsa, tarla ve mesken nitelikli taşınmazlarını il, ilçe, mahalle, ada, parsel ve koordinat bilgileriyle kaydedip harita üzerinde yönetebildiği web uygulamasının **ASP.NET Core Web API** projesidir.

Bu repository yalnızca API katmanını içerir. Angular ile geliştirilen ön yüz ayrı bir repository'de bulunur:

**Ön yüz (Frontend):** https://github.com/emreArvas/TasinmazYonetimiFrontEnd

## Proje Tanıtım Videosu

Projenin gereksinimlerini, mimarisini ve çalışan halini anlattığım video:

[![Taşınmaz Yönetim Sistemi proje tanıtımı](https://img.youtube.com/vi/Q6MwrUsY9ME/hqdefault.jpg)](https://youtu.be/Q6MwrUsY9ME)

https://youtu.be/Q6MwrUsY9ME

## Özellikler

- **Kimlik doğrulama:** E-posta ve parola ile giriş, JWT tabanlı oturum, çıkışta token'ın sunucu tarafında iptal edilmesi
- **Rol bazlı yetkilendirme:** Sistem Yöneticisi (Admin) ve Kullanıcı rolleri
- **Taşınmaz yönetimi:** Ekleme, güncelleme (koordinat hariç), tekli ve çoklu silme
- **Sorgulama:** İl, ilçe, mahalle, ada, parsel, nitelik, kayıt tarihi ve koordinat aralığına göre filtreleme ve sayfalama
- **Excel'e aktarma:** Filtreye uyan taşınmaz ve log kayıtlarının `.xlsx` olarak indirilmesi
- **Kullanıcı yönetimi:** Yöneticinin kullanıcı ekleme, güncelleme, rol atama ve silme işlemleri
- **Loglama:** Giriş, çıkış, ekleme, güncelleme, silme ve beklenmeyen hataların başarılı/başarısız olarak kaydedilmesi
- **Merkezi hata yönetimi:** Yakalanmamış hataların loglanması ve kullanıcıya teknik ayrıntı içermeyen mesaj dönülmesi
- **Swagger UI:** Tüm uç noktaların listelenmesi ve JWT ile test edilmesi

## Kullanılan Teknolojiler

| Teknoloji | Sürüm | Kullanım amacı |
|---|---|---|
| ASP.NET Core Web API | .NET 10 | REST servisleri |
| Entity Framework Core + Npgsql | 10.0 | PostgreSQL veritabanı erişimi |
| PostgreSQL | 18 | İlişkisel veritabanı |
| JWT Bearer | 10.0 | Kimlik doğrulama |
| AutoMapper | 16.3 | Entity ve DTO dönüşümleri |
| Swashbuckle (Swagger UI) | 10.3 | API dokümantasyonu ve test |
| ClosedXML | 0.105 | Excel dosyası üretimi |

## Proje Yapısı

Proje, SOLID prensiplerine uygun olarak sorumlulukları ayrılmış katmanlardan oluşur. Controller'lar yalnızca HTTP isteklerini karşılar; iş kuralları servis katmanındadır ve servisler arayüzler üzerinden bağımlılık enjeksiyonu ile kullanılır.

```
TasinmazYonetimi/
├── Controllers/     Auth, Tasinmazlar, Iller, Ilceler, Mahalleler, Kullanicilar, Loglar, Profil
├── Services/        İş kuralları (TasinmazService, KullaniciService, LogService, AuthService, ExcelService ...)
├── Interfaces/      Servis sözleşmeleri
├── DTOs/            İstek, cevap ve filtre modelleri, doğrulama kuralları
├── Models/          Veritabanı tabloları
├── Data/            DbContext
├── Mappings/        AutoMapper profilleri
├── Middlewares/     Merkezi hata yakalama
├── Constants/       İşlem tipi ve durum sabitleri
├── Extensions/      Swagger ve CORS yapılandırması
└── Database/        SQL scriptleri
```

## Veritabanı

| Tablo | Açıklama | İlişkiler |
|---|---|---|
| `Iller` | İl tanımları | |
| `Ilceler` | İlçe tanımları | `IlId` → `Iller` |
| `Mahalleler` | Mahalle tanımları | `IlceId` → `Ilceler` |
| `Tasinmazlar` | Ada, parsel, nitelik, enlem, boylam, kayıt tarihi | `KullaniciId` → `Kullanicilar`, `MahalleId` → `Mahalleler` |
| `Kullanicilar` | Ad, soyad, e-posta, parola hash'i, adres | `RolId` → `Roller` |
| `Roller` | Admin, Kullanici | |
| `Loglar` | Kullanıcı, durum, işlem tipi, açıklama, tarih-saat, IP | `KullaniciId`, `DurumId`, `IslemTipiId` |
| `Durumlar` | Basarili, Basarisiz | |
| `IslemTipleri` | Yeni Kayıt, Güncelleme, Silme, Giriş, Çıkış, Hata | |
| `IptalEdilenTokenlar` | Çıkış yapılan oturumların token kimlikleri | |

## API Uç Noktaları

Tüm uç noktalar uygulama çalışırken `https://localhost:7118/swagger` adresinde listelenir. Swagger'da sağ üstteki **Authorize** butonuna giriş sonrası alınan token yazılarak korumalı uç noktalar test edilebilir.

### Kimlik doğrulama

| Metot | Adres | Yetki | Açıklama |
|---|---|---|---|
| POST | `/api/auth/login` | Herkes | Giriş; JWT token döner |
| POST | `/api/auth/logout` | Giriş yapmış | Token'ı iptal eder |

### Taşınmaz

| Metot | Adres | Yetki | Açıklama |
|---|---|---|---|
| GET | `/api/tasinmazlar/filtrele` | Giriş yapmış | Filtreli ve sayfalı liste |
| GET | `/api/tasinmazlar/{id}` | Giriş yapmış | Tek taşınmaz (yalnızca kendi kaydı) |
| POST | `/api/tasinmazlar` | Giriş yapmış | Yeni taşınmaz |
| PUT | `/api/tasinmazlar/{id}` | Giriş yapmış | Güncelleme (koordinat hariç) |
| DELETE | `/api/tasinmazlar/{id}` | Giriş yapmış | Tekli silme |
| DELETE | `/api/tasinmazlar?ids=1&ids=2` | Giriş yapmış | Çoklu silme |
| GET | `/api/tasinmazlar/excel` | Giriş yapmış | Filtreye uyan kayıtların Excel dosyası |

### İl, ilçe ve mahalle

| Metot | Adres | Yetki | Açıklama |
|---|---|---|---|
| GET | `/api/iller` | Giriş yapmış | İl listesi |
| GET | `/api/ilceler/ile-gore/{ilId}` | Giriş yapmış | Seçilen ile ait ilçeler |
| GET | `/api/mahalleler/ilceye-gore/{ilceId}` | Giriş yapmış | Seçilen ilçeye ait mahalleler |

### Kullanıcı ve profil

| Metot | Adres | Yetki | Açıklama |
|---|---|---|---|
| GET | `/api/kullanicilar/filtrele` | Yönetici | Filtreli ve sayfalı kullanıcı listesi |
| GET | `/api/kullanicilar/{id}` | Yönetici | Tek kullanıcı |
| POST | `/api/kullanicilar` | Yönetici | Yeni kullanıcı (rol seçimli) |
| PUT | `/api/kullanicilar/{id}` | Yönetici | Kullanıcı güncelleme |
| DELETE | `/api/kullanicilar?ids=1&ids=2` | Yönetici | Tekli veya çoklu silme |
| GET | `/api/kullanicilar/roller` | Yönetici | Rol listesi |
| GET, PUT | `/api/profil` | Giriş yapmış | Kendi profil bilgileri |

### Log

| Metot | Adres | Yetki | Açıklama |
|---|---|---|---|
| GET | `/api/loglar/filtrele` | Yönetici | Filtreli ve sayfalı log listesi |
| GET | `/api/loglar/excel` | Yönetici | Filtreye uyan logların Excel dosyası |
| GET | `/api/loglar/durumlar` | Yönetici | Durum listesi |
| GET | `/api/loglar/islem-tipleri` | Yönetici | İşlem tipi listesi |

## Güvenlik

- Başarılı girişte HMAC-SHA256 ile imzalanmış, 60 dakika geçerli bir JWT üretilir.
- Çıkış yapıldığında token'ın kimliği `IptalEdilenTokenlar` tablosuna yazılır; API her istekte bu tabloyu kontrol ettiği için çıkış yapılmış token tekrar kullanılamaz.
- Parolalar düz metin olarak saklanmaz. ASP.NET Core `PasswordHasher`, parolayı rastgele tuz (salt) ile PBKDF2-HMAC-SHA256 algoritmasından geçirerek saklar.
- Parola en az 8 karakterden oluşmalı ve en az 1 harf, 1 rakam ve 1 özel karakter içermelidir.
- Her kullanıcı yalnızca kendi taşınmazlarını görebilir ve değiştirebilir. Kullanıcı ve log işlemleri yalnızca yöneticiye açıktır.
- JWT anahtarı ve veritabanı parolası kaynak kodda değil, .NET User Secrets içinde tutulur.

## Kurulum

### Gereksinimler

- .NET 10 SDK
- PostgreSQL 18 ve pgAdmin 4

### 1. Repository'yi klonlayın

```bash
git clone <bu-repository-adresi>
cd TasinmazYonetimi
```

### 2. Veritabanını hazırlayın

1. PostgreSQL'de `TasinmazYonetimiDB` adında bir veritabanı oluşturun.
2. Tabloları `Database` klasöründeki şema scriptiyle oluşturun.
3. Sabit tablolara başlangıç kayıtlarını ekleyin. Kayıtların bu sırayla eklenmesi önemlidir, çünkü uygulama `Kullanici` rolünün Id'sinin 2 olmasını bekler:

```sql
INSERT INTO "Roller" ("RolAdi") VALUES ('Admin'), ('Kullanici');
INSERT INTO "Durumlar" ("DurumAdi") VALUES ('Basarisiz'), ('Basarili');
INSERT INTO "IslemTipleri" ("IslemTipiAdi")
VALUES ('Silme'), ('Güncelleme'), ('Yeni Kayıt'), ('Giriş'), ('Çıkış'), ('Hata');
```

4. `Database/Adim6.sql` dosyasını çalıştırın (`IptalEdilenTokenlar` tablosu).
5. İl, ilçe ve mahalle verilerini ekleyin.

### 3. Gizli ayarları girin

API proje klasöründe şu komutları çalıştırın:

```bash
dotnet user-secrets set "Jwt:Key" "<en az 32 bayt uzunluğunda rastgele bir anahtar>"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=TasinmazYonetimiDB;Username=postgres;Password=<parolanız>"
```

### 4. Uygulamayı çalıştırın

```bash
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

API `https://localhost:7118` adresinde çalışır. Swagger UI `https://localhost:7118/swagger` adresinden açılır.

### 5. İlk yönetici hesabı

Bir kullanıcı oluşturduktan sonra pgAdmin'de rolünü yönetici yapın:

```sql
UPDATE "Kullanicilar" SET "RolId" = 1 WHERE "Email" = 'admin@ornek.com';
```

Rol bilgisi giriş sırasında token'a yazıldığı için değişiklikten sonra çıkış yapıp tekrar giriş yapın. Sonraki kullanıcılar yönetici hesabıyla `POST /api/kullanicilar` üzerinden, rol seçilerek eklenebilir.

## Ön Yüz ile Birlikte Çalıştırma

API, CORS ayarı gereği yalnızca `http://localhost:4200` adresinden gelen isteklere izin verir. Ön yüzü çalıştırmak için [TasinmazYonetimiFrontEnd](https://github.com/emreArvas/TasinmazYonetimiFrontEnd) repository'sindeki adımları izleyin. Farklı bir adres kullanılacaksa `appsettings.json` dosyasındaki `Cors:AllowedOrigins` listesi güncellenmelidir.

## Geliştirici

Emre Arvas
