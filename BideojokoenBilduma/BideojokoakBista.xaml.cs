namespace BideojokoenBilduma;

/// <summary>
/// Bideojokoak bista: aukeratutako jokoaren txartel nabarmena, bilaketa, iragazkiak
/// eta bideojokoen txartelen sareta. Bista bera bi aldiz erabiltzen da orri nagusian:
/// argitaratutako jokoentzat (Bideojokoak) eta argitaratu gabeentzat (Laster..., LasterModua aktibo).
/// </summary>
public partial class BideojokoakBista : ContentView
{
    // Aplikazioa Android plataforman exekutatzen ari den egiaztatzen du.
    private static bool DaAndroid => DeviceInfo.Current.Platform == DevicePlatform.Android;

    /// <summary>Garatzailearen ondoko botoia sakatzean jaurtitzen da (jokoaren garatzailea bidaltzen du).</summary>
    public event Action<Garatzailea>? GaratzaileaIrekitzeko;

    /// <summary>Editatu botoia sakatzean jaurtitzen da (aukeratutako jokoa bidaltzen du).</summary>
    public event Action<Bideojokoa>? Editatzeko;

    /// <summary>Ezabatu botoia sakatzean jaurtitzen da (ezabatu beharreko jokoa bidaltzen du).</summary>
    public event Action<Bideojokoa>? Ezabatzeko;

    /// <summary>Genero-iragazkia bista barrutik aldatzen denean jaurtitzen da (txapa kentzean), menua eguneratzeko.</summary>
    public event Action<string?>? GeneroaAldatuta;

    /// <summary>Bilaketa moten aukerak; azkena ("Denak") eremu guztietan bilatzen du.</summary>
    private static readonly List<string> BilaketaMotak = new() { "Izena", "Garatzailea", "Generoa", "Plataforma", "Denak" };

    /// <summary>"Denak" bilaketa motaren posizioa BilaketaMotak zerrendan (lehenetsitako aukera).</summary>
    private const int DenakIndizea = 4;

    /// <summary>Saretako txartel bakoitzak gutxi gorabehera izango duen zabalera (pixeletan).</summary>
    private const double TxartelZabalera = 210;

    /// <summary>Bista guztiz hasieratu den adierazten du (hasierako gertaera goiztiarrak saihesteko).</summary>
    private bool hasieratuta = false;

    /// <summary>Une honetan aukeratuta dagoen jokoa (txartel nabarmenean erakusten dena).</summary>
    private Bideojokoa? aukeratutakoJokoa;

    /// <summary>Aktibo dagoen genero-iragazkia (null = genero guztiak).</summary>
    private string? generoIragazkia;

    /// <summary>
    /// Bista "Laster..." moduan dagoen ala ez: aktibo badago, oraindik argitaratu gabeko
    /// jokoak soilik erakusten dira; bestela, argitaratutakoak soilik.
    /// </summary>
    private bool lasterModua = false;

    /// <summary>
    /// Laster modua aktibatu edo desaktibatzen du (XAML-etik ezartzen da) eta izenburuak egokitzen ditu.
    /// Laster moduan gutxieneko puntuazioaren iragazkia ezkutatzen da, jokoek ez baitute puntuaziorik.
    /// </summary>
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

    /// <summary>
    /// Eraikitzailea: bilaketa moten hautatzailea betetzen du eta "Denak" aukeratzen du.
    /// </summary>
    public BideojokoakBista()
    {
        InitializeComponent();

        // Android-erako diseinu-doikuntzak eraikitzean aplikatzen dira.
        AndroidDiseinuaEzarri();

        BilaketaMotaHautatzailea.ItemsSource = BilaketaMotak;
        BilaketaMotaHautatzailea.SelectedIndex = DenakIndizea;

        hasieratuta = true;
    }

    /// <summary>
    /// Aplikazioaren baliabideetatik kolore bat bilatzen du gakoaren arabera;
    /// aurkitzen ez bada, lehenetsitako kolorea itzultzen du.
    /// </summary>
    /// <param name="gakoa">Baliabide-hiztegiko kolore-gakoa.</param>
    /// <param name="lehenetsia">Gakoa existitzen ez bada erabiliko den kolorea.</param>
    /// <returns>Aurkitutako Color objektua edo lehenetsitako kolorea.</returns>
    private static Color Kolorea(string gakoa, Color lehenetsia)
    {
        if (Application.Current != null
            && Application.Current.Resources.TryGetValue(gakoa, out object? balioa)
            && balioa is Color kolorea)
        {
            return kolorea;
        }
        return lehenetsia;
    }

