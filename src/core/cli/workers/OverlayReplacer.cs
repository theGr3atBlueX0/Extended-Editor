using System;
using System.Collections.Generic;
using System.IO;
using Serilog;
using SM64DSe.core.cli.options;
using SM64DSe.core.cli.utils;
using SM64DSe.Patcher;
using SM64DSe.src.core.cli.utils;

namespace SM64DSe.core.cli.workers
{
    public class OverlayReplacer : CLIWorker<ReplaceOverlayOptions>
    {
        public override int Execute(ReplaceOverlayOptions options)
        {
            // Setup rom
            this.SetupRom(options);
            this.EnsurePatch(options.Force);

            string buildFolder = options.BuildFolderPath;
            if (_currentDirectory != null)
            {
                buildFolder = Path.Combine(_currentDirectory, buildFolder);
            }

            // Ensure the build folder exists
            if (!Directory.Exists(buildFolder))
            {
                Log.Error($"Folder {buildFolder} not found.");
                return 1;
            }

            string symFilePath = Path.Combine(buildFolder, options.NewCode + ".sym");
            string binFilePath = Path.Combine(buildFolder, options.NewCode + ".bin");

            // Ensure the binaries exist
            foreach (var path in new[] { symFilePath, binFilePath })
            {
                if (!File.Exists(path))
                {
                    Log.Error($"Required file '{path}' not found.");
                    return 1;
                }
            }

            try
			{
                OverlayMaker.MakeOverlay(options.TargetOverlay, binFilePath, symFilePath);
            }
            catch (Exception ex)
			{
                Log.Error(ex.Message);
                return 0;
            }

            Log.Information($"Replaced overlay {options.TargetOverlay}");

            return 0;
        }
    }
}
