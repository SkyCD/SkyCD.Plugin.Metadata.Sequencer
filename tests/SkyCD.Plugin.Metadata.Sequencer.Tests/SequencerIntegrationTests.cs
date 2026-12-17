using SkyCD.SDK.Properties;
using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using SkyCD.SDK.Capabilities.Media;
using SkiaSharp;
using Xunit;

namespace SkyCD.Plugin.Metadata.Sequencer.Tests;

public sealed class SequencerIntegrationTests
{
    [Theory]
    [InlineData(".als", "<Ableton Creator='Live 12'><LiveSet><Tracks><AudioTrack/></Tracks><Tempo><Manual Value='132'/></Tempo></LiveSet></Ableton>", 132)]
    [InlineData(".ardour", "<Session version='7000'><TempoMap><Tempo npm='112'/></TempoMap><Routes><Route audio-playlist='1'/></Routes></Session>", 112)]
    [InlineData(".mmp", "<lmms creatorversion='1.2'><head bpm='104'/><song/></lmms>", 104)]
    [InlineData(".rg", "<rosegarden-data version='1'><composition><tempo bph='6300'/></composition></rosegarden-data>", 105)]
    [InlineData(".qtr", "<session version='1'><properties><tempo>125</tempo></properties></session>", 125)]
    [InlineData(".tracktionedit", "<EDIT appVersion='1'><TEMPOSEQUENCE><TEMPO bpm='116'/></TEMPOSEQUENCE></EDIT>", 116)]
    [InlineData(".h2song", "<song><version>1</version><bpm>90</bpm><name>Beat</name><author>Artist</author></song>", 90)]
    public async Task ProjectXmlPublishesTempo(string extension, string xml, double tempo)
    {
        var bytes = Encoding.UTF8.GetBytes(xml);
        var result = await Extract(new SequencerProjectMetadataPlugin(), extension, bytes);
        Assert.Equal(tempo, (double)result["Tempo"]);
    }

    [Fact]
    public async Task ReaperCountsOnlyProjectTracksAndTheirItems()
    {
        var bytes = """
            <REAPER_PROJECT 0.1 "7.0/win64" 0
              TEMPO 120 4 4
              SAMPLERATE 48000 0 0
              MARKER 1 0 "first"
              <TRACK
                NAME "Track <One>"
                <ITEM
                >
              >
            >
            """u8.ToArray();
        var facts = await Extract(new SequencerProjectMetadataPlugin(), ".rpp", bytes);
        Assert.Equal("7.0/win64", (string)facts["ApplicationVersion"]);
        Assert.Equal(1, (long)facts["TrackCount"]);
        Assert.Equal(1, (long)facts["ClipCount"]);
        Assert.Equal(1, (long)facts["MarkerCount"]);
        Assert.Equal(48000, (long)facts[KnownPropertyKeys.SampleRate]);
        await AssertPreview(new SequencerProjectPreviewPlugin(), ".rpp", bytes);
    }

