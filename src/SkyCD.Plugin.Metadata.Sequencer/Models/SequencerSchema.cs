using System.Collections.Generic;
using System;
using SkyCD.SDK.Capabilities.Properties;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Sequencer.Models;

internal static class SequencerSchema
{
    internal static readonly string[] ProjectExtensions =
        [".als", ".flp", ".rpp", ".ardour", ".mmp", ".mmpz", ".rg", ".qtr", ".tracktionedit", ".h2song"];

    internal static readonly string[] MidiExtensions = [".mid", ".midi", ".kar", ".rmi"];
    internal static readonly string[] ModuleExtensions = [".mod", ".nst", ".wow", ".xm", ".s3m", ".it", ".mptm", ".mo3", ".xrns"];

    internal static readonly MediaMetadataSchema Metadata = new("skycd.sequencer.metadata", 1,
    [
        "Kind",
        "Format",
        "Application",
        "ApplicationVersion",
        "Title",
        "Artist",
        "Copyright",
        "Genre",
        "TimeSignature",
        "KeySignature",
        "Tracker",
        "InstrumentNames",
        "TrackCount",
        "DeclaredTrackCount",
        "SceneCount",
        "ClipCount",
        "PatternCount",
        "OrderCount",
        "InstrumentCount",
        "SampleCount",
        "ChannelCount",
        "NoteCount",
        "Division",
        "MediaFileCount",
        "MarkerCount",
        "MidiFormat",
        "AudioTrackCount",
        "MidiTrackCount",
        "ReturnTrackCount",
        "Speed",
        "InstrumentTrackCount",
        "SampleRate",
        "Tempo",
        "Duration",
        "LyricsPresent",
        "Truncated"
    ], new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["SampleRate"] = "Hz",
        ["Tempo"] = "BPM",
        ["Duration"] = "s"
    });

    internal static readonly MediaMetadataSchema Preview = new("skycd.sequencer.preview", 2,
        [KnownPropertyKeys.Thumbnail]);
}
