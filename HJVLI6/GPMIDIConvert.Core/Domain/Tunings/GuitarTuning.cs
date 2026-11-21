using System;
using System.Collections.Generic;
using System.Text;

namespace GPMIDIConvert.Core.Domain.Tunings;

public sealed record GuitarString(
    int StringIndex,
    int MidiPitch,
    int maxFret
);
public sealed record GuitarTuning(
    IEnumerable<GuitarString> Strings
)
{
    public bool SupportsNote(int stringIndex, int midiPitch)
    {
        GuitarString? guitarString = Strings.FirstOrDefault(s => s.StringIndex == stringIndex);

        if (guitarString is null)
        {
            return false;
        }

        return midiPitch >= guitarString.MidiPitch && midiPitch <= (guitarString.MidiPitch + guitarString.maxFret);
    }
}
