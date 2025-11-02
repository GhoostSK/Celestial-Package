# Celestial.Dal.Ef.SqlServer

A unified Entity Framework Core + Dependency Injection infrastructure package  
for the **Celestial** architecture.  
It provides base repository implementations, unit of work support,  
and automatic service registration with Scrutor and MediatR.

---

## 📦 Features

✅ Clean repository abstraction (`IRepositoryEf`)  
✅ Unit of Work pattern (`IUnitOfWorkEf`)  
✅ Base DbContext with transaction management (`AppDbContextBase`)  
✅ Design-time factory for migrations (`DbContextDesignFactoryBase`)  
✅ Built-in dependency injection registration via Scrutor  
✅ Integration with MediatR and FluentValidation  

---

## ⚙️ Usage

```csharp
builder.Services.AddCelestialInfrastructure(builder.Configuration, builder.Environment);