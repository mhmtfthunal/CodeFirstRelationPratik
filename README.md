# CodeFirst Relation Pratik

Kısacık, doğrudan bir **EF Core Code‑First** örneği. Bir **User**’ın birden fazla **Post**’u vardır (1→N). Konsol uygulamasıdır, .NET 8 ile derlenir ve çalışır.

* **Veritabanı:** `PatikaCodeFirstDb2`
* **Context:** `PatikaSecondDbContext`
* **Tablolar:** `Users`, `Posts`
* **İlişki:** `Users (1) → (N) Posts` (`Posts.UserId` dış anahtar)

---

## Hızlı Başlangıç (3 Adım)

**1) Projeyi oluştur**
Visual Studio → *Console App (.NET)* → Proje adı: `CodeFirstRelationPratik` → Framework: **.NET 8.0**

**2) NuGet paketlerini yükle**
`Microsoft.EntityFrameworkCore`
`Microsoft.EntityFrameworkCore.SqlServer`
`Microsoft.EntityFrameworkCore.Design`
`Microsoft.EntityFrameworkCore.Tools`
*(Sürüm olarak 8.x tercih edilir.)*

**3) Dosyaları ekle**

* `Models/User.cs`
* `Models/Post.cs`
* `Data/PatikaSecondDbContext.cs`
* `Program.cs`

> `Program.cs`’te `context.Database.Migrate()` çağrısı bulunur; ilk çalıştırmada veritabanını ve tabloları oluşturur, örnek kayıt ekler.

---

## Bağlantı Dizesi

`PatikaSecondDbContext.OnConfiguring` içinde varsayılan **LocalDB** kullanılır:

```
Server=(localdb)\MSSQLLocalDB;Database=PatikaCodeFirstDb2;Trusted_Connection=True;TrustServerCertificate=True;
```

Alternatif: `Server=.\SQLEXPRESS;Database=PatikaCodeFirstDb2;Trusted_Connection=True;TrustServerCertificate=True;`

---

## Migration & Veritabanı Komutları

**Package Manager Console**:

```powershell
Add-Migration InitialCreate
Update-Database
```

Çalıştır: **Ctrl+F5**
SQL Server Object Explorer’dan `PatikaCodeFirstDb2` içinde `Users` ve `Posts` tablolarını görebilirsiniz.

---

## Model Özeti

**User**
`Id (PK, Identity)`, `Username (Required, MaxLength 50)`, `Email (Required, MaxLength 100)`, `Posts (ICollection<Post>)`

**Post**
`Id (PK, Identity)`, `Title (Required, MaxLength 100)`, `Content (Required)`, `UserId (FK)`, `User (Navigation)`

**İlişki (Fluent API)**
`Post.HasOne(p => p.User).WithMany(u => u.Posts).HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);`

---

## Proje Yapısı

```
CodeFirstRelationPratik/
 ├─ Data/
 │   └─ PatikaSecondDbContext.cs
 ├─ Models/
 │   ├─ Post.cs
 │   └─ User.cs
 ├─ Program.cs
 └─ CodeFirstRelationPratik.csproj
```

