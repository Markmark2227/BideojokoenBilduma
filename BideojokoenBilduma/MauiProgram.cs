using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;

#if WINDOWS
using Microsoft.UI;
using Microsoft.UI.Windowing;
#endif

namespace BideojokoenBilduma
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if WINDOWS
            // Windows-en leihoa maximizatuta irekitzen da, pantaila osoa hartuz.
            // Android eta iOS/MacCatalyst-en aplikazioak jada pantaila osoa betetzen du berez.
            builder.ConfigureLifecycleEvents(bizitza =>
            {
                bizitza.AddWindows(windows => windows.OnWindowCreated(leihoNatiboa =>
                {
                    IntPtr habia = WinRT.Interop.WindowNative.GetWindowHandle(leihoNatiboa);
                    WindowId leihoId = Win32Interop.GetWindowIdFromWindow(habia);
                    AppWindow appLeihoa = AppWindow.GetFromWindowId(leihoId);

                    if (appLeihoa.Presenter is OverlappedPresenter aurkezlea)
                    {
                        aurkezlea.Maximize();
                    }
                }));
            });
#endif

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
