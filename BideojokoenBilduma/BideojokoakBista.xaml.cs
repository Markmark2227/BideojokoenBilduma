namespace BideojokoenBilduma;

// Bideojokoak bista: aukeratutako jokoaren hero-txartela, bilaketa, iragazkiak
// eta bideojoko guztien txartelen sareta.
public partial class BideojokoakBista : ContentView
{
    // Garatzailearen ondoko botoia sakatzean jaurtitzen da (garatzailea bidaltzen du).
    public event Action<Garatzailea>? GaratzaileaIrekitzeko;

    // Editatu botoia sakatzean jaurtitzen da (jokoa bidaltzen du).
    public event Action<Bideojokoa>? Editatzeko;

    // Generoaren iragazkia bista barrutik aldatzen denean jaurtitzen da (txapa kentzean).
    public event Action<string?>? GeneroaAldatuta;

    // Bista guztiz hasieratu den adierazten du (hasierako gertaera goiztiarrak saihesteko).
    private bool hasieratuta = false;

    // Une honetan aukeratuta dagoen jokoa.
    private Bideojokoa? aukeratutakoJokoa;

    // Aktibo dagoen genero-iragazkia (null = genero guztiak).
    private string? generoIragazkia;

    // Bista "Laster..." modua den ala ez: moduak aktibo badago, oraindik argitaratu gabeko
    // jokoak soilik erakusten dira; bestela, argitaratutakoak soilik.
    private bool lasterModua = false;

    // Laster modua aktibatu edo desaktibatzen du eta izenburuak egokitzen ditu.
    // Laster moduan gutxieneko puntuazioaren iragazkia ezkutatzen da (jokoek ez dute puntuaziorik).
    public bool LasterModua
    {
        get => lasterModua;
        set
        {
            lasterModua = value;
            IzenburuEtiketa.Text = value ? "Laster..." : "Bideojokoak";
            AtalIzenburua.Text = value ? "Datozen jokoak" : "Bilduma osoa";
            PuntuazioIragazkia.IsVisible = !value;
        }
    }

    // Eraikitzailea: bilaketa motak kargatzen ditu.
    public BideojokoakBista()
    {
        InitializeComponent();

        BilaketaMotaPicker.ItemsSource = new List<string>
        {
            "Izena", "Garatzailea", "Generoa", "Plataforma", "Denak"
        };
        BilaketaMotaPicker.SelectedIndex = 4; // "Denak" lehenetsia

        hasieratuta = true;
    }

    // Bista erakustean deitzen da. Joko bat jasotzen badu (adib. Garatzaileak bistako
    // klik bikoitzetik), iragazkiak garbitzen ditu eta joko hori aukeratzen du.
    // Gero zerrenda eguneratzen du (alta edo edizioaren aldaketak ikusteko).
    public void Erakutsi(Bideojokoa? hasierakoJokoa = null)
    {
        if (hasierakoJokoa != null)
        {
            hasieratuta = false;
            BilaketaEntry.Text = "";
            PuntuazioSlider.Value = 0;
            PuntuazioEtiketa.Text = "0";
            BilaketaMotaPicker.SelectedIndex = 4;
            hasieratuta = true;

            if (generoIragazkia != null)
            {
                generoIragazkia = null;
                GeneroTxapaEguneratu();
                GeneroaAldatuta?.Invoke(null);
            }

            aukeratutakoJokoa = hasierakoJokoa;
        }

        JokoakIragazi();
    }

    // Genero-iragazkia ezartzen du (null = kendu) eta zerrenda berriro iragazten du.
    // Ezkerreko menutik deitzen da.
    public void GeneroaEzarri(string? generoa)
    {
        generoIragazkia = generoa;
        GeneroTxapaEguneratu();
        JokoakIragazi();
    }

    // Goiko eskuineko genero-txapa erakutsi edo ezkutatzen du iragazkiaren arabera.
    private void GeneroTxapaEguneratu()
    {
        GeneroTxapa.IsVisible = generoIragazkia != null;
        GeneroTxapaTestua.Text = $"{generoIragazkia}   ✕";
    }

    // Genero-txapan klik egitean, generoaren iragazkia kentzen du.
    private void GeneroTxapa_Tapped(object sender, TappedEventArgs e)
    {
        GeneroaEzarri(null);
        GeneroaAldatuta?.Invoke(null);
    }

    // Sareta-zutabe kopurua zabaleraren arabera egokitzen du:
    // txartel bakoitzak gutxi gorabehera 210 pixeleko zabalera izango du (gutxienez 2 zutabe).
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

    // Bilaketa-testua edo bilaketa mota aldatzean zerrenda berriro iragazten du.
    private void Iragazkia_Aldatu(object sender, EventArgs e)
    {
        JokoakIragazi();
    }

