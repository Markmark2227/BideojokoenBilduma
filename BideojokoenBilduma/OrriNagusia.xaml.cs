namespace BideojokoenBilduma;

// Orri nagusia: ezkerreko menua eta eduki-eremua. Hiru bistak (Bideojokoak, Garatzaileak
// eta Formularioa) eduki-eremuan daude elkarren gainean; une bakoitzean bat ikusgai dago.
public partial class OrriNagusia : ContentPage
{
    // Ezkerreko menuaren zabalera: zabaldua (testuarekin) edo uzkurtua (ikonoak soilik).
    private const double MenuZabala = 250;
    private const double MenuUzkurtua = 76;

    // Menua zabalduta dagoen ala ez (null = oraindik ez da kalkulatu).
    private bool? menuaZabalduta = null;

    // Menuko nabigazio-elementuak.
    private readonly List<Border> menuElementuak;

    // Formularioan editatzen ari den jokoa (alta bada, null). Gordeta edo utzita itzultzeko erabiltzen da.
    private Bideojokoa? formularioJokoa;

    // Generoen elementuak: gakoa generoaren izena da ("" = genero guztiak).
    private readonly Dictionary<string, Border> generoElementuak = new();

    // Eraikitzailea: generoen zerrenda sortzen du, bistak elkarri lotzen dizkie
    // (gertaeren bidez) eta Bideojokoak bista erakusten du.
    public OrriNagusia()
    {
        InitializeComponent();

        menuElementuak = new List<Border> { MenuBideojokoak, MenuLaster, MenuGaratzaileak, MenuJokoBerria };

        GeneroakSortu();

        // Bideojokoak bistatik: garatzailearen botoia, editatu botoia eta generoaren txapa.
        BideojokoakBista.GaratzaileaIrekitzeko += garatzailea => GaratzaileakErakutsi(garatzailea);
        BideojokoakBista.Editatzeko += jokoa => FormularioaErakutsi(jokoa);
        BideojokoakBista.GeneroaAldatuta += generoa => GeneroaMarkatu(generoa);

        // Laster... bistatik: garatzailearen botoia eta editatu botoia.
        LasterBista.GaratzaileaIrekitzeko += garatzailea => GaratzaileakErakutsi(garatzailea);
        LasterBista.Editatzeko += jokoa => FormularioaErakutsi(jokoa);

        // Garatzaileak bistatik: joko baten gaineko klik bikoitza.
        GaratzaileakBista.JokoaIrekitzeko += jokoa => JokoaIreki(jokoa);

        // Formularioa bistatik: gorde edo utzi.
        FormularioBista.Gordeta += jokoa => JokoaIreki(jokoa);
        FormularioBista.Utzita += () => FormulariotikItzuli();

        GeneroaMarkatu(null);
        BildumaErakutsi();
    }

    // Leihoaren zabalera aldatzean menua zabaldu edo uzkurtzen du:
    // 860 pixeletik gora testuarekin, hortik behera ikonoekin soilik.
    private void Orria_SizeChanged(object sender, EventArgs e)
    {
        if (Width <= 0) return;

        bool zabalduta = Width >= 860;
        if (menuaZabalduta == zabalduta) return;
        menuaZabalduta = zabalduta;

        AlboMenua.WidthRequest = zabalduta ? MenuZabala : MenuUzkurtua;
        LogoTestua.IsVisible = zabalduta;
        GeneroakTitulua.IsVisible = zabalduta;
        GeneroenScroll.IsVisible = zabalduta;
        JokoKopuruaEtiketa.IsVisible = zabalduta;

        foreach (Border elementua in menuElementuak)
        {
            Grid sareta = (Grid)elementua.Content!;
            Label testua = (Label)sareta.Children[1];
            testua.IsVisible = zabalduta;

            // Uzkurtuta, ikonoak zutabe osoa hartzen du eta erdian geratzen da.
            sareta.ColumnDefinitions[0].Width = zabalduta ? new GridLength(30) : GridLength.Star;
            sareta.ColumnDefinitions[1].Width = zabalduta ? GridLength.Star : new GridLength(0);
        }
    }

    // Aplikazioaren baliabideetatik kolore bat lortzen du (adib. "Azentua").
    private static Color Kolorea(string gakoa)
    {
        if (Application.Current != null
            && Application.Current.Resources.TryGetValue(gakoa, out object? balioa)
            && balioa is Color kolorea)
        {
            return kolorea;
        }
        return Colors.White;
    }

    // Generoen zerrenda sortzen du menuan: "Denak" eta DatuMotorra-ko genero bakoitza.
    // Genero batean klik egitean, bideojokoak genero horren arabera iragazten dira.
    private void GeneroakSortu()
    {
        List<string> generoak = new() { "" };
        generoak.AddRange(DatuMotorra.Generoak);

        foreach (string generoa in generoak)
        {
            Label etiketa = new()
            {
                Text = generoa == "" ? "Genero guztiak" : generoa,
                FontSize = 13,
                VerticalOptions = LayoutOptions.Center
            };

            Border elementua = new()
            {
                Content = etiketa,
                Padding = new Thickness(14, 8),
                StrokeThickness = 0,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) },
                BackgroundColor = Colors.Transparent
            };

            string aukeratutakoa = generoa;
            TapGestureRecognizer klika = new();
            klika.Tapped += (s, e) => GeneroaAukeratu(aukeratutakoa == "" ? null : aukeratutakoa);
            elementua.GestureRecognizers.Add(klika);

