using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.Tunings;

namespace GPMIDIConvert.Core.Domain.Storage;

/// <summary>
/// A deszerializált Guitar Pro kotta feldolgozott, belső domain reprezentációja,
/// amely tartalmazza a metaadatokat és a hangsávokat.
/// 
/// 1. Title: A kotta vagy dal címe
/// 2. Artist: Az előadó / zeneszerző neve.
/// 3. Tracks: A kottához tartozó hangsávok listája, GuitarProTrack listaként eltárolva
/// </summary>
public sealed record GuitarProScore(
    string Title,
    string Artist,
    List<GuitarProTrack> Tracks
);

/// <summary>
/// Egyetlen Guitar Pro hangsáv feldolgozott adatait tároló rekord,
/// amely összefogja a sáv azonosítóját, hangolását és kinyert hangjegyeit.
/// 
/// 1. TrackID: A hangsáv egyedi azonosítója
/// 2. Name: A hangsáv neve
/// 3. Notes: A hangsávhoz tartozó GuitarProNote hangjegyek listája
/// 4. Tuning: A hangsáv hangolását és húrkiosztását leíró GuitarTuning példány
/// </summary>
public sealed record GuitarProTrack(
    int TrackID,
    string Name,
    List<GuitarProNote> Notes,
    GuitarTuning Tuning
);

/// <summary>
/// Egyetlen kinyert Guitar Pro hangjegy időzítési, hangmagassági, pozíciós és artikulációs
/// adatait összefogó rekord a MIDI-konverzióhoz.
/// 
/// 1. NoteID: A hangjegy egyedi azonosítója a .gpif modellben
/// 2. MidiPitch: A hangjegy kiszámított MIDI-hangmagassága (0–127 között)
/// 3. Velocity: A hangjegy MIDI leütési erőssége (velocity)
/// 4. StartTick: A hangjegy abszolút kezdési időpontja MIDI tickben
/// 5. DurationTicks: A hangjegy időtartama MIDI tickben
/// 6. StringNumber: A hangszer húrjának indexe, amelyen a hang megszólal
/// 7. Fret: A lefogott bund száma
/// 8. Articulations: A hangjegyhez és a hozzá tartozó ütéshez kapcsolódó NoteArticulation elemek listája
/// </summary>
public sealed record GuitarProNote(
    int NoteID,
    int MidiPitch,
    int Velocity,
    long StartTick,
    long DurationTicks,
    int StringNumber,
    int Fret,
    List<NoteArticulation> Articulations
);
