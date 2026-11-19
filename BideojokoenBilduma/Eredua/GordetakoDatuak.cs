namespace BideojokoenBilduma;

/// <summary>
/// JSON fitxategian gordetzen den edukia: garatzaile guztiak eta bideojoko guztiak.
/// DatuMotorra klaseak erabiltzen du datuak gorde eta kargatzeko.
/// </summary>
public class GordetakoDatuak
{
    /// <summary>Bildumako garatzaile guztiak.</summary>
    public List<Garatzailea> Garatzaileak { get; set; } = new();

    /// <summary>Bildumako bideojoko guztiak, gordetzeko formatuan.</summary>
    public List<GordetakoJokoa> Bideojokoak { get; set; } = new();

    /// <summary>
    /// Paperontzian dauden jokoak (erabiltzaileak ezabatutakoak). Datu guztiekin gordetzen dira,
    /// geroago berreskuratu ahal izateko. Fitxategi zaharretan ez dago zerrenda hau (hutsik kargatzen da).
    /// </summary>
    public List<GordetakoJokoa> Paperontzia { get; set; } = new();
}

/// <summary>
/// Bideojoko bat fitxategian gordetzeko formatua. Bideojokoa klasearen datu berdinak ditu,
/// baina garatzailearen objektu osoaren ordez bere izena bakarrik gordetzen da
/// (kargatzean, izen horren bidez berreskuratzen da garatzailea).
/// </summary>
public class GordetakoJokoa
{
    /// <summary>Jokoaren izena.</summary>
    public string Izena { get; set; } = "";

    /// <summary>Azalaren fitxategi-izena (Resources/Images karpetakoa).</summary>
    public string Azala { get; set; } = "";

    /// <summary>Argitalpen-data.</summary>
    public DateTime ArgitalpenData { get; set; }

    /// <summary>Jokoaren generoa.</summary>
    public string Generoa { get; set; } = "";

    /// <summary>Jokoa erabilgarri dagoen plataformak.</summary>
    public List<string> Plataformak { get; set; } = new();

    /// <summary>Jokoa garatu duen konpainiaren izena.</summary>
    public string GaratzaileIzena { get; set; } = "";

    /// <summary>Prezioa eurotan.</summary>
    public double Prezioa { get; set; }

    /// <summary>Prezioa oraindik zehaztu gabe dagoen ala ez.</summary>
    public bool PrezioaZehaztuGabe { get; set; }

    /// <summary>Puntuazioa 0tik 10era (0 = puntuatu gabe).</summary>
    public double Puntuazioa { get; set; }

    /// <summary>Puntuazioa oraindik zehaztu gabe dagoen ala ez.</summary>
    public bool PuntuazioaZehaztuGabe { get; set; }
}
