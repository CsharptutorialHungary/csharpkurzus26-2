using System;
using System.Collections.Generic;
using System.Text;

using Melanchall.DryWetMidi.Common;
using Melanchall.DryWetMidi.Core;

namespace GPMIDIConvert.Core.Domain.MIDI_Conversion;

/// <summary>
/// MIDIScore a feldolgozott MIDI-adatok legfelső szintjétt reprezentáló rekord.
/// 
/// 1. ticksperquarternote: Egy negyedhanghoz tartozó MIDI tickek száma (PPQ időfelbontás).
/// 2. Tracks: A kottához tartozó MIDITrack hangsávok csak olvasható listája.
/// </summary>
public sealed record MIDIScore(
    int ticksperquarternote,
    IReadOnlyList<MIDITrack> Tracks
);

/// <summary>
/// MIDITrack egyetlen MIDI-sáv adatait és időzített eseményeit összefogó rekord.
/// 
/// 1. TrackID: A hangsáv egyedi azonosítója.
/// 2. Name: A MIDI-sáv megjelenített neve.
/// 3. Events: A sávhoz tartozó MIDIEvent események csak olvasható listája.
/// </summary>
public sealed record MIDITrack(
    int TrackID,
    string Name,
    IReadOnlyList<MIDIEvent> Events
);

/// <summary>
/// MIDIEvent az absztrakt alaptípus a belső MIDI-események és a
/// közös bitméret-konverziós segédmetódusok reprezentálásához.
/// 
/// 1. absoluteTick: Az esemény abszolút időpontja MIDI tickben.
/// </summary>
public abstract record MIDIEvent(long absoluteTick)
{
    /// <summary>
    /// Átalakítja a belső MIDIEvent példányt a megfelelő DryWetMIDI MidiEvent objektummá.
    /// </summary>
    public abstract MidiEvent RecordToDryWetEventConvert();

    /// <summary>
    /// Egész számot, ami 0 és 127 között van 7 bites MIDI értékké "SevenBitNumber" alakít.
    /// 
    /// Korlátozza a value értékét a [0, 127] tartományba, byte-ra kasztolja,
    /// majd SevenBitNumber típusúvá alakítva visszaadja.
    /// </summary>
    protected static SevenBitNumber ConvertTo7Bit(int value)
    {
        return (SevenBitNumber)(byte)Math.Clamp(value, 0, 127);
    }

    /// <summary>
    /// Egész számot, ami 0 és 15 között van 4 bites MIDI csatornaértékké "FourBitNumber" alakít.
    /// 
    /// Korlátozza a value értékét a [0, 15] tartományba, byte-ra kasztolja,
    /// majd FourBitNumber típusúvá alakítva visszaadja.
    /// </summary>
    protected static FourBitNumber ConvertTo4Bit(int value)
    {
        return (FourBitNumber)(byte)Math.Clamp(value, 0, 15);
    }

}

/// <summary>
/// Absztrakt alaprekord a konkrét MIDI-csatornához kötött eseményekhez.
/// 
/// 
/// Channel: A cél MIDI-csatorna sorszáma (0–15).
/// </summary>
public abstract record ChannelMIDIEvent(
    long AbsoluteTick,
    int Channel
) : MIDIEvent(AbsoluteTick);

/// <summary>
/// Egy hang megszólalását (Note On) reprezentáló MIDI-eseményrekord.
/// 
/// 
/// Pitch: A hang MIDI-hangmagassága (0–127).
/// Velocity: A leütési erősség értéke (0–127).
/// </summary>
public sealed record NoteOnMIDIEvent(
    long AbsoluteTick,
    int Channel,
    int Pitch,
    int Velocity
) : ChannelMIDIEvent(AbsoluteTick, Channel)
{
    public override MidiEvent RecordToDryWetEventConvert()
    {
        return new NoteOnEvent(ConvertTo7Bit(Pitch), ConvertTo7Bit(Velocity))
        {
            Channel = ConvertTo4Bit(Channel)
        };
    }
}

