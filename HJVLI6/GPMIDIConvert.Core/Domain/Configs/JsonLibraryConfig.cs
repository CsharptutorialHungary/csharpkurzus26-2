using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;

using GPMIDIConvert.Core.Domain.Configs.Interfaces;

namespace GPMIDIConvert.Core.Domain.Configs;

/// <summary>
/// JsonLibraryConfig minden gitár Library-nek generikus típusú 
/// konfigurációs beállítások JSON-fájlban történő betöltését,
/// mentését és alapértelmezett értékre visszaállítását végző osztály
/// </summary>
public class JsonLibraryConfig<T> : ILibraryConfig<T> where T : new()
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true
    };

    /// <summary>
    /// Konstruktor létrehozza a JsonLibraryConfig{T} osztály új példányát a megadott konfigurációs
    /// fájl elérési útjával.
    /// 
    /// Elmenti a konfigurációs fájl elérési útvonalát a belső _filePath-be.
    /// </summary>
    public JsonLibraryConfig(string path)
    {
        _filePath = path;
    }

    /// <summary>
    /// LoadConfig betölti a konfigurációt a JSON-fájlból,
    /// vagy ha a fájl még nem létezik, létrehozza és elmenti az alapértelmezett beállításokat.
    /// 
    /// 1. Ellenőrzi, hogy létezik-e a konfigurációs fájl az útvonalon.
    /// 2. defaults: Létrehozza a T típus alapértelmezett példányát.
    /// 3. Kiírja az alapértelmezett konfigurációt a JSON-fájlba.
    /// 4. Visszaadja a létrehozott alapértelmezett beállításokat.
    /// 
    /// 5. .ReadAllText()-el beolvassa a teljes JSON-fájlt szövegként.
    /// 6. Deszerializálja a JSON-szöveget T objektummá.
    /// Ha valahogy az eredmény null, új alapértelmezett példányt ad vissza.
    /// </summary>
    public T LoadConfig()
    {
        if (!File.Exists(_filePath))
        {
            var defaults = new T();
            SaveConfig(defaults);
            return defaults;
        }

        string jsonTxt = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<T>(jsonTxt, options) ?? new T();
    }

    /// <summary>
    /// ResetConfig visszaállítja a konfigurációt alapértelmezett értékekre,
    /// elmenti a fájlba, és visszaadja az új alapértelmezett példányt.
    /// 
    /// 1. Létrehozza a T típus új alapértelmezett példányát.
    /// 2. Felülírja a konfigurációs fájlt az alapértelmezett beállításokkal.
    /// 3. Visszaadja az alapértelmezett konfigurációs objektumot.
    /// </summary>
    public T ResetConfig()
    {
        var defaults = new T();
        SaveConfig(defaults);
        return defaults;
    }

    /// <summary>
    /// SaveConfig szerializálja a megadott beállításokat formázott JSON formátumba,
    /// létrehozza a célkönyvtárat ha szükséges, és kiírja a fájlt.
    /// 
    /// 1. Kiolvassa a konfigurációs fájl elérési útjából a szülőkönyvtár útvonalát.
    /// 2. Ellenőrzi, hogy létezik-e nem üres szülőkönyvtár-útvonal.
    /// 3. Létrehozza a szülőkönyvtárat és a hiányzó mappát, ha még nem létezik.
    /// 4. JsonSerializer.Serialize-al a settings objektumot behúzott JSON-szöveggé alakítja.
    /// 5. File.WriteAllText()-el kiírja a szerializált JSON-szöveget a fájlba.
    /// </summary>
    public void SaveConfig(T settings)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(settings, options);
        File.WriteAllText(_filePath, json);
    }
}

/*
 * FORRÁSOK:
 * Json szerializáció:
 * https://csharptutorial.hu/docs/hellovilag-hellocsharp/12-modern-alkalmazasfejlesztes/json-serialization-system-text-json/
 * https://webmaster442.github.io/ultimatedotnetcheatsheet/112-serialization.html
 * 
 * https://www.youtube.com/watch?v=kj3nPMFTsn0 (Serialization and Deserialization in C# using System.Text.Json | Complete Course)
 * https://www.youtube.com/watch?v=4pqHLyhnuUY (Welcome to System.Text.Json - How to read & write .NET objects as JSON)
 */

/* AI Használat 2 / 3:
 * Saját maga a betöltésnek, mentésnek, és visszaállításának szekvenciája ment a fenti
 * forrásokkal, de önerőmből nem tudtam elég gyorsan rájönni, hogy milyen tipussal lenne
 * legoptimalisabb megoldani, ami Library konfigurációtól függetlenül működik.
 * 
 * Végül azt ajánlotta, hogy generikus tipusokkal érdemes a perzisztenciahoz, amiből lett megírva a
 * ILibraryConfig, ILibraryConfigurator
 */