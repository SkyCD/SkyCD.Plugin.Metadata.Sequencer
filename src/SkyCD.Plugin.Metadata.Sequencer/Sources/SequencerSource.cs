using SkyCD.SDK.Capabilities.Properties;
using System.Xml;
using Melanchall.DryWetMidi.Common;
using SkyCD.Plugin.Metadata.Sequencer.Exceptions;
using SkyCD.Plugin.Metadata.Sequencer.Export;
using SkyCD.Plugin.Metadata.Sequencer.Models;
using SkyCD.Plugin.Metadata.Sequencer.Parsing;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Sequencer.Sources;

internal static class SequencerSource
{
    private const int MaximumSourceBytes = 16 * 1024 * 1024;

    internal static async Task<MetadataGatheringResult> GatherAsync(string sourceId, MediaFamily family,
        MetadataGatheringInput input, IDictionary<string, object> properties, bool preview, CancellationToken token)
    {
        var facts = await ReadAsync(family, input, properties, token).ConfigureAwait(false);
        if (facts is not null && preview)
        {
            var png = SequencerRenderer.Render(facts, token);
            if (png is { Length: > 0 and <= 4 * 1024 * 1024 })
                properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact("image/png", png);
            else
                facts = null;
        }
        else if (facts is not null)
        {
            foreach (var fact in facts.Values)
                properties[fact.Key] = fact.Value;
        }

        input.Progress?.Report(new MediaProgress(1));
        return facts is null ? MetadataGatheringResult.Skip(sourceId) : MetadataGatheringResult.Success(sourceId);
    }

    private static async Task<SequencerFacts?> ReadAsync(MediaFamily family, MetadataGatheringInput input,
        IDictionary<string, object> properties, CancellationToken token)
    {
        var stream = input.Stream;
        var length = stream.CanSeek ? stream.Length : properties.TryGetValue("Length", out var value) && value is long size
            ? size
            : -1;
        if (length is <= 0 or > MaximumSourceBytes)
            return null;

        var bytes = new byte[(int)length];
        var extension = Path.GetExtension(input.FileName)!.ToLowerInvariant();
        try
        {
            await stream.ReadExactlyAsync(bytes, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            return family switch
            {
                MediaFamily.Project => ProjectReader.Read(bytes, extension, token),
                MediaFamily.Midi => MidiReader.Read(bytes, extension, token),
                MediaFamily.Module => ModuleReader.Read(bytes, extension, token),
                _ => null
            };
        }
        catch (Exception error) when (error is XmlException or InvalidDataException or EndOfStreamException
            or SequencerDocumentException or MidiException or OverflowException
            || family == MediaFamily.Midi && error is ArgumentException)
        {
            return null;
        }
    }
}
