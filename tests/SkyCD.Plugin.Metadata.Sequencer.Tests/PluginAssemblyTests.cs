using System.Reflection;
using SkyCD.Testing;
using Xunit;

namespace SkyCD.Plugin.Metadata.Sequencer.Tests;

public sealed class PluginAssemblyTests
{
    [Fact]
    public void AssemblyExposesPluginCapabilities()
    {
        var metadata = PluginAssemblyMetadata.Inspect(Assembly.Load("SkyCD.Plugin.Metadata.Sequencer"));

        Assert.NotEmpty(metadata.CapabilityTypes);
    }
}
