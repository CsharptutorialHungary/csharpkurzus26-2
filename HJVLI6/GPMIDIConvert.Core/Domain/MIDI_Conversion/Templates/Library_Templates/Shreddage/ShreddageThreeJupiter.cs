using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;
using System.Threading.Channels;

using GPMIDIConvert.Core.Domain.Configs.LibraryConfigs.Shreddage;
using GPMIDIConvert.Core.Domain.Storage;
using GPMIDIConvert.Core.Domain.Tunings;

using static GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates.Library_Templates.Shreddage.ShreddageThreeJupiter;

namespace GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates.Library_Templates.Shreddage;

public class ShreddageThreeJupiter : InstrumentProfile
{
    private readonly ShreddageThreeJupiterConfig _config;
    public override string LibraryName => "Shreddage 3 Jupiter";

    public override GuitarTuning Tuning { get; } = new(
    [
        new GuitarString(1, 64, 24), // E4
        new GuitarString(2, 59, 24), // B3
        new GuitarString(3, 55, 24), // G3
        new GuitarString(4, 50, 24), // D3
        new GuitarString(5, 45, 24), // A2
        new GuitarString(6, 40, 24), // E2
        new GuitarString(7, 33, 24)  // A1
    ]);

    public ShreddageThreeJupiter(ShreddageThreeJupiterConfig? config)
    {
        if (config != null)
        {
            _config = config;
        } else
        {
            _config = new ShreddageThreeJupiterConfig();
        }
    }

    public static class KeySwitches
    {
        public const int PalmMute = 13;
    }


    void addPalmMute(GuitarProNote note, List<MIDIEvent> eventList)
    {
        if (note.Articulations.Any(a => a is PalmMuteArticulation))
        {
            long keyswitchTick = Math.Max(0, note.StartTick - 200);

            eventList.Add(new NoteOnMIDIEvent(keyswitchTick, note.StringNumber, KeySwitches.PalmMute, Velocity: 127));
            eventList.Add(new NoteOffMIDIEvent(note.StartTick, note.StringNumber, KeySwitches.PalmMute));

            eventList.Add(new NoteOnMIDIEvent(note.StartTick, note.StringNumber, note.MidiPitch, note.Velocity));
            eventList.Add(new NoteOffMIDIEvent(note.DurationTicks, note.StringNumber, note.MidiPitch));
        }
    }
}
