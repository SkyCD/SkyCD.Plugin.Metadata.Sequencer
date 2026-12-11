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

    public static readonly IReadOnlyDictionary<string, string> MetadataUnits = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["SampleRate"] = "Hz",
        ["Tempo"] = "BPM",
        ["Duration"] = "s"
    };
    public static readonly IReadOnlyList<string> MetadataPropertyKeys = [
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
    ];

    public static readonly IReadOnlyList<string> PreviewPropertyKeys = [KnownPropertyKeys.Thumbnail];
}
