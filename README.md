# 🛒 ECommerce Backend API

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" />
  <img src="https://img.shields.io/badge/Entity_Framework_Core-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/JWT-Bearer-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white" />
  <img src="https://img.shields.io/badge/AutoMapper-12.0-EE4C2C?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" />
</p>

---

**.NET 8** ile geliştirilmiş, katmanlı mimari prensiplerine dayanan, JWT kimlik doğrulaması destekli, tam işlevsel bir **E-Ticaret Backend API**'sidir.

---

## 📁 Proje Yapısı

```
ECcommerceBackend/
│
├── ECommerceBackend.API/           # Sunum Katmanı — Controllers, Program.cs, Mapping profilleri
├── ECommerceBackend.Business/      # İş Katmanı — Servis soyutlamaları ve implementasyonları
├── ECcommerceBackend.DataAccess/   # Veri Erişim Katmanı — EF Core Context, Repository Pattern, Migrations
├── ECcommerceBackend.Entites/      # Varlık Katmanı — Domain modelleri (Entity sınıfları)
└── ECommerceBackend.DTO/           # DTO Katmanı — Request/Response transfer nesneleri
```

> Proje; **N-Tier (Çok Katmanlı) Mimari** ve **Generic Repository Pattern** kullanılarak inşa edilmiştir.

---

## 🏗️ Mimari Diyagram

```
Client (Postman / Frontend)
        │
        ▼
┌─────────────────────┐
│    API Katmanı      │  Controllers, JWT Auth, AutoMapper, Swagger
└────────┬────────────┘
         │
         ▼
┌─────────────────────┐
│   Business Katmanı  │  IGenericService<T>, Servis Sınıfları, JwtService
└────────┬────────────┘
         │
         ▼
┌─────────────────────┐
│  DataAccess Katmanı │  IGenericRepository<T>, EF Core DbContext, Migrations
└────────┬────────────┘
         │
         ▼
┌─────────────────────┐
│     SQL Server      │  ECommerceDb
└─────────────────────┘
```

---

## ⚙️ Kullanılan Teknolojiler

| Teknoloji | Versiyon | Açıklama |
|---|---|---|
| .NET | 8.0 | Platform |
| ASP.NET Core Web API | 8.0 | REST API çerçevesi |
| Entity Framework Core | 8.0.22 | ORM ve Code-First Migrations |
| SQL Server | — | İlişkisel veritabanı |
| JWT Bearer | 8.0.22 | Kimlik doğrulama ve yetkilendirme |
| AutoMapper | 12.0.0 | Entity ↔ DTO dönüşümleri |
| Swagger / OpenAPI | 6.6.2 | API dokümantasyonu |

---

## 🗃️ Veri Modeli

```
User ────────────> (Alışveriş yapan kullanıcılar)
Seller ──────────> (Ürün satan satıcılar)
Product ─────────> (Seller & Category ile ilişkili ürünler)
Category ────────> (Ürün kategorileri)
Cart ────────────> (Kullanıcı sepeti)
CartItem ────────> (Sepet öğeleri)
Order ───────────> (Siparişler)
OrderItem ───────> (Sipariş kalemleri)
```

### Temel Entity'ler

<details>
<summary><b>User</b></summary>

| Alan | Tür |
|---|---|
| ID | int |
| Name | string |
| Surname | string |
| UserName | string? |
| Email | string |
| PasswordHash | string |
| Age | int? |
| BirthDate | DateTime? |
| Phone | string |
| RefreshToken | string? |
| RefreshTokenExpire | DateTime? |

</details>

<details>
<summary><b>Product</b></summary>

| Alan | Tür |
|---|---|
| ID | int |
| Name | string |
| Description | string |
| Stock | int |
| Price | decimal |
| CategoryId | int |
| SellerId | int |

</details>

<details>
<summary><b>Seller</b></summary>

| Alan | Tür |
|---|---|
| ID | int |
| Name | string |
| Surname | string |
| Email | string |
| PasswordHash | string |
| Phone | string |
| Products | List\<Product\> |

</details>

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/tr-tr/sql-server/sql-server-downloads) (LocalDB veya Express yeterlidir)
- [Visual Studio 2022](https://visualstudio.microsoft.com/tr/) veya [VS Code](https://code.visualstudio.com/)

### 1. Projeyi Klonla

```bash
git clone https://github.com/mertdns/ECcommerceBackend.git
cd ECcommerceBackend
```

### 2. Veritabanı Bağlantısını Yapılandır

`ECommerceBackend.API/appsettings.json` dosyasındaki connection string'i kendi SQL Server örneğinize göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "ConnectionString": "Server=localhost; Database=ECommerceDb; Trusted_Connection=true; TrustServerCertificate=true;"
  },
  "Jwt": {
    "Key": "YOUR_SECRET_KEY_MIN_32_CHARS",
    "Issuer": "ECommerce_api",
    "Audience": "ECommerce_ui",
    "Expire": 60
  }
}
```

### 3. Migration'ları Uygula

```bash
cd ECommerceBackend.API
dotnet ef database update
```

### 4. Uygulamayı Başlat

```bash
dotnet run
```

Uygulama başladıktan sonra Swagger UI'a erişebilirsiniz:

```
https://localhost:{PORT}/swagger
```

---

## 📡 API Endpoint'leri

> Tüm endpoint'ler `https://localhost:{PORT}/api/` prefix'i ile başlar.

### 🔐 Auth

