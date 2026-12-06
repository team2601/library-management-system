let addBook (title: string) (author: string) (genre: string) (library: Library) : Result<Library, string> =
    if isBlank title  isBlank author  isBlank genre then
        Error "Title, author and genre are all required."
    else
        let book =
            { Id = nextId library
              Title = title.Trim()
              Author = author.Trim()
              Genre = genre.Trim()
              Status = Available }
        Ok (Map.add book.Id book library)