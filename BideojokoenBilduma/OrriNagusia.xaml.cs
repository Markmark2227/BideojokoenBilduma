namespace BideojokoenBilduma;

/// <summary>
/// Orri nagusia: ezkerreko menua eta eduki-eremua. Sei bistak (Bideojokoak, Laster...,
/// Garatzaileak, joko-formularioa, garatzaile-formularioa eta Paperontzia) eduki-eremuan daude elkarren gainean; une bakoitzean bat
/// bakarrik dago ikusgai. Bistak ez dira elkarren artean zuzenean ezagutzen: gertaeren bidez
/// abisatzen diote orri honi, eta orriak erabakitzen du zein bista erakutsi.
/// </summary>
public partial class OrriNagusia : ContentPage
{
    // Aplikazioa Android plataforman ari den egiaztatzen duen propietate laguntzailea.
    private static bool DaAndroid => DeviceInfo.Current.Platform == DevicePlatform.Android;

    /// <summary>Ezkerreko menuaren zabalera zabalduta dagoenean (ikonoak eta testua).</summary>
    private const double MenuZabala = 250;

    /// <summary>Ezkerreko menuaren zabalera uzkurtuta dagoenean (ikonoak soilik).</summary>
    private const double MenuUzkurtua = 76;

    /// <summary>Menuak zabalduta egoteko behar duen leihoaren gutxieneko zabalera (pixeletan).</summary>
    private const double ZabaltzekoMuga = 860;

    /// <summary>Menua zabalduta dagoen ala ez (null = oraindik ez da kalkulatu).</summary>
    private bool? menuaZabalduta = null;

    /// <summary>Menuko nabigazio-elementuak (Bideojokoak, Laster..., Garatzaileak, Joko berria, Garatzaile berria, Paperontzia).</summary>
    private readonly List<Border> menuElementuak;

    /// <summary>Formularioan editatzen ari den jokoa (alta bada, null). Gorde edo utzi ondoren itzultzeko erabiltzen da.</summary>
    private Bideojokoa? formularioJokoa;

    /// <summary>Menuko generoen elementuak: gakoa generoaren izena da ("" = genero guztiak).</summary>
    private readonly Dictionary<string, Border> generoElementuak = new();

    /// <summary>
    /// Eraikitzailea: generoen zerrenda sortzen du, bisten gertaerak orri honetako
    /// metodoei lotzen dizkie eta hasieran Bideojokoak bista erakusten du.
    /// </summary>
    public OrriNagusia()
    {
        InitializeComponent();

        menuElementuak = new List<Border> { MenuBideojokoak, MenuLaster, MenuGaratzaileak, MenuJokoBerria, MenuGaratzaileBerria, MenuPaperontzia };

        GeneroakSortu();

        // Bideojokoak bistatik: garatzailearen botoia, editatu botoia eta generoaren txapa.
        BideojokoakBista.GaratzaileaIrekitzeko += garatzailea => GaratzaileakErakutsi(garatzailea);
        BideojokoakBista.Editatzeko += jokoa => FormularioaErakutsi(jokoa);
        BideojokoakBista.Ezabatzeko += jokoa => JokoaEzabatu(jokoa);
        BideojokoakBista.GeneroaAldatuta += generoa => GeneroaMarkatu(generoa);

        // Laster... bistatik: garatzailearen botoia eta editatu botoia.
        LasterBista.GaratzaileaIrekitzeko += garatzailea => GaratzaileakErakutsi(garatzailea);
        LasterBista.Editatzeko += jokoa => FormularioaErakutsi(jokoa);
        LasterBista.Ezabatzeko += jokoa => JokoaEzabatu(jokoa);

        // Garatzaileak bistatik: joko baten gaineko klik bikoitza.
        GaratzaileakBista.JokoaIrekitzeko += jokoa => JokoaIreki(jokoa);

        // Formularioa bistatik: gorde edo utzi.
        FormularioBista.Gordeta += jokoa => JokoaIreki(jokoa);
        FormularioBista.Utzita += () => FormulariotikItzuli();

        // Garatzaile berriaren formulariotik: gordetzean garatzailea erakutsi; uztean garatzaileetara itzuli.
        GaratzaileFormularioBista.Gordeta += garatzailea => GaratzaileakErakutsi(garatzailea);
        GaratzaileFormularioBista.Utzita += () => GaratzaileakErakutsi();

        // Paperontzitik: joko bat berreskuratzean, menuko kopuruak eguneratzen dira (bista berean jarraituz).
        PaperontziaBista.Berreskuratuta += jokoa => BistaErakutsi(PaperontziaBista);

        GeneroaMarkatu(null);
        BildumaErakutsi();
    }

