namespace BideojokoenBilduma;

/// <summary>
/// Garatzaile berriak sortzeko formularioa. Eremu guztiak zuzen bete arte Gorde botoia
/// desaktibatuta dago. Gordetzean, garatzailea memoriako zerrendara gehitzen da eta
/// fitxategian gordetzen da, aplikazioa berriro irekitzean ere egon dadin.
/// </summary>
public partial class GaratzaileFormularioBista : ContentView
{
    /// <summary>Garatzailea gordetzean jaurtitzen da (sortutako garatzailea bidaltzen du).</summary>
    public event Action<Garatzailea>? Gordeta;

    /// <summary>Utzi edo Atzera botoia sakatzean jaurtitzen da.</summary>
    public event Action? Utzita;

    /// <summary>Fundazio-urte baliozko txikiena.</summary>
    private const int UrteMinimoa = 1800;

    /// <summary>Formularioa guztiz prestatu den adierazten du (balidazio goiztiarrak saihesteko).</summary>
    private bool hasieratuta = false;

    /// <summary>
    /// Eraikitzailea: formularioaren kontrolak hasieratzen ditu.
    /// </summary>
    public GaratzaileFormularioBista()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Formularioa erakustean deitzen da: eremu guztiak hustu eta aurrebista berrezartzen ditu.
    /// </summary>
    public void Prestatu()
    {
        // Eremuak hustean gertaerak jaurtitzen dira; bitartean ez da balidatzen.
        hasieratuta = false;
        IzenaSarrera.Text = "";
        HerrialdeaSarrera.Text = "";
        UrteaSarrera.Text = "";
        WebguneaSarrera.Text = "";
        AurrebistaEguneratu();

        hasieratuta = true;
        Balidatu();
    }

    /// <summary>
    /// Edozein eremu aldatzean, aurrebista eguneratzen du eta formularioa berriro balidatzen du.
    /// </summary>
    /// <param name="igorlea">Aldatu den testu-sarrera.</param>
    /// <param name="e">Testu zaharra eta berria.</param>
    private void Eremua_Aldatu(object igorlea, TextChangedEventArgs e)
    {
        // Aldaketa bakoitzean txartelaren aurrebista eta botoiaren egoera eguneratzen dira.
        AurrebistaEguneratu();
        Balidatu();
    }

    /// <summary>
    /// Goiko aurrebista-txartela eguneratzen du idatzitako izenarekin eta herrialdearekin
    /// (avatarrean izenaren lehen letra). Eremuak hutsik badaude, testu lagungarriak erakusten dira.
    /// </summary>
    private void AurrebistaEguneratu()
    {
        string izena = (IzenaSarrera.Text ?? "").Trim();
        string herrialdea = (HerrialdeaSarrera.Text ?? "").Trim();

        // Izenik ez badago, "?" jarri eta lehenetsitako testuak erakusten dira.
        AvatarAurrebista.Text = izena.Length > 0 ? izena.Substring(0, 1).ToUpper() : "?";
        IzenaAurrebista.Text = izena.Length > 0 ? izena : "Garatzailearen izena";
        HerrialdeaAurrebista.Text = herrialdea.Length > 0 ? herrialdea : "Herrialdea";
    }

