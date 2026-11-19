using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;

#if WINDOWS
using Microsoft.UI;
using Microsoft.UI.Windowing;
#endif

namespace BideojokoenBilduma
{
    /// <summary>
    /// Aplikazioaren konfigurazioa: plataforma guztiek hemendik sortzen dute MAUI aplikazioa.
    /// </summary>
    public static class MauiProgram
    {
        /// <summary>
        /// MAUI aplikazioa konfiguratu eta eraikitzen du: App klasea, letra-tipoak,
        /// Windows-eko leiho maximizatua eta (arazketa moduan) log-mezuak.
        /// </summary>
        /// <returns>Exekutatzeko prest dagoen MAUI aplikazioa.</returns>
        public static MauiApp CreateMauiApp()
        {
            var eraikitzailea = MauiApp.CreateBuilder();
            eraikitzailea
                .UseMauiApp<App>()
                .ConfigureFonts(letraTipoak =>
                {
                    // Letra-tipoen fitxategiak (Resources/Fonts) eta XAML-ean erabiltzeko izenak.
                    letraTipoak.AddFont("OpenSans-Regular.ttf", "OpenSansArrunta");
                    letraTipoak.AddFont("OpenSans-Semibold.ttf", "OpenSansErdiLodia");
                });

#if WINDOWS
            // Windows-en leihoa maximizatuta irekitzen da, pantaila osoa hartuz.
            // Android eta iOS/MacCatalyst-en aplikazioak jada pantaila osoa betetzen du berez.
            eraikitzailea.ConfigureLifecycleEvents(bizitzaZikloa =>
            {
                bizitzaZikloa.AddWindows(windowsGertaerak => windowsGertaerak.OnWindowCreated(leihoNatiboa =>
                {
                    // Leiho natiboaren heldulekutik AppWindow objektua lortzen da.
                    IntPtr leihoHeldulekua = WinRT.Interop.WindowNative.GetWindowHandle(leihoNatiboa);
                    WindowId leihoId = Win32Interop.GetWindowIdFromWindow(leihoHeldulekua);
                    AppWindow appLeihoa = AppWindow.GetFromWindowId(leihoId);

                    // Leiho arrunta bada (OverlappedPresenter), maximizatu egiten da.
                    if (appLeihoa.Presenter is OverlappedPresenter aurkezlea)
                    {
                        aurkezlea.Maximize();
                    }
                }));
            });
#endif

#if DEBUG
            // Arazketa moduan, log-mezuak Visual Studioko irteera-leihoan ikusten dira.
            eraikitzailea.Logging.AddDebug();
#endif

            return eraikitzailea.Build();
        }
    }
}
