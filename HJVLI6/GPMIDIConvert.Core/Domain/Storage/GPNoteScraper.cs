using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.Storage.Interfaces;
using GPMIDIConvert.Core.Serialization;

namespace GPMIDIConvert.Core.Domain.Storage;

/// <summary>
/// GPNoteScraper kiszámolja a deszerializált GPIFNote és GPIFBeat objektumokból a 
/// 1. hangmagasságot,
/// 2. leütési erősséget
/// 3. tartalmazott artikulációkat
/// 
/// Majd mindezt egy GuitarProNote példánnyá alakítja
/// 
/// </summary>
public class GPNoteScraper : IGPNoteScraper
{
    private static readonly Dictionary<string, int> velocityDictionary = new()
    {
        ["PPP"] = 30,
        ["PP"] = 45,
        ["P"] = 60,
        ["MP"] = 75,
        ["MF"] = 90,
        ["F"] = 105,
        ["FF"] = 115,
        ["FFF"] = 127
    };

    /// <summary>
    /// ExtractTrackTuning kinyeri a megadott hangsáv hangolását (az üres húrok MIDI-hangmagasságait)
    /// a sáv első vonalrendszerének tulajdonságaiból.
    /// 
    /// 1. track: A hangsáv, amelynek a hangolását ki kell nyerni.
    /// 2. tuningProperty: A sáv első vonalrendszeréhez tartozó Property elemek tömbje.
    /// 3. prop: Az éppen vizsgált GPIFTracksTrackStavesStaffPropertiesProperty elem.
    /// 4. pitchStrings: A szóközökkel szétválasztott hangmagasság-értékek át van alakítva szöveges tömbbé.
    /// 5. pitches: Tömb, amibe a kiolvasott üres húrok MIDI-hangmagasságait tároló egész számok tömbje.
    /// </summary>
    public int[] ExtractTrackTuning(GPIFTracksTrack track)
    {

        var tuningProperty = track.Staves.Staff[0].Properties.Property;

        foreach (var prop in tuningProperty)
        {
            if (prop.name == "Tuning")
            {
                string[] pitchStrings = prop.Pitches.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                int[] pitches = new int[pitchStrings.Length];

                for (int i = 0; i < pitchStrings.Length; i++)
                {
                    pitches[i] = int.Parse(pitchStrings[i]);
                }
                return pitches;
            }
        }

        throw new InvalidOperationException($"Tuning missing for track ID {track.id}.");
    }

    /// <summary>
    /// CalculateVelocity segédmetódus meghatározza a hangjegy MIDI 'Velocity' értékét 
    /// - a hangjegy saját beállítása
    /// - az ütés dinamikája
    /// - vagy alapértelmezett érték alapján.
    /// 
    /// 1. note: A vizsgált GPIFNote hangjegyobjektum.
    /// 2. beat: A hangjegyhez tartozó GPIFBeat ütésobjektum.
    /// 3. dynamicVelocityValue: A dinamikai jelzéshez tartozó kiszámított MIDI velocity érték, ami a Dynamic adattagban van elmentve.
    /// </summary>
    private static int CalculateVelocity(GPIFNote note, GPIFBeat beat)
    {
        if (note.VelocitySpecified)
        {
            return note.Velocity;
        }

        if (velocityDictionary.TryGetValue(beat.Dynamic, out int dynamicVelocityValue))
        {
            return dynamicVelocityValue;
        }

        return 95;
    }

    /// <summary>
    /// ExtractBeatXPropertyInt segédmetódus kinyer egy adott azonosítójú egész szám típusú
    /// kiterjesztett tulajdonságot, vagyis XProperty-t a megadott ütésből.
    /// 
    /// 1. beat: A forrásként használt GPIFBeat ütésobjektum.
    /// 2. targetID: A keresett XProperty egyedi azonosítója.
    /// 3. defaultVal: Az alapértelmezett visszatérési érték, ha a tulajdonság nem található vagy nincs megadva.
    /// 4. xproperty: Az éppen vizsgált GPIFBeatXProperty elem.
    /// </summary>

    private static int ExtractBeatXPropertyInt(GPIFBeat beat, uint targetID, int defaultVal)
    {
        if (beat.XProperties != null)
        {
            foreach (var xproperty in beat.XProperties)
            {
                if (xproperty.id == targetID && xproperty.IntSpecified)
                {
                    return xproperty.Int;
                }
            }
        }
        return defaultVal;
    }

