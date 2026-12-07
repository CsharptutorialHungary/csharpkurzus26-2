using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.MIDI_Conversion;
using GPMIDIConvert.Core.Domain.MIDI_Writing.Interfaces;
using Melanchall.DryWetMidi.Common;
using Melanchall.DryWetMidi.Core;

namespace GPMIDIConvert.Core.Domain.MIDI_Writing;

/// <summary>
/// MIDIFileBuilder végzi a feldolgozott MIDIScore modellt
/// standard MIDI (.mid) fájllá alakítja és lemezre kiíja,
/// </summary>
public class MIDIFileBuilder : IMIDIFileBuilder
{
    /// <summary>
    /// WriteToFile a MidiFile objektumot a megadott MIDIScore sávjaiból,
    /// létrehozza a célkönyvtárat ha nem létezik, és kiírja a MIDI fájlt a lemezre.
    /// 
    /// 1. MIDIFile: Létrehozza a MidiFile példányt, és beállítja a 
    /// globális időfelbontását az egész fájlnak TicksPerQuarterNoteTimeDivision
    /// használatával a MIDIScore ticksperquarternote értéke alapján.
    /// 2. Végiglépked a MIDIScore összes MIDITrack hangsávján.
    /// 3. trackChunk: Átalakítja az aktuális sáv eseményeit DryWetMIDI TrackChunk formátumba
    /// a BuildTrackChunk segédmetódussal.
    /// 4. Hozzáadja az elkészült sávblokkot a MidiFile sávjaihoz MIDIFile.Chunks.Add-al.
    /// 5. directory: Kiolvassa a kimeneti fájl elérési útjából a szülőkönyvtár útvonalát, majd
    /// létrehozza a célkönyvtárat, és a hiányzó szülőmappát, ha még nem létezik.
    /// 7. MIDIFile.Write-al kiírja a MIDI fájlt a megadott útvonalra több sávos 
    /// 'MultiTrack' formátumban, az 'overwrite' jelzőnek biztosítja, hogy ha az adott fájl már
    /// létezik, akkor azt felülírja.
    /// </summary>
    public void WriteToFile(MIDIScore score, string outputPath, bool overwrite = true)
    {
        var MIDIFile = new MidiFile
        {
            TimeDivision = new TicksPerQuarterNoteTimeDivision((short)score.ticksperquarternote)
        };

        foreach (var track in score.Tracks)
        {
            TrackChunk trackChunk = BuildTrackChunk(track);
            MIDIFile.Chunks.Add(trackChunk);
        }


        string? directory = Path.GetDirectoryName(outputPath);
        Directory.CreateDirectory(directory);

        MIDIFile.Write(outputPath, overwriteFile: overwrite, format: MidiFileFormat.MultiTrack);
    }

    /// <summary>
    /// BuildTrackChunk egyetlen MIDITrack eseménylistáját DryWetMIDI TrackChunk objektummá 
    /// lakítja az abszolút tickek delta-időkké történő átszámításával.
    /// 
    /// 1. trackChunk: Létrehozza a sáv eseményeit tároló üres TrackChunk példányt.
    /// 2. previousTick: Inicializálja az előző esemény abszolút tick-pozícióját nyilvántartó változót.
    /// 3. Végigiterál a sáv összes belső MIDI event rekordján.
    /// 4. deltaTime: Kiszámítja az előző esemény óta eltelt tickek számát (delta time),
    /// negatív érték esetén 0-ra csonkolja.
    /// 5. previousTick: Frissíti az előző esemény tick-pozícióját a jelenlegi esemény absoluteTick értékére.
    /// 6. dryWetEvent: A RecordToDryWetEventConvert() segédmetódussal átalakítja a
    /// belső eseményrekordot megfelelő DryWetMIDI "MidiEvent" példánnyá.
    /// 7. dryWetEvent.DeltaTime: Beállítja a kiszámított delta-időt a DryWetMIDI eseményen.
    /// 8. Hozzáadja a beállított "MidiEvent" példányt a TrackChunk eseménylistájához
    /// trackChunk.Events.Add-al
    /// 9. Visszaadja a felépített TrackChunk objektumot.
    /// </summary>
    private static TrackChunk BuildTrackChunk(MIDITrack track)
    {
        var trackChunk = new TrackChunk();
        long previousTick = 0;

        foreach (var e in track.Events)
        {
            long deltaTime = Math.Max(0, e.absoluteTick - previousTick);
            previousTick = e.absoluteTick;

            MidiEvent dryWetEvent = e.RecordToDryWetEventConvert();
            dryWetEvent.DeltaTime = deltaTime;

            trackChunk.Events.Add(dryWetEvent);
        }

        return trackChunk;
    }
}

/*
 * FORRÁSOK:
 * 
 * 1. MidiFile létrehozása és írása
 * https://melanchall.github.io/drywetmidi/api/Melanchall.DryWetMidi.Core.MidiFile.html
 * https://melanchall.github.io/drywetmidi/articles/file-reading-writing/MIDI-file-writing.html
 * https://melanchall.github.io/drywetmidi/articles/file-reading-writing/Lazy-reading-writing.html
 * 
 * 2. TicksPerQuarterNote használata
 * https://melanchall.github.io/drywetmidi/api/Melanchall.DryWetMidi.Core.TicksPerQuarterNoteTimeDivision.html
 * 
 * 3. TrackChunk
 * https://melanchall.github.io/drywetmidi/api/Melanchall.DryWetMidi.Core.TrackChunk.html
 * 
 * 4. MidiEvent
 * https://melanchall.github.io/drywetmidi/api/Melanchall.DryWetMidi.Core.MidiEvent.html
 */