    // Puntuazio-graduatzailea mugitzen ari den bitartean etiketa eguneratzen du soilik
    // (balio biribildua), zerrenda ukitu gabe. Horrela graduatzailea leun mugitzen da,
    // mugimendu bakoitzean sareta osoa birfiltratu beharrik gabe.
    private void PuntuazioSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        if (!hasieratuta) return;
        PuntuazioEtiketa.Text = Math.Round(e.NewValue).ToString();
    }

    // Erabiltzaileak graduatzailea askatzean (saguaren botoia edo ukipena), orduan
    // soilik iragazten ditu bideojokoak gutxieneko puntuazio berriarekin.
    private void PuntuazioSlider_DragCompleted(object sender, EventArgs e)
    {
        if (!hasieratuta) return;
        JokoakIragazi();
    }

    // Bilaketa-testuaren, bilaketa motaren, generoaren eta gutxieneko puntuazioaren arabera
    // bideojokoak iragazten ditu eta txartelen sareta eguneratzen du.
    // Aurrez aukeratutako jokoa emaitzetan badago, aukeratuta mantentzen du;
    // bestela, emaitzetako lehenengoa aukeratzen du.
    private void JokoakIragazi()
    {
        if (!hasieratuta) return;

        string testua = (BilaketaEntry.Text ?? "").Trim();
        string mota = BilaketaMotaPicker.SelectedItem as string ?? "Denak";
        double gutxienekoa = lasterModua ? 0 : Math.Round(PuntuazioSlider.Value);

        List<Bideojokoa> emaitza = DatuMotorra.Bideojokoak
            .Where(j => j.Argitaratuta != lasterModua
                        && j.Puntuazioa >= gutxienekoa
                        && (generoIragazkia == null || j.Generoa == generoIragazkia)
                        && TestuarekinBat(j, testua, mota))
            .ToList();

        string kopurua = emaitza.Count == 1 ? "1 joko" : $"{emaitza.Count} joko";
        JokoKopuruaEtiketa.Text = lasterModua ? $"{kopurua} · oraindik argitaratu gabe" : kopurua;

        // ItemsSource aldatzean aukeraketa ezabatzen da; lehenago gorde behar dugu.
        Bideojokoa? berreskuratzekoa = aukeratutakoJokoa;
        JokoakCollectionView.ItemsSource = emaitza;

        aukeratutakoJokoa = (berreskuratzekoa != null && emaitza.Contains(berreskuratzekoa))
            ? berreskuratzekoa
            : emaitza.FirstOrDefault();

        JokoakCollectionView.SelectedItem = aukeratutakoJokoa;
        if (aukeratutakoJokoa != null)
        {
            JokoakCollectionView.ScrollTo(aukeratutakoJokoa, position: ScrollToPosition.MakeVisible, animate: false);
        }

        XehetasunakEguneratu(aukeratutakoJokoa);
    }

    // Joko bat bilaketa-testuarekin eta aukeratutako bilaketa motarekin bat datorren
    // ala ez erabakitzen du. Testua hutsik badago, joko guztiak onartzen dira.
    private bool TestuarekinBat(Bideojokoa jokoa, string testua, string mota)
    {
        if (testua.Length == 0) return true;

        StringComparison konparazioa = StringComparison.CurrentCultureIgnoreCase;

        return mota switch
        {
            "Izena" => jokoa.Izena.Contains(testua, konparazioa),
            "Garatzailea" => jokoa.Garatzailea.Izena.Contains(testua, konparazioa),
            "Generoa" => jokoa.Generoa.Contains(testua, konparazioa),
            "Plataforma" => jokoa.Plataformak.Any(p => p.Contains(testua, konparazioa)),
            // "Denak": eremu guztien artean bilatzen du
            _ => jokoa.Izena.Contains(testua, konparazioa)
                 || jokoa.Garatzailea.Izena.Contains(testua, konparazioa)
                 || jokoa.Generoa.Contains(testua, konparazioa)
                 || jokoa.Plataformak.Any(p => p.Contains(testua, konparazioa))
        };
    }

    // Sareta aldatzean joko bat aukeratzen denean, bere informazioa erakusten du.
    // Aukeraketa hutsa (zerrenda berrezartzean sortzen dena) ez da kontuan hartzen,
    // JokoakIragazi metodoak berak kudeatzen baitu.
    private void JokoakCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Bideojokoa? berria = e.CurrentSelection.FirstOrDefault() as Bideojokoa;
        if (berria == null) return;

        aukeratutakoJokoa = berria;
        XehetasunakEguneratu(aukeratutakoJokoa);
    }

    // Jokoaren datuak hero-txartelean idazten ditu. Jokorik ez badago (null),
    // txartela ezkutatzen du.
    private void XehetasunakEguneratu(Bideojokoa? jokoa)
    {
        HeroTxartela.IsVisible = jokoa != null;
        if (jokoa == null) return;

        AzalaIrudia.Source = string.IsNullOrWhiteSpace(jokoa.Azala) ? null : ImageSource.FromFile(jokoa.Azala);
        HeroGeneroa.Text = jokoa.Argitaratuta ? jokoa.Generoa.ToUpper() : $"{jokoa.Generoa.ToUpper()}  ·  LASTER";
        IzenaEtiketa.Text = jokoa.Izena;
        GaratzaileaEtiketa.Text = jokoa.Garatzailea.Izena;
        DataEtiketa.Text = jokoa.ArgitalpenData.ToString("yyyy-MM-dd");
        PrezioaEtiketa.Text = jokoa.PrezioTestua;
        PuntuazioaEtiketa.Text = jokoa.Argitaratuta ? $"★ {jokoa.Puntuazioa:0.0} / 10" : "—";
        PuntuazioaEtiketa.TextColor = jokoa.PuntuazioKolorea;
        PlataformaEtiketa.Text = jokoa.PlataformenTestua;
    }

    // Garatzailearen ondoko botoia: Garatzaileak bista irekitzeko eskatzen du,
    // jokoaren garatzailea aukeratuta dagoela.
    private void GaratzaileaBotoia_Clicked(object sender, EventArgs e)
    {
        if (aukeratutakoJokoa == null) return;
        GaratzaileaIrekitzeko?.Invoke(aukeratutakoJokoa.Garatzailea);
    }

    // Aukeratutako jokoa editatzeko formularioa irekitzeko eskatzen du.
    private void EditatuBotoia_Clicked(object sender, EventArgs e)
    {
        if (aukeratutakoJokoa == null) return;
        Editatzeko?.Invoke(aukeratutakoJokoa);
    }
}
