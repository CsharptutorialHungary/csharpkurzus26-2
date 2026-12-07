using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        }
        else
        {
            _config = new ShreddageThreeJupiterConfig();
        }

    }

    public static class KeySwitches
    {
        public const int Sustain = 12;
        public const int PalmMute = 13;

        public const int DeadNote = 18;

        public const int Tapping = 19;

        public const int Harmonic = 20;

        public const int PinchHarmonic = 21;

        public const int LegatoSlideBetweenNotes = 29;
        public const int SlideInNOut = 31;

        public const int DownPick = 109;

        public const int AlternatePick = 110;

        public const int EconomyPick = 111;
    }

    public override void ProcessNoteArticulation(GuitarProTrack track, GuitarProNote note, int channel, List<MIDIEvent> eventList)
    {
        if (IsTieDestination(note))
        {
            return;
        }

        GuitarProNote processedNote = note;

        long newEndTick;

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
                    newEndTick = LetRingExtend(track, note);
                    processedNote = processedNote with
                    {
                        DurationTicks = newEndTick - note.StartTick
                    };
                    break;

                case HopoArticulation:
                    processedNote = processedNote with
                    {
                        DurationTicks = ExtendHopoorSlideNote(processedNote),
                        Velocity = 60
                    };
                    continue;


                case PalmMuteArticulation:
                    addPalmMute(track, processedNote, eventList);
                    break;

                case HarmonicArticulation { Type: not "Pinch" }:
                    addHarmonic(track, processedNote, eventList);
                    break;

                case HarmonicArticulation { Type: "Pinch" }:
                    addPinchHarmonic(track, processedNote, eventList);
                    break;

                case DeadNoteArticulation:
                    addChoke(track, processedNote, eventList);
                    break;

                case TapArticulation:
                    addTap(track, processedNote, eventList);
                    break;

                case SlideArticulation s:
                    if ((s.slideFlags & 16) != 0)
                    {
                        addSlideInFromBelow(processedNote, eventList);
                    }
                    if ((s.slideFlags & 4) != 0)
                    {
                        addSlideOutDown(processedNote, eventList);
                    }
                    if ((s.slideFlags & 3) != 0)
                    {
                        addLegatoSlide(processedNote, eventList);
                        processedNote = processedNote with
                        {
                            DurationTicks = ExtendHopoorSlideNote(processedNote)
                        };
                    }
                    break;




            }
        }

        if (IsSustain(processedNote))
        {
            addSustainKeyswitch(track, processedNote, eventList);
        }

        AddNote(eventList, processedNote, channel);
        PickingStyleKeyswitch(track, processedNote, eventList);

    }

    void PickingStyleKeyswitch(GuitarProTrack track, GuitarProNote note, List<MIDIEvent> eventList)
    {
        float alternatepickingThresholdInTPQN = (TicksPerQuarterNote * _config.AlternatePickingThreshold);

        int pickingStyleKeyswitch = KeySwitches.DownPick;

        long keyswitchTick = Math.Max(0, note.StartTick - 2);

        GuitarProNote? previousNote = track.Notes.Where(n => n.StartTick < note.StartTick).OrderByDescending(n => n.StartTick).FirstOrDefault();

        bool noteIsShorterThanThreshold = note.DurationTicks <= alternatepickingThresholdInTPQN;

        if (previousNote is null)
        {
            if (noteIsShorterThanThreshold)
            {
                if (_config.EconomyPicking)
                {
                    pickingStyleKeyswitch = KeySwitches.EconomyPick;
                }
                else
                {
                    pickingStyleKeyswitch = KeySwitches.AlternatePick;
                }
            }

            eventList.Add(new NoteOnMIDIEvent(
            AbsoluteTick: keyswitchTick,
            Channel: 1,
            Pitch: pickingStyleKeyswitch,
            Velocity: 127));

            eventList.Add(new NoteOffMIDIEvent(
                AbsoluteTick: note.StartTick,
                Channel: 1,
                Pitch: pickingStyleKeyswitch));

            return;
        }

        bool previousIsShorterThanThreshold = previousNote.DurationTicks <= alternatepickingThresholdInTPQN;

        if (!previousIsShorterThanThreshold && noteIsShorterThanThreshold)
        {
            if (_config.EconomyPicking)
            {
                pickingStyleKeyswitch = KeySwitches.EconomyPick;
            }
            else
            {
                pickingStyleKeyswitch = KeySwitches.AlternatePick;
            }

            eventList.Add(new NoteOnMIDIEvent(
                AbsoluteTick: keyswitchTick,
                Channel: 1,
                Pitch: pickingStyleKeyswitch,
                Velocity: 127));

            eventList.Add(new NoteOffMIDIEvent(
                AbsoluteTick: note.StartTick,
                Channel: 1,
                Pitch: pickingStyleKeyswitch));
        }
        else if (previousIsShorterThanThreshold && !noteIsShorterThanThreshold)
        {
            eventList.Add(new NoteOnMIDIEvent(
                AbsoluteTick: keyswitchTick,
                Channel: 1,
                Pitch: KeySwitches.DownPick,
                Velocity: 127));

            eventList.Add(new NoteOffMIDIEvent(
                AbsoluteTick: note.StartTick,
                Channel: 1,
                Pitch: KeySwitches.DownPick));
        }


    }


    void addPalmMute(GuitarProTrack track, GuitarProNote note, List<MIDIEvent> eventList)
    {
        bool articulationAlreadyFoundinNeighbour = ShouldSkipKeyswitch(track, note, new PalmMuteArticulation());

        if (!articulationAlreadyFoundinNeighbour)
        {
            long keyswitchTick = Math.Max(0, note.StartTick - 2);

            eventList.Add(new NoteOnMIDIEvent(
                AbsoluteTick: keyswitchTick,
                Channel: 1,
                Pitch: KeySwitches.PalmMute,
                Velocity: 127));

            eventList.Add(new NoteOffMIDIEvent(
                AbsoluteTick: note.StartTick,
                Channel: 1,
                Pitch: KeySwitches.PalmMute));
        }
    }

    void addSustainKeyswitch(GuitarProTrack track, GuitarProNote note, List<MIDIEvent> eventList)
    {
        if (!neighbouringNotesAreSustain(track, note))
        {
            long keyswitchTick = Math.Max(0, note.StartTick - 2);

            eventList.Add(new NoteOnMIDIEvent(
                AbsoluteTick: keyswitchTick,
                Channel: 1,
                Pitch: KeySwitches.Sustain,
                Velocity: 127));

            eventList.Add(new NoteOffMIDIEvent(
                AbsoluteTick: note.StartTick,
                Channel: 1,
                Pitch: KeySwitches.Sustain));
        }
    }

    void addHarmonic(GuitarProTrack track, GuitarProNote note, List<MIDIEvent> eventList)
    {
        GuitarProNote? lowestHarmonicNoteAtTick = track.Notes.Where(n => n.StartTick == note.StartTick && n.Articulations is not null && n.Articulations.Any(a => a is HarmonicArticulation { Type: not "Pinch" })).OrderBy(n => n.StringNumber).FirstOrDefault();

        if (lowestHarmonicNoteAtTick is not null && !lowestHarmonicNoteAtTick.Equals(note))
        {
            return;
        }

        long keyswitchTick = Math.Max(0, note.StartTick - 2);

        eventList.Add(new NoteOnMIDIEvent(
            AbsoluteTick: keyswitchTick,
            Channel: 1,
            Pitch: KeySwitches.Harmonic,
            Velocity: 127));

        eventList.Add(new NoteOffMIDIEvent(
            AbsoluteTick: note.StartTick,
            Channel: 1,
            Pitch: KeySwitches.Harmonic));
    }

    public long ExtendHopoorSlideNote(GuitarProNote note)
    {
        return note.DurationTicks + 40;
    }

    void addChoke(GuitarProTrack track, GuitarProNote note, List<MIDIEvent> eventList)
    {
        bool articulationAlreadyFoundinNeighbour = ShouldSkipKeyswitch(track, note, new DeadNoteArticulation());

        if (!articulationAlreadyFoundinNeighbour)
        {
            long keyswitchTick = Math.Max(0, note.StartTick - 2);

            eventList.Add(new NoteOnMIDIEvent(
                AbsoluteTick: keyswitchTick,
                Channel: 1,
                Pitch: KeySwitches.DeadNote,
                Velocity: 127));

            eventList.Add(new NoteOffMIDIEvent(
                AbsoluteTick: note.StartTick,
                Channel: 1,
                Pitch: KeySwitches.DeadNote));
        }
    }

    void addPinchHarmonic(GuitarProTrack track, GuitarProNote note, List<MIDIEvent> eventList) {

        GuitarProNote? lowestHarmonicNoteAtTick = track.Notes.Where(n => n.StartTick == note.StartTick && n.Articulations is not null && n.Articulations.Any(a => a is HarmonicArticulation { Type: "Pinch" })).OrderBy(n => n.StringNumber).FirstOrDefault();

        if (lowestHarmonicNoteAtTick is not null && !lowestHarmonicNoteAtTick.Equals(note))
        {
            return;
        }

        long keyswitchTick = Math.Max(0, note.StartTick - 2);

        eventList.Add(new NoteOnMIDIEvent(
            AbsoluteTick: keyswitchTick,
            Channel: 1,
            Pitch: KeySwitches.PinchHarmonic,
            Velocity: 127));

        eventList.Add(new NoteOffMIDIEvent(
            AbsoluteTick: note.StartTick,
            Channel: 1,
            Pitch: KeySwitches.PinchHarmonic));
    }

    void addTap(GuitarProTrack track, GuitarProNote note, List<MIDIEvent> eventList)
    {
        bool articulationAlreadyFoundinNeighbour = ShouldSkipKeyswitch(track, note, new TapArticulation());

        if (!articulationAlreadyFoundinNeighbour)
        {
            long keyswitchTick = Math.Max(0, note.StartTick - 2);

            eventList.Add(new NoteOnMIDIEvent(
                AbsoluteTick: keyswitchTick,
                Channel: 1,
                Pitch: KeySwitches.Tapping,
                Velocity: 127));

            eventList.Add(new NoteOffMIDIEvent(
                AbsoluteTick: note.StartTick,
                Channel: 1,
                Pitch: KeySwitches.Tapping));
        }
    }

    void addSlideInFromBelow(GuitarProNote note, List<MIDIEvent> eventList)
    {
        long keyswitchTick = Math.Max(0, note.StartTick - 10);

        eventList.Add(new NoteOnMIDIEvent(
            AbsoluteTick: keyswitchTick,
            Channel: 1,
            Pitch: KeySwitches.SlideInNOut,
            Velocity: 127));

        eventList.Add(new NoteOffMIDIEvent(
            AbsoluteTick: note.StartTick + 40,
            Channel: 1,
            Pitch: KeySwitches.SlideInNOut));
    }

    void addSlideOutDown(GuitarProNote note, List<MIDIEvent> eventList)
    {
        long endTick = note.StartTick + note.DurationTicks;
        long keyswitchStart = Math.Max(note.StartTick + 1, endTick - Math.Min(480, note.DurationTicks / 2));
        long keyswitchEnd = Math.Max(keyswitchStart + 1, endTick - 10);

        eventList.Add(new NoteOnMIDIEvent(
            AbsoluteTick: keyswitchStart,
            Channel: 1,
            Pitch: KeySwitches.SlideInNOut,
            Velocity: 127));

        eventList.Add(new NoteOffMIDIEvent(
            AbsoluteTick: keyswitchEnd,
            Channel: 1,
            Pitch: KeySwitches.SlideInNOut));
    }

    void addLegatoSlide(GuitarProNote note, List<MIDIEvent> eventList)
    {
        long endTick = note.StartTick + note.DurationTicks;
        long startKeyswitch = Math.Max(note.StartTick, endTick - Math.Min(240, note.DurationTicks / 2));

        eventList.Add(new NoteOnMIDIEvent(
            AbsoluteTick: startKeyswitch,
            Channel: 1,
            Pitch: KeySwitches.LegatoSlideBetweenNotes,
            Velocity: 127));

        eventList.Add(new NoteOffMIDIEvent(
            AbsoluteTick: startKeyswitch + 240,
            Channel: 1,
            Pitch: KeySwitches.LegatoSlideBetweenNotes));
    }


}
