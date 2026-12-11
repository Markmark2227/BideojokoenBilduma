namespace BideojokoenBilduma;

/// <summary>
/// Paperontzia bista: erabiltzaileak ezabatutako jokoak erakusten ditu, eta bakoitza
/// bildumara itzultzeko "Berreskuratu" botoia eskaintzen du. Ez dago betiko ezabatzeko aukerarik.
/// </summary>
public partial class PaperontziaBista : ContentView
{
    // Unibertsalki egiaztatzen du aplikazioa Android plataforman ari den exekutatzen.
    private static bool DaAndroid => DeviceInfo.Current.Platform == DevicePlatform.Android;

    /// <summary>Joko bat berreskuratzean jaurtitzen da (berreskuratutako jokoa bidaltzen du).</summary>
    public event Action<Bideojokoa>? Berreskuratuta;

    /// <summary>Saretako txartel bakoitzak gutxi gorabehera izango duen zabalera (pixeletan).</summary>
    private const double TxartelZabalera = 210;

    /// <summary>
    /// Eraikitzailea: XAML-eko kontrolak sortzen ditu.
    /// </summary>
    public PaperontziaBista()
    {
        InitializeComponent();
        // Android-en pantaila estuagoetara egokitzeko doikuntzak eraikitzean aplikatzen dira.
        AndroidDiseinuaEzarri();
    }

    /// <summary>
    /// Aplikazioaren baliabideetatik kolore bat bilatzen du gakoaren arabera;
    /// aurkitzen ez bada, lehenetsitako kolorea itzultzen du.
    /// </summary>
    /// <param name="gakoa">Application.Current.Resources barruko kolorearen gakoa.</param>
    /// <param name="lehenetsia">Gakoa existitzen ez bada erabiliko den kolorea.</param>
    /// <returns>Aurkitutako Color objektua edo lehenetsitako balioa.</returns>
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
    /// Aplikazioaren baliabideetatik Style bat berreskuratzen du gakoaren arabera;
    /// ez badago edo mota bat ez badator, null itzultzen du.
    /// </summary>
    /// <param name="gakoa">Baliabide-hiztegiko estiloaren gakoa.</param>
    /// <returns>Aurkitutako Style objektua edo null.</returns>
    private static Style? Estiloa(string gakoa)
    {
        if (Application.Current != null
            && Application.Current.Resources.TryGetValue(gakoa, out object? balioa)
            && balioa is Style estiloa)
        {
            return estiloa;
        }
        return null;
    }

