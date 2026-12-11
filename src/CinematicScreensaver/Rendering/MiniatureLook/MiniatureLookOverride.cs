using System;
using CinematicScreensaver.Core.Miniature;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace CinematicScreensaver.Rendering.MiniatureLook
{
    /// <summary>
    /// Owns everything the miniature look shader needs (asset bundle, material, custom pass volume) and switches the
    /// look on and off for the game camera.
    /// </summary>
    /// <remarks>
    /// The volume is restricted to one camera, so thumbnails and other cameras of the game are never affected. It is
    /// disabled while the look is released; HDRP then releases the pass's buffers, and the image is exactly the
    /// game's own.
    /// </remarks>
    internal sealed class MiniatureLookOverride : IDisposable
    {
        private const string ShaderName = "Hidden/CinematicScreensaver/MiniatureLook";

        private EmbeddedShaderBundle? m_Bundle;
        private Material? m_Material;
        private GameObject? m_VolumeObject;
        private CustomPassVolume? m_Volume;
        private MiniatureLookPass? m_Pass;

        private MiniatureLookOverride()
        {
        }

        /// <summary>Gets whether the look is currently rendered.</summary>
        public bool IsApplied { get; private set; }

        /// <summary>
        /// Loads the shader and sets up the custom pass in its released state.
        /// </summary>
        /// <param name="lookOverride">The override, or <c>null</c> if the shader is unavailable (logged).</param>
        /// <returns><c>true</c> if the look can be used.</returns>
        public static bool TryCreate(out MiniatureLookOverride? lookOverride)
        {
            var candidate = new MiniatureLookOverride();
            try
            {
                if (candidate.Initialize())
                {
                    lookOverride = candidate;
                    return true;
                }
            }
            catch (Exception exception)
            {
                ModLog.Logger.Error(exception, "The miniature look could not be set up.");
            }

            candidate.Dispose();
            lookOverride = null;
            return false;
        }

        /// <summary>
        /// Renders the look on a camera.
        /// </summary>
        /// <param name="camera">The game camera.</param>
        /// <param name="blurShape">The shape of the tilt-shift blur, <see cref="ScreenBlurShape.None"/> for none.</param>
        /// <param name="clarity">The local contrast, <see cref="Clarity.None"/> for none.</param>
        /// <param name="lensEffects">The lens effects, <see cref="LensEffects.None"/> for none.</param>
        public void Apply(Camera camera, ScreenBlurShape blurShape, Clarity clarity, LensEffects lensEffects)
        {
            if (m_Volume == null || m_Pass == null)
            {
                // Destroyed by Unity during shutdown.
                return;
            }

            m_Pass.BlurShape = blurShape;
            m_Pass.Clarity = clarity;
            m_Pass.LensEffects = lensEffects;
            if (m_Volume.targetCamera != camera)
            {
                m_Volume.targetCamera = camera;
            }

            m_Volume.enabled = true;
            IsApplied = true;
        }

        /// <summary>
        /// Stops rendering the look.
        /// </summary>
        public void Release()
        {
            if (m_Volume != null)
            {
                m_Volume.enabled = false;
            }

            IsApplied = false;
        }

        /// <summary>
        /// Destroys the volume and material and unloads the shader bundle.
        /// </summary>
        public void Dispose()
        {
            IsApplied = false;
            if (m_VolumeObject != null)
            {
                // Destroying the volume disables it first, which releases the pass's buffers (CustomPass.Cleanup).
                UnityEngine.Object.Destroy(m_VolumeObject);
            }

            m_VolumeObject = null;
            m_Volume = null;
            m_Pass = null;
            CoreUtils.Destroy(m_Material);
            m_Material = null;
            m_Bundle?.Dispose();
            m_Bundle = null;
        }

        private bool Initialize()
        {
            if (!EmbeddedShaderBundle.TryLoad(out m_Bundle) || m_Bundle == null)
            {
                return false;
            }

            Shader? shader = m_Bundle.FindShader(ShaderName);
            if (shader == null)
            {
                ModLog.Logger.Warn($"Shader '{ShaderName}' not found in the shader bundle; the miniature look is off.");
                return false;
            }

            if (!shader.isSupported)
            {
                ModLog.Logger.Warn(
                    $"Shader '{ShaderName}' is not supported on {SystemInfo.graphicsDeviceType}; the miniature look is off.");
                return false;
            }

            m_Material = CoreUtils.CreateEngineMaterial(shader);
            m_Pass = new MiniatureLookPass(m_Material);

            m_VolumeObject = new GameObject(ModInfo.Id + ".MiniatureLook") { hideFlags = HideFlags.HideAndDontSave };
            UnityEngine.Object.DontDestroyOnLoad(m_VolumeObject);

            // Set up while inactive, so the volume never runs before it is configured and enabled by Apply.
            m_VolumeObject.SetActive(false);
            m_Volume = m_VolumeObject.AddComponent<CustomPassVolume>();
            m_Volume.isGlobal = true;
            m_Volume.injectionPoint = CustomPassInjectionPoint.AfterPostProcess;
            m_Volume.customPasses.Add(m_Pass);
            m_Volume.enabled = false;
            m_VolumeObject.SetActive(true);

            ModLog.Logger.Info($"Shader '{ShaderName}' loaded ({SystemInfo.graphicsDeviceType}).");
            return true;
        }
    }
}
