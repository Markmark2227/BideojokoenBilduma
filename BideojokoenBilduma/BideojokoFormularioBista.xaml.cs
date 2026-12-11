using System.Globalization;

namespace BideojokoenBilduma;

/// <summary>
/// Bideojokoen alta eta edizio formularioa.
/// Prestatu metodoak jokorik jasotzen ez badu, alta egiten du; jokoa jasotzen badu, hura editatzen du.
/// Eremu guztiak zuzen bete arte Gorde botoia desaktibatuta dago.
/// </summary>
public partial class BideojokoFormularioBista : ContentView
{
    // Aplikazioa Android plataforman exekutatzen ari den egiaztatzen du.
    private static bool DaAndroid => DeviceInfo.Current.Platform == DevicePlatform.Android;

    /// <summary>Jokoa gordetzean jaurtitzen da (gordetako jokoa bidaltzen du).</summary>
    public event Action<Bideojokoa>? Gordeta;

    /// <summary>Utzi edo Atzera botoia sakatzean jaurtitzen da.</summary>
    public event Action? Utzita;

    /// <summary>Editatzen ari garen jokoa (alta egiten bada, null).</summary>
    private Bideojokoa? editatzekoJokoa;

    /// <summary>Plataforma erabilgarrien zerrenda, bakoitza aukeratuta dagoen ala ez adierazita.</summary>
    private List<PlataformaAukera> plataformaAukerak = new();

    /// <summary>Formularioa guztiz prestatu den adierazten du (balidazio goiztiarrak saihesteko).</summary>
    private bool hasieratuta = false;

    /// <summary>
    /// Eraikitzailea: genero eta garatzaileen hautatzaileak DatuMotorra-ko zerrendekin betetzen ditu.
    /// </summary>
    public BideojokoFormularioBista()
    {
        InitializeComponent();
        // Android-erako egokitzapenak hasieran aplikatzen dira hautatzaileak bete aurretik.
        AndroidDiseinuaEzarri();
        GeneroaHautatzailea.ItemsSource = DatuMotorra.Generoak;
        GaratzaileaHautatzailea.ItemsSource = DatuMotorra.Garatzaileak;
    }

    /// <summary>
    /// Android plataforman soilik aplikatzen ditu marjinak, letra-tamaina, azalaren neurriak
    /// eta prezio/puntuazio blokeen antolamendu bertikala.
    /// </summary>
    private void AndroidDiseinuaEzarri()
    {
        // Mahaigainean (Windows) XAML-eko jatorrizko diseinua mantentzen da.
        if (!DaAndroid) return;

        // Formularioaren kanpoko marjinak, tartea eta izenburuaren tamaina egokitu.
        FormularioEdukiLayout.Padding = new Thickness(14, 14, 14, 22);
        FormularioEdukiLayout.Spacing = 12;
        FormularioTitulua.FontSize = 22;
        FormularioTitulua.MaxLines = 1;
        FormularioTitulua.LineBreakMode = LineBreakMode.TailTruncation;

        // Azalaren zutabearen zabalera eta markoaren altuera doitu mugikorrerako.
        AzalaGrid.ColumnDefinitions[0].Width = new GridLength(92);
        AzalaGrid.ColumnSpacing = 12;
        AzalaMarkoa.HeightRequest = 128;

        DataGeneroaGrid.ColumnSpacing = 8;

        // Mugikorrean prezioa eta puntuazioa bertikalean pilatzen dira "zehaztu gabe" laukiak gainjarri ez daitezen.
        PrezioPuntuazioGrid.ColumnDefinitions.Clear();
        PrezioPuntuazioGrid.RowDefinitions.Clear();
        PrezioPuntuazioGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        PrezioPuntuazioGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        PrezioPuntuazioGrid.RowSpacing = 12;

        // Prezioaren aldea lehen errenkadan eta puntuazioaren aldea bigarrenean kokatzen dira.
        Grid.SetColumn(PrezioaAldea, 0);
        Grid.SetRow(PrezioaAldea, 0);

        Grid.SetColumn(PuntuazioaAldea, 0);
        Grid.SetRow(PuntuazioaAldea, 1);
    }

