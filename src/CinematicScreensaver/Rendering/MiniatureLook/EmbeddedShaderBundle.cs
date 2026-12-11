using System;
using System.IO;
using UnityEngine;

namespace CinematicScreensaver.Rendering.MiniatureLook
{
    /// <summary>
    /// The shader asset bundle embedded in the mod assembly (built by <c>shaders/build-shader-bundle.ps1</c>).
    /// </summary>
    /// <remarks>
    /// Unity cannot compile shader source at runtime, so the shaders come precompiled in an asset bundle. Embedding
    /// it keeps the mod a single assembly.
    /// </remarks>
    internal sealed class EmbeddedShaderBundle : IDisposable
    {
        /// <summary>The manifest resource name the project file gives the bundle.</summary>
        public const string ResourceName = "CinematicScreensaver.Shaders.bundle";

        private AssetBundle? m_Bundle;

        private EmbeddedShaderBundle(AssetBundle bundle)
        {
            m_Bundle = bundle;
        }

        /// <summary>
        /// Loads the embedded bundle.
        /// </summary>
        /// <param name="bundle">The loaded bundle, or <c>null</c> if it is missing or cannot be loaded.</param>
        /// <returns><c>true</c> if the bundle was loaded.</returns>
        public static bool TryLoad(out EmbeddedShaderBundle? bundle)
        {
            bundle = null;
            using Stream? stream = typeof(EmbeddedShaderBundle).Assembly.GetManifestResourceStream(ResourceName);
            if (stream == null)
            {
                ModLog.Logger.Warn($"Shader bundle resource '{ResourceName}' is missing; the mod was built without it.");
                return false;
            }

            var bytes = new byte[stream.Length];
            int read = 0;
            while (read < bytes.Length)
            {
                int count = stream.Read(bytes, read, bytes.Length - read);
                if (count == 0)
                {
                    break;
                }

                read += count;
            }

            AssetBundle? assetBundle = AssetBundle.LoadFromMemory(bytes);
            if (assetBundle == null)
            {
                ModLog.Logger.Warn("Shader bundle could not be loaded (built with an incompatible Unity version?).");
                return false;
            }

            bundle = new EmbeddedShaderBundle(assetBundle);
            return true;
        }

        /// <summary>
        /// Looks up a shader in the bundle by its shader name (the name in the <c>Shader "..."</c> declaration).
        /// </summary>
        /// <param name="shaderName">The shader name.</param>
        /// <returns>The shader, or <c>null</c> if the bundle does not contain it.</returns>
        public Shader? FindShader(string shaderName)
        {
            if (m_Bundle == null)
            {
                return null;
            }

            foreach (Shader shader in m_Bundle.LoadAllAssets<Shader>())
            {
                if (shader.name == shaderName)
                {
                    return shader;
                }
            }

            return null;
        }

        /// <summary>
        /// Unloads the bundle together with every asset loaded from it. Materials using its shaders must be
        /// destroyed first.
        /// </summary>
        public void Dispose()
        {
            if (m_Bundle != null)
            {
                m_Bundle.Unload(true);
                m_Bundle = null;
            }
        }
    }
}
