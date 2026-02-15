# Library Management System

A CRUD API built with .NET 8 and Entity Framework Core (Code-First) for managing Books, Authors, and Borrowers.

## Tech Stack

- .NET 8 Web API
- Entity Framework Core 8 (Code-First)
- SQL Server (local)
- xUnit (unit tests)

## How to Run

1. Clone the repo:
   ```
   git clone https://github.com/tarun3503/LibraryManagementSystem.git
   cd LibraryManagementSystem
   ```

2. Update the connection string in `Library Management System/appsettings.json` if needed:
   ```json
   "ConnectionStrings": {
     "LibraryDb": "Server=.;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

3. Apply migrations and create the database:
   ```
   dotnet ef database update --project "Library Management System/Library Management System.csproj"
   ```

4. Run the API:
   ```
   dotnet run --project "Library Management System/Library Management System.csproj"
   ```

5. Open Swagger UI at `https://localhost:7012/swagger` (port may vary).

## Run Tests

```
dotnet test "Library Management System.Tests/Library Management System.Tests.csproj"
```

## API Endpoints

### Books
- `GET /api/books` — List all books
- `GET /api/books/{id}` — Get book by ID
- `POST /api/books` — Add a book
- `PUT /api/books/{id}` — Update a book
- `DELETE /api/books/{id}` — Delete a book
- `POST /api/books/{id}/authors` — Assign an author to a book
- `POST /api/books/{id}/borrow` — Borrow a book
- `POST /api/books/{id}/return` — Return a borrowed book

### Authors
- `GET /api/authors` — List all authors
- `GET /api/authors/{id}` — Get author by ID
- `POST /api/authors` — Add an author
- `PUT /api/authors/{id}` — Update an author
- `DELETE /api/authors/{id}` — Delete an author

### Borrowers
- `GET /api/borrowers` — List all borrowers
- `GET /api/borrowers/{id}` — Get borrower by ID
- `POST /api/borrowers` — Add a borrower
- `PUT /api/borrowers/{id}` — Update a borrower
- `DELETE /api/borrowers/{id}` — Delete a borrower
