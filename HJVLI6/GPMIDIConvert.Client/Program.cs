using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

using GPMIDIConvert.Client.Responsibilities;
using GPMIDIConvert.Client.Responsibilities.Interfaces;
using GPMIDIConvert.Core.Domain.Configs;
using GPMIDIConvert.Core.Domain.Configs.Interfaces;
using GPMIDIConvert.Core.Domain.Configs.LibraryConfigs.Shreddage;
using GPMIDIConvert.Core.Domain.MIDI_Conversion;
using GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates.Library_Templates.Shreddage;
using GPMIDIConvert.Core.Domain.MIDI_Writing;
using GPMIDIConvert.Core.Domain.MIDI_Writing.Interfaces;
using GPMIDIConvert.Core.Domain.Storage;
using GPMIDIConvert.Core.Domain.Storage.Interfaces;
using GPMIDIConvert.Core.FileReader.GPIF_Extraction;
using GPMIDIConvert.Core.Serialization;

using Spectre.Console;

using static System.Net.Mime.MediaTypeNames;

var extractor = new GPIFExtractor();
var deserializer = new GPIFDeserializer();
var calculator = new GPToMIDITimeCalculator();
var noteScraper = new GPNoteScraper();
IEventCollectionBuilder eventCollectionBuilder = new EventCollectionBuilder(extractor, deserializer, calculator, noteScraper);
IMIDIFileBuilder midiFileBuilder = new MIDIFileBuilder();

IConverter converter = new GPToMIDIConverter(eventCollectionBuilder, midiFileBuilder, ticksPerQuarterNote: 480);

string configDirectory = Path.Combine(Environment.CurrentDirectory, "Configs");

IFileExplorer fileExplorer = new FileExplorer();

IEnumerable<ILibraryConfigurator> libraryConfigurators =
[
    new ShreddageThreeJupiterConfigurator(new JsonLibraryConfig<ShreddageThreeJupiterConfig>(Path.Combine(configDirectory, "shreddage3_jupiter.json")))
];

string outputFolder = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, @"..\..\..\Output"));

var app = new GPToMIDIApp(fileExplorer, libraryConfigurators, converter, outputFolder);
app.Run();

/*
string gpFilePath1 = Path.Combine(Environment.CurrentDirectory, @"..\..\..\TestFiles\Welcome to Guitar Tab Player.gp");
string gpFilePath2 = Path.Combine(Environment.CurrentDirectory, @"..\..\..\TestFiles\Creed-Inside Us All.gp");
string midiOutputPath = Path.Combine(Environment.CurrentDirectory, @"..\..\..\TestFiles\Output.mid");

var extractor = new GPIFExtractor();
var deserializer = new GPIFDeserializer();
var calculator = new GPToMIDITimeCalculator();
var noteScraper = new GPNoteScraper();

var builder = new EventCollectionBuilder(extractor, deserializer, calculator, noteScraper);
const int tpqn = 480;
GuitarProScore score = builder.BuildScoreFromFile(gpFilePath2, tpqn);



var profile = new ShreddageThreeJupiter();
MIDIScore midiScore = profile.TranslateScore(score, tpqn);


var MIDIBuilder = new MIDIFileBuilder();
MIDIBuilder.WriteToFile(midiScore, midiOutputPath, overwrite: true);

Console.WriteLine("Kesz.");
*/
/*
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string? selectedFile = null;
string currentFolder = @"C:\Users";
string previousFolder = currentFolder;
bool userIsQuitting = false;

var options = new EnumerationOptions
{
    IgnoreInaccessible = true,
    AttributesToSkip = FileAttributes.Hidden | FileAttributes.System
};

var welcomePanel = new Panel(
    new Markup("[bold]Welcome to GPToMIDIConverter[/]\n\nPress [green]Enter[/] to select a [blue].gp[/] file to convert to [red]MIDI[/] from your file system."))
    .Border(BoxBorder.Rounded)
    .BorderColor(Color.Yellow)
    .Padding(2, 1);

AnsiConsole.Write(welcomePanel);

while (Console.ReadKey(intercept: true).Key != ConsoleKey.Enter) { }

AnsiConsole.Clear();

while (!userIsQuitting)
{
    bool fileIsGP = false;

    while (!fileIsGP)
    {
        List<string> filesAndFolders = new List<string>();
        DirectoryInfo? parentFolder = null;

        try
        {
            parentFolder = Directory.GetParent(currentFolder);
            if (parentFolder != null)
            {

                filesAndFolders.Add(parentFolder.FullName);
            }

            filesAndFolders.AddRange(Directory.GetDirectories(currentFolder, "*", options));
            filesAndFolders.AddRange(Directory.GetFiles(currentFolder, "*.gp", options));

            previousFolder = currentFolder;
        }
        catch (UnauthorizedAccessException)
        {
            currentFolder = previousFolder;
            continue;
        }

        string title = $"Current folder: [yellow]{currentFolder.EscapeMarkup()}[/]\nSelect a folder or Guitar Pro (.gp) file:";

        selectedFile = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title(title)
                .PageSize(12)
                .UseConverter(path =>
                {
                    if (path == parentFolder?.FullName)
                    {
                        return $"{Emoji.Known.Family} {Path.GetFileName(path)}";
                    }

                    if (Directory.Exists(path))
                    {
                        return $"{Emoji.Known.FileFolder} {Path.GetFileName(path)}";
                    }

                    return $"{Emoji.Known.DiamondWithADot} {Path.GetFileName(path)}";
                })
                .AddChoices(filesAndFolders));

        if (Directory.Exists(selectedFile))
        {
            currentFolder = selectedFile;
        }
        else
        {
            fileIsGP = string.Equals(Path.GetExtension(selectedFile), ".gp", StringComparison.OrdinalIgnoreCase);
        }
    }

    var quitOrNewFilePanel = new Panel(
    new Markup("[bold]Conversion is complete.[/]"))
    .Border(BoxBorder.Rounded)
    .BorderColor(Color.Green);

    AnsiConsole.Write(quitOrNewFilePanel);

    List<String> quitOrNewFile = ["Choose another .gp file to convert", "Quit"];

    var quitorNewFilePrompt = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Would you like to select another [blue].gp[/] file or [red]quit[/] out of the application ?")
            .AddChoices(quitOrNewFile));

    if (quitorNewFilePrompt == "Quit")
    {
        userIsQuitting = true;
    }

    AnsiConsole.Clear();
}
*/