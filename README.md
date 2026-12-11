# Library Management System (F#)
 
A Windows Forms application written in F# for managing a library's books.
Programming Language 3 (PL-3) course project, idea #6.
 
## Features
 
| Feature | Where it is |
| --- | --- |
| Add a new book (title, author, genre) | `addBook` in `LibraryManagement.Core/LibraryOps.fs` |
| Search books by title (partial, case-insensitive) | `SearchByTitle` |
| Borrow a book and record the borrow date | `borrowBook` |
| Prevent borrowing a book that is already borrowed | `borrowBook` (the `Borrowed` case) |
| Return a book | `returnBook` |
| Show available and borrowed books with clear labels | `allBooks`, `availableBooks`, `borrowedBooks`, `statusLabel` + colour-coded table |
| Save the library between runs | `LibraryPersistence` in `LibraryManagement.App/Persistence.fs` |
 
Books are immutable F# **Records** stored in an immutable **Map** (`Map<int, Book>`), and a book's
status is a discriminated union (`Available` or `Borrowed of DateTime`). See `LibraryManagement.Core/Domain.fs`.
 
## Project structure
 
```
LibraryManagement.slnx
LibraryManagement.Core/   data types and library logic (pure functions)
  Domain.fs
  LibraryOps.fs
LibraryManagement.App/    Windows Forms user interface
  Persistence.fs          saves and loads the library as JSON
  MainForm.fs
  Program.fs
```
 
## Requirements
 
- Windows 10 or 11 (Windows Forms only runs on Windows)
- .NET 10 SDK (check with `dotnet --list-sdks`)
- VS Code with the Ionide F# extension (or Visual Studio 2026)
 
## How to run
 
From the command line:
 
```
git clone https://github.com/team2601/library-management-system.git
cd library-management-system
dotnet run --project LibraryManagement.App
```
 
To build without running: `dotnet build LibraryManagement.slnx`.
 
## Saved data
 
Changes are saved to `%LOCALAPPDATA%\LibraryManagementSystem\library.json`.
To start again from the 4 sample books, close the app and delete that file.
 