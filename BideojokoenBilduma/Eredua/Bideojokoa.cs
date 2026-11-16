using Microsoft.Maui.Graphics;

namespace BideojokoenBilduma;

// Bideojoko baten datu guztiak gordetzen dituen klasea.
public class Bideojokoa
{
    public string Izena { get; set; } = "";

    // Azalaren fitxategi-izena Resources/Images karpetan, luzapenarekin. Adibidez: "elden_ring.jpg".
    public string Azala { get; set; } = "";

    public DateTime ArgitalpenData { get; set; } = DateTime.Today;
    public string Generoa { get; set; } = "";

    // Joko batek plataforma bat baino gehiago izan ditzake.
    public List<string> Plataformak { get; set; } = new();

    public Garatzailea Garatzailea { get; set; } = null!;
    public double Prezioa { get; set; }
    public double Puntuazioa { get; set; }

    // Plataformak komaz bereizitako testu bakar gisa itzultzen ditu (pantailan erakusteko).
    public string PlataformenTestua => string.Join(", ", Plataformak);

    // Jokoa dagoeneko argitaratuta dagoen ala ez (argitalpen-data gaur edo lehenagokoa bada).
    // Argitaratu gabeko jokoak "Laster..." atalean erakusten dira.
    public bool Argitaratuta => ArgitalpenData.Date <= DateTime.Today;

    // Txartelen azpian erakusteko lerroa: generoa eta argitalpen-urtea
    // (argitaratu gabeko jokoetan, data osoa).
    public string Azpititulua => Argitaratuta
        ? $"{Generoa} · {ArgitalpenData.Year}"
        : $"{Generoa} · {ArgitalpenData:yyyy-MM-dd}";

    // Prezioa testu gisa: argitaratu gabe eta prezio gabe bada "Zehaztu gabe",
    // 0 bada "Doakoa", bestela zenbakia eta euro ikurra.
    public string PrezioTestua
    {
        get
        {
            if (Prezioa <= 0) return Argitaratuta ? "Doakoa" : "Zehaztu gabe";
            return $"{Prezioa:0.00} €";
        }
    }

    // Puntuazioa testu gisa: argitaratu gabeko jokoek ez dute puntuaziorik ("—").
    public string PuntuazioTestua => Argitaratuta ? $"{Puntuazioa:0.0}" : "—";

    // Puntuazioaren araberako kolorea (txartelaren txapan erabiltzen da):
    // berdea 9tik gora, horia 7,5etik gora, laranja gainerakoan eta grisa argitaratu gabeko jokoentzat.
    public Color PuntuazioKolorea
    {
        get
        {
            if (!Argitaratuta) return Color.FromArgb("#8A90A0");
            if (Puntuazioa >= 9) return Color.FromArgb("#2ECC71");
            if (Puntuazioa >= 7.5) return Color.FromArgb("#F1C40F");
            return Color.FromArgb("#E67E22");
        }
    }
}
