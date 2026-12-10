namespace LibraryManagement.App

open System
open System.IO
open System.Text.Json
open LibraryManagement.Core
open LibraryManagement.Core.LibraryOps

[<CLIMutable>]
type SavedBook =
    { Id: int
      Title: string
      Author: string
      Genre: string
      IsBorrowed: bool
      BorrowDate: DateTime }

module LibraryPersistence =
    let private filePath =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LibraryManagementSystem",
            "library.json")

    // Falls back to the sample books if the save file is missing or damaged.
    let load () =
        try
            if not (File.Exists filePath) then
                sample
            else
                let savedBooks = JsonSerializer.Deserialize<SavedBook array>(File.ReadAllText filePath)

                if isNull savedBooks then
                    raise (InvalidDataException("Saved library data is empty or invalid."))

                savedBooks
                |> Array.map (fun savedBook ->
                    if savedBook.Id <= 0
                       || String.IsNullOrWhiteSpace savedBook.Title
                       || String.IsNullOrWhiteSpace savedBook.Author
                       || String.IsNullOrWhiteSpace savedBook.Genre then
                        raise (InvalidDataException("Saved library data contains an invalid book."))

                    let status =
                        if savedBook.IsBorrowed then Borrowed savedBook.BorrowDate
                        else Available

                    savedBook.Id,
                    { Id = savedBook.Id
                      Title = savedBook.Title
                      Author = savedBook.Author
                      Genre = savedBook.Genre
                      Status = status })
                |> Map.ofArray
        with
        | :? JsonException -> sample
        | :? InvalidDataException -> sample
        | :? IOException -> sample
        | :? UnauthorizedAccessException -> sample

    let save (library: Library) =
        try
            Directory.CreateDirectory(Path.GetDirectoryName filePath) |> ignore

            let savedBooks =
                library
                |> Map.toArray
                |> Array.map (fun (_, book) ->
                    let isBorrowed, borrowDate =
                        match book.Status with
                        | Available -> false, DateTime.MinValue
                        | Borrowed date -> true, date

                    { Id = book.Id
                      Title = book.Title
                      Author = book.Author
                      Genre = book.Genre
                      IsBorrowed = isBorrowed
                      BorrowDate = borrowDate })

            File.WriteAllText(filePath, JsonSerializer.Serialize(savedBooks))
            Ok ()
        with
        | :? IOException as error -> Error error.Message
        | :? UnauthorizedAccessException as error -> Error error.Message
