using System;
using System.Collections.Generic;
using System.Text;

namespace GPMIDIConvert.Core.Domain.Tunings;

/// <summary>
/// Egy gitárhúrt tároló, leíró immutable record típus
/// </summary>
/// <param name="StringIndex">Az adott húrnak indexe</param>
/// <param name="MidiPitch">Az adott MIDI-hangmagasság
/// ami a Pitches int tömbböl van kiszedve</param>
/// <param name="maxFret">A bundok számának felsőkorlátja amivel egy húr rendelkezhet.
/// Ez a implementált libraryk-nek fontos. Akármennyire is a Guitar Pro 8 tabletúra szerkeztőben
/// lehet a bundot 70-ig is megadni, minden elektromos / akusztikus gitár VST / Kontakt library-ben
/// legjobb esetben 24-et támogat</param>
public sealed record GuitarString(
    int StringIndex,
    int MidiPitch,
    int maxFret
);
/// <summary>
/// GuitarTuning egy sávhoz kapcsolódó hangolását képviselő húrok IEnumerable kollekciója
/// </summary>
/// 
public sealed record GuitarTuning(
    IEnumerable<GuitarString> Strings
)
{
    /// <summary>
    /// SupportsNote:
    /// Helper függvény, ami megvizsgálja, hogy az adott GuitarTuning támogat egy adott hangjegyet
    /// 
    /// 1. A Strings kollekcióban LINQ query-vel megkeresi az első olyan GuitarString elemet, 
    /// amelynek a StringIndex mezője megegyezik a paraméterként kapott stringIndex értékkel.
    /// 
    /// 2. Kiszámolja a húron elérhető legmagasabb MIDI-hangot a guitarString.MidiPitch 
    /// és guitarString.maxFret össszeadásával és megvizsgálja, hogy a midiPitch 
    /// ebbe a zárt intervallumba esik-e.
    /// 
    /// Alsó határ:
    /// midiPitch >= guitarString.MidiPitch :: Legalább olyan magas, mint az üres húr hangja (0. bund).
    /// 
    /// Felső határ:
    /// midiPitch <= guitarString.MidiPitch + guitarString.maxFret :: Legfeljebb akkora, mint amennyi a húr üres hangja plusz a maximális bundszám (maxFret).
    /// 
    /// </summary>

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