    /// <summary>
    /// Formularioa erakustean deitzen da: eremu guztiak garbitzen ditu (alta) edo
    /// jokoaren datuekin betetzen ditu (edizioa), eta plataformen aukerak berriro sortzen ditu.
    /// </summary>
    /// <param name="jokoa">Editatu beharreko jokoa (null = joko berria).</param>
    public void Prestatu(Bideojokoa? jokoa)
    {
        // Eremuak betetzean gertaerak jaurtitzen dira; bitartean ez da balidatzen.
        hasieratuta = false;
        editatzekoJokoa = jokoa;
        FormularioTitulua.Text = jokoa == null ? "Joko berria" : "Jokoa editatu";

        // Plataforma erabilgarri bakoitzeko aukera bat sortu; editatzean, jokoak
        // dituen plataformak aurrez aukeratuta agertuko dira.
        plataformaAukerak = DatuMotorra.Plataformak
            .Select(p => new PlataformaAukera
            {
                Izena = p,
                Aukeratuta = jokoa != null && jokoa.Plataformak.Contains(p)
            })
            .ToList();
        BindableLayout.SetItemsSource(PlataformenEdukiontzia, plataformaAukerak);

        // Garatzaileen zerrenda berriro kargatzen da, garatzaile berriak sortu badira ager daitezen.
        GaratzaileaHautatzailea.ItemsSource = null;
        GaratzaileaHautatzailea.ItemsSource = DatuMotorra.Garatzaileak;

        // Eremuak bete (edizioa) edo hustu (alta).
        IzenaSarrera.Text = jokoa?.Izena ?? "";
        AzalaSarrera.Text = jokoa?.Azala ?? "";
        DataAukeratzailea.Date = jokoa?.ArgitalpenData ?? DateTime.Today;
        GeneroaHautatzailea.SelectedItem = jokoa?.Generoa;
        GaratzaileaHautatzailea.SelectedItem = jokoa?.Garatzailea;
        PrezioZehaztuGabeLaukia.IsChecked = jokoa?.PrezioaZehaztuGabe ?? false;
        PrezioaSarrera.Text = (jokoa == null || jokoa.PrezioaZehaztuGabe)
            ? ""
            : jokoa.Prezioa.ToString(CultureInfo.InvariantCulture);
        PuntuazioZehaztuGabeLaukia.IsChecked = jokoa?.PuntuazioaZehaztuGabe ?? false;
        PuntuazioaSarrera.Text = (jokoa == null || jokoa.PuntuazioaZehaztuGabe)
            ? ""
            : jokoa.Puntuazioa.ToString(CultureInfo.InvariantCulture);
        AzalaAurrebistaEguneratu();
        LekuTestuakEguneratu();
        PrezioEgoeraEguneratu();
        PuntuazioEgoeraEguneratu();

        hasieratuta = true;
        Balidatu();
    }

    /// <summary>
    /// Azalaren fitxategi-izena aldatzean, aurrebista eguneratzen du.
    /// </summary>
    /// <param name="igorlea">Azalaren testu-sarrera.</param>
    /// <param name="e">Testu zaharra eta berria.</param>
    private void Azala_Aldatu(object igorlea, TextChangedEventArgs e)
    {
        AzalaAurrebistaEguneratu();
    }

    /// <summary>
    /// Azalaren aurrebista jartzen du idatzitako fitxategi-izenarekin. Irudia
    /// Resources/Images karpetan ez badago, aurrebista hutsik geratzen da.
    /// </summary>
    private void AzalaAurrebistaEguneratu()
    {
        string izena = (AzalaSarrera.Text ?? "").Trim();
        AzalaAurrebista.Source = izena.Length == 0 ? null : ImageSource.FromFile(izena);
    }

