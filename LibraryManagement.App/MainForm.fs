namespace LibraryManagement.App

open System
open System.Drawing
open System.IO
open System.Text.Json
open System.Windows.Forms
open LibraryManagement.Core
open LibraryManagement.Core.LibraryOps

[<CLIMutable>]
type private SavedBook =
    { Id: int
      Title: string
      Author: string
      Genre: string
      IsBorrowed: bool
      BorrowDate: DateTime }

module private LibraryPersistence =
    let private filePath =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LibraryManagementSystem",
            "library.json")

    let load () =
        if not (File.Exists filePath) then
            sample
        else
            let savedBooks = JsonSerializer.Deserialize<SavedBook array>(File.ReadAllText filePath)

            if isNull savedBooks then
                raise (InvalidDataException("Saved library data is empty or invalid."))

            savedBooks
            |> Array.map (fun savedBook ->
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

type MainForm() as this =
    inherit Form()

    // The ONLY mutable value in the program: which immutable Library is the current one.
    let mutable library : Library = LibraryPersistence.load ()

    // ----- Add-book row -----
    let lblTitle  = new Label(Text = "Title:", Location = Point(15, 18), AutoSize = true)
    let txtTitle  = new TextBox(Location = Point(65, 15), Width = 190)
    let lblAuthor = new Label(Text = "Author:", Location = Point(270, 18), AutoSize = true)
    let txtAuthor = new TextBox(Location = Point(325, 15), Width = 160)
    let lblGenre  = new Label(Text = "Genre:", Location = Point(500, 18), AutoSize = true)
    let txtGenre  = new TextBox(Location = Point(550, 15), Width = 120)
    let btnAdd    = new Button(Text = "Add Book", Location = Point(685, 13), Width = 105)

    // ----- Search and filter row -----
    let lblSearch = new Label(Text = "Search title:", Location = Point(15, 58), AutoSize = true)
    let txtSearch = new TextBox(Location = Point(100, 55), Width = 260)
    let btnSearch = new Button(Text = "Search", Location = Point(370, 53), Width = 80)
    let lblShow   = new Label(Text = "Show:", Location = Point(470, 58), AutoSize = true)
    let cmbFilter = new ComboBox(Location = Point(515, 55), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList)

    // ----- Book table -----
    let grid =
        new DataGridView(
            Location = Point(15, 95),
            Size = Size(775, 330),
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill)

    // ----- Bottom row -----
    let btnBorrow = new Button(Text = "Borrow Selected", Location = Point(15, 440), Width = 150)
    let btnReturn = new Button(Text = "Return Selected", Location = Point(180, 440), Width = 150)
    let btnRefresh = new Button(Text = "Refresh", Location = Point(345, 440), Width = 150)
    let lblCounts = new Label(Location = Point(510, 445), AutoSize = true)

    // "Show" box: 0 = all books, 1 = available only, 2 = borrowed only
    let matchesFilter (book: Book) =
        match cmbFilter.SelectedIndex, book.Status with
        | 1, Borrowed _ -> false
        | 2, Available -> false
        | _ -> true

    // Redraw the table from the current library, the search text and the filter
    let refreshGrid () =
        grid.Rows.Clear()
        for book in SearchByTitle txtSearch.Text library |> List.filter matchesFilter do
            let rowIndex =
                grid.Rows.Add([| box book.Id; box book.Title; box book.Author; box book.Genre; box (statusLabel book) |])
            grid.Rows.[rowIndex].DefaultCellStyle.BackColor <-
                match book.Status with
                | Available -> Color.Honeydew
                | Borrowed _ -> Color.MistyRose
        lblCounts.Text <-
            $"Total: {Map.count library}   Available: {List.length (availableBooks library)}   Borrowed: {List.length (borrowedBooks library)}"

    let showError (message: string) =
        MessageBox.Show(message, "Library", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore

    // Runs any Library -> Result operation (a function passed in as a value)
    let apply (operation: Library -> Result<Library, string>) : bool =
        match operation library with
        | Ok updated ->
            library <- updated
            refreshGrid ()
            match LibraryPersistence.save library with
            | Ok () -> ()
            | Error message -> showError $"Change applied for this session, but could not be saved: {message}"
            true
        | Error message ->
            showError message
            false

    let selectedBookId () : int option =
        if grid.SelectedRows.Count = 0 then None
        else Some (grid.SelectedRows.[0].Cells.[0].Value :?> int)

    do
        this.Text <- "Library Management System"
        this.ClientSize <- Size(805, 480)
        this.StartPosition <- FormStartPosition.CenterScreen
        this.FormBorderStyle <- FormBorderStyle.FixedSingle
        this.MaximizeBox <- false

        cmbFilter.Items.AddRange([| box "All books"; box "Available only"; box "Borrowed only" |])
        cmbFilter.SelectedIndex <- 0

        for name in [ "ID"; "Title"; "Author"; "Genre"; "Status" ] do
            grid.Columns.Add(name, name) |> ignore

        this.Controls.AddRange(
            [| lblTitle :> Control; txtTitle :> Control; lblAuthor :> Control; txtAuthor :> Control
               lblGenre :> Control; txtGenre :> Control; btnAdd :> Control
               lblSearch :> Control; txtSearch :> Control; btnSearch :> Control
               lblShow :> Control; cmbFilter :> Control; grid :> Control
               btnBorrow :> Control; btnReturn :> Control; lblCounts :> Control |])

        // ----- Events -----
        btnAdd.Click.Add(fun _ ->
            if apply (addBook txtTitle.Text txtAuthor.Text txtGenre.Text) then
                txtTitle.Clear()
                txtAuthor.Clear()
                txtGenre.Clear())

        btnSearch.Click.Add(fun _ -> refreshGrid ())
        txtSearch.TextChanged.Add(fun _ -> refreshGrid ())
        cmbFilter.SelectedIndexChanged.Add(fun _ -> refreshGrid ())

        btnBorrow.Click.Add(fun _ ->
            match selectedBookId () with
            | Some bookId -> apply (borrowBook bookId DateTime.Today) |> ignore
            | None -> showError "Select a book in the table first.")

        btnReturn.Click.Add(fun _ ->
            match selectedBookId () with
            | Some bookId -> apply (returnBook bookId) |> ignore
            | None -> showError "Select a book in the table first.")

        refreshGrid ()