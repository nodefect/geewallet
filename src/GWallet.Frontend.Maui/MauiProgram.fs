namespace GWallet.Frontend.Maui

#if GTK
open Gdk
open Microsoft.Extensions.Configuration
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.DependencyInjection.Extensions
#else
open Microsoft.Maui.Controls.Compatibility.Hosting
#endif
open Microsoft.Maui.Controls
open Microsoft.Maui.Controls.Hosting
open Microsoft.Maui.Hosting

open ZXing.Net.Maui.Controls


type MauiProgram =
    static member CreateMauiApp() =
#if GTK4
        DependencyService.RegisterSingleton<Internals.IFontNamedSizeService>(
            new Microsoft.Maui.Platforms.Linux.Gtk4.Platform.GtkFontNamedSizeService());
#endif

        MauiApp
            .CreateBuilder()
            .UseMauiApp<App>()
            .UseBarcodeReader()
#if GTK && XAMARIN
            .UseMauiCompatibility()
#endif
            .ConfigureFonts(fun fonts ->
                fonts
                    .AddFont("OpenSans-Regular.ttf", "OpenSansRegular")
                    .AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold")
                |> ignore
            )         
            .Build()