/// <summary>
/// Egy hang elengedését (Note Off) reprezentáló MIDI-eseményrekord.
/// 
/// Velocity: Az elengedési erősség értéke (0–127, alapértelmezetten 0 a Note Off eventeknél).
/// </summary>
public sealed record NoteOffMIDIEvent(
    long AbsoluteTick,
    int Channel,
    int Pitch,
    int Velocity = 0
) : ChannelMIDIEvent(AbsoluteTick, Channel)
{
    public override MidiEvent RecordToDryWetEventConvert()
    {
        return new NoteOffEvent(ConvertTo7Bit(Pitch), ConvertTo7Bit(Velocity))
        {
            Channel = ConvertTo4Bit(Channel)
        };
    }
}

/// <summary>
/// Hangmagasság-hajlítást (Pitch Bend) reprezentáló MIDI-esemény rekord.

/// Value: A 14 bites pitch bend érték (0–16383, ahol a 8192 a középső, eltolás nélküli állás
/// , ami fontos, mert a hang eredeti frekvenciája középső állásnál marad meg).
/// </summary>
public sealed record PitchBendMIDIEvent(
    long AbsoluteTick,
    int Channel,
    int Value = 8192
) : ChannelMIDIEvent(AbsoluteTick, Channel)
{
    public override MidiEvent RecordToDryWetEventConvert()
    {
        return new PitchBendEvent((ushort)Math.Clamp(Value, 0, 16383))
        {
            Channel = ConvertTo4Bit(Channel)
        };
    }
}

/// <summary>
/// A sáv nevét tároló MIDI metaesemény-rekord.
/// 
/// Name: A beállítandó sávnév.
/// </summary>
public sealed record TrackNameMetaEvent(
    long AbsoluteTick,
    string Name
) : MIDIEvent(AbsoluteTick)
{
    /// <summary>
    /// Létrehoz egy DryWetMIDI SequenceTrackNameEvent metaeseményt, ami
    /// A MIDI-sáv (track) nevét tárolja ASCII / szöveges formában, a rekord Name értékét
    /// felhasználva
    /// 
    /// </summary>
    public override MidiEvent RecordToDryWetEventConvert()
    {
        return new SequenceTrackNameEvent(Name);
    }
}

/// <summary>
/// A tempót negyedhangonkénti mikroszekundumban megadó MIDI metaesemény-rekord.
/// 
/// MicrosecondsPerQuarterNote: Egy negyedhang időtartama mikroszekundumban (általábs 500000).
/// </summary>
public sealed record TempoMetaEvent(
    long AbsoluteTick,
    int MicrosecondsPerQuarterNote
) : MIDIEvent(AbsoluteTick)
{
    /// <summary>
    /// Létrehoz egy DryWetMIDI SetTempoEvent metaeseményt a megadott tempóértékkel,
    /// de hozzá meg kell adni a lejátszás tempóját úgy, hogy meghatározza egy 
    /// negyedhang időtartamát mikroszekundumban,
    /// a MicrosecondsPerQuarterNote tulajdonságon keresztül.
    /// 
    /// </summary>
    public override MidiEvent RecordToDryWetEventConvert()
    {
        return new SetTempoEvent(MicrosecondsPerQuarterNote);
    }
}

/*
 * FORRÁSOK:
 * 1. Számok átalakítása x-bites adattagokká:
 * https://melanchall.github.io/drywetmidi/api/Melanchall.DryWetMidi.Common.html
 * 
 * https://melanchall.github.io/drywetmidi/api/Melanchall.DryWetMidi.Common.SevenBitNumber.html
 * https://melanchall.github.io/drywetmidi/api/Melanchall.DryWetMidi.Common.FourBitNumber.html
 * 
 * 2. Track elnevezése SequenceTrackNameEvent-el
 * https://melanchall.github.io/drywetmidi/api/Melanchall.DryWetMidi.Core.SequenceTrackNameEvent.html
 * 
 * 3. Tempot beállítása mikroszekundum pontossággal SetTempoEvent-el
 * https://melanchall.github.io/drywetmidi/api/Melanchall.DryWetMidi.Core.SetTempoEvent.html
 */