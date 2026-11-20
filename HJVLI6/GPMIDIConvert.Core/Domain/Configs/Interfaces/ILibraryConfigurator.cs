using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates;

namespace GPMIDIConvert.Core.Domain.Configs.Interfaces;

public interface ILibraryConfigurator
{
    string LibraryName { get; }
    InstrumentProfile ConfigureAndCreate();
}
