namespace BideojokoenBilduma;

// Aplikazioaren datu guztiak memorian gordetzen dituen klase estatikoa.
// Hasierako datu batzuk kargatzen ditu aplikazioa abiaraztean.
public static class DatuMotorra
{
    // Onartutako generoak: jokoren bat duten generoak soilik (menuko iragazkian
    // eta formularioan jokorik gabeko generoak ez dira erakutsi behar).
    public static readonly List<string> Generoak = new()
    {
        "Akzioa", "Abentura", "RPG", "Simulazioa", "Kirolak",
        "Plataforma", "Survival", "Beldurra"
    };

    // Erabilgarri dauden plataformak.
    public static readonly List<string> Plataformak = new()
    {
        "PC", "PlayStation 5", "PlayStation 4", "Xbox Series X/S",
        "Xbox One", "Nintendo Switch", "Nintendo Switch 2", "Mugikorra"
    };

    public static readonly List<Garatzailea> Garatzaileak = new();
    public static readonly List<Bideojokoa> Bideojokoak = new();

    // Eraikitzaile estatikoa: lehen aldiz erabiltzean hasierako datuak sortzen ditu.
    static DatuMotorra()
    {
        var nintendo = new Garatzailea { Izena = "Nintendo", Herrialdea = "Japonia", FundazioUrtea = 1889, Webgunea = "https://www.nintendo.com" };
        var cdProjekt = new Garatzailea { Izena = "CD Projekt RED", Herrialdea = "Polonia", FundazioUrtea = 1994, Webgunea = "https://www.cdprojektred.com" };
        // FromSoftware kendu da: ez dauka jokorik bildumatik Elden Ring kendu zenetik.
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

        Bideojokoak.Add(JokoaSortu("The Legend of Zelda: Breath of the Wild", "zelda_botw.jpg", new DateTime(2017, 3, 3), "Abentura", new() { "Nintendo Switch" }, nintendo, 59.99, 9.7));
        Bideojokoak.Add(JokoaSortu("Super Mario Odyssey", "mario_odyssey.jpg", new DateTime(2017, 10, 27), "Plataforma", new() { "Nintendo Switch" }, nintendo, 49.99, 9.5));
        Bideojokoak.Add(JokoaSortu("Cyberpunk 2077", "cyberpunk2077.jpg", new DateTime(2020, 12, 10), "RPG", new() { "PC", "PlayStation 5", "Xbox Series X/S" }, cdProjekt, 59.99, 8.5));
        Bideojokoak.Add(JokoaSortu("Red Dead Redemption 2", "rdr2.jpg", new DateTime(2018, 10, 26), "Abentura", new() { "PC", "PlayStation 4", "PlayStation 5", "Xbox One" }, rockstar, 59.99, 9.7));
        Bideojokoak.Add(JokoaSortu("Grand Theft Auto 5", "gta5.jpg", new DateTime(2013, 9, 17), "Akzioa", new() { "PC", "PlayStation 4", "PlayStation 5", "Xbox One" }, rockstar, 29.99, 9.8));
        Bideojokoak.Add(JokoaSortu("Minecraft", "minecraft.jpg", new DateTime(2011, 11, 18), "Survival", new() { "PC", "PlayStation 4", "PlayStation 5", "Xbox Series X/S", "Nintendo Switch", "Mugikorra" }, mojang, 29.99, 9.0));
        Bideojokoak.Add(JokoaSortu("Friday the 13th: The Game", "viernes13.jpg", new DateTime(2017, 5, 26), "Beldurra", new() { "PC", "PlayStation 5", "Xbox Series X/S", "Nintendo Switch", "Mugikorra" }, illfonic, 26.95, 7.0));

        // ----- Joko berriak -----
        Bideojokoak.Add(JokoaSortu("The Last of Us", "thelastofus.jpg", new DateTime(2013, 6, 14), "Survival", new() { "PC", "PlayStation 4", "PlayStation 5" }, naughtyDog, 39.99, 9.5));
        Bideojokoak.Add(JokoaSortu("EA Sports FC 27", "fc27.jpg", new DateTime(2026, 9, 25), "Kirolak", new() { "PC", "PlayStation 5", "PlayStation 4", "Xbox Series X/S", "Xbox One", "Nintendo Switch", "Nintendo Switch 2" }, eaSports, 69.99, 7.5));
        Bideojokoak.Add(JokoaSortu("NBA 2K27", "nba2k27.jpg", new DateTime(2026, 9, 4), "Kirolak", new() { "PC", "PlayStation 5", "Xbox Series X/S", "Nintendo Switch 2" }, visualConcepts, 69.99, 7.8));
        Bideojokoak.Add(JokoaSortu("Call of Duty: Modern Warfare 4", "codmw4.jpg", new DateTime(2026, 10, 23), "Akzioa", new() { "PC", "PlayStation 5", "Xbox Series X/S", "Nintendo Switch 2" }, infinityWard, 69.99, 8.6));
        Bideojokoak.Add(JokoaSortu("Counter-Strike: Global Offensive", "csgo.jpg", new DateTime(2012, 8, 21), "Akzioa", new() { "PC" }, valve, 0, 8.3));
        Bideojokoak.Add(JokoaSortu("Euro Truck Simulator 2", "ets2.jpg", new DateTime(2012, 10, 19), "Simulazioa", new() { "PC" }, scsSoftware, 19.99, 8.0));
        Bideojokoak.Add(JokoaSortu("Marvel's Wolverine", "wolverine.jpg", new DateTime(2026, 9, 15), "Akzioa", new() { "PlayStation 5" }, insomniac, 69.99, 7.7));

        // ----- Laster: oraindik argitaratu gabeko jokoak (data etorkizunean) -----
        // Prezioa eta puntuazioa 0 dira oraindik ez daudelako zehaztuta.
        Bideojokoak.Add(JokoaSortu("Grand Theft Auto 6", "gta6.jpg", new DateTime(2026, 11, 19), "Akzioa", new() { "PlayStation 5", "Xbox Series X/S" }, rockstar, 0, 0));
    }

    // Parametroekin Bideojokoa objektu bat sortu eta itzultzen du (hasierako datuak kargatzeko).
    // "azala" parametroa Resources/Images karpetako irudiaren izena da (luzapenarekin, adib. "gta6.jpg").
    private static Bideojokoa JokoaSortu(string izena, string azala, DateTime data, string generoa,
        List<string> plataformak, Garatzailea garatzailea, double prezioa, double puntuazioa)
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
            Puntuazioa = puntuazioa
        };
    }

    // Garatzaile jakin batek garatutako joko guztiak itzultzen ditu.
    public static List<Bideojokoa> JokoakLortu(Garatzailea garatzailea)
    {
        return Bideojokoak.Where(j => j.Garatzailea == garatzailea).ToList();
    }
}