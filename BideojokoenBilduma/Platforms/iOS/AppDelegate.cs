using Foundation;

namespace BideojokoenBilduma
{
    /// <summary>
    /// Apple plataformetako aplikazio-ordezkaria (AppDelegate): sistemaren gertaerak jasotzen ditu
    /// eta MAUI aplikazioa sortzeko MauiProgram klaseari deitzen dio.
    /// </summary>
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        /// <summary>
        /// MAUI aplikazioa sortzen du konfigurazio partekatua erabiliz.
        /// </summary>
        /// <returns>MauiProgram-ek eraikitako MAUI aplikazioa.</returns>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
