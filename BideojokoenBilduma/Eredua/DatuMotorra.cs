using System.Text.Json;
using Microsoft.Maui.Storage;

namespace BideojokoenBilduma;

/// <summary>
/// Aplikazioaren datu guztiak (garatzaileak eta bideojokoak) kudeatzen dituen klase estatikoa.
/// Datuak memorian erabiltzen dira, baina JSON fitxategi batean ere gordetzen dira, aplikazioa
/// berriro irekitzean aldaketak (alta eta edizioak) ez galtzeko. Fitxategirik ez badago
/// (lehen aldia), hasierako adibide-datuak kargatzen dira.
/// </summary>
public static class DatuMotorra
{
    /// <summary>
    /// Aukeratu daitezkeen generoak. Menuko genero-iragazkian eta formularioko
    /// genero-hautatzailean erabiltzen dira. Genero batzuk hutsik egon daitezke
    /// (oraindik joko gabe), formularioan joko berriak sailkatzeko erabilgarri egon daitezen.
    /// </summary>
    public static readonly List<string> Generoak = new()
    {
        "Akzioa", "Abentura", "RPG", "Tiroketa", "Estrategia", "Simulazioa",
        "Kirolak", "Lasterketak", "Borroka", "Plataforma", "Survival",
        "Beldurra", "Puzzlea", "Musika"
    };

    /// <summary>Erabilgarri dauden plataformak (formularioko kontrol-laukietan agertzen dira).</summary>
    public static readonly List<string> Plataformak = new()
    {
        "PC", "PlayStation 5", "PlayStation 4", "Xbox Series X/S",
        "Xbox One", "Nintendo Switch", "Nintendo Switch 2", "Mugikorra"
    };

    /// <summary>Bildumako garatzaile guztiak.</summary>
    public static readonly List<Garatzailea> Garatzaileak = new();

    /// <summary>Bildumako bideojoko guztiak (argitaratuak eta argitaratu gabeak).</summary>
    public static readonly List<Bideojokoa> Bideojokoak = new();

    /// <summary>
    /// Datuak gordetzen diren JSON fitxategiaren bide osoa. Aplikazioaren datu-karpetan dago
    /// (Windows-en, %LOCALAPPDATA% barruan), eta aplikazioa ixtean ez da ezabatzen.
    /// </summary>
    public static readonly string FitxategiBidea = Path.Combine(FileSystem.Current.AppDataDirectory, "bilduma.json");

    /// <summary>JSON fitxategia idazteko aukerak: koska eta lerro-jauziekin, irakurterraza izan dadin.</summary>
    private static readonly JsonSerializerOptions JsonAukerak = new() { WriteIndented = true };

    /// <summary>
    /// Eraikitzaile estatikoa: klasea lehen aldiz erabiltzean behin bakarrik exekutatzen da.
    /// Gordetako datuak fitxategitik kargatzen saiatzen da; fitxategirik ez badago edo
    /// irakurtzean akatsen bat badago, hasierako adibide-datuak sortzen ditu. Ondoren,
    /// geroago gehitutako datu berriak falta badira, gehitu eta fitxategian gordetzen ditu.
    /// </summary>
    static DatuMotorra()
    {
        if (!Kargatu())
        {
            HasierakoDatuakSortu();
        }

        // Datu berririk gehitu bada, fitxategia eguneratzen da.
        if (DatuBerriakGehitu())
        {
            Gorde();
        }
    }

