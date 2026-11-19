namespace BideojokoenBilduma;

/// <summary>
/// Aplikazioaren klase nagusia: baliabide partekatuak (App.xaml) kargatzen ditu
/// eta aplikazioaren leihoa sortzen du.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Eraikitzailea: aplikazioaren baliabideak (App.xaml) hasieratzen ditu eta
    /// gai iluna behartzen du, kontrol natiboak (Entry, Picker...) ere ilunak izan daitezen.
    /// </summary>
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Dark;
    }

    /// <summary>
    /// Aplikazioaren leihoa sortzen du eta orri nagusia jartzen dio: ezkerreko menua eta
    /// edukiaren bistak (bideojokoak, garatzaileak eta formularioa) dituena.
    /// </summary>
    /// <param name="aktibazioEgoera">Sistemak emandako aktibazio-egoera (ez da erabiltzen).</param>
    /// <returns>Orri nagusia eta izenburua dituen leiho berria.</returns>
    protected override Window CreateWindow(IActivationState? aktibazioEgoera)
    {
        return new Window(new OrriNagusia()) { Title = "Bideojokoen Bilduma" };
    }
}
