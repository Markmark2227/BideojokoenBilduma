namespace BideojokoenBilduma;

/// <summary>
/// Paperontzia bista: erabiltzaileak ezabatutako jokoak erakusten ditu, eta bakoitza
/// bildumara itzultzeko "Berreskuratu" botoia eskaintzen du. Ez dago betiko ezabatzeko aukerarik.
/// </summary>
public partial class PaperontziaBista : ContentView
{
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
        AndroidDiseinuaEzarri();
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

    private DataTemplate AndroidZerrendaTxantiloiaSortu()
    {
        Color txartelaArgia = Kolorea("TxartelaArgia", Colors.DarkSlateGray);
        Color txartela = Kolorea("Txartela", Colors.Black);
        Color ertza = Kolorea("Ertza", Colors.Gray);
        Color testuNagusia = Kolorea("TestuNagusia", Colors.White);
        Color testuBigarrena = Kolorea("TestuBigarrena", Colors.LightGray);
        Style? botoiEstiloa = Estiloa("BotoiNagusia");

        return new DataTemplate(() =>
        {
            Image irudia = new()
            {
                WidthRequest = 60,
                HeightRequest = 60,
                Aspect = Aspect.AspectFill,
                Opacity = 0.6,
                BackgroundColor = txartelaArgia
            };
            irudia.SetBinding(Image.SourceProperty, nameof(Bideojokoa.Azala));

            Border irudiMarkoa = new()
            {
                WidthRequest = 60,
                HeightRequest = 60,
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

    private void AndroidDiseinuaEzarri()
    {
        if (!DaAndroid) return;

        NagusiGrid.Padding = new Thickness(14, 14, 14, 0);
        NagusiGrid.RowSpacing = 10;
        IzenburuEtiketa.FontSize = 24;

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
            int zutabeak = DaAndroid ? 1 : Math.Max(2, (int)(JokoZerrenda.Width / TxartelZabalera));

            // Zutabe kopurua aldatu bada bakarrik eguneratzen da (sareta alferrik ez marrazteko).
            if (diseinua.Span != zutabeak)
            {
                diseinua.Span = zutabeak;
            }
        }
    }
}