    /// <summary>
    /// Proiektuaren bertsio berrietan gehitutako garatzaileak eta jokoak bildumara gehitzen ditu,
    /// oraindik ez badaude. Horrela, lehendik gordetako fitxategia duten erabiltzaileek ere
    /// jasotzen dituzte, beren datuak (altak eta edizioak) galdu gabe.
    /// </summary>
    /// <returns>True zerbait gehitu bada (fitxategia gorde behar da); bestela, false.</returns>
    private static bool DatuBerriakGehitu()
    {
        int garatzaileKopurua = Garatzaileak.Count;
        int jokoKopurua = Bideojokoak.Count;

        // ----- Garatzaile berriak (lehendik badaude, daudenak erabiltzen dira) -----
        Garatzailea playground = GaratzaileaLortuEdoSortu("Playground Games", "Erresuma Batua", 2010, "https://playground-games.com");
        Garatzailea santaMonica = GaratzaileaLortuEdoSortu("Santa Monica Studio", "Estatu Batuak", 1999, "https://sms.playstation.com");
        Garatzailea capcom = GaratzaileaLortuEdoSortu("Capcom", "Japonia", 1979, "https://www.capcom.com");

        // ----- Laster... ataleko joko berriak (prezioa eta puntuazioa oraindik zehaztu gabe) -----
        JokoaGehituEzBadago(JokoaSortu("Fable", "fable.jpg", new DateTime(2027, 2, 23), "RPG",
            new() { "PC", "PlayStation 5", "Xbox Series X/S" }, playground, 0, 0,
            prezioaZehaztuGabe: true, puntuazioaZehaztuGabe: true));

        JokoaGehituEzBadago(JokoaSortu("God of War Laufey", "godofwarlaufey.jpg", new DateTime(2027, 5, 20), "Akzioa",
            new() { "PlayStation 5" }, santaMonica, 0, 0,
            prezioaZehaztuGabe: true, puntuazioaZehaztuGabe: true));

        // Resident Evil Veronica: data ofizialik ez dago (2027 bakarrik); urte-amaiera jartzen da.
        JokoaGehituEzBadago(JokoaSortu("Resident Evil Veronica", "residentevilveronica.jpg", new DateTime(2027, 12, 31), "Beldurra",
            new() { "PC", "PlayStation 5", "Xbox Series X/S" }, capcom, 0, 0,
            prezioaZehaztuGabe: true, puntuazioaZehaztuGabe: true));

        return Garatzaileak.Count != garatzaileKopurua || Bideojokoak.Count != jokoKopurua;
    }

    /// <summary>
    /// Izen jakin bat duen garatzailea itzultzen du. Ez badago, datu horiekin sortu,
    /// bildumara gehitu eta berria itzultzen du.
    /// </summary>
    /// <param name="izena">Garatzailearen izena.</param>
    /// <param name="herrialdea">Egoitza dagoen herrialdea (sortu behar bada).</param>
    /// <param name="urtea">Fundazio-urtea (sortu behar bada).</param>
    /// <param name="webgunea">Webgunearen helbidea (sortu behar bada).</param>
    /// <returns>Lehendik zegoen garatzailea edo sortu berria.</returns>
    private static Garatzailea GaratzaileaLortuEdoSortu(string izena, string herrialdea, int urtea, string webgunea)
    {
        Garatzailea? badago = Garatzaileak.FirstOrDefault(g => g.Izena == izena);
        if (badago != null) return badago;

        Garatzailea berria = new() { Izena = izena, Herrialdea = herrialdea, FundazioUrtea = urtea, Webgunea = webgunea };
        Garatzaileak.Add(berria);
        return berria;
    }

    /// <summary>
    /// Jokoa bildumara gehitzen du, izen bereko jokorik ez badago.
    /// </summary>
    /// <param name="jokoa">Gehitu beharreko jokoa.</param>
    private static void JokoaGehituEzBadago(Bideojokoa jokoa)
    {
        if (!Bideojokoak.Any(j => j.Izena == jokoa.Izena))
        {
            Bideojokoak.Add(jokoa);
        }
    }

    /// <summary>
    /// Bilduma osoa (garatzaileak eta bideojokoak) JSON fitxategian gordetzen du.
    /// Joko edo garatzaile bat sortu edo editatu ondoren deitu behar da.
    /// </summary>
    /// <returns>True ondo gorde bada; false idaztean akatsen bat gertatu bada.</returns>
    public static bool Gorde()
    {
        try
        {
            // Memoriako objektuak gordetzeko formatura bihurtzen dira. Jokoen garatzailea
            // izenaren bidez gordetzen da, objektu bera bi aldiz ez idazteko.
            GordetakoDatuak datuak = new()
            {
                Garatzaileak = Garatzaileak.ToList(),
                Bideojokoak = Bideojokoak.Select(j => new GordetakoJokoa
                {
                    Izena = j.Izena,
                    Azala = j.Azala,
                    ArgitalpenData = j.ArgitalpenData,
                    Generoa = j.Generoa,
                    Plataformak = j.Plataformak,
                    GaratzaileIzena = j.Garatzailea.Izena,
                    Prezioa = j.Prezioa,
                    PrezioaZehaztuGabe = j.PrezioaZehaztuGabe,
                    Puntuazioa = j.Puntuazioa,
                    PuntuazioaZehaztuGabe = j.PuntuazioaZehaztuGabe
                }).ToList()
            };

            string json = JsonSerializer.Serialize(datuak, JsonAukerak);
            File.WriteAllText(FitxategiBidea, json);
            return true;
        }
        catch (Exception)
        {
            // Diskoan idaztean akatsen bat (baimenak, diskoa beteta...): aplikazioak jarraitzen du.
            return false;
        }
    }

