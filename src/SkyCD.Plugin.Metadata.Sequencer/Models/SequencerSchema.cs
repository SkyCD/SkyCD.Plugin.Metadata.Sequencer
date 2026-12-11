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

}
