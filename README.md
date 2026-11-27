# Bibliotheca — Library Management (ASP.NET Core MVC)

A complete MVC web application for a small library, built for the **DEPI — Full Stack .NET Web Developer (ONL5_SWD5_S4)** MVC sessions. It uses the same Library domain as the Frontend, Docker and Web API tasks.

---

## Sessions covered

The six MVC sessions are applied to one project:

| Session | Applied in this project |
|---|---|
| **01 — MVC fundamentals** | Controllers, Razor views, layout, partials (`_BookCard`, `_LoanTable`), tag helpers (`asp-for`, `asp-action`, `asp-items`), model binding, static files |
| **02 — EF Core** | `LibraryDbContext`, Fluent API configurations, relationships, migrations, automatic seeding on startup, CRUD with EF Core |
| **03 — Architecture** | DTO-style view models, AutoMapper profile, generic `IGenericRepository<T>`, specialised `IBookRepository`, service layer (`IBookService`, `ILoanService`), `IServiceCollection` extension (`AddApplicationServices`) |
| **04 — Validation, state & filters** | Data annotations, custom `[Isbn]` attribute with check-digit validation, client-side validation, session-based login, global action filter (timing header), global exception filter, request-logging middleware |
| **05 — Search, paging, upload** | Keyword / category / author / availability filters, five sort orders, `PaginatedList<T>` paging, JSON live-search endpoint, cover image upload with size/type checks |
| **06 — Polish & security** | Cookie-backed session auth, PBKDF2 password hashing, role checks (Admin vs Member), anti-forgery tokens on every POST, guarded deletes, friendly error page, responsive UI |

---

## Features

| Area | Details |
|---|---|
| **Data** | `LibraryDbContext` + Fluent API configurations, seeder with 13 books, 9 authors, 6 categories, 5 publishers, 5 shelves, 3 users and 3 sample loans |
| **Repository** | Generic `IGenericRepository<T>` plus a specialised `IBookRepository` (search, sort, paging, featured and related books) |
| **Service** | `IBookService` (index, details, CRUD, cover upload, ISBN validation) and `ILoanService` (borrow, return, fines) |
| **Mapping** | AutoMapper profile for book list/details and loan view models |
| **Validation** | Data annotations + a custom ISBN-10/13 attribute with check-digit verification |
| **Auth** | Session-based login/register with PBKDF2 password hashing (`PasswordHasher`) and Admin/Member roles |
| **UI** | Responsive Bootstrap 5 views: home, catalogue with filters/paging, details, create/edit/delete, my loans, admin loans, login/register, about |

### Books controller

- `GET /Books` — search by keyword, category, author, availability, sort order and page size
- `GET /Books/Details/{id}` — full metadata, borrow button and related titles
- `GET /Books/Search?term=` — JSON endpoint for live search in the navbar
- `GET/POST /Books/Create`, `GET/POST /Books/Edit/{id}` — validated forms with cover upload (JPG/PNG/WEBP, max 2 MB)
- `GET /Books/Delete/{id}` + `POST /Books/DeleteConfirmed/{id}` — deletion guarded against books with loan history

### Loans controller

- `GET /Loans` — the signed-in member's loans with status and days remaining
- `GET /Loans/Admin` — all loans (admin only)
- `POST /Loans/Borrow/{id}` — 14-day loan, marks the copy unavailable
- `POST /Loans/Return/{id}` — records the return and charges 2.50 EGP per late day

### Account controller

- `GET/POST /Account/Login`, `GET/POST /Account/Register`, `POST /Account/Logout`

---

## Run it

```bash
cd src/Library.MVC
dotnet restore
dotnet run
```

Then open the URL printed by the app (by default **http://localhost:5232**).

On the first run the app applies migrations and seeds the database automatically. The connection string targets a local SQL Server instance:

```
Server=localhost;Database=LibraryMvcDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

Change `ConnectionStrings:DefaultConnection` in `appsettings.json` to point at another SQL Server instance if needed.

---

## Demo accounts

| Role | Email | Password |
|---|---|---|
| Admin | `admin@library.local` | `Admin@123` |
| Member | `doha@library.local` | `Member@123` |

The admin can add, edit and delete books and see every loan. Members can borrow and return books.

---

## Project structure

```
src/Library.MVC/
├── Controllers/        Home, Books, Account, Loans
├── Data/               DbContext, Fluent configurations, seeder
├── Extensions/         DI extension, session helpers
├── Filters/            Timing action filter, global exception filter
├── Mapping/            AutoMapper profile
├── Middleware/         Request logging
├── Migrations/         EF Core migrations
├── Models/
│   ├── Common/         OperationResult, PaginatedList
│   ├── Entities/       Book, Author, Category, Publisher, Shelf, User, Borrow, BookAuthor
│   ├── Queries/        BookQuery
│   └── ViewModels/     Book, Home and Account view models
├── Repositories/       Generic + Book repository
├── Services/           Book, Loan, ImageStorage, PasswordHasher
├── Validation/         IsbnAttribute
├── Views/              Razor views and shared partials
└── wwwroot/            Bootstrap, site.css, site.js, uploads/covers
```

---

## Author

**Doha Mohamed Osman** — DEPI Full Stack .NET Web Developer (ONL5_SWD5_S4)