    /// <summary>
    /// Edozein eremu aldatzean (testua, data edo hautatzailea) formularioa berriro balidatzen du.
    /// </summary>
    /// <param name="igorlea">Aldatu den kontrola.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void Eremua_Aldatu(object igorlea, EventArgs e)
    {
        // Eremu bat aldatzean, leku-testuak eta data-mendeko egoerak eguneratzen dira balidatu aurretik.
        LekuTestuakEguneratu();
        PrezioEgoeraEguneratu();
        PuntuazioEgoeraEguneratu();
        Balidatu();
    }

    /// <summary>
    /// "Prezioa zehaztu gabe" kontrol-laukia markatzean edo desmarkatzean, prezioaren
    /// eremua aktibatu edo desaktibatzen du eta formularioa berriro balidatzen du.
    /// </summary>
    /// <param name="igorlea">Aldatu den kontrol-laukia.</param>
    /// <param name="e">Kontrol-laukiaren egoera berria.</param>
    private void PrezioZehaztuGabe_Aldatu(object igorlea, CheckedChangedEventArgs e)
    {
        PrezioEgoeraEguneratu();
        Balidatu();
    }

    /// <summary>
    /// Prezioaren eremuen egoera eguneratzen du. "Prezioa zehaztu gabe" aukera argitaratu
    /// gabeko jokoetan bakarrik erabil daiteke (argitalpen-data gaur baino geroagokoa); bestela,
    /// laukia desmarkatu eta desaktibatzen da. Laukia markatuta badago, prezioaren testu-eremua
    /// hustu eta desaktibatzen da, ez baita preziorik behar.
    /// </summary>
    private void PrezioEgoeraEguneratu()
    {
        // DatePicker-aren data null izan daiteke (.NET 10); hala bada, gaurko data erabiltzen da.
        DateTime data = (DataAukeratzailea.Date ?? DateTime.Today).Date;
        bool etorkizunekoa = data > DateTime.Today;

        // Argitaratutako jokoek prezio zehatza izan behar dute.
        if (!etorkizunekoa && PrezioZehaztuGabeLaukia.IsChecked)
        {
            PrezioZehaztuGabeLaukia.IsChecked = false;
        }
        PrezioZehaztuGabeLaukia.IsEnabled = etorkizunekoa;
        PrezioZehaztuGabeEtiketa.Opacity = etorkizunekoa ? 1 : 0.4;

        // Prezioa zehaztu gabe badago, testu-eremua hustu eta blokeatu.
        bool zehaztuGabe = PrezioZehaztuGabeLaukia.IsChecked;
        if (zehaztuGabe && !string.IsNullOrEmpty(PrezioaSarrera.Text))
        {
            PrezioaSarrera.Text = "";
        }
        PrezioaSarrera.IsEnabled = !zehaztuGabe;
        PrezioaSarrera.Placeholder = zehaztuGabe ? "Zehaztu gabe" : "Adib.: 59.99";
    }

    /// <summary>
    /// "Puntuazioa zehaztu gabe" kontrol-laukia markatzean edo desmarkatzean, puntuazioaren
    /// eremua aktibatu edo desaktibatzen du eta formularioa berriro balidatzen du.
    /// </summary>
    /// <param name="igorlea">Aldatu den kontrol-laukia.</param>
    /// <param name="e">Kontrol-laukiaren egoera berria.</param>
    private void PuntuazioZehaztuGabe_Aldatu(object igorlea, CheckedChangedEventArgs e)
    {
        PuntuazioEgoeraEguneratu();
        Balidatu();
    }