    [Fact]
    public async Task FlpRetainsFactsFromCompleteEventsWhenDataIsTruncated()
    {
        var bytes = new byte[33];
        "FLhd"u8.CopyTo(bytes);
        bytes[4] = 6;
        bytes[10] = 2;
        bytes[12] = 96;
        "FLdt"u8.CopyTo(bytes.AsSpan(14));
        bytes[18] = 20;
        new byte[] { 65, 1, 0, 156, 0xc0, 0xd4, 1, 0, 194, 7, 65 }.CopyTo(bytes, 22);
        var facts = await Extract(new SequencerProjectMetadataPlugin(), ".flp", bytes);
        Assert.Equal(120, (double)facts["Tempo"]);
        Assert.Equal(1, (long)facts["PatternCount"]);
        Assert.True((bool)facts["Truncated"]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MidiRecognizesSmfAndRiff(bool riff)
    {
        var bytes = Convert.FromHexString("4D546864000000060000000101E04D54726B0000000D00903C648360803C0000FF2F00");
        var extension = riff ? ".rmi" : ".mid";
        if (riff)
        {
            var wrapped = new byte[20 + bytes.Length + (bytes.Length & 1)];
            "RIFF"u8.CopyTo(wrapped);
            BinaryPrimitives.WriteInt32LittleEndian(wrapped.AsSpan(4), wrapped.Length - 8);
            "RMIDdata"u8.CopyTo(wrapped.AsSpan(8));
            BinaryPrimitives.WriteInt32LittleEndian(wrapped.AsSpan(16), bytes.Length);
            bytes.CopyTo(wrapped, 20);
            bytes = wrapped;
        }
        var facts = await Extract(new SequencerMidiMetadataPlugin(), extension, bytes);
        Assert.Equal(1, (long)facts["TrackCount"]);
        Assert.Equal(1, (long)facts["NoteCount"]);
        Assert.Equal(0.5, (double)facts[KnownPropertyKeys.Duration]);
    }

    [Theory]
    [InlineData(".mid")]
    [InlineData(".midi")]
    [InlineData(".kar")]
    [InlineData(".rmi")]
    public async Task MidiPreviewPublishesOnlyThumbnailAndPreservesMetadata(string extension)
    {
        var bytes = MidiFixture([
            MidiName("Fixture song"),
            new byte[] { 0, 255, 81, 3, 7, 161, 32, 0, 255, 88, 4, 4, 2, 24, 8, 0, 255, 89, 2, 0, 0 },
            MidiName("Piano", 4),
            new byte[] { 0, 0x90, 60, 100, 0x83, 0x60, 0x80, 60, 0 }
        ]);
        if (extension == ".rmi")
        {
            var wrapped = new byte[20 + bytes.Length + (bytes.Length & 1)];
            "RIFF"u8.CopyTo(wrapped);
            BinaryPrimitives.WriteInt32LittleEndian(wrapped.AsSpan(4), wrapped.Length - 8);
            "RMIDdata"u8.CopyTo(wrapped.AsSpan(8));
            BinaryPrimitives.WriteInt32LittleEndian(wrapped.AsSpan(16), bytes.Length);
            bytes.CopyTo(wrapped, 20);
            bytes = wrapped;
        }

        var metadata = await Extract(new SequencerMidiMetadataPlugin(), extension, bytes);
        Assert.Equal("Fixture song", metadata["Title"]);
        Assert.Equal("Piano", metadata["InstrumentNames"]);
        Assert.Equal("C major", metadata["KeySignature"]);
        Assert.Equal("4/4", metadata["TimeSignature"]);
        Assert.Equal(1L, metadata["NoteCount"]);
        Assert.Equal(0.5, metadata[KnownPropertyKeys.Duration]);
        var preview = await Gather(new SequencerMidiPreviewPlugin(), extension, bytes);
        Assert.Equal(new[] { KnownPropertyKeys.Thumbnail }, preview.Keys);
        await AssertPreview(new SequencerMidiPreviewPlugin(), extension, bytes);

        using var input = new MetadataGatheringInput("fixture" + extension, new MemoryStream(bytes, writable: false));
        await new SequencerMidiPreviewPlugin().GatherAsync(MetadataTarget.Text("fixture"), metadata, input, CancellationToken.None);
        metadata.Remove(KnownPropertyKeys.Thumbnail);
        Assert.Equal(await Extract(new SequencerMidiMetadataPlugin(), extension, bytes), metadata);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task MidiPreviewHandlesMultipleTracks(int format)
    {
        var first = MidiFixture([MidiName("First track")]);
        var second = MidiFixture([MidiName("Second track")]);
        BinaryPrimitives.WriteUInt16BigEndian(first.AsSpan(8), (ushort)format);
        BinaryPrimitives.WriteUInt16BigEndian(first.AsSpan(10), 2);
        byte[] bytes = [.. first, .. second[14..]];
        var metadata = await Extract(new SequencerMidiMetadataPlugin(), ".mid", bytes);
        Assert.Equal(2L, metadata["TrackCount"]);
        Assert.Equal(2L, metadata["DeclaredTrackCount"]);
        await AssertPreview(new SequencerMidiPreviewPlugin(), ".mid", bytes);
    }

    [Fact]
    public async Task MidiPreviewCapsNamesAndText()
    {
        var names = Enumerable.Range(0, 30).Select(index => MidiName($"Track {index}"));
        var bounded = (await Gather(new SequencerMidiPreviewPlugin(), ".mid", MidiFixture(names)))[KnownPropertyKeys.Thumbnail];
        var extra = (await Gather(new SequencerMidiPreviewPlugin(), ".mid",
            MidiFixture(names.Append(MidiName("Not displayed")))))[KnownPropertyKeys.Thumbnail];
        Assert.Equal((byte[])bounded, (byte[])extra);

        var prefix = new string('A', 120);
        bounded = (await Gather(new SequencerMidiPreviewPlugin(), ".mid", MidiFixture([MidiName(prefix)])))[KnownPropertyKeys.Thumbnail];
        extra = (await Gather(new SequencerMidiPreviewPlugin(), ".mid", MidiFixture([MidiName(prefix + "extra")])))[KnownPropertyKeys.Thumbnail];
        Assert.Equal((byte[])bounded, (byte[])extra);
        await AssertPreview(new SequencerMidiPreviewPlugin(), ".mid", MidiFixture([]));
    }

    [Fact]
    public async Task MidiPreviewSkipsInvalidAndPhysicallyTruncatedFiles()
    {
        var plugin = new SequencerMidiPreviewPlugin();
        var valid = MidiFixture([]);
        Assert.Empty(await Gather(plugin, ".mid", valid[..^1]));
        Assert.Empty(await Gather(plugin, ".mid", "not MIDI"u8.ToArray()));
        Assert.Empty(await Gather(plugin, ".rmi", "RIFF"u8.ToArray()));
        Assert.Empty(await Gather(plugin, ".mid", new byte[16 * 1024 * 1024 + 1]));
        using var unsupported = new MetadataGatheringInput("fixture.txt", new MemoryStream(valid));
        Assert.False(plugin.IsSupported(unsupported));
    }

    [Fact]
    public async Task MidiPreviewHonorsCancellationWithoutPublishingThumbnail()
    {
        var properties = new Dictionary<string, object>();
        using var input = new MetadataGatheringInput("fixture.mid", new MemoryStream(MidiFixture([])));
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new SequencerMidiPreviewPlugin().GatherAsync(
            MetadataTarget.Text("fixture.mid"), properties, input, cancellation.Token));
        Assert.Empty(properties);
    }

    private static byte[] MidiName(string name, byte kind = 3)
    {
        var text = Encoding.ASCII.GetBytes(name);
        return [0, 255, kind, (byte)text.Length, .. text];
    }

    private static byte[] MidiFixture(IEnumerable<byte[]> events)
    {
        var track = events.SelectMany(value => value).Concat(new byte[] { 0, 255, 47, 0 }).ToArray();
        var header = Convert.FromHexString("4D546864000000060000000101E04D54726B00000000");
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(18), track.Length);
        return [.. header, .. track];
    }

    [Fact]
    public async Task MidiEventLimitKeepsHeaderFacts()
    {
        var events = Enumerable.Range(0, 250_001).SelectMany(_ => new byte[] { 0, 0x90, 60, 100 }).ToArray();
        var header = Convert.FromHexString("4D546864000000060000000101E04D54726B00000000");
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(18), events.Length + 4);
        var facts = await Extract(new SequencerMidiMetadataPlugin(), ".mid", [.. header, .. events, 0, 255, 47, 0]);
        Assert.True((bool)facts["Truncated"]);
        Assert.Equal(1, (long)facts["TrackCount"]);
        Assert.DoesNotContain("NoteCount", facts.Keys);
        Assert.DoesNotContain(KnownPropertyKeys.Duration, facts.Keys);
        await AssertPreview(new SequencerMidiPreviewPlugin(), ".mid", [.. header, .. events, 0, 255, 47, 0]);
    }

