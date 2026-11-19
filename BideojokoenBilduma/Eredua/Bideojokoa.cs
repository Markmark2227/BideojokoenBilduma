using Microsoft.Maui.Graphics;

namespace BideojokoenBilduma;

/// <summary>
/// Bideojoko baten datu guztiak gordetzen dituen klasea.
/// Datuez gain, pantailan erakusteko testu eta kolore kalkulatuak ere ematen ditu
/// (XAML-eko Binding-ek zuzenean erabiltzen dituzte).
/// </summary>
public class Bideojokoa
{
    /// <summary>Jokoaren izena.</summary>
    public string Izena { get; set; } = "";

    /// <summary>
    /// Azalaren fitxategi-izena Resources/Images karpetan, luzapenarekin.
    /// Adibidez: "gta6.jpg". Hutsik badago, ez da irudirik erakusten.
    /// </summary>
    public string Azala { get; set; } = "";

    /// <summary>Jokoaren argitalpen-data. Etorkizunekoa bada, jokoa "Laster..." atalean agertzen da.</summary>
    public DateTime ArgitalpenData { get; set; } = DateTime.Today;

    /// <summary>Jokoaren generoa (DatuMotorra.Generoak zerrendakoa).</summary>
    public string Generoa { get; set; } = "";

    /// <summary>Jokoa erabilgarri dagoen plataformak. Joko batek plataforma bat baino gehiago izan ditzake.</summary>
    public List<string> Plataformak { get; set; } = new();

    /// <summary>Jokoa garatu duen konpainia.</summary>
    public Garatzailea Garatzailea { get; set; } = null!;

    /// <summary>Prezioa eurotan. 0 bada, doakoa da (PrezioaZehaztuGabe aktibo ez badago).</summary>
    public double Prezioa { get; set; }

    /// <summary>
    /// Prezioa oraindik ezagutzen ez den adierazten du (argitaratu gabeko jokoetarako).
    /// True bada, Prezioa ez da kontuan hartzen eta pantailan "Zehaztu gabe" erakusten da.
    /// </summary>
    public bool PrezioaZehaztuGabe { get; set; }

    /// <summary>Puntuazioa 0tik 10era. 0 bada, oraindik puntuatu gabe dagoela esan nahi du.</summary>
    public double Puntuazioa { get; set; }

    /// <summary>
    /// Puntuazioa oraindik ezagutzen ez den adierazten du (argitaratu gabeko jokoetarako).
    /// True bada, Puntuazioa ez da kontuan hartzen eta pantailan "—" erakusten da.
    /// </summary>
    public bool PuntuazioaZehaztuGabe { get; set; }

    /// <summary>Plataformak komaz bereizitako testu bakar gisa (pantailan erakusteko).</summary>
    public string PlataformenTestua => string.Join(", ", Plataformak);

    /// <summary>
    /// Jokoa dagoeneko argitaratuta dagoen ala ez: argitalpen-data gaur edo lehenagokoa bada, true.
    /// Argitaratu gabeko jokoak "Laster..." atalean erakusten dira, eta data iristean
    /// automatikoki pasatzen dira Bideojokoak atalera.
    /// </summary>
    public bool Argitaratuta => ArgitalpenData.Date <= DateTime.Today;

    /// <summary>
    /// Jokoak puntuazioa duen ala ez: argitaratuta egon behar du, puntuazioa ez du zehaztu gabe
    /// egon behar, eta puntuazioak 0 baino handiagoa izan behar du.
    /// </summary>
    public bool Puntuatuta => Argitaratuta && !PuntuazioaZehaztuGabe && Puntuazioa > 0;

    /// <summary>
    /// Txartelen azpian erakusteko lerroa: generoa eta argitalpen-urtea
    /// (argitaratu gabeko jokoetan, data osoa).
    /// </summary>
    public string Azpititulua => Argitaratuta
        ? $"{Generoa} · {ArgitalpenData.Year}"
        : $"{Generoa} · {ArgitalpenData:yyyy-MM-dd}";

    /// <summary>
    /// Prezioa testu gisa: "Zehaztu gabe" prezioa ezagutzen ez bada, "Doakoa" 0 bada,
    /// eta bestela zenbakia bi hamartarrekin eta euro ikurra.
    /// </summary>
    public string PrezioTestua
    {
        get
        {
            // Prezioa oraindik ezezaguna bada, ez da zenbakirik erakusten.
            if (PrezioaZehaztuGabe) return "Zehaztu gabe";
            if (Prezioa <= 0) return "Doakoa";
            return $"{Prezioa:0.00} €";
        }
    }

    /// <summary>Puntuazioa testu gisa (adib. "8.5"). Puntuatu gabeko jokoetan "—" itzultzen du.</summary>
    public string PuntuazioTestua => Puntuatuta ? $"{Puntuazioa:0.0}" : "—";

    /// <summary>
    /// Puntuazioaren araberako kolorea (txartelaren txapan erabiltzen da):
    /// berdea 9tik gora, horia 7,5etik gora, laranja gainerakoan eta grisa puntuatu gabeko jokoentzat.
    /// </summary>
    public Color PuntuazioKolorea
    {
        get
        {
            if (!Puntuatuta) return Color.FromArgb("#8A90A0");
            if (Puntuazioa >= 9) return Color.FromArgb("#2ECC71");
            if (Puntuazioa >= 7.5) return Color.FromArgb("#F1C40F");
            return Color.FromArgb("#E67E22");
        }
    }
}
