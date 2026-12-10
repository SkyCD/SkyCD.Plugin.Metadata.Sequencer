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
        new("Kind"),
        new("Format"),
        new("Application"),
        new("ApplicationVersion"),
        new("Title"),
        new("Artist"),
        new("Copyright"),
        new("Genre"),
        new("TimeSignature"),
        new("KeySignature"),
        new("Tracker"),
        new("InstrumentNames"),
        new("TrackCount"),
        new("DeclaredTrackCount"),
        new("SceneCount"),
        new("ClipCount"),
        new("PatternCount"),
        new("OrderCount"),
        new("InstrumentCount"),
        new("SampleCount"),
        new("ChannelCount"),
        new("NoteCount"),
        new("Division"),
        new("MediaFileCount"),
        new("MarkerCount"),
        new("MidiFormat"),
        new("AudioTrackCount"),
        new("MidiTrackCount"),
        new("ReturnTrackCount"),
        new("Speed"),
        new("InstrumentTrackCount"),
        new("SampleRate", "Hz"),
        new("Tempo", "BPM"),
        new("Duration", "s"),
        new("LyricsPresent"),
        new("Truncated")
    ]);

    internal static readonly MediaMetadataSchema Preview = new("skycd.sequencer.preview", 2,
        [new(KnownPropertyKeys.Thumbnail)]);
}