    [Fact]
    public async Task TrackerValidatesSignatureAndRejectsLyingPatternTable()
    {
        var bytes = new byte[2108];
        "Fixture MOD"u8.CopyTo(bytes);
        bytes[950] = 1;
        "M.K."u8.CopyTo(bytes.AsSpan(1080));
        var facts = await Extract(new SequencerModuleMetadataPlugin(), ".mod", bytes);
        Assert.Equal("Fixture MOD", (string)facts["Title"]);
        Assert.Equal(4, (long)facts["ChannelCount"]);
        await AssertPreview(new SequencerModulePreviewPlugin(), ".mod", bytes);
        Assert.Empty(await Extract(new SequencerModuleMetadataPlugin(), ".mod", bytes[..^1]));
        Assert.Empty(await Extract(new SequencerModuleMetadataPlugin(), ".mod", "<html/>"u8.ToArray()));
        bytes[952] = 127;
        Assert.Empty(await Extract(new SequencerModuleMetadataPlugin(), ".mod", bytes));
    }

    [Fact]
    public async Task RenoiseReadsSongXmlFromZip()
    {
        var bytes = Pack(true, "<RenoiseSong><GlobalSongData><SongName>Demo</SongName><BeatsPerMin>123</BeatsPerMin></GlobalSongData><Tracks><SequencerTrack><Name>Drums</Name></SequencerTrack></Tracks></RenoiseSong>"u8.ToArray());
        var facts = await Extract(new SequencerModuleMetadataPlugin(), ".xrns", bytes);
        Assert.Equal("Demo", (string)facts["Title"]);
        Assert.Equal(1, (long)facts["TrackCount"]);
        await AssertPreview(new SequencerModulePreviewPlugin(), ".xrns", bytes);
    }