    /// <summary>
    /// Ezkerreko menuaren egoera (zabalduta edo uzkurtuta) eguneratzen du eta, Android-en,
    /// itxiera-geruza eta edukiaren ikusgarritasuna kudeatzen ditu.
    /// </summary>
    /// <param name="zabalduta">True menua zabalduta egoteko; false ikonoekin uzkurtzeko.</param>
    private void MenuEgoeraEguneratu(bool zabalduta)
    {
        // Egoera ez bada aldatu, ez da berriro aplikatzen.
        if (menuaZabalduta == zabalduta) return;
        menuaZabalduta = zabalduta;

        AlboMenua.WidthRequest = zabalduta ? MenuZabala : MenuUzkurtua;
        LogoTestua.IsVisible = zabalduta;
        GeneroakTitulua.IsVisible = zabalduta;
        GeneroenKorritzeEremua.IsVisible = zabalduta;
        JokoKopuruaEtiketa.IsVisible = zabalduta;

        foreach (Border elementua in menuElementuak)
        {
            // Elementu bakoitzaren barruan: Grid bat, 0. zutabean ikonoa eta 1.ean testua.
            Grid sareta = (Grid)elementua.Content!;
            Label testua = (Label)sareta.Children[1];
            testua.IsVisible = zabalduta;

            // Uzkurtuta, ikonoak zutabe osoa hartzen du eta erdian geratzen da.
            sareta.ColumnDefinitions[0].Width = zabalduta ? new GridLength(30) : GridLength.Star;
            sareta.ColumnDefinitions[1].Width = zabalduta ? GridLength.Star : new GridLength(0);
        }

        // Android-en menua zabaltzean atzeko bista ilundu eta ezkutatzen da nahasterik ez sortzeko.
        if (DaAndroid)
        {
            EdukiItxiGeruza.IsVisible = zabalduta;
            EdukiItxiGeruza.BackgroundColor = zabalduta ? Color.FromArgb("#99000000") : Colors.Transparent;
            BistaEdukiakEzkutatu(zabalduta);
        }
        else
        {
            EdukiItxiGeruza.IsVisible = false;
            EdukiItxiGeruza.BackgroundColor = Colors.Transparent;
            BistaEdukiakEzkutatu(false);
        }
    }

    /// <summary>
    /// Sei bistetako edukien Opacity balioa aldatzen du (0 ezkutatzeko, 1 erakusteko).
    /// </summary>
    /// <param name="ezkutatu">True bistak gardentasun osoz ezkutatzeko; false ikusgai uzteko.</param>
    private void BistaEdukiakEzkutatu(bool ezkutatu)
    {
        double opazitatea = ezkutatu ? 0 : 1;
        BideojokoakBista.Opacity = opazitatea;
        LasterBista.Opacity = opazitatea;
        GaratzaileakBista.Opacity = opazitatea;
        FormularioBista.Opacity = opazitatea;
        GaratzaileFormularioBista.Opacity = opazitatea;
        PaperontziaBista.Opacity = opazitatea;
    }

    /// <summary>
    /// Android plataforman menua zabalduta mantentzen du eta itxiera-geruza aktibatuta dagoela ziurtatzen du.
    /// </summary>
    private void AndroidMenuaZabaldutaJarri()
    {
        if (!DaAndroid) return;

        // Menua lehendik zabalduta badago, egoera bera behartzen da EdukiItxiGeruza ikusgai egoteko.
        if (menuaZabalduta == true)
        {
            EdukiItxiGeruza.IsVisible = true;
            EdukiItxiGeruza.BackgroundColor = Color.FromArgb("#99000000");
            BistaEdukiakEzkutatu(true);
            return;
        }

        menuaZabalduta = null;
        MenuEgoeraEguneratu(true);
    }

