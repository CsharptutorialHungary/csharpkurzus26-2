using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Client.Responsibilities.Interfaces;
using GPMIDIConvert.Core.Domain.Configs.Interfaces;
using GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates;

using Spectre.Console;

namespace GPMIDIConvert.Client.Responsibilities;

public class GPToMIDIApp
{
    private readonly IFileExplorer _fileExplorer;
    private readonly IEnumerable<ILibraryConfigurator> _libraryConfigurators;
    private readonly IConverter _converter;

    private string outputPath { get; set; }

    public GPToMIDIApp(IFileExplorer fileExplorer, IEnumerable<ILibraryConfigurator> libraryConfigs, IConverter converter, string output)
    {
        _fileExplorer = fileExplorer;
        _libraryConfigurators = libraryConfigs;
        _converter = converter;
        outputPath = output;
    }

    private static void WelcomePanel()
    {
        AnsiConsole.Clear();

        var welcomePanel = new Panel(
            new Markup("[bold]Welcome to GPToMIDIConverter[/]\n\nPress [green]Enter[/] to select a [blue].gp[/] file to convert to [red]MIDI[/] from your file system."))
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Yellow)
            .Padding(2, 1);

        AnsiConsole.Write(welcomePanel);

        while (Console.ReadKey(intercept: true).Key != ConsoleKey.Enter) { }

        AnsiConsole.Clear();
    }

    private ILibraryConfigurator SelectLibraryConfigurator(string gpFile)
    {
        AnsiConsole.Clear();

        string fileName = Path.GetFileName(gpFile).EscapeMarkup();

        return AnsiConsole.Prompt(
            new SelectionPrompt<ILibraryConfigurator>()
                .Title($"Selected file: [blue]{fileName}[/]\nChoose a target VST library:")
                .UseConverter(configurator => configurator.LibraryName.EscapeMarkup())
                .AddChoices(_libraryConfigurators));
    }

    private static bool AfterConversion(string inputGpPath, string outputMidiPath, string libraryName)
    {
        AnsiConsole.Clear();

        string inputName = Path.GetFileName(inputGpPath).EscapeMarkup();
        string outputName = Path.GetFileName(outputMidiPath).EscapeMarkup();

        var completionPanel = new Panel(
            new Markup(
                $"[bold green]Conversion is complete![/]\n\n" +
                $"Input:   [blue]{inputName}[/]\n" +
                $"Library: [yellow]{libraryName.EscapeMarkup()}[/]\n" +
                $"Output:  [green]{outputName}[/]"))
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Green)
            .Padding(2, 1);

        AnsiConsole.Write(completionPanel);

        const string convertAnotherChoice = "Choose another .gp file to convert";
        const string quitChoice = "Quit";

        string choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("\nWould you like to select another [blue].gp[/] file or [red]quit[/] out of the application?")
                .AddChoices(convertAnotherChoice, quitChoice));

        if (choice == quitChoice)
        {
            return true;
        }

        AnsiConsole.Clear();
        return false;
    }

    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        WelcomePanel();

        bool userIsQuitting = false;

        while (!userIsQuitting)
        {
            string selectedGpFile = _fileExplorer.SelectFile();

            ILibraryConfigurator selectedConfigurator = SelectLibraryConfigurator(selectedGpFile);
            InstrumentProfile profile = selectedConfigurator.ConfigureAndCreate();

            string outputMidiPath = _converter.ConvertToMIDI(selectedGpFile, profile, outputPath);
            userIsQuitting = AfterConversion(selectedGpFile, outputMidiPath, profile.LibraryName);
        }
    }


}
