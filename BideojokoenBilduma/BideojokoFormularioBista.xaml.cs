using System.Globalization;

namespace BideojokoenBilduma;

// Bideojokoen alta eta edizio formularioa.
// Prestatu metodoak jokorik jasotzen ez badu, alta egiten du; jokoa jasotzen badu, hura editatzen du.
public partial class BideojokoFormularioBista : ContentView
{
    // Jokoa gordetzean jaurtitzen da (gordetako jokoa bidaltzen du).
    public event Action<Bideojokoa>? Gordeta;

    // Utzi edo atzera botoia sakatzean jaurtitzen da.
    public event Action? Utzita;

    // Editatzen ari garen jokoa (alta egiten bada, null).
    private Bideojokoa? editatzekoJokoa;

    // Plataforma erabilgarrien zerrenda, aukeratuta dauden ala ez adierazita.
    private List<PlataformaAukera> plataformaAukerak = new();

    // Formularioa guztiz prestatu den adierazten du (balidazio goiztiarrak saihesteko).
    private bool hasieratuta = false;

    // Eraikitzailea: aukeratzaileen zerrenda estatikoak kargatzen ditu.
    public BideojokoFormularioBista()
    {
        InitializeComponent();
        GeneroaPicker.ItemsSource = DatuMotorra.Generoak;
        GaratzaileaPicker.ItemsSource = DatuMotorra.Garatzaileak;
    }

    // Formularioa erakustean deitzen da: eremu guztiak garbitzen ditu (alta) edo
    // jokoaren datuekin betetzen ditu (edizioa), eta plataformen aukerak berriro sortzen ditu.
    public void Prestatu(Bideojokoa? jokoa)
    {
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
        BindableLayout.SetItemsSource(PlataformenLayout, plataformaAukerak);

        IzenaEntry.Text = jokoa?.Izena ?? "";
        AzalaEntry.Text = jokoa?.Azala ?? "";
        DataAukeratzailea.Date = jokoa?.ArgitalpenData ?? DateTime.Today;
        GeneroaPicker.SelectedItem = jokoa?.Generoa;
        GaratzaileaPicker.SelectedItem = jokoa?.Garatzailea;
        PrezioaEntry.Text = jokoa == null ? "" : jokoa.Prezioa.ToString(CultureInfo.InvariantCulture);
        PuntuazioaEntry.Text = jokoa == null ? "" : jokoa.Puntuazioa.ToString(CultureInfo.InvariantCulture);
        AzalaAurrebistaEguneratu();

        hasieratuta = true;
        Balidatu();
    }

    // Azalaren fitxategi-izena aldatzean, aurrebista eguneratzen du.
    private void Azala_Aldatu(object sender, TextChangedEventArgs e)
    {
        AzalaAurrebistaEguneratu();
    }

    // Azalaren aurrebista jartzen du. Irudia Resources/Images karpetan ez badago,
    // aurrebista hutsik geratzen da.
    private void AzalaAurrebistaEguneratu()
    {
        string izena = (AzalaEntry.Text ?? "").Trim();
        AzalaAurrebista.Source = izena.Length == 0 ? null : ImageSource.FromFile(izena);
    }

    // Edozein eremu aldatzean (testua, data edo aukeratzailea) formularioa berriro balidatzen du.
    private void Eremua_Aldatu(object sender, EventArgs e)
    {
        Balidatu();
    }

