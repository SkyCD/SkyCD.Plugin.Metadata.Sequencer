using SkyCD.Plugin.Metadata.Sequencer.Models;
using SkyCD.Plugin.Metadata.Sequencer.Sources;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Sequencer;

public sealed class SequencerMidiMetadataPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Sequencer Midi Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public string OutputSchemaId => "skycd.sequencer.metadata";
    public int OutputSchemaVersion => 1;
    public IReadOnlyList<string> OutputPropertyKeys => SequencerSchema.MetadataPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => SequencerSchema.MetadataUnits;
    public IReadOnlyList<string> SupportedExtensions => SequencerSchema.MidiExtensions;
    public IReadOnlyList<string> SupportedContentTypes => ["audio/midi", "audio/x-midi"];
    public int GatheringPriority => 10;
    public bool IsOptIn => false;

    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    public Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken) =>
        IsSupported(target, input, properties)
            ? SequencerSource.GatherAsync(SourceId, MediaFamily.Midi, input, properties, preview: false, cancellationToken)
            : Task.FromResult(MetadataGatheringResult.Skip(SourceId));
}
