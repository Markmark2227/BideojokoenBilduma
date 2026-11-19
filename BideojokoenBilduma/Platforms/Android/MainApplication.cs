using Android.App;
using Android.Runtime;

namespace BideojokoenBilduma
{
    /// <summary>
    /// Android-eko aplikazio-klasea: MAUI aplikazioa sortzeko MauiProgram klaseari deitzen dio.
    /// </summary>
    [Application]
    public class MainApplication : MauiApplication
    {
        /// <summary>
        /// Eraikitzailea: Android sistemak deitzen du objektu natiboa sortzean.
        /// </summary>
        /// <param name="heldulekua">Java objektu natiboaren erreferentzia.</param>
        /// <param name="jabetza">Erreferentzia horren jabetza nola kudeatu behar den.</param>
        public MainApplication(IntPtr heldulekua, JniHandleOwnership jabetza)
            : base(heldulekua, jabetza)
        {
        }

        /// <summary>
        /// MAUI aplikazioa sortzen du konfigurazio partekatua erabiliz.
        /// </summary>
        /// <returns>MauiProgram-ek eraikitako MAUI aplikazioa.</returns>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