| Method | Endpoint | Açıklama | Auth |
|---|---|---|---|
| `POST` | `/api/Auth` | Kullanıcı girişi, JWT token döner | ❌ |

**İstek Gövdesi:**
```json
{
  "email": "kullanici@email.com",
  "password": "sifreniz"
}
```

**Başarılı Yanıt:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

### 👤 Users

| Method | Endpoint | Açıklama | Auth |
|---|---|---|---|
| `GET` | `/api/Users` | Tüm kullanıcıları listele | ✅ |
| `GET` | `/api/Users/{id}` | ID'ye göre kullanıcı getir | ✅ |
| `POST` | `/api/Users` | Yeni kullanıcı oluştur | ❌ |
| `PUT` | `/api/Users/{id}` | Kullanıcı güncelle | ✅ |
| `DELETE` | `/api/Users/{id}` | Kullanıcı sil | ✅ |

---

### 🏪 Sellers

| Method | Endpoint | Açıklama | Auth |
|---|---|---|---|
| `GET` | `/api/Sellers` | Tüm satıcıları listele | ✅ |
| `GET` | `/api/Sellers/{id}` | ID'ye göre satıcı getir | ✅ |
| `POST` | `/api/Sellers` | Yeni satıcı oluştur | ❌ |
| `PUT` | `/api/Sellers/{id}` | Satıcı güncelle | ✅ |
| `DELETE` | `/api/Sellers/{id}` | Satıcı sil | ✅ |

---

### 📦 Products

| Method | Endpoint | Açıklama | Auth |
|---|---|---|---|
| `GET` | `/api/Products` | Tüm ürünleri (kategoriyle) listele | ✅ |
| `GET` | `/api/Products/{id}` | ID'ye göre ürün getir | ✅ |
| `POST` | `/api/Products` | Yeni ürün oluştur | ✅ |
| `PUT` | `/api/Products/{id}` | Ürün güncelle | ✅ |
| `DELETE` | `/api/Products/{id}` | Ürün sil | ✅ |

---

### 🗂️ Categories

| Method | Endpoint | Açıklama | Auth |
|---|---|---|---|
| `GET` | `/api/Categories` | Tüm kategorileri listele | ✅ |
| `GET` | `/api/Categories/{id}` | ID'ye göre kategori getir | ✅ |
| `POST` | `/api/Categories` | Yeni kategori oluştur | ✅ |
| `PUT` | `/api/Categories/{id}` | Kategori güncelle | ✅ |
| `DELETE` | `/api/Categories/{id}` | Kategori sil | ✅ |

> ✅ **Auth** sütununda `✅` olan endpoint'ler için `Authorization: Bearer {token}` başlığı gereklidir.

---

## 🔑 JWT Kimlik Doğrulama

Kimlik doğrulama gerektiren endpoint'lere istek gönderirken HTTP header'ına aşağıdaki şekilde token ekleyin:

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

Token ömrü: **60 dakika** (appsettings.json üzerinden yapılandırılabilir)

---

## 🗂️ Proje Katmanları Detayı

### API Katmanı (`ECommerceBackend.API`)
- **Controllers**: HTTP endpoint tanımları, request/response yönetimi
- **Mapping**: AutoMapper profilleri (Entity ↔ DTO eşlemeleri)
- **Program.cs**: Uygulama servisleri, middleware pipeline, DI kayıtları

### Business Katmanı (`ECommerceBackend.Business`)
- **Abstract**: `IGenericService<T>` arayüzü
- **Concrete**: `GenericService<T>`, `ProductService`, `UserService`, `JwtService` implementasyonları

### DataAccess Katmanı (`ECcommerceBackend.DataAccess`)
- **Context**: `ECommerceContext` (EF Core DbContext)
- **Repositories**: `IGenericRepository<T>`, `GenericRepository<T>`, özelleştirilmiş repository'ler
- **Concrete**: `ProductRepository`, `UserRepository`
- **Migrations**: Code-First veritabanı migration'ları

### Entity Katmanı (`ECcommerceBackend.Entites`)
- `BaseEntity`: Ortak alanlar (ID, CreatedAt, UpdatedAt)
- `User`, `Seller`, `Product`, `Category`, `Cart`, `CartItem`, `Order`, `OrderItem`

### DTO Katmanı (`ECommerceBackend.DTO`)
- **User**: `AddUser`, `UpdateUser`, `SelectUser`
- **Seller**: `AddSeller`, `UpdateSeller`, `SelectSeller`
- **Product**: `AddProduct`, `UpdateProduct`, `SelectProduct`
- **Category**: `AddCategory`, `UpdateCategory`, `SelectCategory`

---

## 🌐 CORS

Geliştirme ortamında tüm kaynaklara izin verilmektedir:

```csharp
// Program.cs
builder.Services.AddCors(cor =>
    cor.AddPolicy("_MyPolicy", plc =>
        plc.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));
```

> ⚠️ Production ortamına geçmeden önce CORS politikasını yalnızca güvenilir origin'lere kısıtlayın.

---

## 🤝 Katkıda Bulunma

1. Bu repoyu fork'layın
2. Yeni bir branch oluşturun: `git checkout -b feature/yeni-ozellik`
3. Değişikliklerinizi commit edin: `git commit -m 'feat: yeni özellik eklendi'`
4. Branch'inizi push edin: `git push origin feature/yeni-ozellik`
5. Pull Request oluşturun

---

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.

---

<p align="center">
  <b>ECommerce Backend API</b> — .NET 8 ile geliştirilmiştir ❤️
</p>
