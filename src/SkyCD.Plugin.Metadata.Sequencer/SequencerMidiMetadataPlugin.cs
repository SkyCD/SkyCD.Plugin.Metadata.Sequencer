using SkyCD.Plugin.Metadata.Sequencer.Models;
using SkyCD.Plugin.Metadata.Sequencer.Sources;
using SkyCD.SDK.Scanning.Metadata.Gathering;

namespace SkyCD.Plugin.Metadata.Sequencer;

public sealed class SequencerMidiMetadataPlugin : IMetadataGathererCapability
{
    public string SourceId => "skycd.sequencer.metadata";
    public string DisplayName => "Sequencer Midi Metadata";
    private static IReadOnlyList<string> Extensions => SequencerSchema.MidiExtensions;
    private static IReadOnlyList<string> ContentTypes => ["audio/midi", "audio/x-midi"];
    public int GatheringPriority => 10;
    public bool IsOptIn => false;

    public bool IsSupported(MetadataGatheringInput input) =>
        input.MatchesFile(Extensions, ContentTypes);

    public Task<MetadataGatheringResult> GatherAsync(MetadataGatheringInput input, IDictionary<string, object> properties,
        CancellationToken cancellationToken) =>
        IsSupported(input)
            ? SequencerSource.GatherAsync(SourceId, MediaFamily.Midi, input, properties, preview: false, cancellationToken)
            : Task.FromResult(MetadataGatheringResult.Skip(SourceId));
}
