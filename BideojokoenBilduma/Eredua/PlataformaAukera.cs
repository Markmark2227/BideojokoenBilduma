namespace BideojokoenBilduma;

/// <summary>
/// Formularioan erabiltzen den klase laguntzailea: plataforma bat eta aukeratuta dagoen ala ez.
/// Formularioko kontrol-lauki (CheckBox) bakoitzak elementu bat izango du lotuta.
/// </summary>
public class PlataformaAukera
{
    /// <summary>Plataformaren izena (adib. "PC").</summary>
    public string Izena { get; set; } = "";

    /// <summary>Erabiltzaileak plataforma hau markatu duen ala ez.</summary>
    public bool Aukeratuta { get; set; }
}
