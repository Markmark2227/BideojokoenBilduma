using System.Text.Json.Serialization;

namespace BideojokoenBilduma;

/// <summary>
/// Bideojokoak garatzen dituen konpainia baten datuak gordetzen dituen klasea.
/// </summary>
public class Garatzailea
{
    /// <summary>Konpainiaren izena.</summary>
    public string Izena { get; set; } = "";

    /// <summary>Konpainiaren egoitza dagoen herrialdea.</summary>
    public string Herrialdea { get; set; } = "";

    /// <summary>Konpainia sortu zen urtea.</summary>
    public int FundazioUrtea { get; set; }

    /// <summary>Konpainiaren webgunearen helbidea (https://...).</summary>
    public string Webgunea { get; set; } = "";

    /// <summary>
    /// Izenaren lehen letra larriz (avatar borobilean erakusteko).
    /// Izena hutsik badago, "?" itzultzen du. Ez da fitxategian gordetzen (izenetik kalkulatzen da).
    /// </summary>
    [JsonIgnore]
    public string Hasierakoa => Izena.Length > 0 ? Izena.Substring(0, 1).ToUpper() : "?";
}
