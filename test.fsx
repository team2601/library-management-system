// Logic tests for the Library Management System.
// Run from the repo root:
//   dotnet build LibraryManagement.Core
//   dotnet fsi text.fsx
#r "LibraryManagement.Core/bin/Debug/net10.0/LibraryManagement.Core.dll"

open System
open LibraryManagement.Core
open LibraryManagement.Core.LibraryOps

let check name condition =
    printfn "%s %s" (if condition then "PASS" else "FAIL") name

let lib1 =
    match addBook "Dune" "Frank Herbert" "Sci-Fi" empty with
    | Ok l -> l
    | Error e -> failwith e

check "add a book" (Map.count lib1 = 1)
check "add rejects blank fields" (Result.isError (addBook "" "x" "y" lib1))
check "search is case-insensitive and partial" (SearchByTitle "dUN" lib1 |> List.length = 1)

let lib2 =
    match borrowBook 1 DateTime.Today lib1 with
    | Ok l -> l
    | Error e -> failwith e

check "borrow a book" (borrowedBooks lib2 |> List.length = 1)
check "cannot borrow the same book twice" (Result.isError (borrowBook 1 DateTime.Today lib2))
check "old library unchanged (immutable)" (availableBooks lib1 |> List.length = 1)

let lib3 =
    match returnBook 1 lib2 with
    | Ok l -> l
    | Error e -> failwith e

check "return a book" (availableBooks lib3 |> List.length = 1)
check "cannot return an available book" (Result.isError (returnBook 1 lib3))