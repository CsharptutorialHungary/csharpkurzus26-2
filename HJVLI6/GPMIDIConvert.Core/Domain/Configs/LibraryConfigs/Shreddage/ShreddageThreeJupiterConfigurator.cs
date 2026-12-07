using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.Configs.Interfaces;
using GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates;
using GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates.Library_Templates.Shreddage;

using Spectre.Console;

namespace GPMIDIConvert.Core.Domain.Configs.LibraryConfigs.Shreddage;

/// <summary>
/// A Shreddage 3 Jupiter Library konzolalapú beállítómenüjét kezelő osztály,
/// amely betölti, módosítja, menti és visszaállítja a ShreddageThreeJupiterConfig beállításokat,
/// majd létrehozza a ShreddageThreeJupiter" InstrumentProfile példányt
/// </summary>
public class ShreddageThreeJupiterConfigurator : ILibraryConfigurator
{
    private readonly ILibraryConfig<ShreddageThreeJupiterConfig> _config;

    public string LibraryName => "Shreddage 3 Jupiter";

    /// <summary>
    /// Konstruktor létrehozza a ShreddageThreeJupiterConfigurator" osztály új példányát a konfigurációkezelő függőség befecskendezésével.
    /// 
    /// Elmenti a ILibraryConfig T példányt a belső _config-ba.
    /// </summary>
    public ShreddageThreeJupiterConfigurator(ILibraryConfig<ShreddageThreeJupiterConfig> config)
    {
        _config = config;
    }

    public InstrumentProfile ConfigureAndCreate()
    {
        ShreddageThreeJupiterConfig config = _config.LoadConfig();

        while (true)
        {
            AnsiConsole.Clear();

            var settingsTable = new Table()
                .Border(TableBorder.Rounded)
                .Title($"[yellow]{LibraryName} Configuration[/]")
                .AddColumn("Setting")
                .AddColumn("Value");

            settingsTable.AddRow("Note Timing Randomization", $"{config.NoteTimingRandomization:0.00}");
            settingsTable.AddRow("Alternate Picking Threshold", $"{config.AlternatePickingThreshold:0.00}");
            settingsTable.AddRow("Economy Picking", config.EconomyPicking ? "[green]Enabled[/]" : "[red]Disabled[/]");

            AnsiConsole.Write(settingsTable);

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\nSelect an option:")
                    .AddChoices(
                        "Start Conversion",
                        "Note Timing Randomization (0.0 - 1.0)",
                        "Alternate Picking Threshold",
                        "Toggle Economy Picking",
                        "Reset to Defaults"
                    ));

            if (choice == "Start Conversion")
            {
                break;
            }

            switch (choice)
            {
                case "Note Timing Randomization (0.0 - 1.0)":
                    float newRandomization = AnsiConsole.Prompt(
                        new TextPrompt<float>("Enter [yellow]Note Timing Randomization[/] (0.0 to 1.0):")
                            .DefaultValue(config.NoteTimingRandomization)
                            .Validate(v => v is >= 0.0f and <= 1.0f
                                ? ValidationResult.Success()
                                : ValidationResult.Error("[red]Must be between 0.0 and 1.0.[/]")));

                    config = config with {
                        NoteTimingRandomization = newRandomization
                    };
                    _config.SaveConfig(config);
                    break;

                case "Alternate Picking Threshold":
                    float newThreshold = AnsiConsole.Prompt(
                        new TextPrompt<float>("Enter [yellow]Alternate Picking Threshold[/]:")
                            .DefaultValue(config.AlternatePickingThreshold)
                            .Validate(v => v >= 0.0f
                                ? ValidationResult.Success()
                                : ValidationResult.Error("[red]Must be 0.0 or greater.[/]")));

                    config = config with {
                        AlternatePickingThreshold = newThreshold
                    };
                    _config.SaveConfig(config);
                    break;

                case "Toggle Economy Picking":
                    config = config with {
                        EconomyPicking = !config.EconomyPicking
                    };
                    _config.SaveConfig(config);
                    break;

                case "Reset to Defaults":
                    config = _config.ResetConfig();
                    break;
            }
        }

        return new ShreddageThreeJupiter(config);
    }
}

/*
 * 
 */