    /// <summary>
    /// Gordetako datuak JSON fitxategitik irakurri eta memoriako zerrendetan kargatzen ditu.
    /// Jokoen garatzailea izenaren bidez berreskuratzen da garatzaileen zerrendatik.
    /// </summary>
    /// <returns>True datuak ondo kargatu badira; false fitxategirik ez badago edo akatsen bat badago.</returns>
    private static bool Kargatu()
    {
        try
        {
            if (!File.Exists(FitxategiBidea)) return false;

            string json = File.ReadAllText(FitxategiBidea);
            GordetakoDatuak? datuak = JsonSerializer.Deserialize<GordetakoDatuak>(json);
            if (datuak == null || datuak.Garatzaileak.Count == 0) return false;

            Garatzaileak.Clear();
            Bideojokoak.Clear();
            Garatzaileak.AddRange(datuak.Garatzaileak);

            foreach (GordetakoJokoa gordetakoa in datuak.Bideojokoak)
            {
                // Garatzailea izenaren bidez bilatzen da; aurkitzen ez bada, jokoa ez da kargatzen.
                Garatzailea? garatzailea = Garatzaileak.FirstOrDefault(g => g.Izena == gordetakoa.GaratzaileIzena);
                if (garatzailea == null) continue;

                Bideojokoak.Add(new Bideojokoa
                {
                    Izena = gordetakoa.Izena,
                    Azala = gordetakoa.Azala,
                    ArgitalpenData = gordetakoa.ArgitalpenData,
                    Generoa = gordetakoa.Generoa,
                    Plataformak = gordetakoa.Plataformak,
                    Garatzailea = garatzailea,
                    Prezioa = gordetakoa.Prezioa,
                    PrezioaZehaztuGabe = gordetakoa.PrezioaZehaztuGabe,
                    Puntuazioa = gordetakoa.Puntuazioa,
                    PuntuazioaZehaztuGabe = gordetakoa.PuntuazioaZehaztuGabe
                });
            }
            return true;
        }
        catch (Exception)
        {
            // Fitxategia hondatuta badago, zerrendak hustu eta hasierako datuak erabiliko dira.
            Garatzaileak.Clear();
            Bideojokoak.Clear();
            return false;
        }
    }

