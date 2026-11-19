namespace BideojokoenBilduma;

/// <summary>
/// Garatzaileak bista: goian garatzaileen zerrenda horizontala; garatzaile bat aukeratzean
/// bere datuak eta garatutako jokoak erakusten ditu.
/// </summary>
public partial class GaratzaileakBista : ContentView
{
    /// <summary>Joko baten gainean klik bikoitza egitean jaurtitzen da (jokoa bidaltzen du).</summary>
    public event Action<Bideojokoa>? JokoaIrekitzeko;

    /// <summary>Jokoen saretako txartel bakoitzak gutxi gorabehera izango duen zabalera (pixeletan).</summary>
    private const double TxartelZabalera = 210;

    /// <summary>Garatzaileen saretako txartel bakoitzak gutxi gorabehera izango duen zabalera (pixeletan).</summary>
    private const double GaratzaileTxartelZabalera = 230;

    /// <summary>Une honetan aukeratuta dagoen garatzailea.</summary>
    private Garatzailea? aukeratutakoGaratzailea;

    /// <summary>
    /// Eraikitzailea: garatzaileen zerrenda DatuMotorra-ko datuekin kargatzen du.
    /// </summary>
    public GaratzaileakBista()
    {
        InitializeComponent();
        GaratzaileZerrenda.ItemsSource = DatuMotorra.Garatzaileak;
    }

    /// <summary>
    /// Bista erakustean deitzen da. Garatzailea jasotzen badu, hura aukeratzen du;
    /// bestela, lehen aukeratutakoa mantentzen du (edo lehenengoa hautatzen du).
    /// Jokoak berriro kargatzen ditu, alta edo edizioen ondoren zerrenda eguneratuta egon dadin.
    /// </summary>
    /// <param name="garatzailea">Aukeratu beharreko garatzailea (null = aurrekoa mantendu).</param>
    public void Erakutsi(Garatzailea? garatzailea = null)
    {
        // Zerrenda berriro kargatzen da, garatzaile berriak sortu badira ager daitezen.
        GaratzaileZerrenda.ItemsSource = null;
        GaratzaileZerrenda.ItemsSource = DatuMotorra.Garatzaileak;

        Garatzailea? helburua = garatzailea
                                ?? aukeratutakoGaratzailea
                                ?? DatuMotorra.Garatzaileak.FirstOrDefault();

        GaratzaileZerrenda.SelectedItem = helburua;
        XehetasunakEguneratu(helburua);

        // Aukeratutako garatzailea zerrendaren erdian jartzen da, ikusgai egon dadin.
        if (helburua != null)
        {
            GaratzaileZerrenda.ScrollTo(helburua, position: ScrollToPosition.Center, animate: false);
        }
    }

    /// <summary>
    /// Jokoen sareta-zutabe kopurua zabaleraren arabera egokitzen du
    /// (txartel bakoitzak TxartelZabalera pixel inguru, gutxienez 2 zutabe).
    /// </summary>
    /// <param name="igorlea">Tamaina aldatu duen zerrenda.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void JokoZerrenda_TamainaAldatuta(object igorlea, EventArgs e)
    {
        if (JokoZerrenda.Width > 0 && JokoZerrenda.ItemsLayout is GridItemsLayout diseinua)
        {
            int zutabeak = Math.Max(2, (int)(JokoZerrenda.Width / TxartelZabalera));
            if (diseinua.Span != zutabeak)
            {
                diseinua.Span = zutabeak;
            }
        }
    }

    /// <summary>
    /// Garatzaileen sareta-zutabe kopurua zabaleraren arabera egokitzen du, taula itxura izan dezan:
    /// txartel bakoitzak GaratzaileTxartelZabalera pixel inguru, gutxienez 2 zutabe.
    /// Garatzaile guztiak beti ikusgai daude, errenkadetan banatuta, korritu beharrik gabe.
    /// </summary>
    /// <param name="igorlea">Tamaina aldatu duen zerrenda.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void GaratzaileZerrenda_TamainaAldatuta(object igorlea, EventArgs e)
    {
        if (GaratzaileZerrenda.Width > 0 && GaratzaileZerrenda.ItemsLayout is GridItemsLayout diseinua)
        {
            int zutabeak = Math.Max(2, (int)(GaratzaileZerrenda.Width / GaratzaileTxartelZabalera));
            if (diseinua.Span != zutabeak)
            {
                diseinua.Span = zutabeak;
            }
        }
    }

    /// <summary>
    /// Zerrendan garatzaile bat aukeratzean, bere datuak eta garatutako jokoak erakusten ditu.
    /// </summary>
    /// <param name="igorlea">Garatzaileen zerrenda.</param>
    /// <param name="e">Aukeraketa berria eta aurrekoa.</param>
    private void GaratzaileZerrenda_AukeraketaAldatuta(object igorlea, SelectionChangedEventArgs e)
    {
        Garatzailea? garatzailea = e.CurrentSelection.FirstOrDefault() as Garatzailea;
        if (garatzailea == null) return;

        XehetasunakEguneratu(garatzailea);
    }

    /// <summary>
    /// Garatzailearen datuak xehetasun-txartelean idazten ditu eta beheko saretan
    /// konpainia horrek garatutako jokoak kargatzen ditu.
    /// </summary>
    /// <param name="garatzailea">Erakutsi beharreko garatzailea (null bada, ez da ezer aldatzen).</param>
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
        JokoZerrenda.ItemsSource = jokoak;
    }

    /// <summary>
    /// Webgunearen etiketan klik egitean, helbidea sistemaren nabigatzailean irekitzen du.
    /// Helbidea baliozkoa ez bada, ez da ezer egiten.
    /// </summary>
    /// <param name="igorlea">Sakatutako etiketa.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private async void Webgunea_Klik(object igorlea, TappedEventArgs e)
    {
        if (aukeratutakoGaratzailea != null
            && Uri.TryCreate(aukeratutakoGaratzailea.Webgunea, UriKind.Absolute, out Uri? helbidea))
        {
            await Launcher.Default.OpenAsync(helbidea);
        }
    }

    /// <summary>
    /// Joko baten gainean klik bikoitza egitean, joko hori bere atalean irekitzeko
    /// eskatzen dio orri nagusiari.
    /// </summary>
    /// <param name="igorlea">Sakatutako txartela (bere BindingContext-a jokoa da).</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void Jokoa_KlikBikoitza(object igorlea, TappedEventArgs e)
    {
        if (igorlea is BindableObject elementua && elementua.BindingContext is Bideojokoa jokoa)
        {
            JokoaIrekitzeko?.Invoke(jokoa);
        }
    }
}