    /// <summary>
    /// Android-erako zerrenda-txantiloia sortzen du: ezkerrean 56x56 azala
    /// eta eskuinean jokoaren izena eta azpititulua.
    /// </summary>
    /// <returns>Bideojokoen zerrendarako DataTemplate-a.</returns>
    private DataTemplate AndroidZerrendaTxantiloiaSortu()
    {
        // Gaiaren koloreak behin lortzen dira txartelen DataTemplate-a eraikitzean.
        Color txartelaArgia = Kolorea("TxartelaArgia", Colors.DarkSlateGray);
        Color txartelaKolorea = Kolorea("Txartela", Colors.Black);
        Color ertzaKolorea = Kolorea("Ertza", Colors.Gray);
        Color testuNagusia = Kolorea("TestuNagusia", Colors.White);
        Color testuBigarrena = Kolorea("TestuBigarrena", Colors.LightGray);

        return new DataTemplate(() =>
        {
            // Jokoaren azala 56x56 marko biribilduan.
            Image irudia = new()
            {
                WidthRequest = 56,
                HeightRequest = 56,
                Aspect = Aspect.AspectFill,
                BackgroundColor = txartelaArgia
            };
            irudia.SetBinding(Image.SourceProperty, nameof(Bideojokoa.Azala));

            Border irudiMarkoa = new()
            {
                WidthRequest = 56,
                HeightRequest = 56,
                Padding = 0,
                StrokeThickness = 0,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) },
                Content = irudia
            };

            // Izena eta azpititulua lerro bakarrean moztuta, txartelaren altuera kontrolatzeko.
            Label izena = new()
            {
                FontAttributes = FontAttributes.Bold,
                FontSize = 14,
                MaxLines = 1,
                LineBreakMode = LineBreakMode.TailTruncation,
                TextColor = testuNagusia
            };
            izena.SetBinding(Label.TextProperty, nameof(Bideojokoa.Izena));

            Label azpititulua = new()
            {
                FontSize = 12,
                MaxLines = 1,
                LineBreakMode = LineBreakMode.TailTruncation,
                TextColor = testuBigarrena
            };
            azpititulua.SetBinding(Label.TextProperty, nameof(Bideojokoa.Azpititulua));

            VerticalStackLayout testuak = new()
            {
                Spacing = 2,
                VerticalOptions = LayoutOptions.Center,
                Children = { izena, azpititulua }
            };

            // Bi zutabeko saretak azala eta testuak lerrokatzen ditu txartelaren barruan.
            Grid edukia = new()
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star)
                },
                ColumnSpacing = 12,
                Padding = new Thickness(10, 8)
            };
            edukia.Add(irudiMarkoa, 0, 0);
            edukia.Add(testuak, 1, 0);

            return new Border
            {
                Padding = 0,
                StrokeThickness = 1,
                Stroke = ertzaKolorea,
                BackgroundColor = txartelaKolorea,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(14) },
                Content = edukia
            };
        });
    }

    /// <summary>
    /// Android plataforman soilik aplikatzen ditu marjinak, letra-tamainak,
    /// txartel nabarmenaren antolamendu bertikala eta zutabe bakarreko zerrenda.
    /// </summary>
    private void AndroidDiseinuaEzarri()
    {
        // Mahaigainean (Windows) XAML-eko jatorrizko diseinua mantentzen da.
        if (!DaAndroid) return;

        // Goiburuaren eta bilaketa-barren neurriak pantaila estuetara egokitu.
        NagusiGrid.Padding = new Thickness(14, 14, 14, 0);
        NagusiGrid.RowSpacing = 10;

        IzenburuEtiketa.FontSize = 24;
        BilaketaGrid.ColumnDefinitions[1].Width = new GridLength(120);
        BilaketaSarrera.FontSize = 13;
        BilaketaMotaHautatzailea.FontSize = 13;
        PuntuazioIzenaEtiketa.FontSize = 12;

        // Mugikorrean txartel nabarmena bertikalean pilatzen da testu eta botoi guztiak ondo kabitzeko.
        NabarmenTxartela.HeightRequest = -1;
        NabarmenGrid.ColumnDefinitions.Clear();
        NabarmenGrid.RowDefinitions.Clear();
        NabarmenGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        NabarmenGrid.RowDefinitions.Add(new RowDefinition(new GridLength(175)));

        // 0. errenkadan testuak/botoiak eta 1. errenkadan azal-irudia kokatzen dira.
        Grid.SetColumn(NabarmenTestuAldea, 0);
        Grid.SetRow(NabarmenTestuAldea, 0);
        NabarmenTestuAldea.Padding = new Thickness(16, 14, 16, 14);
        NabarmenTestuAldea.Spacing = 6;
        IzenaEtiketa.FontSize = 20;
        DatuLaburrakLayout.Spacing = 14;

        Grid.SetColumn(AzalaIrudia, 0);
        Grid.SetRow(AzalaIrudia, 1);

        // Jokoen zerrenda zutabe bakarrera pasatzen da Android-en.
        if (JokoZerrenda.ItemsLayout is GridItemsLayout diseinua)
        {
            diseinua.Span = 1;
            diseinua.HorizontalItemSpacing = 8;
            diseinua.VerticalItemSpacing = 8;
        }

        JokoZerrenda.ItemTemplate = AndroidZerrendaTxantiloiaSortu();
    }

    /// <summary>
    /// Bista erakustean deitzen da. Joko bat jasotzen badu (adib. Garatzaileak bistako
    /// klik bikoitzetik), iragazki guztiak garbitzen ditu eta joko hori aukeratzen du.
    /// Azkenik zerrenda eguneratzen du (alta edo edizioaren aldaketak ikusteko).
    /// </summary>
    /// <param name="hasierakoJokoa">Aukeratuta agertu behar den jokoa (null = aurrekoa mantendu).</param>
    public void Erakutsi(Bideojokoa? hasierakoJokoa = null)
    {
        if (hasierakoJokoa != null)
        {
            // Iragazkiak garbitzean gertaerak jaurtitzen dira; bitartean ez dugu iragazi nahi.
            hasieratuta = false;
            BilaketaSarrera.Text = "";
            PuntuazioGraduatzailea.Value = 0;
            PuntuazioEtiketa.Text = "0";
            BilaketaMotaHautatzailea.SelectedIndex = DenakIndizea;
            hasieratuta = true;

            // Genero-iragazkia aktibo bazegoen, kendu eta menuari abisatu.
            if (generoIragazkia != null)
            {
                generoIragazkia = null;
                GeneroTxapaEguneratu();
                GeneroaAldatuta?.Invoke(null);
            }

            // Eskatutako jokoa hautatuta geratuko da emaitzetan badago.
            aukeratutakoJokoa = hasierakoJokoa;
        }

        JokoakIragazi();
    }

    /// <summary>
    /// Genero-iragazkia ezartzen du eta zerrenda berriro iragazten du. Ezkerreko menutik deitzen da.
    /// </summary>
    /// <param name="generoa">Iragazteko generoa (null = iragazkia kendu).</param>
    public void GeneroaEzarri(string? generoa)
    {
        generoIragazkia = generoa;
        GeneroTxapaEguneratu();
        JokoakIragazi();
    }

    /// <summary>
    /// Goiko eskuineko genero-txapa erakutsi edo ezkutatzen du iragazkiaren arabera.
    /// </summary>
    private void GeneroTxapaEguneratu()
    {
        GeneroTxapa.IsVisible = generoIragazkia != null;
        GeneroTxapaTestua.Text = $"{generoIragazkia}   ✕";
    }

    /// <summary>
    /// Genero-txapan klik egitean, generoaren iragazkia kentzen du eta menuari abisatzen dio.
    /// </summary>
    /// <param name="igorlea">Sakatutako txapa.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void GeneroTxapa_Sakatuta(object igorlea, TappedEventArgs e)
    {
        GeneroaEzarri(null);
        GeneroaAldatuta?.Invoke(null);
    }

    /// <summary>
    /// Sareta-zutabe kopurua zabaleraren arabera egokitzen du: txartel bakoitzak
    /// TxartelZabalera pixel inguru izango ditu, eta gutxienez 2 zutabe egongo dira.
    /// </summary>
    /// <param name="igorlea">Tamaina aldatu duen zerrenda.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void JokoZerrenda_TamainaAldatuta(object igorlea, EventArgs e)
    {
        if (JokoZerrenda.Width > 0 && JokoZerrenda.ItemsLayout is GridItemsLayout diseinua)
        {
            // Android-en beti zutabe bakarra mantentzen da; mahaigainean zabaleraren arabera kalkulatzen da.
            int zutabeak = DaAndroid ? 1 : Math.Max(2, (int)(JokoZerrenda.Width / TxartelZabalera));

            // Zutabe kopurua aldatu bada bakarrik eguneratzen da (sareta alferrik ez marrazteko).
            if (diseinua.Span != zutabeak)
            {
                diseinua.Span = zutabeak;
            }
        }
    }

    /// <summary>
    /// Bilaketa-testua edo bilaketa mota aldatzean zerrenda berriro iragazten du.
    /// </summary>
    /// <param name="igorlea">Aldatu den kontrola (sarrera edo hautatzailea).</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void Iragazkia_Aldatu(object igorlea, EventArgs e)
    {
        JokoakIragazi();
    }

    /// <summary>
    /// Puntuazio-graduatzailea mugitzen ari den bitartean etiketa eguneratzen du soilik
    /// (balio biribildua), zerrenda ukitu gabe. Horrela graduatzailea leun mugitzen da,
    /// mugimendu bakoitzean sareta osoa berriro iragazi beharrik gabe.
    /// </summary>
    /// <param name="igorlea">Puntuazio-graduatzailea.</param>
    /// <param name="e">Balio zaharra eta berria.</param>
    private void PuntuazioGraduatzailea_BalioaAldatuta(object igorlea, ValueChangedEventArgs e)
    {
        if (!hasieratuta) return;
        PuntuazioEtiketa.Text = Math.Round(e.NewValue).ToString();
    }

    /// <summary>
    /// Erabiltzaileak graduatzailea askatzean (saguaren botoia edo ukipena), orduan
    /// soilik iragazten ditu bideojokoak gutxieneko puntuazio berriarekin.
    /// </summary>
    /// <param name="igorlea">Puntuazio-graduatzailea.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void PuntuazioGraduatzailea_ArrastatzeaAmaituta(object igorlea, EventArgs e)
    {
        if (!hasieratuta) return;
        JokoakIragazi();
    }

    /// <summary>
    /// Bilaketa-testuaren, bilaketa motaren, generoaren eta gutxieneko puntuazioaren arabera
    /// bideojokoak iragazten ditu eta txartelen sareta eguneratzen du.
    /// Aurrez aukeratutako jokoa emaitzetan badago, aukeratuta mantentzen du;
    /// bestela, emaitzetako lehenengoa aukeratzen du.
    /// </summary>
    private void JokoakIragazi()
    {
        if (!hasieratuta) return;

        string testua = (BilaketaSarrera.Text ?? "").Trim();
        string mota = BilaketaMotaHautatzailea.SelectedItem as string ?? "Denak";

        // Laster moduan ez dago puntuazio-iragazkirik (gutxienekoa 0).
        double gutxienekoa = lasterModua ? 0 : Math.Round(PuntuazioGraduatzailea.Value);

        // Baldintza guztiak betetzen dituzten jokoak: atal egokikoak (argitaratuak edo ez),
        // gutxieneko puntuazioa dutenak, genero egokikoak eta bilaketarekin bat datozenak.
        List<Bideojokoa> emaitza = DatuMotorra.Bideojokoak
            .Where(j => j.Argitaratuta != lasterModua
                        && j.Puntuazioa >= gutxienekoa
                        && (generoIragazkia == null || j.Generoa == generoIragazkia)
                        && TestuarekinBat(j, testua, mota))
            .ToList();

        string kopurua = $"{emaitza.Count} joko";
        JokoKopuruaEtiketa.Text = lasterModua ? $"{kopurua} · oraindik argitaratu gabe" : kopurua;

        // ItemsSource aldatzean aukeraketa ezabatzen da; horregatik lehenago gordetzen dugu.
        Bideojokoa? berreskuratzekoa = aukeratutakoJokoa;
        JokoZerrenda.ItemsSource = emaitza;

        aukeratutakoJokoa = (berreskuratzekoa != null && emaitza.Contains(berreskuratzekoa))
            ? berreskuratzekoa
            : emaitza.FirstOrDefault();

        // Aukeratutako jokoa saretan markatu eta ikusgai egon dadin korritu.
        JokoZerrenda.SelectedItem = aukeratutakoJokoa;
        if (aukeratutakoJokoa != null)
        {
            JokoZerrenda.ScrollTo(aukeratutakoJokoa, position: ScrollToPosition.MakeVisible, animate: false);
        }

        XehetasunakEguneratu(aukeratutakoJokoa);
    }

    /// <summary>
    /// Joko bat bilaketa-testuarekin eta aukeratutako bilaketa motarekin bat datorren erabakitzen du.
    /// Bilaketak ez ditu maiuskulak eta minuskulak bereizten.
    /// </summary>
    /// <param name="jokoa">Aztertu beharreko jokoa.</param>
    /// <param name="testua">Bilatu beharreko testua (hutsik egon daiteke).</param>
    /// <param name="mota">Bilaketa mota: "Izena", "Garatzailea", "Generoa", "Plataforma" edo "Denak".</param>
    /// <returns>True jokoa bilaketarekin bat badator edo testua hutsik badago; bestela, false.</returns>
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

    /// <summary>
    /// Saretan joko bat aukeratzen denean, bere informazioa txartel nabarmenean erakusten du.
    /// Aukeraketa hutsa (zerrenda berrezartzean sortzen dena) ez da kontuan hartzen,
    /// JokoakIragazi metodoak berak kudeatzen baitu.
    /// </summary>
    /// <param name="igorlea">Jokoen zerrenda.</param>
    /// <param name="e">Aukeraketa berria eta aurrekoa.</param>
    private void JokoZerrenda_AukeraketaAldatuta(object igorlea, SelectionChangedEventArgs e)
    {
        // Hautatutako lehen jokoa baliozkoa bada, erreferentzia eta xehetasunak eguneratzen dira.
        Bideojokoa? berria = e.CurrentSelection.FirstOrDefault() as Bideojokoa;
        if (berria == null) return;

        aukeratutakoJokoa = berria;
        XehetasunakEguneratu(aukeratutakoJokoa);
    }

    /// <summary>
    /// Jokoaren datuak txartel nabarmenean idazten ditu. Jokorik ez badago, txartela ezkutatzen du.
    /// </summary>
    /// <param name="jokoa">Erakutsi beharreko jokoa (null = txartela ezkutatu).</param>
    private void XehetasunakEguneratu(Bideojokoa? jokoa)
    {
        NabarmenTxartela.IsVisible = jokoa != null;
        if (jokoa == null) return;

        // Azal-irudia eta oinarrizko datu guztiak txartel nabarmenean kargatzen dira.
        AzalaIrudia.Source = string.IsNullOrWhiteSpace(jokoa.Azala) ? null : ImageSource.FromFile(jokoa.Azala);
        NabarmenGeneroa.Text = jokoa.Argitaratuta ? jokoa.Generoa.ToUpper() : $"{jokoa.Generoa.ToUpper()}  ·  LASTER";
        IzenaEtiketa.Text = jokoa.Izena;
        GaratzaileaEtiketa.Text = jokoa.Garatzailea.Izena;
        DataEtiketa.Text = jokoa.ArgitalpenData.ToString("yyyy-MM-dd");
        PrezioaEtiketa.Text = jokoa.PrezioTestua;

        // Puntuatu gabeko jokoetan "—" erakusten da, izarrik gabe.
        PuntuazioaEtiketa.Text = jokoa.Puntuatuta ? $"★ {jokoa.Puntuazioa:0.0} / 10" : "—";
        PuntuazioaEtiketa.TextColor = jokoa.PuntuazioKolorea;
        PlataformaEtiketa.Text = jokoa.PlataformenTestua;
    }

    /// <summary>
    /// Garatzailearen ondoko botoia: Garatzaileak bista irekitzeko eskatzen dio orri nagusiari,
    /// jokoaren garatzailea aukeratuta dagoela.
    /// </summary>
    /// <param name="igorlea">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void GaratzaileaBotoia_Klik(object igorlea, EventArgs e)
    {
        if (aukeratutakoJokoa == null) return;
        // Orri nagusiari jakinarazten zaio aukeratutako jokoaren garatzailea ireki dezan.
        GaratzaileaIrekitzeko?.Invoke(aukeratutakoJokoa.Garatzailea);
    }

    /// <summary>
    /// Editatu botoia: aukeratutako jokoa editatzeko formularioa irekitzeko eskatzen dio orri nagusiari.
    /// </summary>
    /// <param name="igorlea">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void EditatuBotoia_Klik(object igorlea, EventArgs e)
    {
        if (aukeratutakoJokoa == null) return;
        // Edizio-formularioa irekitzeko eskaera bidaltzen da uneko jokoarekin.
        Editatzeko?.Invoke(aukeratutakoJokoa);
    }

    /// <summary>
    /// Ezabatu botoia: aukeratutako jokoa ezabatzeko eskatzen dio orri nagusiari.
    /// Baieztapen-mezua eta ezabaketa bera orri nagusiak egiten ditu.
    /// </summary>
    /// <param name="igorlea">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void EzabatuBotoia_Klik(object igorlea, EventArgs e)
    {
        if (aukeratutakoJokoa == null) return;
        // Ezabaketa-fluxua orri nagusian kudeatzen da baieztapen-elkarrizketarekin.
        Ezabatzeko?.Invoke(aukeratutakoJokoa);
    }
}
