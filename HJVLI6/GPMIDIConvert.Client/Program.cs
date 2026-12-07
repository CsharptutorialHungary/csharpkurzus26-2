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