    /// <summary>
    /// Hasierako adibide-datuak sortzen ditu (12 garatzaile eta haien jokoak).
    /// Aplikazioa lehen aldiz irekitzean bakarrik erabiltzen da, gordetako fitxategirik ez dagoenean.
    /// </summary>
    private static void HasierakoDatuakSortu()
    {
        // ----- Garatzaileak -----
        var nintendo = new Garatzailea { Izena = "Nintendo", Herrialdea = "Japonia", FundazioUrtea = 1889, Webgunea = "https://www.nintendo.com" };
        var cdProjekt = new Garatzailea { Izena = "CD Projekt RED", Herrialdea = "Polonia", FundazioUrtea = 1994, Webgunea = "https://www.cdprojektred.com" };
        var rockstar = new Garatzailea { Izena = "Rockstar Games", Herrialdea = "Estatu Batuak", FundazioUrtea = 1998, Webgunea = "https://www.rockstargames.com" };
        var valve = new Garatzailea { Izena = "Valve", Herrialdea = "Estatu Batuak", FundazioUrtea = 1996, Webgunea = "https://www.valvesoftware.com" };
        var mojang = new Garatzailea { Izena = "Mojang Studios", Herrialdea = "Suedia", FundazioUrtea = 2009, Webgunea = "https://www.minecraft.net" };
        var illfonic = new Garatzailea { Izena = "IllFonic", Herrialdea = "Estatu Batuak", FundazioUrtea = 2007, Webgunea = "https://www.illfonic.com" };
        var naughtyDog = new Garatzailea { Izena = "Naughty Dog", Herrialdea = "Estatu Batuak", FundazioUrtea = 1984, Webgunea = "https://www.naughtydog.com" };
        var eaSports = new Garatzailea { Izena = "EA Sports", Herrialdea = "Estatu Batuak", FundazioUrtea = 1991, Webgunea = "https://www.ea.com/sports" };
        var visualConcepts = new Garatzailea { Izena = "Visual Concepts", Herrialdea = "Estatu Batuak", FundazioUrtea = 1988, Webgunea = "https://www.vcentertainment.com" };
        var infinityWard = new Garatzailea { Izena = "Infinity Ward", Herrialdea = "Estatu Batuak", FundazioUrtea = 2002, Webgunea = "https://www.infinityward.com" };
        var scsSoftware = new Garatzailea { Izena = "SCS Software", Herrialdea = "Txekia", FundazioUrtea = 1997, Webgunea = "https://scssoft.com" };
        var insomniac = new Garatzailea { Izena = "Insomniac Games", Herrialdea = "Estatu Batuak", FundazioUrtea = 1994, Webgunea = "https://insomniac.games" };

        Garatzaileak.AddRange(new[] { nintendo, cdProjekt, rockstar, valve, mojang, illfonic,
            naughtyDog, eaSports, visualConcepts, infinityWard, scsSoftware, insomniac });

        // ----- Bideojokoak -----
        Bideojokoak.Add(JokoaSortu("The Legend of Zelda: Breath of the Wild", "zelda_botw.jpg", new DateTime(2017, 3, 3), "Abentura", new() { "Nintendo Switch" }, nintendo, 59.99, 9.7));
        Bideojokoak.Add(JokoaSortu("Super Mario Odyssey", "mario_odyssey.jpg", new DateTime(2017, 10, 27), "Plataforma", new() { "Nintendo Switch" }, nintendo, 49.99, 9.5));
        Bideojokoak.Add(JokoaSortu("Cyberpunk 2077", "cyberpunk2077.jpg", new DateTime(2020, 12, 10), "RPG", new() { "PC", "PlayStation 5", "Xbox Series X/S" }, cdProjekt, 59.99, 8.5));
        Bideojokoak.Add(JokoaSortu("Red Dead Redemption 2", "rdr2.jpg", new DateTime(2018, 10, 26), "Abentura", new() { "PC", "PlayStation 4", "PlayStation 5", "Xbox One" }, rockstar, 59.99, 9.7));
        Bideojokoak.Add(JokoaSortu("Grand Theft Auto 5", "gta5.jpg", new DateTime(2013, 9, 17), "Akzioa", new() { "PC", "PlayStation 4", "PlayStation 5", "Xbox One" }, rockstar, 29.99, 9.8));
        Bideojokoak.Add(JokoaSortu("Minecraft", "minecraft.jpg", new DateTime(2011, 11, 18), "Survival", new() { "PC", "PlayStation 4", "PlayStation 5", "Xbox Series X/S", "Nintendo Switch", "Mugikorra" }, mojang, 29.99, 9.0));
        Bideojokoak.Add(JokoaSortu("Friday the 13th: The Game", "viernes13.jpg", new DateTime(2017, 5, 26), "Beldurra", new() { "PC", "PlayStation 5", "Xbox Series X/S", "Nintendo Switch", "Mugikorra" }, illfonic, 26.95, 7.0));
        Bideojokoak.Add(JokoaSortu("The Last of Us", "thelastofus.jpg", new DateTime(2013, 6, 14), "Survival", new() { "PC", "PlayStation 4", "PlayStation 5" }, naughtyDog, 39.99, 9.5));
        Bideojokoak.Add(JokoaSortu("EA Sports FC 27", "fc27.jpg", new DateTime(2026, 9, 25), "Kirolak", new() { "PC", "PlayStation 5", "PlayStation 4", "Xbox Series X/S", "Xbox One", "Nintendo Switch", "Nintendo Switch 2" }, eaSports, 69.99, 7.5));
        Bideojokoak.Add(JokoaSortu("NBA 2K27", "nba2k27.jpg", new DateTime(2026, 9, 4), "Kirolak", new() { "PC", "PlayStation 5", "Xbox Series X/S", "Nintendo Switch 2" }, visualConcepts, 69.99, 7.8));
        Bideojokoak.Add(JokoaSortu("Call of Duty: Modern Warfare 4", "codmw4.jpg", new DateTime(2026, 10, 23), "Akzioa", new() { "PC", "PlayStation 5", "Xbox Series X/S", "Nintendo Switch 2" }, infinityWard, 69.99, 8.6));
        Bideojokoak.Add(JokoaSortu("Counter-Strike: Global Offensive", "csgo.jpg", new DateTime(2012, 8, 21), "Akzioa", new() { "PC" }, valve, 0, 8.3));
        Bideojokoak.Add(JokoaSortu("Euro Truck Simulator 2", "ets2.jpg", new DateTime(2012, 10, 19), "Simulazioa", new() { "PC" }, scsSoftware, 19.99, 8.0));
        Bideojokoak.Add(JokoaSortu("Marvel's Wolverine", "wolverine.jpg", new DateTime(2026, 9, 15), "Akzioa", new() { "PlayStation 5" }, insomniac, 69.99, 7.7));

        // GTA 6: 2026ko azaroaren 19an argitaratzen da. Data hori iristean automatikoki
        // agertuko da Bideojokoak atalean (puntuazioa ere orduan erakutsiko da).
        Bideojokoak.Add(JokoaSortu("Grand Theft Auto 6", "gta6.jpg", new DateTime(2026, 11, 19), "Akzioa", new() { "PlayStation 5", "Xbox Series X/S" }, rockstar, 79.99, 10));
    }

