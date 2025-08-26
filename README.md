# UserManagement

Case çalışması için geliştirdiğim RESTful bir Web API.

## 📌 Özellikler

- **CRUD İşlemleri**: Kullanıcı oluşturma, okuma, güncelleme ve silme işlemleri.
- **Global Hata Yönetimi**: Merkezi hata yönetimi için özel middleware kullanımı.
- **MediatR**: CQRS desenine uygun olarak komut ve sorgu işleme.
- **Entity Framework Core**: Veritabanı işlemleri için EF Core kullanımı.

!! appsettings.json dosyasındaki connection string'i kendi ortamınıza göre düzenleyin.

## CRUD İşlemleri ve API Endpointleri

### Kullanıcı Oluşturma
**POST** `/api/users`  

**Gövde (Body) Örneği:**  
```json
{
  "firstName": "Semih",
  "lastName": "Güllboy",
  "email": "semih@example.com",
  "address": "İstanbul"
}
 ```

### Tüm Kullanıcıları Listeleme

**GET** /api/users

### ID ile Kullanıcı Getirme

**GET** /api/users/{id}

### Kullanıcı Güncelleme
**PUT** `/api/users`  

**Gövde (Body) Örneği:**  
```json
{
  "id": 1,
  "firstName": "Semih",
  "lastName": "Gülboy",
  "email": "semih@example.com",
  "address": "Ankara"
}
 ```

### Kullanıcı Silme

**Delete** `/api/users/{id}`  
