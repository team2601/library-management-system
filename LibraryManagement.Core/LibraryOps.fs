module LibraryManagement.Core.LibraryOps

open System

let empty : Library = Map.empty

let private nextId (library: Library) =
    if Map.isEmpty library then 1
    else (library |> Map.toSeq |> Seq.map fst |> Seq.max) + 1

let private isBlank (s: string) = String.IsNullOrWhiteSpace s
let addBook (title: string) (author: string) (genre: string) (library: Library) : Result<Library, string> =
    if isBlank title || isBlank author || isBlank genre then
        Error "Title, author and genre are all required."
    else
        let book =
            { Id = nextId library
              Title = title.Trim()
              Author = author.Trim()
              Genre = genre.Trim()
              Status = Available }
        Ok (Map.add book.Id book library)

let SearchByTitle (query: string) (library: Library) : Book list =
    library
    |> Map.toList
    |> List.map snd
    |> List.filter (fun book -> book.Title.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))


let borrowBook (bookId: int) (date: DateTime) (library: Library) : Result<Library, string> =
    match Map.tryFind bookId library with
    | None -> Error $"No book with ID {bookId}."
    | Some book ->
        match book.Status with
        | Borrowed since ->
            let formattedSince = since.ToString("yyyy-MM-dd")
            Error $"'{book.Title}' is already borrowed (since {formattedSince})."
        | Available ->
            Ok (Map.add bookId { book with Status = Borrowed date } library)    

let returnBook (bookId: int) (library: Library) : Result<Library, string> =
    match Map.tryFind bookId library with
    | None -> Error $"No book with ID {bookId}."
    | Some book ->
        match book.Status with
        | Available -> Error $"'{book.Title}' is not borrowed."
        | Borrowed _ -> Ok (Map.add bookId { book with Status = Available } library)

let allBooks (library: Library) : Book list =
    library |> Map.toList |> List.map snd

let isBorrowed (book: Book) =
    match book.Status with
    | Borrowed _ -> true
    | Available -> false


let availableBooks library = allBooks library |> List.filter (isBorrowed >> not)
let borrowedBooks library = allBooks library |> List.filter isBorrowed

let statusLabel (book: Book) =
    match book.Status with
    | Available -> "Available"
    | Borrowed date ->
        let formattedDate = date.ToString("yyyy-MM-dd")
        $"Borrowed ({formattedDate})"

// ---------- Sample data so the demo does not start empty ----------
let sample : Library =
    [ ("Clean Code", "Robert C. Martin", "Programming")
      ("Dune", "Frank Herbert", "Science Fiction")
      ("The Hobbit", "J. R. R. Tolkien", "Fantasy")
      ("Sapiens", "Yuval Noah Harari", "History") ]
    |> List.fold
        (fun lib (title, author, genre) ->
            match addBook title author genre lib with
            | Ok updated -> updated
            | Error _ -> lib)
        empty