    /// <summary>
    /// Parametroekin Bideojokoa objektu bat sortzen du (hasierako datuak kargatzeko laguntzailea).
    /// </summary>
    /// <param name="izena">Jokoaren izena.</param>
    /// <param name="azala">Resources/Images karpetako irudiaren izena, luzapenarekin (adib. "gta6.jpg").</param>
    /// <param name="data">Argitalpen-data.</param>
    /// <param name="generoa">Jokoaren generoa.</param>
    /// <param name="plataformak">Jokoa erabilgarri dagoen plataformak.</param>
    /// <param name="garatzailea">Jokoa garatu duen konpainia.</param>
    /// <param name="prezioa">Prezioa eurotan (0 = doakoa).</param>
    /// <param name="puntuazioa">Puntuazioa 0tik 10era (0 = puntuatu gabe).</param>
    /// <param name="prezioaZehaztuGabe">Prezioa oraindik ezezaguna den (aukerakoa, lehenetsia false).</param>
    /// <param name="puntuazioaZehaztuGabe">Puntuazioa oraindik ezezaguna den (aukerakoa, lehenetsia false).</param>
    /// <returns>Datu guztiekin betetako Bideojokoa objektu berria.</returns>
    private static Bideojokoa JokoaSortu(string izena, string azala, DateTime data, string generoa,
        List<string> plataformak, Garatzailea garatzailea, double prezioa, double puntuazioa,
        bool prezioaZehaztuGabe = false, bool puntuazioaZehaztuGabe = false)
    {
        return new Bideojokoa
        {
            Izena = izena,
            Azala = azala,
            ArgitalpenData = data,
            Generoa = generoa,
            Plataformak = plataformak,
            Garatzailea = garatzailea,
            Prezioa = prezioa,
            Puntuazioa = puntuazioa,
            PrezioaZehaztuGabe = prezioaZehaztuGabe,
            PuntuazioaZehaztuGabe = puntuazioaZehaztuGabe
        };
    }

    /// <summary>
    /// Garatzaile jakin batek garatutako joko guztiak bilatzen ditu.
    /// </summary>
    /// <param name="garatzailea">Jokoak bilatu nahi zaizkion garatzailea.</param>
    /// <returns>Garatzaile horren joko guztien zerrenda (hutsik egon daiteke).</returns>
    public static List<Bideojokoa> JokoakLortu(Garatzailea garatzailea)
    {
        return Bideojokoak.Where(j => j.Garatzailea == garatzailea).ToList();
    }

    /// <summary>
    /// Izen jakin bat duen garatzailerik dagoen egiaztatzen du (maiuskulak eta minuskulak bereizi gabe).
    /// Garatzaile berria sortzean izenak errepikatzea saihesteko erabiltzen da.
    /// </summary>
    /// <param name="izena">Bilatu beharreko izena.</param>
    /// <returns>True izen hori duen garatzaile bat badago; bestela, false.</returns>
    public static bool GaratzaileaBadago(string izena)
    {
        return Garatzaileak.Any(g => string.Equals(g.Izena.Trim(), izena.Trim(), StringComparison.CurrentCultureIgnoreCase));
    }
}