    /// <summary>
    /// Webgune baten helbidea baliozkoa den egiaztatzen du: http edo https motako helbide osoa izan behar du.
    /// </summary>
    /// <param name="helbidea">Egiaztatu beharreko helbidea.</param>
    /// <returns>True helbidea baliozkoa bada; bestela, false.</returns>
    private static bool WebguneZuzena(string helbidea)
    {
        return Uri.TryCreate(helbidea, UriKind.Absolute, out Uri? uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    /// <summary>
    /// Eremu guztiak balidatzen ditu: izena beteta eta errepikatu gabe; herrialdea beteta;
    /// fundazio-urtea zenbaki osoa, UrteMinimoa eta aurtengo urtearen artean; eta webgunea,
    /// idatzita badago, http(s) helbide baliozkoa. Lehen errorearen mezua erakusten du eta
    /// Gorde botoia dena zuzena denean soilik aktibatzen du.
    /// </summary>
    /// <returns>True eremu guztiak zuzenak badira; bestela, false.</returns>
    private bool Balidatu()
    {
        if (!hasieratuta) return false;

        string izena = (IzenaSarrera.Text ?? "").Trim();
        string webgunea = (WebguneaSarrera.Text ?? "").Trim();
        string mezua = "";

        // Baldintzak ordenan egiaztatzen dira; lehen akatsa bakarrik erakusten da.
        if (izena.Length == 0)
        {
            mezua = "Izena nahitaezkoa da.";
        }
        else if (DatuMotorra.GaratzaileaBadago(izena))
        {
            mezua = "Izen hori duen garatzaile bat badago jada.";
        }
        else if (string.IsNullOrWhiteSpace(HerrialdeaSarrera.Text))
        {
            mezua = "Herrialdea nahitaezkoa da.";
        }
        else if (!int.TryParse((UrteaSarrera.Text ?? "").Trim(), out int urtea))
        {
            mezua = "Fundazio-urtea zenbaki osoa izan behar da.";
        }
        else if (urtea < UrteMinimoa || urtea > DateTime.Today.Year)
        {
            mezua = $"Fundazio-urtea {UrteMinimoa} eta {DateTime.Today.Year} artekoa izan behar da.";
        }
        else if (webgunea.Length > 0 && !WebguneZuzena(webgunea))
        {
            mezua = "Webguneak http:// edo https:// helbide osoa izan behar du.";
        }

        // Errore-mezurik ez badago (mezua == ""), formularioa baliozkoa da eta Gorde gaitzen da.
        bool zuzena = mezua == "";
        ErroreEtiketa.Text = mezua;
        GordeBotoia.IsEnabled = zuzena;
        return zuzena;
    }

    /// <summary>
    /// Gorde botoia: datuak balidatu ondoren garatzaile berria sortzen du, memoriako zerrendara
    /// gehitzen du, fitxategian gordetzen du eta orri nagusiari garatzailea erakusteko eskatzen dio.
    /// </summary>
    /// <param name="igorlea">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void GordeBotoia_Klik(object igorlea, EventArgs e)
    {
        // Azken egiaztapena gorde aurretik, balidazioa saihestu ez dadin.
        if (!Balidatu()) return;

        // Balioak garbituta (Trim) hartzen dira Garatzailea objektu berria osatzeko.
        Garatzailea garatzailea = new()
        {
            Izena = IzenaSarrera.Text.Trim(),
            Herrialdea = HerrialdeaSarrera.Text.Trim(),
            FundazioUrtea = int.Parse(UrteaSarrera.Text.Trim()),
            Webgunea = (WebguneaSarrera.Text ?? "").Trim()
        };

        DatuMotorra.Garatzaileak.Add(garatzailea);

        // Fitxategian gordetzen da; huts egiten badu, abisatu (memorian behintzat badago).
        if (!DatuMotorra.Gorde())
        {
            ErroreEtiketa.Text = "Garatzailea sortu da, baina ezin izan da fitxategian gorde.";
        }

        // Orri nagusiari jakinarazten zaio sortutako garatzailearekin bista eguneratzeko.
        Gordeta?.Invoke(garatzailea);
    }

    /// <summary>
    /// Utzi edo Atzera botoia: ezer gorde gabe aurreko bistara itzultzeko eskatzen dio orri nagusiari.
    /// </summary>
    /// <param name="igorlea">Sakatutako botoia.</param>
    /// <param name="e">Gertaeraren datuak (ez dira erabiltzen).</param>
    private void UtziBotoia_Klik(object igorlea, EventArgs e)
    {
        Utzita?.Invoke();
    }
}
