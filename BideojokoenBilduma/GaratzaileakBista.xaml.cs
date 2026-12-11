namespace BideojokoenBilduma;

/// <summary>
/// Garatzaileak bista: goian garatzaileen zerrenda horizontala; garatzaile bat aukeratzean
/// bere datuak eta garatutako jokoak erakusten ditu.
/// </summary>
public partial class GaratzaileakBista : ContentView
{
    // Aplikazioa Android plataforman exekutatzen ari den detektatzen du.
    private static bool DaAndroid => DeviceInfo.Current.Platform == DevicePlatform.Android;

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
        // Android-erako egokitzapenak hasieran aplikatzen dira zerrenda bete aurretik.
        AndroidDiseinuaEzarri();
        GaratzaileZerrenda.ItemsSource = DatuMotorra.Garatzaileak;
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
    /// Android-erako garatzaile-txartelaren DataTemplate-a sortzen du:
    /// ezkerrean hasierakoarekin avatar biribila eta eskuinean izena eta herrialdea.
    /// </summary>
    /// <returns>Garatzaileen zerrendarako DataTemplate-a.</returns>
    private DataTemplate AndroidGaratzaileTxantiloiaSortu()
    {
        // Gaiaren koloreak behin lortzen dira txartelak sortzean.
        Color azentua = Kolorea("Azentua", Colors.MediumPurple);
        Color txartela = Kolorea("Txartela", Colors.Black);
        Color ertza = Kolorea("Ertza", Colors.Gray);
        Color testuNagusia = Kolorea("TestuNagusia", Colors.White);
        Color testuBigarrena = Kolorea("TestuBigarrena", Colors.LightGray);

        return new DataTemplate(() =>
        {
            // Garatzailearen hasierako letra avatar biribilaren erdian.
            Label hasierakoa = new()
            {
                FontSize = 15,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            hasierakoa.SetBinding(Label.TextProperty, nameof(Garatzailea.Hasierakoa));

            // 36x36 avatar biribila (CornerRadius = 18) garatzailearen hasierakoarekin.
            Border avatarra = new()
            {
                WidthRequest = 36,
                HeightRequest = 36,
                Padding = 0,
                StrokeThickness = 0,
                BackgroundColor = azentua,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(18) },
                Content = hasierakoa
            };

            // Garatzailearen izena eta herrialdea lerro bakarrean moztuta.
            Label izena = new()
            {
                FontAttributes = FontAttributes.Bold,
                FontSize = 14,
                MaxLines = 1,
                LineBreakMode = LineBreakMode.TailTruncation,
                TextColor = testuNagusia
            };
            izena.SetBinding(Label.TextProperty, nameof(Garatzailea.Izena));

            Label herrialdea = new()
            {
                FontSize = 12,
                MaxLines = 1,
                LineBreakMode = LineBreakMode.TailTruncation,
                TextColor = testuBigarrena
            };
            herrialdea.SetBinding(Label.TextProperty, nameof(Garatzailea.Herrialdea));

            // Testu-bloke bertikala izena eta herrialdea elkarren gainean kokatzeko.
            VerticalStackLayout testuak = new()
            {
                Spacing = 1,
                VerticalOptions = LayoutOptions.Center,
                Children = { izena, herrialdea }
            };

            // Bi zutabeko saretak avatarra eta testuak lerrokatzen ditu txartelaren barruan.
            Grid edukia = new()
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star)
                },
                ColumnSpacing = 10,
                Padding = new Thickness(12, 9),
                VerticalOptions = LayoutOptions.Center
            };
            edukia.Add(avatarra, 0, 0);
            edukia.Add(testuak, 1, 0);

