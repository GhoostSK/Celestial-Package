# 🏗️ Celestial.Dal.Ef.SqlServer

**Celestial.Dal.Ef.SqlServer** is a modular and extensible **Entity Framework Core (EF Core)** library  
built as part of the **Celestial Framework**.  

It provides a clean and powerful abstraction over EF Core with repository patterns,  
automatic entity registration, transaction management, and DI configuration.

---

## 🚀 Overview

`Celestial.Dal.Ef.SqlServer` streamlines data access in large-scale .NET applications.  
It encapsulates EF Core best practices in a structured and reusable way — so developers can focus on business logic instead of boilerplate code.

---

## 🧩 Features

- ✅ Clean Repository and Unit of Work patterns  
- ✅ Automatic entity registration via `DbBaseEntity<T>`  
- ✅ Full transaction control with rollback and commit support  
- ✅ Built-in dependency injection configuration (`AddDalEf`)  
- ✅ Fluent API registration for configuration classes  

---

## ⚙️ Installation

Install the package from NuGet:

```bash
dotnet add package Celestial.Dal.Ef.SqlServer