    /// <summary>
    /// NoteScraper összegyűjti a hangjegy és a hozzá tartozó ütés alapadatait és artikulációit,
    /// majd ezekkel létrehoz egy GuitarProNote példányt.
    /// 
    /// 1. note: A feldolgozandó GPIFNote hangjegyobjektum.
    /// 2. beat: A hangjegyhez tartozó GPIFBeat ütésobjektum.
    /// 3. trackTuningPitches: A hangsáv üres húrjainak MIDI-hangmagasságait tartalmazó tömb.
    /// 4. startTick: A hangjegy kezdési időpontja MIDI tickben.
    /// 5. durationTicks: A hangjegy hossza MIDI tickben.
    /// 
    /// 
    /// 
    /// 6. stringIndex: A hangjegy húrjának 0-alapú indexe.
    /// 7. fret: A hangjegy bundszáma.
    /// 8. explicitMidiPitch: A hangjegyen explicit megadott MIDI-hangmagasság,
    /// vagy -1, ha nincs külön megadva.
    /// 
    /// 9. articulations: A hangjegyhez és az ütéshez tartozó NoteArticulation-eket ebbe a listába rakja.
    /// 10. prop: A hangjegy aktuálisan vizsgált GPIFNoteProperty tulajdonsága.
    /// 11. hopo: A kinyert HopoArticulation , ha van.
    /// 12. harmonic: A kinyert HarmonicArticulation objektum, ha van.
    /// 13. bend: A kinyert BendArticulation, ha van.
    /// 14. trillspeed: A trilla váltási sebessége MIDI tickben (alapértelmezetten 120).
    /// 15. xproperty: A hangjegy aktuálisan vizsgált GPIFNoteXPropertiesXProperty eleme.
    /// 16. whammy: A kinyert GPIFBeatWhammy tremolókar-beállítás objektum.
    /// 17. arpTicks: Az arpeggio akkordfelbontás időtartama MIDI tickben (alapértelmezetten 120).
    /// 18. beatProp: Az ütés aktuálisan vizsgált GPIFBeatProperty tulajdonsága.
    /// 19. brushTicks: Az akkordseprés 'Brush' időtartama MIDI tickben (alapértelmezetten 120).
    /// 20. midiPitch: A hangjegy végső kiszámított MIDI-hangmagassága.
    /// 21. velocity: A hangjegy végső kiszámított MIDI velocity értéke.
    /// </summary>
    public GuitarProNote NoteScraper(GPIFNote note, GPIFBeat beat, int[] trackTuningPitches, long startTick, long durationTicks)
    {
        int stringIndex = 0;
        int fret = 0;
        int explicitMidiPitch = -1;
        var articulations = new List<NoteArticulation>();

        if (note.Properties != null)
        {
            foreach (var prop in note.Properties)
            {
                switch (prop.name)
                {
                    case "String" when prop.StringSpecified:
                        stringIndex = prop.String;
                        break;
                    case "Fret" when prop.FretSpecified:
                        fret = prop.Fret;
                        break;
                    case "Midi" when prop.NumberSpecified:
                        explicitMidiPitch = prop.Number;
                        break;
                    case "PalmMuted" when prop.Enable != null:
                        articulations.Add(new PalmMuteArticulation());
                        break;
                    case "Muted" when prop.Enable != null:
                        articulations.Add(new DeadNoteArticulation());
                        break;
                    case "Tapped" when prop.Enable != null:
                        articulations.Add(new TapArticulation());
                        break;
                    case "Slide" when prop.FlagsSpecified:
                        articulations.Add(new SlideArticulation(prop.Flags));
                        break;
                }
            }

            if (ExtractHopo(note.Properties, out var hopo))
            {
                articulations.Add(hopo);
            }

            if (ExtractHarmonic(note.Properties, out var harmonic))
            {
                articulations.Add(harmonic);
            }

            if (ExtractBend(note.Properties, out var bend))
            {
                articulations.Add(bend);
            }
        }

        if (note.LetRing != null)
        {
            articulations.Add(new LetRingArticulation());
        }

        if (!string.IsNullOrEmpty(note.Vibrato))
        {
            articulations.Add(new VibratoArticulation(note.Vibrato, isTremolo: false));
        }

        if (!string.IsNullOrEmpty(note.AntiAccent))
        {
            articulations.Add(new GhostNoteArticulation());
        }

        if (note.AccentSpecified && note.Accent > 0)
        {
            articulations.Add(new AccentArticulation(note.Accent));
        }

        if (!string.IsNullOrEmpty(note.Ornament))
        {
            articulations.Add(new OrnamentArticulation(note.Ornament));
        }

        if (note.Tie != null && (note.Tie.origin || note.Tie.destination))
        {
            articulations.Add(new TieArticulation(note.Tie.origin, note.Tie.destination));
        }

        if (note.TrillSpecified)
        {
            int trillspeed = 120;
            if (note.XProperties?.XProperty != null)
            {
                foreach (var xproperty in note.XProperties.XProperty)
                {
                    if (xproperty.id == 688062467)
                    {
                        trillspeed = xproperty.Int;
                    }
                }
            }

            articulations.Add(new TrillArticulation(note.Trill, trillspeed));
        }

        if (beat.Whammy != null)
        {
            var whammy = beat.Whammy;

            articulations.Add(new WhammyArticulation(
                whammy.originValue,
                whammy.originOffset,
                whammy.middleValue,
                whammy.middleOffset1,
                whammy.middleOffset2,
                whammy.destinationValue,
                whammy.destinationOffset));
        }

        if (beat.Legato != null && (beat.Legato.origin || beat.Legato.destination))
        {
            articulations.Add(new LegatoArticulation(beat.Legato.origin, beat.Legato.destination));
        }

        if (!string.IsNullOrEmpty(beat.GraceNotes))
        {
            articulations.Add(new GraceNoteArticulation(beat.GraceNotes));
        }

        if (!string.IsNullOrEmpty(beat.Tremolo))
        {
            articulations.Add(new TremoloPickingArticulation(beat.Tremolo));
        }

        if (!string.IsNullOrEmpty(beat.Golpe))
        {
            articulations.Add(new GolpeArticulation(beat.Golpe));
        }

        if (beat.DeadSlapped != null)
        {
            articulations.Add(new DeadSlapArticulation());
        }

        if (!string.IsNullOrEmpty(beat.Arpeggio))
        {
            int arpTicks = ExtractBeatXPropertyInt(beat, 687931393, defaultVal: 120);

            articulations.Add(new ArpeggioArticulation(beat.Arpeggio, arpTicks));
        }

        foreach (var beatProp in beat.Properties)
        {
            switch (beatProp.name)
            {
                case "PickStroke" when !string.IsNullOrEmpty(beatProp.Direction):
                    articulations.Add(new PickStrokeArticulation(beatProp.Direction));
                    break;
                case "VibratoWTremBar" when !string.IsNullOrEmpty(beatProp.Strength):
                    articulations.Add(new VibratoArticulation(beatProp.Strength, isTremolo: true));
                    break;
                case "Slapped" when beatProp.Enable != null:
                    articulations.Add(new SlapArticulation());
                    break;
                case "Popped" when beatProp.Enable != null:
                    articulations.Add(new PopArticulation());
                    break;
                case "Brush" when !string.IsNullOrEmpty(beatProp.Direction):
                    int brushTicks = ExtractBeatXPropertyInt(beat, 687935489, defaultVal: 120);
                    articulations.Add(new BrushArticulation(beatProp.Direction, brushTicks));
                    break;
            }
        }

        int midiPitch = CalculateMidiPitch(explicitMidiPitch, trackTuningPitches, stringIndex, fret);
        int velocity = CalculateVelocity(note, beat);

        return new GuitarProNote(
            NoteID: note.id,
            MidiPitch: midiPitch,
            Velocity: velocity,
            StartTick: startTick,
            DurationTicks: durationTicks,
            StringNumber: stringIndex + 1,
            Fret: fret,
            Articulations: articulations
        );
    }

