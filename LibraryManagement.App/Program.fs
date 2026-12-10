module LibraryManagement.App.Program

open System
open System.Windows.Forms
open LibraryManagement.App

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault false
    Application.Run(new MainForm())
    0