            generoElementuak[generoa] = elementua;
            GeneroenLayout.Add(elementua);
        }
    }

    // Menuan genero bat aukeratzean: iragazkia aplikatzen du eta Bideojokoak bista erakusten du.
    private void GeneroaAukeratu(string? generoa)
    {
        BideojokoakBista.GeneroaEzarri(generoa);
        GeneroaMarkatu(generoa);
        BildumaErakutsi();
    }

    // Menuko generoen artean aktibo dagoena nabarmentzen du (hondo argiagoa eta testu zuria).
    private void GeneroaMarkatu(string? generoa)
    {
        foreach (var bikotea in generoElementuak)
        {
            bool aktiboa = bikotea.Key == (generoa ?? "");
            bikotea.Value.BackgroundColor = aktiboa ? Kolorea("TxartelaArgia") : Colors.Transparent;
            ((Label)bikotea.Value.Content!).TextColor = aktiboa ? Kolorea("TestuNagusia") : Kolorea("TestuBigarrena");
        }
    }

    // Menuko nabigazio-elementu bat aktibo gisa markatzen du (ertz morea eta hondo argiagoa);
    // gainerakoak desmarkatzen ditu.
    private void MenuaMarkatu(Border aktiboa)
    {
        foreach (Border elementua in menuElementuak)
        {
            bool hautatua = elementua == aktiboa;
            elementua.BackgroundColor = hautatua ? Kolorea("TxartelaArgia") : Colors.Transparent;
            elementua.Stroke = hautatua ? Kolorea("Azentua") : Colors.Transparent;
            elementua.StrokeThickness = hautatua ? 1 : 0;

            Label testua = (Label)((Grid)elementua.Content!).Children[1];
            testua.TextColor = hautatua ? Kolorea("TestuNagusia") : Kolorea("TestuBigarrena");
            testua.FontAttributes = hautatua ? FontAttributes.Bold : FontAttributes.None;
        }
    }

    // Hiru bistatik bakarra uzten du ikusgai.
    private void BistaErakutsi(View bista)
    {
        BideojokoakBista.IsVisible = bista == BideojokoakBista;
        LasterBista.IsVisible = bista == LasterBista;
        GaratzaileakBista.IsVisible = bista == GaratzaileakBista;
        FormularioBista.IsVisible = bista == FormularioBista;

        JokoKopuruaEtiketa.Text = $"{DatuMotorra.Bideojokoak.Count} joko · {DatuMotorra.Garatzaileak.Count} garatzaile";
    }

    // Bideojokoak bista erakusten du. Jokoa jasotzen badu, hura aukeratuta agertuko da.
    private void BildumaErakutsi(Bideojokoa? jokoa = null)
    {
        MenuaMarkatu(MenuBideojokoak);
        BistaErakutsi(BideojokoakBista);
        BideojokoakBista.Erakutsi(jokoa);
    }

    // Laster... bista erakusten du (oraindik argitaratu gabeko jokoak).
    // Jokoa jasotzen badu, hura aukeratuta agertuko da.
    private void LasterErakutsi(Bideojokoa? jokoa = null)
    {
        MenuaMarkatu(MenuLaster);
        BistaErakutsi(LasterBista);
        LasterBista.Erakutsi(jokoa);
    }

    // Joko bat bere atalean irekitzen du: argitaratuta badago Bideojokoak bistan,
    // argitaratu gabe badago (data etorkizunean) Laster... bistan.
    private void JokoaIreki(Bideojokoa jokoa)
    {
        if (jokoa.Argitaratuta)
        {
            BildumaErakutsi(jokoa);
        }
        else
        {
            LasterErakutsi(jokoa);
        }
    }

    // Formulariotik utzi edo atzera sakatzean: editatzen ari zen jokora itzultzen da
    // (bere atalean); alta bazen, Bideojokoak bistara.
    private void FormulariotikItzuli()
    {
        if (formularioJokoa != null)
        {
            JokoaIreki(formularioJokoa);
        }
        else
        {
            BildumaErakutsi();
        }
    }

    // Garatzaileak bista erakusten du. Garatzailea jasotzen badu, hura aukeratuta agertuko da.
    private void GaratzaileakErakutsi(Garatzailea? garatzailea = null)
    {
        MenuaMarkatu(MenuGaratzaileak);
        BistaErakutsi(GaratzaileakBista);
        GaratzaileakBista.Erakutsi(garatzailea);
    }

    // Formularioa erakusten du: jokorik gabe alta egiteko, jokoarekin hura editatzeko.
    private void FormularioaErakutsi(Bideojokoa? jokoa = null)
    {
        formularioJokoa = jokoa;
        MenuaMarkatu(jokoa == null ? MenuJokoBerria : (jokoa.Argitaratuta ? MenuBideojokoak : MenuLaster));
        BistaErakutsi(FormularioBista);
        FormularioBista.Prestatu(jokoa);
    }

    // Menuko "Bideojokoak" elementuan klik egitean.
    private void MenuBideojokoak_Tapped(object sender, TappedEventArgs e)
    {
        BildumaErakutsi();
    }

    // Menuko "Laster..." elementuan klik egitean.
    private void MenuLaster_Tapped(object sender, TappedEventArgs e)
    {
        LasterErakutsi();
    }

    // Menuko "Garatzaileak" elementuan klik egitean.
    private void MenuGaratzaileak_Tapped(object sender, TappedEventArgs e)
    {
        GaratzaileakErakutsi();
    }

    // Menuko "Joko berria" elementuan klik egitean: alta-formularioa irekitzen du.
    private void MenuJokoBerria_Tapped(object sender, TappedEventArgs e)
    {
        FormularioaErakutsi();
    }
}
