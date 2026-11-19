namespace BideojokoenBilduma;

/// <summary>
/// Paperontzia bista: erabiltzaileak ezabatutako jokoak erakusten ditu, eta bakoitza
/// bildumara itzultzeko "Berreskuratu" botoia eskaintzen du. Ez dago betiko ezabatzeko aukerarik.
/// </summary>
public partial class PaperontziaBista : ContentView
{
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
            int zutabeak = Math.Max(2, (int)(JokoZerrenda.Width / TxartelZabalera));

            // Zutabe kopurua aldatu bada bakarrik eguneratzen da (sareta alferrik ez marrazteko).
            if (diseinua.Span != zutabeak)
            {
                diseinua.Span = zutabeak;
            }
        }
    }
}
