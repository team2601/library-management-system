namespace LibraryManagement.Core

open System

/// A book is either on the shelf, or borrowed on a specific date.
type BookStatus =
    | Available
    | Borrowed of borrowDate: DateTime

/// One book. Records are immutable: to "change" a book you create a copy.
type Book =
    { Id: int
      Title: string
      Author: string
      Genre: string
      Status: BookStatus }

/// The whole library: book ID -> Book. Map is immutable too.
type Library = Map<int, Book>