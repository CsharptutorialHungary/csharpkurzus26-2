using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

using GPMIDIConvert.Core.Domain.Storage;
using GPMIDIConvert.Core.Domain.Tunings;

using Spectre.Console;

namespace GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates;

/// <summary>
/// InstrumentProfile az absztrakt alaposztály a hangszer Library-hez szükséges fordíásához
/// , amely összefogja hangolás-ellenőrzést, a sávok és hangjegyek MIDI-eseményekké alakítását,
/// az artikulációk, átkötések és let-ring időtartamok kezelését.
/// 
/// Minden egyes gitár library fordító osztálynak ebből az osztályból fog származni
/// </summary>
public abstract class InstrumentProfile
{
    public abstract string LibraryName { get; }
    public abstract GuitarTuning Tuning { get; }

    public int TicksPerQuarterNote { get; set; } = 480;

    /// <summary>
    /// TranslateScore felépíti a MIDI-sávokat, és visszaadja a MIDIScore modellt.
    /// 
    /// 1. Ellenőrzi a kotta sávjainak hangolását ValidateScoreTuning-al, 
    /// és visszaadja a kompatibilis GuitarProTrack sávok listáját.
    /// 2. Átalakítja az aktuális hangsávot MIDITrack objektummá, és hozzáadja a listához.
    /// 3. Létrehozza és visszaadja a MIDIScore példányt a megadott TPQN időfelbontással és sávlistával.
    /// </summary>
    public MIDIScore TranslateScore(GuitarProScore score, int ticksPerQuarterNote)
    {
        List<GuitarProTrack> tracksCompatible = ValidateScoreTuning(score);

        var midiTracks = new List<MIDITrack>(tracksCompatible.Count);

        foreach (var gpTrack in tracksCompatible)
        {
            midiTracks.Add(CreateTracks(gpTrack));
        }

        return new MIDIScore(ticksPerQuarterNote, midiTracks);
    }

    /// <summary>
    /// CreateTracks egyetlen GuitarProTrack hangsávból létrehoz egy
    /// időrendben rendezett MIDITrack objektumot a sávnév-metaeseménnyel és a hangjegyeseményekkel.
    /// 
    /// 1. Létrehozza a sávhoz tartozó belső MIDIEvent események listáját.
    /// 2. Felvételezi a sáv nevét tartalmazó TrackNameMetaEvent eseményt a 0. ticknél.
    /// 3. Végigiterál a hangsáv összes GuitarProNote hangjegyén.
    /// 4. RemapNoteToMIDIChannel-el meghatározza a hangjegyhez tartozó:
    /// - cél MIDI-csatornát a hangsáv és a profil hangolása alapján.
    /// 
    /// 5. ProcessNoteArticulation-el feldolgozza a hangjegy artikulációit és időtartam-módosításait,
    /// majd hozzáadja a létrejövő MIDI-eseményeket a listához.
    /// 6. Az összes összegyűjtött eseményt növekvő 'absoluteTick' sorrendbe rendezi.
    /// 7. Létrehozza és visszaadja a rendezett eseménylistát tartalmazó MIDITrack példányt.
    /// </summary>

    public MIDITrack CreateTracks(GuitarProTrack track)
    {
        var newEventList = new List<MIDIEvent>();

        newEventList.Add(new TrackNameMetaEvent(0, track.Name));

        foreach (var note in track.Notes)
        {
            int remappedChannel = RemapNoteToMIDIChannel(track, note);

            ProcessNoteArticulation(track, note, remappedChannel, newEventList);
        }

        var sorted = newEventList.OrderBy(e => e.absoluteTick).ToList();

        return new MIDITrack(track.TrackID, track.Name, sorted);
    }

    /// <summary>
    /// AddNote hozzáad egy hang kezdetéhez tartozó NoteOnMIDIEvent 
    /// és végéhez tartozó NoteOffMIDIEvent eseményt az eseménylistához.
    /// 
    /// </summary>
    public static void AddNote(List<MIDIEvent> eventList, GuitarProNote note, int channel)
    {

        eventList.Add(new NoteOnMIDIEvent(
            AbsoluteTick: note.StartTick,
            Channel: channel,
            Pitch: note.MidiPitch,
            Velocity: note.Velocity
        ));

        eventList.Add(new NoteOffMIDIEvent(
            AbsoluteTick: note.StartTick + note.DurationTicks,
            Channel: channel,
            Pitch: note.MidiPitch,
            Velocity: 0
        ));
    }

