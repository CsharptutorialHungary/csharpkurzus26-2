using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Client.Responsibilities.Interfaces;
using GPMIDIConvert.Core.Domain.MIDI_Conversion;
using GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates;
using GPMIDIConvert.Core.Domain.MIDI_Writing.Interfaces;
using GPMIDIConvert.Core.Domain.Storage;
using GPMIDIConvert.Core.Domain.Storage.Interfaces;

using Melanchall.DryWetMidi.Core;

namespace GPMIDIConvert.Client.Responsibilities;

public class GPToMIDIConverter : IConverter
{
    private readonly IEventCollectionBuilder _eventCollectionBuilder;
    private readonly IMIDIFileBuilder _midiFileBuilder;
    private readonly int _ticksPerQuarterNote;

    public GPToMIDIConverter(IEventCollectionBuilder eventCollectionBuilder, IMIDIFileBuilder midiFileBuilder, int ticksPerQuarterNote = 480)
    {
        _eventCollectionBuilder = eventCollectionBuilder;
        _midiFileBuilder = midiFileBuilder;
        _ticksPerQuarterNote = ticksPerQuarterNote;
    }

    public string ConvertToMIDI(string gpFilePath, InstrumentProfile profile, string outputDirectory)
    {

        GuitarProScore score = _eventCollectionBuilder.BuildScoreFromFile(gpFilePath, _ticksPerQuarterNote);

        MIDIScore midiScore = profile.TranslateScore(score, _ticksPerQuarterNote);

        string targetDirectory;

        if (outputDirectory != null)
        {
            targetDirectory = outputDirectory;
        }
        else if (Path.GetDirectoryName(gpFilePath) != null)
        {
            targetDirectory = Path.GetDirectoryName(gpFilePath)!;
        }
        else
        {
            targetDirectory = Environment.CurrentDirectory;
        }

        string outputFileName = $"{Path.GetFileNameWithoutExtension(gpFilePath)}.mid";
        string outputPath = Path.Combine(targetDirectory, outputFileName);

        _midiFileBuilder.WriteToFile(midiScore, outputPath, overwrite: true);

        return outputPath;
    }
}
