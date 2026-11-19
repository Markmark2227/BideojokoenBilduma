using Android.App;
using Android.Content.PM;
using Android.OS;

namespace BideojokoenBilduma
{
    /// <summary>
    /// Android-eko jarduera nagusia: aplikazioa irekitzean abiarazten den pantaila.
    /// Atributuak hasierako irudia (splash), abiarazte-modua eta jarduerak berak kudeatzen
    /// dituen konfigurazio-aldaketak (biraketa, tamaina...) zehazten ditu.
    /// </summary>
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
    }
}