    /// <summary>
    /// ProcessNoteArticulation feldolgozza egy hangjegy
    /// - átkötési
    /// - let-ring artikulációit,
    /// hiszen ez a 2 artikuláció garantált megtalálható mindegyik library-ben
    /// Ezután kiszámítja a módosított időtartamot, és hozzáadja a hang MIDI-eseményeit a listához.
    /// 
    /// </summary>
    public virtual void ProcessNoteArticulation(GuitarProTrack track, GuitarProNote note, int channel, List<MIDIEvent> eventList)
    {
        if (IsTieDestination(note))
        {
            return;
        }

        if (note.Articulations is null || note.Articulations.Count == 0)
        {
            AddNote(eventList, note, channel);
            return;
        }

        GuitarProNote processedNote = note;

        foreach (var articulation in note.Articulations)
        {
            switch (articulation)
            {
                case TieArticulation { isOrigin: true }:
                    long extendedDuration = CalculateTiedNoteDuration(track, note);
                    processedNote = processedNote with
                    {
                        DurationTicks = extendedDuration
                    };
                    break;

                case LetRingArticulation:
                    long newEndTick = LetRingExtend(track, note);
                    processedNote = processedNote with
                    {
                        DurationTicks = newEndTick - note.StartTick
                    };
                    break;
            }
        }

        AddNote(eventList, processedNote, channel);

    }

    /// <summary>
    /// LetRingExtend egy segédmetódus, ami egy LetRingArticulation 
    /// artikulációval ellátott hangjegynek a befejezési tickjét meghosszabbítja a későbbi hangjegyek figyelembevételével.
    /// 
    /// 1. Beállítja a kiindulási befejezési tick-pozíciót a hangjegy saját hossza alapján.
    /// 2. Ha a hangjegyen nincs LetRingArticulation, akkor visszaadja az eredeti befejezési tick-et.
    /// 3. LINQ Query-vel kiválasztja a később kezdődő hangjegyeket, és időrendben rendezi őket.
    /// 4. Végiglépked a későbbi hangjegyek sorozatán.
    /// 5. Ha ugyanazon a húron megszólal egy későbbi hang, lezárja a let-ringet, majd kilép a ciklusból.
    /// 6. Ha a következő hang nem let-ring, szintén lezárja a let-ringet.
    /// 7. Kiszámítja a következő let-ring hang befejezési tick-jét.
    /// 8. Ha a következő let-ring hang tovább tart, kitolja a 'newEndTick' értékét arra.
    /// 9. Végül visszaadja a kiszámított befejezési tick-et.
    /// </summary>
    public static long LetRingExtend(GuitarProTrack track, GuitarProNote note)
    {
        long newEndTick = note.StartTick + note.DurationTicks;

        if (note.Articulations is null || !note.Articulations.Any(a => a is LetRingArticulation))
        {
            return newEndTick;
        }

        var notesWithGreaterStartTick = track.Notes.Where(n => n.StartTick > note.StartTick).OrderBy(n => n.StartTick);

        foreach (var next in notesWithGreaterStartTick)
        {
            if (next.StringNumber == note.StringNumber)
            {
                newEndTick = Math.Max(note.StartTick + 1, next.StartTick - 1);
                break;
            }

            if (next.Articulations is null || !next.Articulations.Any(a => a is LetRingArticulation))
            {
                newEndTick = Math.Max(note.StartTick + 1, next.StartTick - 1);
                break;
            }
            long nextEndTick = next.StartTick + next.DurationTicks;
            if (nextEndTick > newEndTick)
            {
                newEndTick = nextEndTick;
            }
        }

        return newEndTick;
    }

