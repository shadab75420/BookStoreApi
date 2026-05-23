# BookStoreApi

## Overview

BookStoreApi is a RESTful Web API developed using ASP.NET Core Web API.  
The project demonstrates CRUD operations for managing books and authors using hardcoded in-memory data without a database.

The API is tested using Swagger, Postman, and Fiddler.

--- 

# Features

- RESTful API implementation
- CRUD operations for Books
- CRUD operations for Authors
- Attribute Routing
- Swagger API Documentation
- Postman API Testing
- Fiddler HTTP Request Monitoring
- Hardcoded In-Memory Data
- Proper HTTP Status Codes
- JSON Response Handling

---

# Technologies Used

- ASP.NET Core Web API
- C#
- Swagger / OpenAPI
- Postman
- Fiddler

---

# Project Structure

```txt
BookStoreApi
│
├── Controllers
│   ├── AuthorsController.cs
│   └── BooksController.cs
│
├── Data
│   └── BookStoreData.cs
│
├── Models
│   ├── Author.cs
│   └── Book.cs
│
├── Program.cs
└── README.md
```

---

# API Endpoints

## Books Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/books | Get all books |
| GET | /api/books/{id} | Get book by ID |
| POST | /api/books | Create new book |
| PUT | /api/books/{id} | Update existing book |
| DELETE | /api/books/{id} | Delete book |

---

## Authors Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/authors | Get all authors |
| POST | /api/authors | Create new author |
| GET | /api/authors/{authorId}/books | Get books by author |

---

# Sample JSON Requests

## Create Author

```json
{
  "name": "J.K. Rowling"
}
```

---

## Create Book

```json
{
  "title": "Harry Potter",
  "publicationYear": 2001,
  "authorId": 1
}
```

---

## Update Book

```json
{
  "id": 1,
  "title": "Harry Potter Updated",
  "publicationYear": 2005,
  "authorId": 1
}
```

---

# Swagger Configuration

Swagger is enabled for API testing and documentation.

Swagger URL:

```txt
https://localhost:7088/swagger/index.html
```

---

# How To Run The Project

## Step 1

Clone the repository or open the project in Visual Studio.

---

## Step 2

Install Swagger Package using Package Manager Console:

```powershell
Install-Package Swashbuckle.AspNetCore
```

---

## Step 3

Build the solution:

```txt
Build → Rebuild Solution
```

---

## Step 4

Run the project:

```txt
Ctrl + F5
```

---

## Step 5

Swagger UI will open automatically.

---

# Testing Using Swagger

The API can be tested directly from Swagger UI.

Available operations:

- GET
- POST
- PUT
- DELETE

---

# Testing Using Postman

The API endpoints can also be tested using Postman.

Test cases include:

- Successful Requests
- Invalid Requests
- Missing Data
- Status Code Verification

---

# Testing Using Fiddler

Fiddler is used to inspect:

- HTTP Requests
- HTTP Responses
- Headers
- Status Codes
- JSON Payloads

---

# HTTP Status Codes Used

| Status Code | Meaning |
|---|---|
| 200 OK | Successful Request |
| 201 Created | Resource Created |
| 400 Bad Request | Invalid Request |
| 404 Not Found | Resource Not Found |

---

# RESTful Principles Followed

- Proper HTTP Methods
- Resource-Based URLs
- Attribute Routing
- JSON Data Format
- Stateless Communication

---

# Author

Developed as part of ASP.NET Core RESTful API Practice Project.
