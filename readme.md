CommerceAPI

Türkçe: CommerceAPI, ASP.NET Core Web API kullanılarak geliştirilen bir e-ticaret backend projesidir. Proje kapsamında ürün yönetimi, katmanlı mimari, Dependency Injection, DTO kullanımı, veri doğrulama ve standart API yanıtları gibi temel backend geliştirme konuları uygulanmaktadır.

English: CommerceAPI is an e-commerce backend project developed using ASP.NET Core Web API. The project covers essential backend development concepts such as product management, layered architecture, Dependency Injection, DTOs, data validation, and standardized API responses.

⸻

🚀 Technologies / Teknolojiler

* C#
* .NET 10
* ASP.NET Core Web API
* FluentValidation
* LINQ
* Dependency Injection
* RESTful API

⸻

📁 Project Structure / Proje Yapısı

CommerceAPI.Api/
│
├── Controllers/
│   └── ProductsController.cs
│
├── DTOs/
│   ├── ApiResponse.cs
│   ├── CreateProductDto.cs
│   └── ProductResponseDto.cs
│
├── Interfaces/
│   └── IProductService.cs
│
├── Models/
│   └── Product.cs
│
├── Services/
│   └── ProductService.cs
│
├── Validators/
│   └── CreateProductValidator.cs
│
└── Program.cs

⸻

✨ Features / Özellikler

1. Product Management / Ürün Yönetimi

Türkçe:

* Ürünleri listeleme
* ID üzerinden ürün getirme
* Yeni ürün oluşturma
* Otomatik ürün ID oluşturma

English:

* Listing products
* Retrieving a product by ID
* Creating new products
* Automatic product ID generation

2. Layered Architecture / Katmanlı Mimari

Türkçe: Controller ve Service katmanları birbirinden ayrılmıştır. İş mantığı Service katmanında tutulurken HTTP istekleri Controller üzerinden yönetilmektedir.

English: Controller and Service layers are separated. Business logic is handled in the Service layer, while HTTP requests are managed by Controllers.

3. Dependency Injection

Türkçe: Servis bağımlılıkları Dependency Injection kullanılarak yönetilmektedir. Interface tabanlı bir yapı tercih edilmiştir.

English: Service dependencies are managed through Dependency Injection. An interface-based approach is used.

4. DTO (Data Transfer Object)

Türkçe: API’ye gönderilen ve API’den döndürülen veriler için ayrı DTO sınıfları kullanılmıştır.

English: Separate DTO classes are used for data sent to and returned from the API.

5. Data Validation / Veri Doğrulama

Türkçe: FluentValidation kullanılarak ürün oluşturma işlemlerinde veri doğrulama kuralları uygulanmıştır.

English: FluentValidation is used to enforce data validation rules when creating products.

Validation rules / Doğrulama kuralları:

* Product name cannot be empty. / Ürün adı boş olamaz.
* Product price must be greater than zero. / Ürün fiyatı sıfırdan büyük olmalıdır.
* Stock cannot be negative. / Stok miktarı negatif olamaz.

6. Standardized API Responses / Standart API Yanıtları

Türkçe: API yanıtlarında tutarlı bir yapı sağlamak amacıyla generic ApiResponse<T> sınıfı kullanılmıştır.

English: A generic ApiResponse<T> class is used to provide a consistent structure for API responses.

Response fields / Yanıt alanları:

* Success
* Message
* Data
* Errors

⸻

🔗 API Endpoints / API Uç Noktaları

Method	Endpoint	Description / Açıklama
GET	/api/products	Ürünleri listeler / Lists products
GET	/api/products/{id}	ID ile ürün getirir / Gets a product by ID
POST	/api/products	Yeni ürün oluşturur / Creates a new product

⸻

📦 Example Request / Örnek İstek

POST /api/products

{
"name": "Laptop",
"description": "Gaming Laptop",
"price": 45000,
"stock": 10,
"categoryId": 1
}

📤 Example Response / Örnek Yanıt

{
"success": true,
"message": "Ürün başarıyla oluşturuldu.",
"data": {
"id": 1,
"name": "Laptop",
"description": "Gaming Laptop",
"price": 45000,
"stock": 10,
"categoryId": 1
},
"errors": null
}

⸻

⚙️ Getting Started / Başlangıç

Requirements / Gereksinimler

* .NET 10 SDK

Installation / Kurulum

git clone <repository-url>
cd CommerceAPI.Api
dotnet restore

Run the Project / Projeyi Çalıştırma

dotnet run

For development with automatic reload / Otomatik yenileme ile geliştirme:

dotnet watch run

⸻

🛠️ Development Roadmap / Geliştirme Yol Haritası

The following features are planned for future development.

Aşağıdaki özelliklerin ilerleyen aşamalarda projeye eklenmesi planlanmaktadır.

* Global Exception Handling / Merkezi Hata Yönetimi
* Entity Framework Core
* PostgreSQL Database Integration / PostgreSQL Veritabanı Entegrasyonu
* Repository Pattern
* Clean Architecture
* JWT Authentication & Authorization
* Redis Caching
* RabbitMQ
* Background Services
* Unit & Integration Testing
* Docker
* CI/CD
* Microservices Architecture / Mikroservis Mimarisi

⸻

📌 Project Status / Proje Durumu

Türkçe: Proje aktif olarak geliştirilmektedir. Şu an ürün verileri bellekte (in-memory) tutulmaktadır. Uygulama yeniden başlatıldığında veriler sıfırlanır. İlerleyen aşamalarda kalıcı veritabanı entegrasyonu yapılacaktır.

English: This project is currently under active development. Product data is currently stored in memory (in-memory). Data is reset when the application restarts. Persistent database integration will be implemented in future stages.