    /// <summary>
    /// RemapNoteToMIDIChannel egy segédmetódus, ami hozzárendeli a hangjegy húrjához
    /// tartozó 0-alapú MIDI-csatornát a hangsáv és a hangszerprofil hangolásának húrsorrendje alapján.
    /// 
    /// 1. trackStrings: LINQ query-vel a hangsáv húrjait hangmagasság szerint csökkenő sorrendbe rendezi.
    /// 2. libraryStrings: A profil "Tuning" húrjait hangmagasság szerint csökkenő sorrendbe rendezi.
    /// 3. sortedIndex: Megkeresi a hangjegy StringNumber értékéhez tartozó húr pozícióját a rendezett sávlistában.
    /// 4. Ellenőrzi, hogy a húrszám egyáltalán létezik-e a hangsáv hangolásában.
    /// 5. Nem létező húrszám esetén InvalidOperationException kivételt dob.
    /// 6. Ha a sáv több húrral rendelkezik, mint a profil, az utolsó (legmélyebb) profilhúr indexére szorítja a pozíciót.
    /// 7. targetString: Kiválasztja a megfelelő GuitarString elemet a profil húrjai közül.
    /// 8. Végül visszaadja a célhúrhoz tartozó 0-alapú MIDI-csatornaszámot, hogy
    /// targetString.StringIndex-ből kivon 1-et.
    /// </summary>
    public int RemapNoteToMIDIChannel(GuitarProTrack track, GuitarProNote note)
    {
        List<GuitarString> trackStrings = track.Tuning.Strings.OrderByDescending(str => str.MidiPitch).ToList();

        List<GuitarString> libraryStrings = Tuning.Strings.OrderByDescending(str => str.MidiPitch).ToList();

        int sortedIndex = trackStrings.FindIndex(str => str.StringIndex == note.StringNumber);

        if (sortedIndex < 0)
        {
            throw new InvalidOperationException($"String index {note.StringNumber} does not exist in track '{track.Name}'.");
        }

        if (sortedIndex >= libraryStrings.Count)
        {
            sortedIndex = libraryStrings.Count - 1;
        }

        GuitarString targetString = libraryStrings[sortedIndex];
        return targetString.StringIndex - 1;
    }

    /// <summary>
    /// IsTrackTuningCompatible összehasonlítja a hangsáv és a hangszerprofil hangolását és hangterjedelmét,
    /// és 0–4 közötti kompatibilitási kódot ad vissza:
    /// 0: a hangsáv és a profil hangolása és hangterjedelme teljes mértékben egyezik.
    /// 1: a profil több húrral rendelkezik a sávnál, de minden hangmagasság és húrhangolás kompatibilis.
    /// 2: a sáv legalább egyik húrja mélyebbre van hangolva a profilénál,
    /// de minden hangjegy lejátszható a profil legmélyebb húrjánál magasabban.
    /// 3: a sáv mélyebbre van hangolva, és legalább egy hangjegy a profil legmélyebb húrjának hangja alá esik.
    /// 4: a sáv inkompatibilis (több húr, magasabb húrhangolás, hiányzó húrindex 
    /// vagy a maximális bundhatárt túllépő hangmagasság).
    /// </summary>

    public virtual int IsTrackTuningCompatible(GuitarProTrack track)
    {
        List<GuitarString> trackStrings = track.Tuning.Strings.OrderByDescending(str => str.MidiPitch).ToList();

        List<GuitarString> libraryStrings = Tuning.Strings.OrderByDescending(str => str.MidiPitch).ToList();

        if (trackStrings.Count > libraryStrings.Count)
        {
            return 4;
        }


        var trackToLibraryString = new Dictionary<int, GuitarString>(trackStrings.Count);

        bool hasLowerTrackPitch = false;

        for (int i = 0; i < trackStrings.Count; i++)
        {
            GuitarString trackString = trackStrings[i];
            GuitarString libraryString = libraryStrings[i];

            if (trackString.MidiPitch > libraryString.MidiPitch)
            {
                return 4;
            }

            if (trackString.MidiPitch < libraryString.MidiPitch)
            {
                hasLowerTrackPitch = true;
            }

            trackToLibraryString[trackString.StringIndex] = libraryString;
        }


        if (track.Notes is not null)
        {
            foreach (var note in track.Notes)
            {
                if (!trackToLibraryString.TryGetValue(note.StringNumber, out GuitarString? libraryString))
                {
                    return 4;
                }

                if (note.MidiPitch > libraryString.MidiPitch + libraryString.maxFret)
                {
                    return 4;
                }
            }
        }

        if (hasLowerTrackPitch)
        {

            GuitarString lowestLibraryString = libraryStrings[libraryStrings.Count - 1];

            if (track.Notes is not null)
            {
                foreach (var note in track.Notes)
                {
                    if (note.MidiPitch < lowestLibraryString.MidiPitch)
                    {
                        return 3;
                    }
                }
            }

            return 2;
        }

        if (libraryStrings.Count > trackStrings.Count)
        {
            return 1;
        }

        return 0;
    }

