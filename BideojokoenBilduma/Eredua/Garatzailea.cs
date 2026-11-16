namespace BideojokoenBilduma;

// Bideojokoak garatzen dituen konpainia baten datuak gordetzen dituen klasea.
public class Garatzailea
{
    public string Izena { get; set; } = "";
    public string Herrialdea { get; set; } = "";
    public int FundazioUrtea { get; set; }
    public string Webgunea { get; set; } = "";

    // Izenaren lehen letra larriz (avatar borobilean erakusteko).
    public string Hasierakoa => Izena.Length > 0 ? Izena.Substring(0, 1).ToUpper() : "?";
}
