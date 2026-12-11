using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace CinematicScreensaver.Shaders.Editor
{
    /// <summary>
    /// Builds the mod's shaders into an asset bundle. Meant to be run in batch mode by
    /// <c>shaders/build-shader-bundle.ps1</c>, which passes the output directory with <c>-bundleOutput</c>.
    /// </summary>
    public static class ShaderBundleBuilder
    {
        /// <summary>The bundle's file name; the mod embeds the file under this name.</summary>
        public const string BundleName = "cinematicscreensaver-shaders";

        private const string OutputArgument = "-bundleOutput";

        private const int SuccessExitCode = 0;

        private const int FailureExitCode = 1;

        private static readonly string[] ShaderAssetPaths =
        {
            "Assets/Shaders/MiniatureLook.shader",
        };

        // The game runs on Direct3D 11 by default; Direct3D 12 and Vulkan can be selected with launch options.
        private static readonly GraphicsDeviceType[] WindowsGraphicsApis =
        {
            GraphicsDeviceType.Direct3D11,
            GraphicsDeviceType.Direct3D12,
            GraphicsDeviceType.Vulkan,
        };

        /// <summary>Entry point for <c>-executeMethod</c>.</summary>
        public static void BuildFromCommandLine()
        {
            try
            {
                Build(GetOutputDirectory());
                EditorApplication.Exit(SuccessExitCode);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(FailureExitCode);
            }
        }

        private static void Build(string outputDirectory)
        {
            Directory.CreateDirectory(outputDirectory);

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, WindowsGraphicsApis);

            var bundle = new AssetBundleBuild
            {
                assetBundleName = BundleName,
                assetNames = ShaderAssetPaths,
            };

            AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(
                outputDirectory,
                new[] { bundle },
                BuildAssetBundleOptions.StrictMode | BuildAssetBundleOptions.ChunkBasedCompression,
                BuildTarget.StandaloneWindows64);

            if (manifest == null)
            {
                throw new InvalidOperationException("Building the shader bundle failed; see the log above.");
            }
        }

        private static string GetOutputDirectory()
        {
            string[] arguments = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(arguments, OutputArgument);
            if (index < 0 || index + 1 >= arguments.Length)
            {
                throw new ArgumentException($"Missing {OutputArgument} <directory>.");
            }

            return arguments[index + 1];
        }
    }
}