    /// <summary>
    /// Android-en eduki-eremuko itxiera-geruza sakatzean, alboko menua uzkurtzen du.
    /// </summary>
    /// <param name="igorlea">Sakatutako geruza.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void EdukiItxiGeruza_Sakatuta(object igorlea, TappedEventArgs e)
    {
        if (!DaAndroid) return;

        menuaZabalduta = null;
        MenuEgoeraEguneratu(false);
    }

    /// <summary>
    /// Leihoaren zabalera aldatzean menua zabaldu edo uzkurtzen du:
    /// ZabaltzekoMuga pixeletik gora testuarekin, hortik behera ikonoekin soilik.
    /// </summary>
    /// <param name="igorlea">Gertaera jaurti duen orria.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void Orria_TamainaAldatuta(object igorlea, EventArgs e)
    {
        if (Width <= 0) return;

        // Android-en hasierako egoera uzkurtuta ezartzen da behin bakarrik; gero erabiltzaileak kudeatzen du.
        if (DaAndroid)
        {
            if (menuaZabalduta == null)
            {
                MenuEgoeraEguneratu(false);
            }
            return;
        }

        bool zabalduta = Width >= ZabaltzekoMuga;
        MenuEgoeraEguneratu(zabalduta);
    }

    /// <summary>
    /// Aplikazioaren baliabideetatik (Colors.xaml) kolore bat lortzen du.
    /// </summary>
    /// <param name="gakoa">Kolorearen gakoa (adib. "Azentua").</param>
    /// <returns>Aurkitutako kolorea; gakoa ez badago, zuria.</returns>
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