    [Fact]
    public async Task LmmsReadsQtCompressedProject()
    {
        var payload = "<lmms><head bpm='98'/></lmms>"u8;
        using var output = new MemoryStream();
        var length = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(length, payload.Length);
        output.Write(length);
        using (var zlib = new ZLibStream(output, CompressionMode.Compress, leaveOpen: true))
            zlib.Write(payload);

        var facts = await Extract(new SequencerProjectMetadataPlugin(), ".mmpz", output.ToArray());
        Assert.Equal(98, (double)facts["Tempo"]);
    }

    [Theory]
    [InlineData(".xm", "xm", 80)]
    [InlineData(".s3m", "s3m", 96)]
    [InlineData(".it", "it", 192)]
    [InlineData(".mptm", "mptm", 192)]
    [InlineData(".mo3", "mo3", 13)]
    public async Task CoreTrackerHeadersAreDispatchedBySignature(string extension, string format, int size)
    {
        var bytes = new byte[size];
        switch (format)
        {
            case "xm":
                "Extended Module: "u8.CopyTo(bytes);
                bytes[37] = 0x1a;
                bytes[58] = 4;
                bytes[59] = 1;
                bytes[60] = 20;
                bytes[68] = 4;
                break;
            case "s3m":
                bytes[28] = 0x1a;
                bytes[29] = 16;
                "SCRM"u8.CopyTo(bytes.AsSpan(44));
                break;
            case "it":
                "IMPM"u8.CopyTo(bytes);
                break;
            case "mptm":
                "tpm."u8.CopyTo(bytes);
                break;
            case "mo3":
                "MO3"u8.CopyTo(bytes);
                bytes[3] = 5;
                bytes[5] = 2;
                bytes[8] = 1;
                break;
        }
        var facts = await Extract(new SequencerModuleMetadataPlugin(), extension, bytes);
        Assert.Equal(format, (string)facts["Format"]);
        Assert.Empty(await Extract(new SequencerModuleMetadataPlugin(), extension, bytes[..^1]));
    }

    [Fact]
    public async Task CompressedXmlRejectsExpansionBeyondLimit()
    {
        var payload = new byte[32 * 1024 * 1024 + 1];
        Assert.Empty(await Extract(new SequencerProjectMetadataPlugin(), ".mmpz", Pack(false, payload)));
        Assert.Empty(await Extract(new SequencerModuleMetadataPlugin(), ".xrns", Pack(true, payload)));
        Assert.Empty(await Extract(new SequencerProjectMetadataPlugin(), ".mmp", "<!DOCTYPE lmms [<!ENTITY x 'value'>]><lmms>&x;</lmms>"u8.ToArray()));
        Assert.Equal(98, (double)(await Extract(new SequencerProjectMetadataPlugin(), ".mmpz",
            Pack(false, "<lmms><head bpm='98'/></lmms>"u8.ToArray())))["Tempo"]);
    }

    private static byte[] Pack(bool zip, byte[] payload)
    {
        using var output = new MemoryStream();
        if (zip)
        {
            using var archive = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true);
            using var entry = archive.CreateEntry("Song.xml").Open();
            entry.Write(payload);
        }
        else
        {
            using var gzip = new GZipStream(output, CompressionMode.Compress, leaveOpen: true);
            gzip.Write(payload);
        }
        return output.ToArray();
    }

    private static async Task<Dictionary<string, object>> Extract(IMetadataGatherer plugin, string extension, byte[] bytes)
    {
        Assert.Equal(10, plugin.GatheringPriority);

        return await Gather(plugin, extension, bytes);
    }

    private static async Task AssertPreview(IMetadataGatherer plugin, string extension, byte[] bytes)
    {
        Assert.Equal(10, plugin.GatheringPriority);

        var first = Assert.IsType<byte[]>((await Gather(plugin, extension, bytes))[KnownPropertyKeys.Thumbnail]);
        var second = Assert.IsType<byte[]>((await Gather(plugin, extension, bytes))[KnownPropertyKeys.Thumbnail]);

        Assert.Equal(first, second);
        Assert.InRange(first.Length, 1, 4 * 1024 * 1024);
        using var image = SKBitmap.Decode(first);
        Assert.Equal(512, image.Width);
        Assert.Equal(384, image.Height);
    }

    private static async Task<Dictionary<string, object>> Gather(IMetadataGatherer plugin, string extension, byte[] bytes)
    {
        var properties = new Dictionary<string, object>();
        var name = "fixture" + extension;
        using var input = new MetadataGatheringInput(name, new MemoryStream(bytes, writable: false));
        var target = MetadataTarget.Text(name);
        Assert.True(plugin.IsSupported(input));
        await plugin.GatherAsync(target, properties, input, CancellationToken.None);
        return properties;
    }
}
