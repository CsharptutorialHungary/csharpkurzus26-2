using System;
using System.Collections.Generic;
using System.Text;

using GPMIDIConvert.Core.Domain.Configs.LibraryConfigs.Shreddage;
using GPMIDIConvert.Core.Domain.MIDI_Conversion;
using GPMIDIConvert.Core.Domain.MIDI_Conversion.Templates.Library_Templates.Shreddage;
using GPMIDIConvert.Core.Domain.Storage;
using GPMIDIConvert.Core.Domain.Tunings;

namespace GPMIDIConvert.Tests;

public class ShreddageThreeJupiterLibraryTests
{
    private ShreddageThreeJupiter _profile = null!;

    [SetUp]
    public void SetUp()
    {
        _profile = new ShreddageThreeJupiter(new ShreddageThreeJupiterConfig());
    }

    private GuitarTuning Standard6StringTuning() => new(
    [
        new GuitarString(1, 64, 24),
        new GuitarString(2, 59, 24),
        new GuitarString(3, 55, 24),
        new GuitarString(4, 50, 24),
        new GuitarString(5, 45, 24),
        new GuitarString(6, 40, 24)
    ]);

    [Test]
    public void processNoteArticulation_HopoOrigin_ExtendsNoteBy40TicksAndSetsVelocityTo60()
    {
        var hopoOrigin = new GuitarProNote(
            NoteID: 1,
            MidiPitch: 52,
            Velocity: 95,
            StartTick: 480,
            DurationTicks: 160,
            StringNumber: 5,
            Fret: 7,
            Articulations: [new HopoArticulation(isOrigin: true, isDestination: false)]);

        var track = new GuitarProTrack(
            TrackID: 0,
            Name: "Guitar",
            Notes: [hopoOrigin],
            Tuning: Standard6StringTuning());

        var events = new List<MIDIEvent>();

        _profile.ProcessNoteArticulation(track, hopoOrigin, channel: 4, events);

        var noteOn = events.OfType<NoteOnMIDIEvent>().Single(e => e.Channel == 4 && e.Pitch == 52);
        var noteOff = events.OfType<NoteOffMIDIEvent>().Single(e => e.Channel == 4 && e.Pitch == 52);

        Assert.That(noteOn.AbsoluteTick, Is.EqualTo(480));
        Assert.That(noteOn.Velocity, Is.EqualTo(60));
        Assert.That(noteOff.AbsoluteTick, Is.EqualTo(480 + 160 + 40));
    }

    [Test]
    public void processNoteArticulation_ShiftSlideFlag1_EmitsSlideKeyswitchAndOverlaps()
    {
        var slideNote = new GuitarProNote(
            NoteID: 1,
            MidiPitch: 52,
            Velocity: 95,
            StartTick: 960,
            DurationTicks: 160,
            StringNumber: 5,
            Fret: 7,
            Articulations: [new SlideArticulation(slideFlags: 1)]);

        var track = new GuitarProTrack(
            TrackID: 0,
            Name: "Guitar",
            Notes: [slideNote],
            Tuning: Standard6StringTuning());

        var events = new List<MIDIEvent>();

        _profile.ProcessNoteArticulation(track, slideNote, channel: 4, events);

        bool hasSlideKeyswitch = events.OfType<NoteOnMIDIEvent>()
            .Any(e => e.Channel == 1 && e.Pitch == ShreddageThreeJupiter.KeySwitches.LegatoSlideBetweenNotes);

        var noteOff = events.OfType<NoteOffMIDIEvent>().Single(e => e.Channel == 4 && e.Pitch == 52);

        Assert.That(hasSlideKeyswitch, Is.True);
        Assert.That(noteOff.AbsoluteTick, Is.EqualTo(960 + 160 + 40));
    }

    [Test]
    public void processNoteArticulation_PalmMuteChain_EmitsKeyswitchOnlyOnFirstNote()
    {
        var note1 = new GuitarProNote(
            NoteID: 1,
            MidiPitch: 47,
            Velocity: 95,
            StartTick: 480,
            DurationTicks: 240,
            StringNumber: 6,
            Fret: 7,
            Articulations: [new PalmMuteArticulation()]);

        var note2 = new GuitarProNote(
            NoteID: 2,
            MidiPitch: 47,
            Velocity: 95,
            StartTick: 720,
            DurationTicks: 240,
            StringNumber: 6,
            Fret: 7,
            Articulations: [new PalmMuteArticulation()]);

        var track = new GuitarProTrack(
            TrackID: 0,
            Name: "Guitar",
            Notes: [note1, note2],
            Tuning: Standard6StringTuning());

        var events = new List<MIDIEvent>();

        _profile.ProcessNoteArticulation(track, note1, channel: 5, events);
        _profile.ProcessNoteArticulation(track, note2, channel: 5, events);

        int palmMuteKeyswitches = events.OfType<NoteOnMIDIEvent>()
            .Count(e => e.Channel == 1 && e.Pitch == ShreddageThreeJupiter.KeySwitches.PalmMute);

        Assert.That(palmMuteKeyswitches, Is.EqualTo(1));
    }

    [Test]
    public void createTracks_FirstNoteAtTick0_DoesNotThrowNullReferenceException()
    {
        var firstNote = new GuitarProNote(
            NoteID: 1,
            MidiPitch: 40,
            Velocity: 95,
            StartTick: 0,
            DurationTicks: 480,
            StringNumber: 6,
            Fret: 0,
            Articulations: []);

        var track = new GuitarProTrack(
            TrackID: 0,
            Name: "Guitar",
            Notes: [firstNote],
            Tuning: Standard6StringTuning());

        MIDITrack midiTrack = _profile.CreateTracks(track);

        Assert.That(midiTrack.Events, Is.Not.Empty);
    }
}

/*
 * AI Használat 3 / 3
 * Igazából a ShreddageThreeJupiterLibraryTests-hez szükséges példaobjektum generáláshoz és a
 * deserialize_TheMinimalValidGpif_WhichPopulatesVersionAndScore teszthez a GPIFDeserializerTest-ben
 * használtam, mert általába ezeknek manuális írását túlgondolom és sok idő megy el vele,
 * ezért AI-ra bíztam így a projekt legvégére.
 * 
 */