    /// <summary>
    /// Generoen zerrenda sortzen du menuan: "Genero guztiak" eta DatuMotorra-ko genero bakoitza.
    /// Genero batean klik egitean, bideojokoak genero horren arabera iragazten dira.
    /// </summary>
    private void GeneroakSortu()
    {
        // Lehen elementua ("") genero guztiak erakusteko da.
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

            // Generoa aldagai lokal batean gordetzen da, klik-gertaerak balio zuzena izan dezan.
            string aukeratutakoa = generoa;
            TapGestureRecognizer klika = new();
            klika.Tapped += (igorlea, e) => GeneroaAukeratu(aukeratutakoa == "" ? null : aukeratutakoa);
            elementua.GestureRecognizers.Add(klika);

            generoElementuak[generoa] = elementua;
            GeneroenEdukiontzia.Add(elementua);
        }
    }

    /// <summary>
    /// Menuan genero bat aukeratzean: iragazkia aplikatzen du eta Bideojokoak bista erakusten du.
    /// </summary>
    /// <param name="generoa">Aukeratutako generoa (null = genero guztiak).</param>
    private void GeneroaAukeratu(string? generoa)
    {
        AndroidMenuaZabaldutaJarri();
        BideojokoakBista.GeneroaEzarri(generoa);
        GeneroaMarkatu(generoa);
        BildumaErakutsi();
    }

    /// <summary>
    /// Menuko generoen artean aktibo dagoena nabarmentzen du (hondo argiagoa eta testu zuria);
    /// gainerakoak itzalita uzten ditu.
    /// </summary>
    /// <param name="generoa">Aktibo dagoen generoa (null = genero guztiak).</param>
    private void GeneroaMarkatu(string? generoa)
    {
        foreach (var bikotea in generoElementuak)
        {
            bool aktiboa = bikotea.Key == (generoa ?? "");
            bikotea.Value.BackgroundColor = aktiboa ? Kolorea("TxartelaArgia") : Colors.Transparent;
            ((Label)bikotea.Value.Content!).TextColor = aktiboa ? Kolorea("TestuNagusia") : Kolorea("TestuBigarrena");
        }
    }

    /// <summary>
    /// Menuko nabigazio-elementu bat aktibo gisa markatzen du (ertz morea, hondo argiagoa eta
    /// testu lodia) eta gainerakoak desmarkatzen ditu.
    /// </summary>
    /// <param name="aktiboa">Markatu behar den menu-elementua.</param>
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

    /// <summary>
    /// Sei bistetatik bakarra uzten du ikusgai eta menuaren oineko kopuruak eguneratzen ditu.
    /// </summary>
    /// <param name="bista">Erakutsi behar den bista.</param>
    private void BistaErakutsi(View bista)
    {
        BideojokoakBista.IsVisible = bista == BideojokoakBista;
        LasterBista.IsVisible = bista == LasterBista;
        GaratzaileakBista.IsVisible = bista == GaratzaileakBista;
        FormularioBista.IsVisible = bista == FormularioBista;
        GaratzaileFormularioBista.IsVisible = bista == GaratzaileFormularioBista;
        PaperontziaBista.IsVisible = bista == PaperontziaBista;

        // Menua zabalduta badago Android-en, bista berriaren edukia ere ezkutatuta mantentzen da.
        BistaEdukiakEzkutatu(DaAndroid && menuaZabalduta == true);

        JokoKopuruaEtiketa.Text = $"{DatuMotorra.Bideojokoak.Count} joko · {DatuMotorra.Garatzaileak.Count} garatzaile";
    }

    /// <summary>
    /// Bideojokoak bista erakusten du eta menuan markatzen du.
    /// </summary>
    /// <param name="jokoa">Aukeratuta agertu behar den jokoa (null = aurrekoa mantendu).</param>
    private void BildumaErakutsi(Bideojokoa? jokoa = null)
    {
        MenuaMarkatu(MenuBideojokoak);
        BistaErakutsi(BideojokoakBista);
        BideojokoakBista.Erakutsi(jokoa);
    }

    /// <summary>
    /// Laster... bista erakusten du (oraindik argitaratu gabeko jokoak) eta menuan markatzen du.
    /// </summary>
    /// <param name="jokoa">Aukeratuta agertu behar den jokoa (null = aurrekoa mantendu).</param>
    private void LasterErakutsi(Bideojokoa? jokoa = null)
    {
        MenuaMarkatu(MenuLaster);
        BistaErakutsi(LasterBista);
        LasterBista.Erakutsi(jokoa);
    }

    /// <summary>
    /// Joko bat bere atalean irekitzen du: argitaratuta badago Bideojokoak bistan,
    /// argitaratu gabe badago (data etorkizunean) Laster... bistan.
    /// </summary>
    /// <param name="jokoa">Ireki behar den jokoa.</param>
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

    /// <summary>
    /// Joko bat ezabatzen du, erabiltzaileari baieztapena eskatu ondoren.
    /// Baieztatzen badu, jokoa paperontzira eraman eta fitxategian gordetzen da; ondoren,
    /// jokoa zegoen bista (Bideojokoak edo Laster...) eta menuko kopuruak eguneratzen dira.
    /// </summary>
    /// <param name="jokoa">Ezabatu beharreko jokoa.</param>
    private async void JokoaEzabatu(Bideojokoa jokoa)
    {
        // Baieztapen-mezua: "Ezabatu" sakatzen badu true itzultzen da; "Utzi" sakatzen badu, false.
        bool baieztatuta = await DisplayAlertAsync(
            "Jokoa ezabatu",
            $"Ziur zaude \"{jokoa.Izena}\" ezabatu nahi duzula? Paperontzitik berreskura dezakezu.",
            "Ezabatu",
            "Utzi");
        if (!baieztatuta) return;

        // Ezabatu aurretik gordetzen da zein ataletan zegoen, atal horretara itzultzeko.
        bool argitaratuta = jokoa.Argitaratuta;
        DatuMotorra.JokoaEzabatu(jokoa);

        // Bista berriro erakusteak zerrenda eta kopuruak eguneratzen ditu; ezabatutako jokoa
        // jada ez dagoenez, zerrendako lehen jokoa aukeratzen da automatikoki.
        if (argitaratuta)
        {
            BildumaErakutsi();
        }
        else
        {
            LasterErakutsi();
        }
    }

    /// <summary>
    /// Formularioan Utzi edo Atzera sakatzean: editatzen ari zen jokora itzultzen da
    /// (bere atalean); alta bazen, Bideojokoak bistara.
    /// </summary>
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

    /// <summary>
    /// Garatzaileak bista erakusten du eta menuan markatzen du.
    /// </summary>
    /// <param name="garatzailea">Aukeratuta agertu behar den garatzailea (null = aurrekoa mantendu).</param>
    private void GaratzaileakErakutsi(Garatzailea? garatzailea = null)
    {
        MenuaMarkatu(MenuGaratzaileak);
        BistaErakutsi(GaratzaileakBista);
        GaratzaileakBista.Erakutsi(garatzailea);
    }

    /// <summary>
    /// Formularioa erakusten du: jokorik gabe alta egiteko, jokoarekin hura editatzeko.
    /// Menuan, alta bada "Joko berria" markatzen da; edizioa bada, jokoaren atala.
    /// </summary>
    /// <param name="jokoa">Editatu behar den jokoa (null = joko berria).</param>
    private void FormularioaErakutsi(Bideojokoa? jokoa = null)
    {
        formularioJokoa = jokoa;
        MenuaMarkatu(jokoa == null ? MenuJokoBerria : (jokoa.Argitaratuta ? MenuBideojokoak : MenuLaster));
        BistaErakutsi(FormularioBista);
        FormularioBista.Prestatu(jokoa);
    }

    /// <summary>Menuko "Bideojokoak" elementuan klik egitean, bilduma osoa erakusten du.</summary>
    /// <param name="igorlea">Sakatutako menu-elementua.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void MenuBideojokoak_Sakatuta(object igorlea, TappedEventArgs e)
    {
        AndroidMenuaZabaldutaJarri();
        BildumaErakutsi();
    }

    /// <summary>Menuko "Laster..." elementuan klik egitean, argitaratu gabeko jokoak erakusten ditu.</summary>
    /// <param name="igorlea">Sakatutako menu-elementua.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void MenuLaster_Sakatuta(object igorlea, TappedEventArgs e)
    {
        AndroidMenuaZabaldutaJarri();
        LasterErakutsi();
    }

    /// <summary>Menuko "Garatzaileak" elementuan klik egitean, garatzaileen bista erakusten du.</summary>
    /// <param name="igorlea">Sakatutako menu-elementua.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void MenuGaratzaileak_Sakatuta(object igorlea, TappedEventArgs e)
    {
        AndroidMenuaZabaldutaJarri();
        GaratzaileakErakutsi();
    }

    /// <summary>Menuko "Joko berria" elementuan klik egitean, alta-formularioa irekitzen du.</summary>
    /// <param name="igorlea">Sakatutako menu-elementua.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void MenuJokoBerria_Sakatuta(object igorlea, TappedEventArgs e)
    {
        AndroidMenuaZabaldutaJarri();
        FormularioaErakutsi();
    }

    /// <summary>
    /// Garatzaile berria sortzeko formularioa erakusten du eta menuan "Garatzaile berria" markatzen du.
    /// </summary>
    private void GaratzaileFormularioaErakutsi()
    {
        MenuaMarkatu(MenuGaratzaileBerria);
        BistaErakutsi(GaratzaileFormularioBista);
        GaratzaileFormularioBista.Prestatu();
    }

    /// <summary>Menuko "Garatzaile berria" elementuan klik egitean, garatzaileen alta-formularioa irekitzen du.</summary>
    /// <param name="igorlea">Sakatutako menu-elementua.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void MenuGaratzaileBerria_Sakatuta(object igorlea, TappedEventArgs e)
    {
        AndroidMenuaZabaldutaJarri();
        GaratzaileFormularioaErakutsi();
    }

    /// <summary>
    /// Paperontzia bista erakusten du (ezabatutako jokoak) eta menuan "Paperontzia" markatzen du.
    /// </summary>
    private void PaperontziaErakutsi()
    {
        MenuaMarkatu(MenuPaperontzia);
        BistaErakutsi(PaperontziaBista);
        PaperontziaBista.Erakutsi();
    }

    /// <summary>Menuko "Paperontzia" elementuan klik egitean, ezabatutako jokoen bista irekitzen du.</summary>
    /// <param name="igorlea">Sakatutako menu-elementua.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void MenuPaperontzia_Sakatuta(object igorlea, TappedEventArgs e)
    {
        AndroidMenuaZabaldutaJarri();
        PaperontziaErakutsi();
    }
}
