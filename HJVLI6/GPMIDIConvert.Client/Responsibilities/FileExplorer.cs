using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Client.Responsibilities.Interfaces;

using Spectre.Console;

namespace GPMIDIConvert.Client.Responsibilities;

/// <summary>
/// FileExplorer a konzolalapú fájlböngésző osztály,
/// amely Spectre.Console menüben teszi lehetővé a mappák közötti navigálást
/// és a .gp Guitar Pro fájl kiválasztását.
/// </summary>
public class FileExplorer : IFileExplorer
{
    private const string ext = ".gp";
    private readonly EnumerationOptions _options;
    private string _currentFolder;
    private string _previousFolder;

    public FileExplorer(string startingDirectory = @"C:\Users")
    {
        if (Directory.Exists(startingDirectory))
        {
            _currentFolder = startingDirectory;
        } else
        {
            _currentFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }

        _previousFolder = _currentFolder;

        _options = new EnumerationOptions
        {
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.Hidden | FileAttributes.System
        };
    }

    public string SelectFile()
    {
        string? selectedFile = null;
        bool fileIsGP = false;

        while (!fileIsGP)
        {
            List<string> filesAndFolders = new List<string>();
            DirectoryInfo? parentFolder = null;

            try
            {
                parentFolder = Directory.GetParent(_currentFolder);
                if (parentFolder != null)
                {
                    filesAndFolders.Add(parentFolder.FullName);
                }

                filesAndFolders.AddRange(Directory.GetDirectories(_currentFolder, "*", _options));
                filesAndFolders.AddRange(Directory.GetFiles(_currentFolder, $"*{ext}", _options));

                _previousFolder = _currentFolder;
            }
            catch (UnauthorizedAccessException)
            {
                _currentFolder = _previousFolder;
                continue;
            }

            string title = $"Current folder: [yellow]{_currentFolder.EscapeMarkup()}[/]\nSelect a folder or Guitar Pro ({ext}) file:";

            selectedFile = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title(title)
                    .PageSize(12)
                    .UseConverter(path =>
                    {
                        string name = Path.GetFileName(path);
                        string displayName = string.IsNullOrEmpty(name) ? path : name;

                        if (path == parentFolder?.FullName)
                        {
                            return $"{Emoji.Known.Family} {displayName.EscapeMarkup()}";
                        }

                        if (Directory.Exists(path))
                        {
                            return $"{Emoji.Known.FileFolder} {displayName.EscapeMarkup()}";
                        }

                        return $"{Emoji.Known.DiamondWithADot} {displayName.EscapeMarkup()}";
                    })
                    .AddChoices(filesAndFolders));

            if (Directory.Exists(selectedFile))
            {
                _currentFolder = selectedFile;
            }
            else
            {
                fileIsGP = string.Equals(Path.GetExtension(selectedFile), ext, StringComparison.OrdinalIgnoreCase);
            }
        }

        return selectedFile!;
    }
}

/* FORRÁSOK:
 * Minden, amit lehet tudni Spectre.Console Prompot-ok és Panelek használatáról, 
 * ebben a 16 videós sorozatról tudtam meg IAmTimCorey-tól, nagyon ajánlom:
 * 
 * https://www.youtube.com/watch?v=gXAbvu_ZB04&list=PLLWMQd6PeGY0IReztlVcGLVZk9mzc4Hvr
 */

/* AI Használat 1 / 3:
 * A Spectre.Console-os fájlkezelő while ciklus logika megírása után a tesztelésben olyan
 * kivételbe futottam bele, hogy egy olvashatatlan exception-láncot dobott ha egy olyan könyvtárba próbáltam
 * belépni aminek különleges hozzáférési engedélyei vannak vagy igazából rejtett könyvtár, vagy system könyvtár
 * Pl. pgAdmin4-nek a postgres könyvtárja a C meghajtón.
 * Magamtól nem találtam komfortos idő alatt megoldást
 * 
 * Az AI EnumerationOptions osztályt adott javaslatként, amit ha odaadunk paraméterként a Directory
 * osztály metódusainak, akkor a könyvtárlistázásból ezeket ki lehet hagyni:
 * "IgnoreInaccessible = true" - A hozzáférhetetlen-t elkerüli
 *  "AttributesToSkip = FileAttributes.Hidden" - A Hidden (rejtett) FileAttributes propertyvel
 *  rendelkező fájlokat nem mutatja
 *  "FileAttributes.System - A System (rendster) FileAttributes propertyvel
 *  rendelkező fájlokat nem mutatja
 *  
 */