    /// <summary>
    /// CalculateMidiPitch segédmetódus kiszámítja a hangjegy MIDI-hangmagasságát
    /// az explicit MIDI-érték alapján, ha az nincs akkor a húrhangolás és a bundszám alapján.
    /// 
    /// 1. explicitMIDIPitch: Külön megadott MIDI-hangmagasság (ha negatív, a húrhangolásból számol).
    /// 2. trackTuningPitches: A hangsáv üres húrjainak MIDI-hangmagasságait tartalmazó tömb.
    /// 3. stringIndex: A húr indexe a hangolástömbben.
    /// 4. fret: A lefogni kívánt bund száma.
    /// </summary>

    private static int CalculateMidiPitch(int explicitMIDIPitch, int[] trackTuningPitches, int stringIndex, int fret)
    {
        if (explicitMIDIPitch >= 0)
        {
            return explicitMIDIPitch;
        }

        return trackTuningPitches[stringIndex] + fret;
    }

    /// <summary>
    /// ExtractHopo segédmetódus kinyeri a hammer-on és pull-off (HOPO)
    /// kiindulási és célpont jelzőit a hangjegy tulajdonságaiból.
    /// 
    /// 1. properties: A hangjegy GPIFNoteProperty elemeinek tömbje.
    /// 2. hopo: A kimeneti HopoArticulation példány, ha található HOPO-beállítás.
    /// 3. origin: Igaz, ha a hang HOPO-kiindulópont, vagyis HopoOrigin.
    /// 4. dest: Igaz, ha a hang HOPO-végpont, vagyis HopoDestination.
    /// 5. found: Igaz, ha legalább az egyik HOPO-tulajdonság engedélyezve szerepel.
    /// 6. prop: Az éppen vizsgált GPIFNoteProperty elem.
    /// </summary

