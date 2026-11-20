using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates;

namespace GPMIDIConvert.Client.Responsibilities.Interfaces;

public interface IConverter
{
    string ConvertToMIDI(string gpFilePath, InstrumentProfile profile, string outputDirectory);
}