    /// <summary>
    /// Android-erako errenkada-txantiloia sortzen du: ezkerrean azala karratua,
    /// erdian izenburua eta azpititulua, eta eskuinean "Berreskuratu" botoia.
    /// </summary>
    /// <returns>Paperontziko elementu bakoitzarentzako DataTemplate-a.</returns>
    private DataTemplate AndroidZerrendaTxantiloiaSortu()
    {
        // Aplikazioaren gaiaren koloreak eta botoi nagusiaren estiloa behin lortzen dira.
        Color txartelaArgia = Kolorea("TxartelaArgia", Colors.DarkSlateGray);
        Color txartela = Kolorea("Txartela", Colors.Black);
        Color ertza = Kolorea("Ertza", Colors.Gray);
        Color testuNagusia = Kolorea("TestuNagusia", Colors.White);
        Color testuBigarrena = Kolorea("TestuBigarrena", Colors.LightGray);
        Style? botoiEstiloa = Estiloa("BotoiNagusia");

        return new DataTemplate(() =>
        {
            // Jokoaren azala, pixka bat lausotuta (Opacity 0.6) paperontzian dagoela nabaritzeko.
            Image irudia = new()
            {
                WidthRequest = 60,
                HeightRequest = 60,
                Aspect = Aspect.AspectFill,
                Opacity = 0.6,
                BackgroundColor = txartelaArgia
            };
            irudia.SetBinding(Image.SourceProperty, nameof(Bideojokoa.Azala));

            // Izkinak biribiltzeko markoa azalaren inguruan.
            Border irudiMarkoa = new()
            {
                WidthRequest = 60,
                HeightRequest = 60,
                Padding = 0,
                StrokeThickness = 0,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) },
                Content = irudia
            };

            // Jokoaren izena lerro bakarrean moztuta, mugikorrean errenkada garbi mantentzeko.
            Label izena = new()
            {
                FontAttributes = FontAttributes.Bold,
                FontSize = 14,
                MaxLines = 1,
                LineBreakMode = LineBreakMode.TailTruncation,
                TextColor = testuNagusia
            };
            izena.SetBinding(Label.TextProperty, nameof(Bideojokoa.Izena));

            // Azpititulua (generoa eta urtea) lerro bakarrean.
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

            // Berreskuratzeko botoia errenkadaren eskuinean; "." binding-ak uneko Bideojokoa pasatzen dio.
            Button berreskuratuBotoia = new()
            {
                Text = "Berreskuratu",
                HeightRequest = 32,
                MinimumHeightRequest = 32,
                Padding = new Thickness(12, 0),
                FontSize = 12,
                VerticalOptions = LayoutOptions.Center
            };
            if (botoiEstiloa != null)
            {
                berreskuratuBotoia.Style = botoiEstiloa;
            }
            berreskuratuBotoia.SetBinding(BindableObject.BindingContextProperty, ".");
            berreskuratuBotoia.Clicked += BerreskuratuBotoia_Klik;

            // Hiru zutabeko antolamendua: [azala] [testuak (*)] [botoia].
            Grid edukia = new()
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                },
                ColumnSpacing = 10,
                Padding = new Thickness(10, 8),
                VerticalOptions = LayoutOptions.Center
            };
            edukia.Add(irudiMarkoa, 0, 0);
            edukia.Add(testuak, 1, 0);
            edukia.Add(berreskuratuBotoia, 2, 0);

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
    /// Android plataforman soilik exekutatzen da: marjinak, izenburuaren tamaina,
    /// zutabe bakarreko sareta eta mugikorreko txantiloia ezartzen ditu.
    /// </summary>
    private void AndroidDiseinuaEzarri()
    {
        // Mahaigainean (Windows) XAML-eko jatorrizko diseinua ukitu gabe uzten da.
        if (!DaAndroid) return;

        NagusiGrid.Padding = new Thickness(14, 14, 14, 0);
        NagusiGrid.RowSpacing = 10;
        IzenburuEtiketa.FontSize = 24;

        // Zerrenda zutabe bakarrera pasatzen da mugikorreko txartelak estuegi ez geratzeko.
        if (JokoZerrenda.ItemsLayout is GridItemsLayout diseinua)
        {
            diseinua.Span = 1;
            diseinua.HorizontalItemSpacing = 8;
            diseinua.VerticalItemSpacing = 8;
        }

        JokoZerrenda.ItemTemplate = AndroidZerrendaTxantiloiaSortu();
    }

    /// <summary>
    /// Bista erakustean deitzen da: paperontziko jokoen zerrenda eta kopurua eguneratzen ditu.
    /// </summary>
    public void Erakutsi()
    {
        // Zerrendaren kopia bat erabiltzen da, CollectionView-ak aldaketak ikus ditzan berriro kargatzean.
        List<Bideojokoa> jokoak = DatuMotorra.Paperontzia.ToList();
        JokoZerrenda.ItemsSource = jokoak;

        // Singularra eta plurala bereizten dira testu naturalean.
        JokoKopuruaEtiketa.Text = jokoak.Count == 1
            ? "Joko 1 paperontzian"
            : $"{jokoak.Count} joko paperontzian";
    }

    /// <summary>
    /// Txartel baten "Berreskuratu" botoia sakatzean: botoiaren BindingContext-etik jokoa lortzen du,
    /// bildumara itzultzen du, zerrenda eguneratzen du eta orri nagusiari abisatzen dio.
    /// </summary>
    /// <param name="igorlea">Sakatutako botoia (bere BindingContext-a txarteleko jokoa da).</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void BerreskuratuBotoia_Klik(object igorlea, EventArgs e)
    {
        // DataTemplate barruko botoiaren BindingContext-a txartelari dagokion jokoa da.
        if (igorlea is not Button botoia || botoia.BindingContext is not Bideojokoa jokoa) return;

        // Jokoa bildumara itzuli (eta fitxategian gorde), zerrenda eguneratu eta orri nagusiari abisatu.
        DatuMotorra.JokoaBerreskuratu(jokoa);
        Erakutsi();
        Berreskuratuta?.Invoke(jokoa);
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
}