    private static bool ExtractHopo(GPIFNoteProperty[] properties, out HopoArticulation hopo)
    {
        bool origin = false;
        bool dest = false;
        bool found = false;

        foreach (var prop in properties)
        {
            if (prop.name == "HopoOrigin" && prop.Enable != null)
            {
                origin = true;
                found = true;
            }

            if (prop.name == "HopoDestination" && prop.Enable != null)
            {
                dest = true;
                found = true;
            }
        }

        if (found)
        {
            hopo = new HopoArticulation(origin, dest);
        }
        else
        {
            hopo = null;
        }

        return found;
    }

    /// <summary>
    /// ExtractHarmonic segédmetódus kinyeri az üveghang (harmonic) típusát és bundpozícióját a hangjegy tulajdonságaiból.
    /// 
    /// 1. properties: A hangjegy GPIFNoteProperty elemeinek tömbje.
    /// 2. harmonic: A kimeneti HarmonicArticulation példány, ha a hang üveghang.
    /// 3. isHarmonic: Igaz, ha a 'Harmonic' tulajdonság engedélyezve van.
    /// 4. type: Az üveghang típusa, ami alapértelmezetten "Natural".
    /// 5. fret: Az üveghang bundpozíciója.
    /// 6. prop: Az éppen vizsgált GPIFNoteProperty elem.
    /// </summary>
    private static bool ExtractHarmonic(GPIFNoteProperty[] properties, out HarmonicArticulation harmonic)
    {
        bool isHarmonic = false;
        string type = "Natural";
        decimal fret = 0;

        foreach (var prop in properties)
        {
            if (prop.name == "Harmonic" && prop.Enable != null)
            {
                isHarmonic = true;
            }

            if (prop.name == "HarmonicType" && !string.IsNullOrEmpty(prop.HType))
            {
                type = prop.HType;
            }

            if (prop.name == "HarmonicFret" && prop.HFretSpecified)
            {
                fret = prop.HFret;
            }
        }

        if (isHarmonic)
        {
            harmonic = new HarmonicArticulation(type, fret);
        }
        else
        {
            harmonic = null;
        }

        return isHarmonic;
    }

    /// <summary>
    /// ExtractBend segédmetódus inyeri a húrnyújtás (bend)
    /// görbéjének értékeit és időbeli eltolásait a hangjegy tulajdonságaiból.
    /// 
    /// 1. properties: A hangjegy GPIFNoteProperty elemeinek tömbje.
    /// 2. bend: A kimeneti BendArticulation példány, ha a hang nyújtott.
    /// 3. isBend: Igaz, ha a 'Bended' tulajdonság engedélyezve van.
    /// 4. value: A nyújtás kezdő értéke.
    /// 5. offset: A nyújtás kezdőpontjának időbeli eltolása.
    /// 6. middleValue: A köztes nyújtási érték.
    /// 7. midOffset1: Az első köztes pont időbeli eltolása.
    /// 8. midOffset2: A második köztes pont időbeli eltolása.
    /// 9. destValue: A nyújtás végértéke.
    /// 10. destOffset: A nyújtás végpontjának időbeli eltolása.
    /// 11. prop: Az éppen vizsgált GPIFNoteProperty elem.
    /// </summary>
    private static bool ExtractBend(GPIFNoteProperty[] properties, out BendArticulation bend)
    {
        bool isBend = false;
        decimal value= 0;
        decimal offset = 0;
        decimal middleValue = 0;
        decimal midOffset1 = 0;
        decimal midOffset2 = 0;
        decimal destValue = 0; 
        decimal destOffset = 0;

        foreach (var prop in properties)
        {
            switch (prop.name)
            {
                case "Bended" when prop.Enable != null: isBend = true; break;
                case "BendOriginValue" when prop.FloatSpecified: value = prop.Float; break;
                case "BendOriginOffset" when prop.FloatSpecified: offset = prop.Float; break;
                case "BendMiddleValue" when prop.FloatSpecified: middleValue = prop.Float; break;
                case "BendMiddleOffset1" when prop.FloatSpecified: midOffset1 = prop.Float; break;
                case "BendMiddleOffset2" when prop.FloatSpecified: midOffset2 = prop.Float; break;
                case "BendDestinationValue" when prop.FloatSpecified: destValue = prop.Float; break;
                case "BendDestinationOffset" when prop.FloatSpecified: destOffset = prop.Float; break;
            }
        }

        if (isBend)
        {
            bend = new BendArticulation(value, offset, middleValue, midOffset1, midOffset2, destValue, destOffset);
        }
        else
        {
            bend = null;
        }

        return isBend;
    }
}

