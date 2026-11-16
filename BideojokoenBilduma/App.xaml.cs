namespace BideojokoenBilduma;

// Aplikazioaren sarrera-puntua.
public partial class App : Application
{
    // Eraikitzailea: aplikazioaren baliabideak (App.xaml) hasieratzen ditu eta
    // gai iluna behartzen du, kontrol natiboak (Entry, Picker...) ere ilunak izan daitezen.
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Dark;
    }

    // Leihoa sortzen du eta orri nagusia jartzen du: ezkerreko menua eta
    // edukiaren bistak (bideojokoak, garatzaileak eta formularioa) dituena.
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new OrriNagusia()) { Title = "Bideojokoen Bilduma" };
    }
}
