using SkyCD.Plugin.Metadata.Sequencer.Models;
using SkyCD.Plugin.Metadata.Sequencer.Sources;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Sequencer;

public sealed class SequencerProjectPreviewPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Sequencer Project Preview";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public string OutputSchemaId => "skycd.sequencer.preview";
    public int OutputSchemaVersion => 2;
    public IReadOnlyList<string> OutputPropertyKeys => SequencerSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => SequencerSchema.ProjectExtensions;
    public IReadOnlyList<string> SupportedContentTypes => [];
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
            ? SequencerSource.GatherAsync(SourceId, MediaFamily.Project, input, properties, preview: true, cancellationToken)
            : Task.FromResult(MetadataGatheringResult.Skip(SourceId));
}
