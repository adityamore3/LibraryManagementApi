# 📚 Library Management API (.NET 8)

A clean and simple **.NET 8 Web API** for managing library operations — books, members, borrowing, returning, and reporting — built using **Entity Framework Core (Code First)** and **JWT Authentication**.

---

## 🚀 Tech Stack

* .NET 8 Web API
* Entity Framework Core (Code First)
* SQL Server
* JWT Authentication
* C#
* VS Code `.http` file for API testing (no Postman required)

---

## 📁 Project Structure

```
Controllers/       → API endpoints
Services/          → Business logic layer
Models/            → Entities (Book, Member, BorrowRecord)
DTOs/              → Request & Response models
Data/              → DbContext + EF Configuration
LibraryTest.http   → API testing file (VS Code)
```

---

## ✨ Features

### 🔐 Authentication

* Register
* Login
* JWT-based secured endpoints

---

### 📘 Books

* Add books
* View all books
* Track available copies

---

### 👤 Members

* Register & authenticate
* Borrow/return history

---

### 📦 Borrowing System

* Borrow book (checks availability)
* Return book
* Updates available copies automatically

---

### 📊 Reports (LINQ Queries)

* Top borrowed books
* Overdue books
* Books borrowed by a specific member

---

## ▶️ How to Run

### 1️⃣ Update Connection String

Modify `appsettings.json` with your SQL Server connection.

### 2️⃣ Apply Migrations

```
dotnet ef database update
```

### 3️⃣ Run the API

```
dotnet run
```

### 4️⃣ Test Using `.http` File

Open **LibraryTest.http** in VS Code and click **Send Request**.
(No Postman or Swagger needed.)

---

## 🧱 Code-First Approach

Uses **Entity Framework Core Code First** — database generated through migrations.

```
dotnet ef database update
```

Recreates the entire database.

---

## 🔑 JWT Authentication

* Secure endpoints
* Token generated during login
* Sent using: `Authorization: Bearer <token>`

---

## 👨‍💻 Author

**Aditya More**

 Software Engineer 
