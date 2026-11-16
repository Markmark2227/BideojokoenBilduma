namespace BideojokoenBilduma;

// Garatzaileak bista: garatzaile bat aukeratzean bere datuak eta garatutako jokoak erakusten ditu.
public partial class GaratzaileakBista : ContentView
{
    // Joko baten gainean klik bikoitza egitean jaurtitzen da (jokoa bidaltzen du).
    public event Action<Bideojokoa>? JokoaIrekitzeko;

    // Une honetan aukeratuta dagoen garatzailea.
    private Garatzailea? aukeratutakoGaratzailea;

    // Eraikitzailea: garatzaileen zerrenda kargatzen du.
    public GaratzaileakBista()
    {
        InitializeComponent();
        GaratzaileakCollectionView.ItemsSource = DatuMotorra.Garatzaileak;
    }

    // Bista erakustean deitzen da. Garatzailea jasotzen badu, hura aukeratzen du;
    // bestela, lehen aukeratutakoa mantentzen du (edo lehenengoa hautatzen du).
    // Datuak berriro kargatzen ditu, jokoen zerrenda eguneratuta egon dadin.
    public void Erakutsi(Garatzailea? garatzailea = null)
    {
        Garatzailea? helburua = garatzailea
                                ?? aukeratutakoGaratzailea
                                ?? DatuMotorra.Garatzaileak.FirstOrDefault();

        GaratzaileakCollectionView.SelectedItem = helburua;
        XehetasunakEguneratu(helburua);

        if (helburua != null)
        {
            GaratzaileakCollectionView.ScrollTo(helburua, position: ScrollToPosition.Center, animate: false);
        }
    }

    // Jokoen sareta-zutabe kopurua zabaleraren arabera egokitzen du
    // (txartel bakoitzak gutxi gorabehera 210 pixeleko zabalera, gutxienez 2 zutabe).
    private void JokoakCollectionView_SizeChanged(object sender, EventArgs e)
    {
        if (JokoakCollectionView.Width > 0 && JokoakCollectionView.ItemsLayout is GridItemsLayout diseinua)
        {
            int zutabeak = Math.Max(2, (int)(JokoakCollectionView.Width / 210));
            if (diseinua.Span != zutabeak)
            {
                diseinua.Span = zutabeak;
            }
        }
    }

    // Garatzaile bat aukeratzean bere datuak eta garatutako jokoak erakusten ditu.
    private void GaratzaileakCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Garatzailea? garatzailea = e.CurrentSelection.FirstOrDefault() as Garatzailea;
        if (garatzailea == null) return;

        XehetasunakEguneratu(garatzailea);
    }

    // Garatzailearen datuak xehetasun-txartelean idazten ditu eta beheko saretan
    // konpainia horrek garatutako jokoak kargatzen ditu.
    private void XehetasunakEguneratu(Garatzailea? garatzailea)
    {
        aukeratutakoGaratzailea = garatzailea;
        if (garatzailea == null) return;

        List<Bideojokoa> jokoak = DatuMotorra.JokoakLortu(garatzailea);

        AvatarEtiketa.Text = garatzailea.Hasierakoa;
        IzenaEtiketa.Text = garatzailea.Izena;
        HerrialdeaEtiketa.Text = garatzailea.Herrialdea;
        UrteaEtiketa.Text = garatzailea.FundazioUrtea.ToString();
        WebguneaEtiketa.Text = garatzailea.Webgunea;
        JokoKopuruaEtiketa.Text = jokoak.Count.ToString();
        JokoakCollectionView.ItemsSource = jokoak;
    }

    // Webgunearen etiketan klik egitean, helbidea nabigatzailean irekitzen du.
    private async void Webgunea_Klik(object sender, TappedEventArgs e)
    {
        if (aukeratutakoGaratzailea != null
            && Uri.TryCreate(aukeratutakoGaratzailea.Webgunea, UriKind.Absolute, out Uri? helbidea))
        {
            await Launcher.Default.OpenAsync(helbidea);
        }
    }

    // Joko baten gainean klik bikoitza egitean, Bideojokoak bista irekitzeko eskatzen du
    // joko hori aukeratuta dagoela.
    private void Jokoa_KlikBikoitza(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject elementua && elementua.BindingContext is Bideojokoa jokoa)
        {
            JokoaIrekitzeko?.Invoke(jokoa);
        }
    }
}