    /// <summary>
    /// Puntuazioaren eremuen egoera eguneratzen du, prezioarenaren modu berean.
    /// "Puntuazioa zehaztu gabe" aukera argitaratu gabeko jokoetan bakarrik erabil daiteke
    /// (argitalpen-data gaur baino geroagokoa); bestela, laukia desmarkatu eta desaktibatzen da.
    /// Laukia markatuta badago, puntuazioaren testu-eremua hustu eta desaktibatzen da.
    /// </summary>
    private void PuntuazioEgoeraEguneratu()
    {
        // DatePicker-aren data null izan daiteke (.NET 10); hala bada, gaurko data erabiltzen da.
        DateTime data = (DataAukeratzailea.Date ?? DateTime.Today).Date;
        bool etorkizunekoa = data > DateTime.Today;

        // Argitaratutako jokoek puntuazioa izan behar dute.
        if (!etorkizunekoa && PuntuazioZehaztuGabeLaukia.IsChecked)
        {
            PuntuazioZehaztuGabeLaukia.IsChecked = false;
        }
        PuntuazioZehaztuGabeLaukia.IsEnabled = etorkizunekoa;
        PuntuazioZehaztuGabeEtiketa.Opacity = etorkizunekoa ? 1 : 0.4;

        // Puntuazioa zehaztu gabe badago, testu-eremua hustu eta blokeatu.
        bool zehaztuGabe = PuntuazioZehaztuGabeLaukia.IsChecked;
        if (zehaztuGabe && !string.IsNullOrEmpty(PuntuazioaSarrera.Text))
        {
            PuntuazioaSarrera.Text = "";
        }
        PuntuazioaSarrera.IsEnabled = !zehaztuGabe;
        PuntuazioaSarrera.Placeholder = zehaztuGabe ? "Zehaztu gabe" : "Adib.: 8.5";
    }

    /// <summary>
    /// Hautatzaileen gaineko leku-testuak ("Aukeratu generoa", "Aukeratu garatzailea")
    /// erakutsi edo ezkutatzen ditu: hautatzailean ezer aukeratu gabe badago bakarrik ikusten dira.
    /// </summary>
    private void LekuTestuakEguneratu()
    {
        GeneroaLekuTestua.IsVisible = GeneroaHautatzailea.SelectedIndex < 0;
        GaratzaileaLekuTestua.IsVisible = GaratzaileaHautatzailea.SelectedIndex < 0;
    }

    /// <summary>
    /// Hautatzaile baten leku-testuan klik egitean, dagokion hautatzailearen zerrenda zabaltzen du.
    /// Horrela, eremuaren edozein lekutan klik eginda (testuaren gainean ere) zerrenda irekitzen da.
    /// </summary>
    /// <param name="igorlea">Sakatutako leku-testua (generoarena edo garatzailearena).</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void LekuTestua_Sakatuta(object igorlea, TappedEventArgs e)
    {
        // Sakatutako etiketaren arabera, dagokion hautatzailea aukeratzen da.
        Picker hautatzailea = igorlea == GeneroaLekuTestua ? GeneroaHautatzailea : GaratzaileaHautatzailea;
        HautatzaileaZabaldu(hautatzailea);
    }

    /// <summary>
    /// Hautatzaile baten aukera-zerrenda kodetik zabaltzen du. Windows-en, atzean dagoen
    /// ComboBox natiboaren zerrenda irekitzen da zuzenean; beste plataformetan, hautatzaileari
    /// fokua ematen zaio (horrek zerrenda irekitzen du).
    /// </summary>
    /// <param name="hautatzailea">Zabaldu beharreko hautatzailea.</param>
    private static void HautatzaileaZabaldu(Picker hautatzailea)
    {
#if WINDOWS
        if (hautatzailea.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.ComboBox konboa)
        {
            konboa.IsDropDownOpen = true;
            return;
        }
#endif
        hautatzailea.Focus();
    }