    /// <summary>
    /// ValidateScoreTuning ellenőrzi a kotta sávjainak hangoláskompatibilitását,
    /// eltérés esetén figyelmeztető paneleket jelenít meg, és a felhasználói választás
    /// alapján szűri vagy megtartja a sávokat.
    /// </summary>
    public List<GuitarProTrack> ValidateScoreTuning(GuitarProScore score)
    {
        var lowerTuningTracks = new List<GuitarProTrack>();
        var unsupportedRangeTracks = new List<GuitarProTrack>();
        var incompatibleTracks = new List<GuitarProTrack>();

        foreach (var track in score.Tracks)
        {
            int compatibilityCode = IsTrackTuningCompatible(track);

            switch (compatibilityCode)
            {
                case 2:
                    lowerTuningTracks.Add(track);
                    break;
                case 3:
                    unsupportedRangeTracks.Add(track);
                    break;
                case 4:
                    incompatibleTracks.Add(track);
                    break;
            }
        }

        if (lowerTuningTracks.Count == 0 && unsupportedRangeTracks.Count == 0 && incompatibleTracks.Count == 0)
        {
            return score.Tracks;
        }

        RenderWarningPanels(lowerTuningTracks, unsupportedRangeTracks, incompatibleTracks);

        var flaggedTrackIds = lowerTuningTracks.Concat(unsupportedRangeTracks).Concat(incompatibleTracks).Select(t => t.TrackID).ToList();

        string choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"[yellow]Some tracks do not match {Markup.Escape(LibraryName)}'s native tuning. How would you like to proceed?[/]")
                .AddChoices(
                    "Skip flagged tracks",
                    "Translate all tracks anyway"
                ));

        if (choice == "Skip flagged tracks")
        {
            return score.Tracks.Where(trk => !flaggedTrackIds.Contains(trk.TrackID)).ToList();
        }

        return score.Tracks;
    }

    /// <summary>
    /// RenderWarningPanels kezeli a mélyebb hangolású, tartományon kívüli és inkompatibilis hangsávokhoz
    /// tartozó Spectre.Console figyelmeztető paneleket.
    /// </summary>
    private static void RenderWarningPanels(List<GuitarProTrack> lowerTuningTracks, List<GuitarProTrack> unsupportedRangeTracks, List<GuitarProTrack> incompatibleTracks)
    {
        if (lowerTuningTracks.Count > 0)
        {
            string lowerBody = string.Join("\n", lowerTuningTracks.Select(t => $"• [bold]{Markup.Escape(t.Name)}[/] (ID: {t.TrackID})"));

            var lowerPanel = new Panel(new Markup(lowerBody))
                .Header($"[yellow]Lower Tuning (Playable Higher on Neck) ({lowerTuningTracks.Count})[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Yellow)
                .Expand();

            AnsiConsole.Write(lowerPanel);
        }

        if (unsupportedRangeTracks.Count > 0)
        {
            string unsupportedBody = string.Join("\n", unsupportedRangeTracks.Select(t => $"• [bold]{Markup.Escape(t.Name)}[/] (ID: {t.TrackID})"));

            var unsupportedPanel = new Panel(new Markup(unsupportedBody))
                .Header($"[orange1]Lower Tuning (Out of Range Below Lowest String) ({unsupportedRangeTracks.Count})[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Orange1)
                .Expand();

            AnsiConsole.Write(unsupportedPanel);
        }

        if (incompatibleTracks.Count > 0)
        {
            string incompatibleBody = string.Join("\n", incompatibleTracks.Select(t => $"• [bold]{Markup.Escape(t.Name)}[/] (ID: {t.TrackID})"));

            var incompatiblePanel = new Panel(new Markup(incompatibleBody))
                .Header($"[red]Incompatible Tuning / Exceeds Max Fret ({incompatibleTracks.Count})[/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Red)
                .Expand();

            AnsiConsole.Write(incompatiblePanel);
        }
    }

    /// <summary>
    /// HasArticulation egy segédmetódus, ami megvizsgálja, hogy a 
    /// hangjegy rendelkezik-e a megadott NoteArticulation 
    /// típusú artikulációval.
    /// </summary>
    public virtual bool HasArticulation(GuitarProNote note, NoteArticulation articulation)
    {
        if (note.Articulations is null)
        {
            return false;
        }

        if (note.Articulations.Any(a => a.GetType() == articulation.GetType()))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// ShouldSkipKeyswitch egy segéd metódus, ami eldönti, hogy kihagyható-e a
    /// keyswitch-esemény kiküldése akkordbeli duplikáció vagy az előző ütésben már
    /// meglévő artikuláció miatt.
    /// 
    /// 1. lowestStringNoteAtTick: LINQ query-vel megkeresi az adott 'StartTick' időpontban a legkisebb
    /// StringNumber húrszámú hangjegyet, amelyen szerepel a célartikuláció.
    /// 2. Ha az aktuális hangjegy nem ez a legkisebb húrszámú hang az akkordban,
    /// true értékkel jelzi a kihagyást.
    /// 3. previousNote: LINQ Query-vel megkeresi a legutóbbi, aktuális hang előtt kezdődő hangjegyet.
    /// 4. Ellenőrzi, hogy létezik-e megelőző hangjegy.
    /// 5. previousBeatHadArticulation: .Any LINQ Queryvel megvizsgálja, hogy a megelőző hangjeggyel azonos
    /// StartTick időpontban volt-e már ilyen artikuláció.
    /// 6. Ha igen, true értékkel jelzi a keyswitch kihagyását.
    /// 7. Egyébként false lesz a visszaadott eredmény.
    /// </summary>

    public bool ShouldSkipKeyswitch(GuitarProTrack track, GuitarProNote note, NoteArticulation targetArticulation)
    {
        GuitarProNote? lowestStringNoteAtTick = track.Notes.Where(n => n.StartTick == note.StartTick && HasArticulation(n, targetArticulation)).OrderBy(n => n.StringNumber).FirstOrDefault();

        if (lowestStringNoteAtTick is not null && !lowestStringNoteAtTick.Equals(note))
        {
            return true;
        }


        GuitarProNote? previousNote = track.Notes.Where(n => n.StartTick < note.StartTick).OrderByDescending(n => n.StartTick).FirstOrDefault();

        if (previousNote is not null)
        {
            bool previousBeatHadArticulation = track.Notes.Any(n => n.StartTick == previousNote.StartTick && HasArticulation(n, targetArticulation));

            if (previousBeatHadArticulation)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// neighbouringNotesAreSustain egy segédmetóds, ami megvizsgálja, hogy a hangjegy előtt
    /// közvetlenül megelőző pozícióban megszólaló akkord vagy hang SUSTAIN jellegűnek minősül-e.
    /// 
    /// 1. previousNote = WHERE LINQ Query-vel megkeresi az aktuális hang előtt kezdődő legközelebbi hangjegyet.
    /// 2. Ha nincs megelőző hangjegy, nyilvánvalóan false értékkel tér vissza.
    /// 3. previousChordIsSustain: Ellenőrzi, hogy a megelőző StartTick pozícióban lévő
    /// összes hangjegyre igaz-e az IsSustain feltétel.
    /// 4. Végül visszaadja a kiértékelt logikai eredményt.
    /// </summary>

    public static bool neighbouringNotesAreSustain(GuitarProTrack track, GuitarProNote note)
    {
        GuitarProNote? previousNote = track.Notes.Where(n => n.StartTick < note.StartTick).OrderByDescending(n => n.StartTick).FirstOrDefault();

        if (previousNote is null)
        {
            return false;
        }

        bool previousChordIsSustain = track.Notes.Where(n => n.StartTick == previousNote.StartTick).All(IsSustain);

        return previousChordIsSustain;
    }

    /// <summary>
    /// IsSustain segédmetódus eldönti egy "GuitarProNote" hangjegyről,
    /// hogy artikulációi alapján sustain hangnak számít-e.
    /// 
    /// 1. Artikuláció nélküli hangjegy esetén true.
    /// 2. Ha minden artikuláció TieArticulation, PickStrokeArticulation,
    /// vagy HopoArticulation, akkor true.
    /// 3. Egyéb esetekben false-al tér vissza.
    /// </summary>
    public static bool IsSustain(GuitarProNote note)
    {
        if (note.Articulations is null || note.Articulations.Count == 0)
        {
            return true;
        }

        if (note.Articulations.All(a => a is TieArticulation))
        {
            return true;
        }

        if (note.Articulations.All(a => a is PickStrokeArticulation))
        {
            return true;
        }

        if (note.Articulations.All(a => a is HopoArticulation))
        {
            return true;
        }


        return false;
    }

    public static bool IsTieDestination(GuitarProNote note)
    {
        if (note.Articulations is null)
        {
            return false;
        }

        if (note.Articulations.Any(a => a is TieArticulation {
            isDestination: true }))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// IsTieOrigin segédmetódus, ami ellenőrzi, hogy a hangjegy egy hangátkötés 
    /// TieArticulation végpontja-e, vagyis hogy a isDestination == true.
    /// 
    /// 1. Ha az artikulációlista null, akkor nyilvánvalóan false.
    /// 2. Ha van olyan TieArticulation" elem, amelynek 
    /// isDestination értéke true, akkor true.
    /// 3. Egyébként false értékkel tér vissza.
    /// </summary>
    public static bool IsTieOrigin(GuitarProNote note)
    {
        if (note.Articulations is null)
        {
            return false;
        }

        if (note.Articulations.Any(a => a is TieArticulation {
            isOrigin: true }))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// CalculateTiedNoteDuration összegzi egy átkötött hangjegy teljes időtartamát 
    /// MIDI tickben az azonos húron folytatódó átkötött hangjegyek hosszával.
    /// 
    /// 1. totalDuration: Inicializálja a teljes időtartamot a kiinduló hangjegy 
    /// DurationTicks értékével.
    /// 2. subsequentNotesOnString: WHERE LINQ Query-veliválasztja és időrendben rendezi az azonos
    /// húron 'StringNumber' később kezdődő hangjegyeket.
    /// 3. Végiglépked a későbbi hangjegyek listáján.
    /// 4. Ellenőrzi, hogy a következő hangjegy átkötés-végpont-e.
    /// 5. Hozzáadja a következő hangjegy hosszát a 'totalDuration' értékéhez.
    /// 6. Ha a következő hangjegy már nem indít újabb átkötést,
    /// vagyis az isOrigin == false, befejezi a lánc bejárását.
    /// 7. Ha a következő hangjegy nem átkötés-végpont, megszakítja a ciklust break-el.
    /// 8. Végül visszaadja az összegzett teljes tick-időtartamot.
    /// </summary>
    public static long CalculateTiedNoteDuration(GuitarProTrack track, GuitarProNote note)
    {
        long totalDuration = note.DurationTicks;


        List<GuitarProNote> subsequentNotesOnString = track.Notes.Where(n => n.StringNumber == note.StringNumber && n.StartTick > note.StartTick).OrderBy(n => n.StartTick).ToList();

        foreach (var next in subsequentNotesOnString)
        {
            if (IsTieDestination(next))
            {
                totalDuration += next.DurationTicks;

                if (!IsTieOrigin(next))
                {
                    break;
                }
            }
            else
            {
                break;
            }
        }

        return totalDuration;
    }
}