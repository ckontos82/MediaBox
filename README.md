# 🎬 MediaBox API

A demo **.NET 9 Web API** for saving and organizing media bookmarks (YouTube, Spotify, articles, etc.) with full **JWT authentication** and **refresh tokens**.  
Built with **ASP.NET Core Identity**, **Entity Framework Core**, and documented with **Scalar UI**.

---

## 🚀 Features

- User registration & login
- JWT **access tokens** + **refresh tokens** with rotation
- Secure logout & token revocation
- Protected endpoints (`[Authorize]`)
- Bookmarks CRUD tied to authenticated users
- OpenAPI documentation served via [Scalar](https://scalar.com)

---

## 🛠️ Tech Stack

- **.NET 9** (ASP.NET Core Web API)
- **EF Core 9** + SQL Server (LocalDB by default)
- **ASP.NET Core Identity** with `AppUser` entity
- **JWT Bearer Authentication**
- **Scalar.AspNetCore** for interactive API docs

---

## ⚙️ Getting Started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB works fine for dev)
- (Optional) Postman / curl for testing

### Setup

1. Clone the repo:
   ```
   git clone https://github.com/ckontos82/MediaBox.git
   cd MediaBox
   ```