    /// <summary>
    /// Plataforma baten kontrol-laukia markatzean edo desmarkatzean, aukeraren egoera
    /// eguneratzen du eta formularioa berriro balidatzen du.
    /// </summary>
    /// <param name="igorlea">Aldatu den kontrol-laukia (bere BindingContext-a PlataformaAukera da).</param>
    /// <param name="e">Kontrol-laukiaren egoera berria.</param>
    private void Plataforma_Aldatu(object igorlea, CheckedChangedEventArgs e)
    {
        // Aukeraren egoera eguneratu ondoren, gutxienez plataforma bat badagoela balidatzen da.
        if (igorlea is CheckBox laukia && laukia.BindingContext is PlataformaAukera aukera)
        {
            aukera.Aukeratuta = e.Value;
        }
        Balidatu();
    }

    /// <summary>
    /// Testu bat zenbaki hamartar bihurtzen saiatzen da; koma eta puntua onartzen ditu.
    /// </summary>
    /// <param name="testua">Bihurtu beharreko testua (null izan daiteke).</param>
    /// <param name="balioa">Irteera: bihurtutako zenbakia (zuzena ez bada, 0).</param>
    /// <returns>True testua zenbaki baliozkoa bada; bestela, false.</returns>
    private static bool ZenbakiaIrakurri(string? testua, out double balioa)
    {
        // Koma puntu bihurtzen da, kultura neutroarekin beti berdin irakurtzeko.
        string garbia = (testua ?? "").Trim().Replace(',', '.');
        return double.TryParse(garbia, NumberStyles.Float, CultureInfo.InvariantCulture, out balioa);
    }

    /// <summary>
    /// Eremu guztiak balidatzen ditu: izena, generoa eta garatzailea beteta; prezioa 0 edo handiagoa
    /// (zehaztu gabe markatuta ez badago);
    /// puntuazioa 0 eta 10 artean (zehaztu gabe markatuta ez badago); gutxienez plataforma bat. Lehen errorearen mezua erakusten du
    /// eta Gorde botoia dena zuzena denean soilik aktibatzen du.
    /// </summary>
    /// <returns>True eremu guztiak zuzenak badira; bestela, false.</returns>
    private bool Balidatu()
    {
        if (!hasieratuta) return false;

        string mezua = "";

        // Prezioa aldez aurretik irakurtzen da; "zehaztu gabe" markatuta badago, ez da egiaztatzen.
        bool prezioaZehaztuGabe = PrezioZehaztuGabeLaukia.IsChecked;
        bool prezioaIrakurrita = ZenbakiaIrakurri(PrezioaSarrera.Text, out double prezioa);

        // Puntuazioarekin berdin: "zehaztu gabe" markatuta badago, ez da egiaztatzen.
        bool puntuazioaZehaztuGabe = PuntuazioZehaztuGabeLaukia.IsChecked;
        bool puntuazioaIrakurrita = ZenbakiaIrakurri(PuntuazioaSarrera.Text, out double puntuazioa);

        // Baldintzak ordenan egiaztatzen dira; lehen akatsa bakarrik erakusten da.
        if (string.IsNullOrWhiteSpace(IzenaSarrera.Text))
        {
            mezua = "Izena nahitaezkoa da.";
        }
        else if (GeneroaHautatzailea.SelectedItem == null)
        {
            mezua = "Generoa aukeratu behar da.";
        }
        else if (GaratzaileaHautatzailea.SelectedItem == null)
        {
            mezua = "Garatzailea aukeratu behar da.";
        }
        else if (!prezioaZehaztuGabe && !prezioaIrakurrita)
        {
            mezua = "Prezioa zenbaki baliozkoa izan behar da.";
        }
        else if (!prezioaZehaztuGabe && prezioa < 0)
        {
            mezua = "Prezioa ezin da negatiboa izan.";
        }
        else if (!puntuazioaZehaztuGabe && !puntuazioaIrakurrita)
        {
            mezua = "Puntuazioa zenbaki baliozkoa izan behar da.";
        }
        else if (!puntuazioaZehaztuGabe && (puntuazioa < 0 || puntuazioa > 10))
        {
            mezua = "Puntuazioa 0 eta 10 artekoa izan behar da.";
        }
        else if (!plataformaAukerak.Any(a => a.Aukeratuta))
        {
            mezua = "Gutxienez plataforma bat aukeratu behar da.";
        }

        bool zuzena = mezua == "";
        ErroreEtiketa.Text = mezua;
        GordeBotoia.IsEnabled = zuzena;
        return zuzena;
    }

