using CommandLine;

namespace SM64DSe.core.cli.options
{
    [Verb("replaceOverlay", HelpText = "Generate an overlay from precompiled binaries and insert it to the ROM")]
    public class ReplaceOverlayOptions : AbstractFileOptions
    {
        [Value(1, Required = true, HelpText = "Path to the build folder")]
        public string BuildFolderPath { get; set; }

        [Value(2, Required = true, HelpText = "Target overlay to be replaced")]
        public int TargetOverlay { get; set; }

        [Option("newcode", Required = false, HelpText = "", Default = "newcode")]
        public string NewCode { get; set; }
    }
}