    // Plataforma baten kontrol-laukia markatzean edo desmarkatzean, aukeraren egoera
    // eguneratzen du eta formularioa berriro balidatzen du.
    private void Plataforma_Aldatu(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox laukia && laukia.BindingContext is PlataformaAukera aukera)
        {
            aukera.Aukeratuta = e.Value;
        }
        Balidatu();
    }

    // Testu bat zenbaki hamartar bihurtzen saiatzen da; koma eta puntua onartzen ditu.
    // Zuzena bada true itzultzen du eta zenbakia "balioa" parametroan uzten du.
    private static bool ZenbakiaIrakurri(string? testua, out double balioa)
    {
        string garbia = (testua ?? "").Trim().Replace(',', '.');
        return double.TryParse(garbia, NumberStyles.Float, CultureInfo.InvariantCulture, out balioa);
    }

    // Eremu guztiak balidatzen ditu: izena, generoa, garatzailea beteta; prezioa >= 0;
    // puntuazioa 0 eta 10 artean; gutxienez plataforma bat. Errore-mezua erakusten du eta
    // Gorde botoia aktibatzen du soilik dena zuzena bada. Zuzena bada true itzultzen du.
    private bool Balidatu()
    {
        if (!hasieratuta) return false;

        string mezua = "";

        if (string.IsNullOrWhiteSpace(IzenaEntry.Text))
        {
            mezua = "Izena nahitaezkoa da.";
        }
        else if (GeneroaPicker.SelectedItem == null)
        {
            mezua = "Generoa aukeratu behar da.";
        }
        else if (GaratzaileaPicker.SelectedItem == null)
        {
            mezua = "Garatzailea aukeratu behar da.";
        }
        else if (!ZenbakiaIrakurri(PrezioaEntry.Text, out double prezioa))
        {
            mezua = "Prezioa zenbaki baliozkoa izan behar da.";
        }
        else if (prezioa < 0)
        {
            mezua = "Prezioa ezin da negatiboa izan.";
        }
        else if (!ZenbakiaIrakurri(PuntuazioaEntry.Text, out double puntuazioa))
        {
            mezua = "Puntuazioa zenbaki baliozkoa izan behar da.";
        }
        else if (puntuazioa < 0 || puntuazioa > 10)
        {
            mezua = "Puntuazioa 0 eta 10 artekoa izan behar da.";
        }
        else if (!plataformaAukerak.Any(a => a.Aukeratuta))
        {
            mezua = "Gutxienez plataforma bat aukeratu behar da.";
        }

        bool zuzena = mezua == "";
        ErroEtiketa.Text = mezua;
        GordeBotoia.IsEnabled = zuzena;
        return zuzena;
    }

    // Gorde botoia: datuak balidatu ondoren joko berria sortzen du (alta) edo lehendik
    // dagoena eguneratzen du (edizioa), eta Bideojokoak bistara itzultzeko eskatzen du.
    private void GordeBotoia_Clicked(object sender, EventArgs e)
    {
        if (!Balidatu()) return;

        ZenbakiaIrakurri(PrezioaEntry.Text, out double prezioa);
        ZenbakiaIrakurri(PuntuazioaEntry.Text, out double puntuazioa);

        Bideojokoa jokoa = editatzekoJokoa ?? new Bideojokoa();

        jokoa.Izena = IzenaEntry.Text.Trim();
        jokoa.Azala = (AzalaEntry.Text ?? "").Trim();
        // DatePicker-aren data null izan daiteke (.NET 10); hala bada, gaurko data erabiltzen da.
        jokoa.ArgitalpenData = DataAukeratzailea.Date ?? DateTime.Today;
        jokoa.Generoa = (string)GeneroaPicker.SelectedItem;
        jokoa.Garatzailea = (Garatzailea)GaratzaileaPicker.SelectedItem;
        jokoa.Prezioa = prezioa;
        jokoa.Puntuazioa = puntuazioa;
        jokoa.Plataformak = plataformaAukerak
            .Where(a => a.Aukeratuta)
            .Select(a => a.Izena)
            .ToList();

        // Alta bada, jokoa memoriako zerrendara gehitzen da.
        if (editatzekoJokoa == null)
        {
            DatuMotorra.Bideojokoak.Add(jokoa);
        }

        Gordeta?.Invoke(jokoa);
    }

    // Utzi edo atzera botoia: aldaketarik gorde gabe Bideojokoak bistara itzultzeko eskatzen du.
    private void UtziBotoia_Clicked(object sender, EventArgs e)
    {
        Utzita?.Invoke();
    }
}
