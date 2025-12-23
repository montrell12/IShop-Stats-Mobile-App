namespace IShop_Montrell.WinUI

open System

module Program =
    [<EntryPoint; STAThread>]
    let main args =
        do FSharp.Maui.WinUICompat.Program.Main(args, typeof<IShop_Montrell.WinUI.App>)
        0