    /// <summary>
    /// Gorde botoia: datuak balidatu ondoren joko berria sortzen du (alta) edo lehendik
    /// dagoena eguneratzen du (edizioa), bilduma fitxategian gordetzen du eta orri nagusiari
    /// jokoa irekitzeko eskatzen dio.
    /// </summary>
    /// <param name="igorlea">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void GordeBotoia_Klik(object igorlea, EventArgs e)
    {
        if (!Balidatu()) return;

        // Prezio eta puntuazio balioak irakurtzen dira gorde aurretik.
        bool prezioaZehaztuGabe = PrezioZehaztuGabeLaukia.IsChecked;
        bool puntuazioaZehaztuGabe = PuntuazioZehaztuGabeLaukia.IsChecked;
        ZenbakiaIrakurri(PrezioaSarrera.Text, out double prezioa);
        ZenbakiaIrakurri(PuntuazioaSarrera.Text, out double puntuazioa);

        // Edizioan objektu bera aldatzen da; altan objektu berria sortzen da.
        Bideojokoa jokoa = editatzekoJokoa ?? new Bideojokoa();

        jokoa.Izena = IzenaSarrera.Text.Trim();
        jokoa.Azala = (AzalaSarrera.Text ?? "").Trim();
        // DatePicker-aren data null izan daiteke (.NET 10); hala bada, gaurko data erabiltzen da.
        jokoa.ArgitalpenData = DataAukeratzailea.Date ?? DateTime.Today;
        jokoa.Generoa = (string)GeneroaHautatzailea.SelectedItem;
        jokoa.Garatzailea = (Garatzailea)GaratzaileaHautatzailea.SelectedItem;
        // Prezioa zehaztu gabe badago, 0 gordetzen da (ez da erabiltzen).
        jokoa.PrezioaZehaztuGabe = prezioaZehaztuGabe;
        jokoa.Prezioa = prezioaZehaztuGabe ? 0 : prezioa;
        // Puntuazioa zehaztu gabe badago, 0 gordetzen da (ez da erabiltzen).
        jokoa.PuntuazioaZehaztuGabe = puntuazioaZehaztuGabe;
        jokoa.Puntuazioa = puntuazioaZehaztuGabe ? 0 : puntuazioa;
        // Aukeratutako plataformen izenak bakarrik gordetzen dira zerrendan.
        jokoa.Plataformak = plataformaAukerak
            .Where(a => a.Aukeratuta)
            .Select(a => a.Izena)
            .ToList();

        // Alta bada, jokoa memoriako zerrendara gehitzen da.
        if (editatzekoJokoa == null)
        {
            DatuMotorra.Bideojokoak.Add(jokoa);
        }

        // Aldaketak fitxategian gordetzen dira, aplikazioa berriro irekitzean ere egon daitezen.
        if (!DatuMotorra.Gorde())
        {
            ErroreEtiketa.Text = "Jokoa gorde da, baina ezin izan da fitxategian idatzi.";
        }

        // Orri nagusiari abisatzen zaio gordetako jokoa ireki dezan.
        Gordeta?.Invoke(jokoa);
    }

    /// <summary>
    /// Utzi edo Atzera botoia: aldaketarik gorde gabe aurreko bistara itzultzeko eskatzen dio orri nagusiari.
    /// </summary>
    /// <param name="igorlea">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void UtziBotoia_Klik(object igorlea, EventArgs e)
    {
        // Ez da ezer gordetzen; orri nagusiak erabakitzen du nora itzuli.
        Utzita?.Invoke();
    }
}