            // Kanpoko ertz biribildua garatzailearen txartelari itxura emateko.
            return new Border
            {
                Padding = 0,
                StrokeThickness = 1,
                Stroke = ertza,
                BackgroundColor = txartela,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(14) },
                Content = edukia
            };
        });
    }

    /// <summary>
    /// Android-erako joko-txartel trinkoa sortzen du: ezkerrean azala karratua
    /// eta eskuinean izena eta azpititulua.
    /// </summary>
    /// <returns>Garatzaileak garatutako jokoen zerrendarako DataTemplate-a.</returns>
    private DataTemplate AndroidJokoTxantiloiaSortu()
    {
        // Txartelaren eta testuen koloreak gaiaren baliabideetatik hartzen dira.
        Color txartelaArgia = Kolorea("TxartelaArgia", Colors.DarkSlateGray);
        Color txartela = Kolorea("Txartela", Colors.Black);
        Color ertza = Kolorea("Ertza", Colors.Gray);
        Color testuNagusia = Kolorea("TestuNagusia", Colors.White);
        Color testuBigarrena = Kolorea("TestuBigarrena", Colors.LightGray);

        return new DataTemplate(() =>
        {
            // Jokoaren azala 52x52 marko biribilduan.
            Image irudia = new()
            {
                WidthRequest = 52,
                HeightRequest = 52,
                Aspect = Aspect.AspectFill,
                BackgroundColor = txartelaArgia
            };
            irudia.SetBinding(Image.SourceProperty, nameof(Bideojokoa.Azala));

            Border irudiMarkoa = new()
            {
                WidthRequest = 52,
                HeightRequest = 52,
                Padding = 0,
                StrokeThickness = 0,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) },
                Content = irudia
            };

            // Jokoaren izena eta azpititulua (generoa eta urtea) lerro bakarrean moztuta.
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

            // Izenburua eta azpititulua bertikalki pilatuta, erdian lerrokatuta.
            VerticalStackLayout testuak = new()
            {
                Spacing = 2,
                VerticalOptions = LayoutOptions.Center,
                Children = { izena, azpititulua }
            };

            // Bi zutabeko antolamendua: ezkerrean azala eta eskuinean (* zabalera) testuak.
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

            // Jokoaren txartelaren marko biribildua.
            Border txartelaBidea = new()
            {
                Padding = 0,
                StrokeThickness = 1,
                Stroke = ertza,
                BackgroundColor = txartela,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(14) },
                Content = edukia
            };

            // Mugikorrean ukitu bakarrarekin edo bikoitzarekin erraz irekitzeko.
            TapGestureRecognizer sakatuta = new();
            sakatuta.Tapped += Jokoa_KlikBikoitza;
            txartelaBidea.GestureRecognizers.Add(sakatuta);

            return txartelaBidea;
        });
    }

    /// <summary>
    /// Android plataforman soilik aplikatzen ditu marjinak, letra-tamainak,
    /// zutabe bakarreko saretak eta mugikorreko txantiloiak.
    /// </summary>
    private void AndroidDiseinuaEzarri()
    {
        // Mahaigainean (Windows) XAML-eko jatorrizko diseinua mantentzen da.
        if (!DaAndroid) return;

        // Bistaren kanpoko marjinak eta goiburuko testuen tamainak doitu.
        NagusiGrid.Padding = new Thickness(14, 14, 14, 0);
        NagusiGrid.RowSpacing = 10;

        IzenburuEtiketa.FontSize = 24;
        AzpitituluEtiketa.FontSize = 12;

        // Garatzaileen zerrendari leku zabalagoa ematen zaio mugikorrean errazago arakatzeko.
        if (GaratzaileZerrenda.ItemsLayout is GridItemsLayout garatzaileSareta)
        {
            garatzaileSareta.Span = 1;
            garatzaileSareta.HorizontalItemSpacing = 6;
            garatzaileSareta.VerticalItemSpacing = 6;
        }
        GaratzaileZerrenda.MaximumHeightRequest = 305;
        GaratzaileZerrenda.ItemTemplate = AndroidGaratzaileTxantiloiaSortu();

        // Xehetasun-txartelaren neurriak pantaila estuetara egokitzen dira.
        XehetasunTxartela.Padding = new Thickness(14, 14);
        XehetasunGrid.ColumnSpacing = 10;
        AvatarMarkoa.WidthRequest = 48;
        AvatarMarkoa.HeightRequest = 48;
        AvatarEtiketa.FontSize = 20;
        XehetasunDatuAldea.Spacing = 6;
        IzenaEtiketa.FontSize = 20;
        DatuGaratzaileaLayout.Spacing = 10;
        HerrialdeaEtiketa.FontSize = 13;
        UrteaEtiketa.FontSize = 13;
        JokoKopuruaEtiketa.FontSize = 13;

        // Ukipen-interakzioari egokitutako argibidea erakusten da Android-en.
        KlikLaguntzaEtiketa.Text = "sakatu: jokoa ireki";

        // Garatutako jokoen sareta zutabe bakarrera pasatzen da Android-en.
        if (JokoZerrenda.ItemsLayout is GridItemsLayout jokoSareta)
        {
            jokoSareta.Span = 1;
            jokoSareta.HorizontalItemSpacing = 8;
            jokoSareta.VerticalItemSpacing = 8;
        }
        JokoZerrenda.ItemTemplate = AndroidJokoTxantiloiaSortu();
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

        // Lehentasuna: parametroan jasotakoa -> aurretik hautatutakoa -> zerrendako lehena.
        Garatzailea? helburua = garatzailea
                                ?? aukeratutakoGaratzailea
                                ?? DatuMotorra.Garatzaileak.FirstOrDefault();

        // Hautapena eta xehetasun-panela sinkronizatuta mantentzen dira.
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
        // Zerrendak benetako zabalera baliozkoa duenean soilik kalkulatzen da zutabe kopurua.
        if (JokoZerrenda.Width > 0 && JokoZerrenda.ItemsLayout is GridItemsLayout diseinua)
        {
            // Android-en beti zutabe bakarra; mahaigainean zabaleraren arabera kalkulatzen da.
            int zutabeak = DaAndroid ? 1 : Math.Max(2, (int)(JokoZerrenda.Width / TxartelZabalera));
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
        // Saretaren zabalera erabilgarria neurtu ondoren egokitzen da zutabe-kopurua.
        if (GaratzaileZerrenda.Width > 0 && GaratzaileZerrenda.ItemsLayout is GridItemsLayout diseinua)
        {
            // Android-en zutabe bakarra erabiltzen da; mahaigainean zabaleraren arabera doituta.
            int zutabeak = DaAndroid ? 1 : Math.Max(2, (int)(GaratzaileZerrenda.Width / GaratzaileTxartelZabalera));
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
        // Hautatutako lehen elementua Garatzailea motakoa bada, xehetasunak eguneratzen dira.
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

        // Garatzaileak sortutako jokoak eskuratu eta xehetasun-eremu guztiak eguneratzen dira.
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
        // Webgunea URI absolutu baliozko gisa parseatu bada bakarrik irekitzen da nabigatzailean.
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
        // Sakatutako elementuaren BindingContext-etik jokoa atera eta orri nagusiari jakinarazten zaio.
        if (igorlea is BindableObject elementua && elementua.BindingContext is Bideojokoa jokoa)
        {
            JokoaIrekitzeko?.Invoke(jokoa);
        }
    }
}
