namespace BideojokoenBilduma;

/// <summary>
/// Garatzaileak bista: goian garatzaileen zerrenda horizontala; garatzaile bat aukeratzean
/// bere datuak eta garatutako jokoak erakusten ditu.
/// </summary>
public partial class GaratzaileakBista : ContentView
{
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
        AndroidDiseinuaEzarri();
        GaratzaileZerrenda.ItemsSource = DatuMotorra.Garatzaileak;
    }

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

    private DataTemplate AndroidGaratzaileTxantiloiaSortu()
    {
        Color azentua = Kolorea("Azentua", Colors.MediumPurple);
        Color txartela = Kolorea("Txartela", Colors.Black);
        Color ertza = Kolorea("Ertza", Colors.Gray);
        Color testuNagusia = Kolorea("TestuNagusia", Colors.White);
        Color testuBigarrena = Kolorea("TestuBigarrena", Colors.LightGray);

        return new DataTemplate(() =>
        {
            Label hasierakoa = new()
            {
                FontSize = 15,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            hasierakoa.SetBinding(Label.TextProperty, nameof(Garatzailea.Hasierakoa));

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

            VerticalStackLayout testuak = new()
            {
                Spacing = 1,
                VerticalOptions = LayoutOptions.Center,
                Children = { izena, herrialdea }
            };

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

    private DataTemplate AndroidJokoTxantiloiaSortu()
    {
        Color txartelaArgia = Kolorea("TxartelaArgia", Colors.DarkSlateGray);
        Color txartela = Kolorea("Txartela", Colors.Black);
        Color ertza = Kolorea("Ertza", Colors.Gray);
        Color testuNagusia = Kolorea("TestuNagusia", Colors.White);
        Color testuBigarrena = Kolorea("TestuBigarrena", Colors.LightGray);

        return new DataTemplate(() =>
        {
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

    private void AndroidDiseinuaEzarri()
    {
        if (!DaAndroid) return;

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

        KlikLaguntzaEtiketa.Text = "sakatu: jokoa ireki";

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
        if (GaratzaileZerrenda.Width > 0 && GaratzaileZerrenda.ItemsLayout is GridItemsLayout diseinua)
        {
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