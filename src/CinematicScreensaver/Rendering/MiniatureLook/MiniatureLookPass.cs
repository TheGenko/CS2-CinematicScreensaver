using System;
using CinematicScreensaver.Core.Miniature;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace CinematicScreensaver.Rendering.MiniatureLook
{
    /// <summary>
    /// HDRP custom pass that applies the mod's miniature look to the finished image: a screen-space tilt-shift blur,
    /// local contrast (clarity) and lens effects (see <c>shaders/Assets/Shaders/MiniatureLook.shader</c>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Steps: copy the sharp image; for blur or clarity, downsample it to half resolution and prefilter it with a
    /// small Gaussian blur; for blur, gather samples over the aperture with a per-pixel radius ("Blur" pass); finally
    /// add clarity, mix sharp and blurred image, darken the corners and write back to the camera ("Composite" pass).
    /// Blur radii are proportional to the image height, so the look is the same at every resolution.
    /// </para>
    /// <para>
    /// The pass must run at <see cref="CustomPassInjectionPoint.AfterPostProcess"/>: earlier, it would blur the
    /// jittered image before temporal anti-aliasing, which makes small bright details flicker.
    /// </para>
    /// </remarks>
    internal sealed class MiniatureLookPass : CustomPass
    {
        /// <summary>Blur buffers at half resolution: cheaper, and one of the two scales GaussianBlur accepts.</summary>
        private const float HalfResolutionScale = 0.5f;

        /// <summary>Scale of the copy of the sharp image: the full resolution.</summary>
        private const float FullResolutionScale = 1f;

        /// <summary>Gaussian taps of the prefilter.</summary>
        private const int PrefilterSampleCount = 9;

        /// <summary>
        /// Prefilter radius as a fraction of the viewport height (3 half-resolution pixels at 1440p). It smooths the
        /// gaps between the blur samples and is the low-pass of the clarity.
        /// </summary>
        private const float PrefilterRadiusPerViewportHeight = 1f / 240f;

        /// <summary>
        /// Blur radius at the image edge for a strength of 1, as a fraction of the viewport height (36 half-resolution
        /// pixels at 1440p).
        /// </summary>
        private const float MaximumBlurRadiusPerViewportHeight = 0.05f;

        /// <summary>
        /// Targeted distance between neighboring blur samples relative to the prefilter radius. Slightly more than
        /// the prefilter radius still gives a smooth disc while keeping the sample count low.
        /// </summary>
        private const float SampleSpacingPerPrefilterRadius = 4f / 3f;

        /// <summary>Extra weight of the brightest pixels in the blur at the strongest highlight boost.</summary>
        private const float MaximumHighlightWeight = 8f;

        /// <summary>Share of the local detail added at the strongest clarity.</summary>
        private const float MaximumClarityGain = 2f;

        private const float FullCircleRadians = 2f * Mathf.PI;

        private const string BlurShaderPassName = "Blur";
        private const string CompositeShaderPassName = "Composite";

        private static readonly int TiltShiftId = Shader.PropertyToID("_TiltShift");
        private static readonly int BlurId = Shader.PropertyToID("_Blur");
        private static readonly int ApertureId = Shader.PropertyToID("_Aperture");
        private static readonly int SourceTextureId = Shader.PropertyToID("_SourceTexture");
        private static readonly int SourceViewportId = Shader.PropertyToID("_SourceViewport");
        private static readonly int SharpTextureId = Shader.PropertyToID("_SharpTexture");
        private static readonly int SharpViewportId = Shader.PropertyToID("_SharpViewport");
        private static readonly int BlurTextureId = Shader.PropertyToID("_BlurTexture");
        private static readonly int BlurViewportId = Shader.PropertyToID("_BlurViewport");
        private static readonly int PrefilteredTextureId = Shader.PropertyToID("_PrefilteredTexture");
        private static readonly int PrefilteredViewportId = Shader.PropertyToID("_PrefilteredViewport");
        private static readonly int CompositeId = Shader.PropertyToID("_Composite");
        private static readonly int VignetteId = Shader.PropertyToID("_Vignette");

        private readonly Material m_Material;
        private readonly int m_BlurShaderPass;
        private readonly int m_CompositeShaderPass;
        private readonly MaterialPropertyBlock m_Properties;
        private RTHandle? m_SharpCopy;
        private RTHandle? m_PrefilteredBuffer;
        private RTHandle? m_TempBuffer;
        private RTHandle? m_BlurredBuffer;
        private bool m_HasExecuted;
        private bool m_HasFailed;

        /// <summary>
        /// Initializes a new instance of the <see cref="MiniatureLookPass"/> class.
        /// </summary>
        /// <param name="material">Material with the miniature look shader from the mod's bundle.</param>
        /// <exception cref="ArgumentException">Thrown if the shader lacks one of the expected passes.</exception>
        public MiniatureLookPass(Material material)
        {
            m_Material = material ?? throw new ArgumentNullException(nameof(material));
            m_BlurShaderPass = FindShaderPass(material, BlurShaderPassName);
            m_CompositeShaderPass = FindShaderPass(material, CompositeShaderPassName);
            m_Properties = new MaterialPropertyBlock();
            name = ModInfo.Id + ".MiniatureLook";
        }

        /// <summary>Gets or sets the shape of the tilt-shift blur; <see cref="ScreenBlurShape.None"/> for none.</summary>
        public ScreenBlurShape BlurShape { get; set; } = ScreenBlurShape.None;

        /// <summary>Gets or sets the local contrast; <see cref="Core.Miniature.Clarity.None"/> for none.</summary>
        public Clarity Clarity { get; set; } = Clarity.None;

        /// <summary>Gets or sets the lens effects; <see cref="Core.Miniature.LensEffects.None"/> for none.</summary>
        public LensEffects LensEffects { get; set; } = LensEffects.None;

        /// <inheritdoc />
        protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
        {
            m_SharpCopy = AllocateBuffer(FullResolutionScale, GraphicsFormat.R16G16B16A16_SFloat, ModInfo.Id + ".Sharp");
            m_PrefilteredBuffer = AllocateHalfResolutionBuffer(ModInfo.Id + ".Prefiltered");
            m_TempBuffer = AllocateHalfResolutionBuffer(ModInfo.Id + ".Temp");
            m_BlurredBuffer = AllocateHalfResolutionBuffer(ModInfo.Id + ".Blurred");
        }

        /// <inheritdoc />
        protected override void Execute(CustomPassContext ctx)
        {
            if (m_HasFailed || m_SharpCopy == null || m_PrefilteredBuffer == null || m_TempBuffer == null || m_BlurredBuffer == null)
            {
                return;
            }

            try
            {
                Render(ctx, m_SharpCopy, m_PrefilteredBuffer, m_TempBuffer, m_BlurredBuffer);
            }
            catch (Exception exception)
            {
                // Runs inside HDRP's frame rendering; never let it fail every frame.
                m_HasFailed = true;
                ModLog.Logger.Error(exception, "Miniature look pass failed and is disabled until the game is restarted.");
            }
        }

        /// <inheritdoc />
        protected override void Cleanup()
        {
            m_SharpCopy?.Release();
            m_SharpCopy = null;
            m_PrefilteredBuffer?.Release();
            m_PrefilteredBuffer = null;
            m_TempBuffer?.Release();
            m_TempBuffer = null;
            m_BlurredBuffer?.Release();
            m_BlurredBuffer = null;
        }

        private void Render(in CustomPassContext ctx, RTHandle sharpCopy, RTHandle prefiltered, RTHandle temp, RTHandle blurred)
        {
            ScreenBlurShape shape = BlurShape;
            Clarity clarity = Clarity;
            LensEffects lens = LensEffects;
            bool hasBlur = shape.IsVisible;
            bool hasClarity = !clarity.IsNone;

            // After post-processing, HDRP has reset the reference size to the final (upscaled) viewport.
            Vector2Int targetViewport = RTHandles.rtHandleProperties.currentViewportSize;
            Vector4 fullResolutionViewport = GetViewport(sharpCopy, targetViewport);
            Vector4 halfResolutionViewport = GetViewport(prefiltered, targetViewport);
            float halfResolutionHeight = halfResolutionViewport.y;
            float prefilterRadius = PrefilterRadiusPerViewportHeight * halfResolutionHeight;
            float maximumBlurRadius = MaximumBlurRadiusPerViewportHeight * halfResolutionHeight;

            CustomPassUtils.Copy(ctx, ctx.cameraColorBuffer, sharpCopy);
            if (hasBlur || hasClarity)
            {
                CustomPassUtils.GaussianBlur(ctx, ctx.cameraColorBuffer, prefiltered, temp, PrefilterSampleCount, prefilterRadius);
            }

            m_Properties.SetVector(
                TiltShiftId,
                new Vector4(
                    shape.BandCenter,
                    shape.BandHalfHeight,
                    1f / shape.BackgroundRampHeight,
                    1f / shape.ForegroundRampHeight));
            m_Properties.SetVector(
                BlurId,
                new Vector4(
                    shape.BackgroundStrength * maximumBlurRadius,
                    shape.ForegroundStrength * maximumBlurRadius,
                    SampleSpacingPerPrefilterRadius * prefilterRadius,
                    lens.HighlightBoost * MaximumHighlightWeight));

            if (hasBlur)
            {
                float bladeAngle = FullCircleRadians / shape.ApertureBladeCount;
                float halfBladeAngle = 0.5f * bladeAngle;
                m_Properties.SetVector(ApertureId, new Vector4(halfBladeAngle, Mathf.Cos(halfBladeAngle), bladeAngle, 0f));
                m_Properties.SetTexture(SourceTextureId, prefiltered);
                m_Properties.SetVector(SourceViewportId, halfResolutionViewport);
                CoreUtils.SetRenderTarget(ctx.cmd, blurred, ClearFlag.None);
                CoreUtils.DrawFullScreen(ctx.cmd, m_Material, m_Properties, m_BlurShaderPass);
            }

            // Textures the composite does not sample still need a valid binding.
            m_Properties.SetTexture(SharpTextureId, sharpCopy);
            m_Properties.SetVector(SharpViewportId, fullResolutionViewport);
            m_Properties.SetTexture(BlurTextureId, hasBlur ? blurred : sharpCopy);
            m_Properties.SetVector(BlurViewportId, hasBlur ? halfResolutionViewport : fullResolutionViewport);
            m_Properties.SetTexture(PrefilteredTextureId, hasBlur || hasClarity ? prefiltered : sharpCopy);
            m_Properties.SetVector(PrefilteredViewportId, hasBlur || hasClarity ? halfResolutionViewport : fullResolutionViewport);
            m_Properties.SetVector(
                CompositeId, new Vector4(prefilterRadius, clarity.Amount * MaximumClarityGain, prefilterRadius, 0f));
            m_Properties.SetVector(
                VignetteId, new Vector4(lens.Vignette, (float)targetViewport.x / targetViewport.y, 0f, 0f));
            CoreUtils.SetRenderTarget(ctx.cmd, ctx.cameraColorBuffer, ClearFlag.None);
            CoreUtils.DrawFullScreen(ctx.cmd, m_Material, m_Properties, m_CompositeShaderPass);

            if (!m_HasExecuted)
            {
                m_HasExecuted = true;
                ModLog.Logger.Info(
                    $"Miniature look rendered for camera '{ctx.hdCamera.camera.name}' at " +
                    $"{targetViewport.x}x{targetViewport.y} ({ctx.cameraColorBuffer.rt.graphicsFormat}).");
            }
        }

        private static int FindShaderPass(Material material, string passName)
        {
            int index = material.FindPass(passName);
            if (index < 0)
            {
                throw new ArgumentException($"Shader '{material.shader.name}' has no pass '{passName}'.", nameof(material));
            }

            return index;
        }

        /// <summary>
        /// Viewport size of a scaled buffer in pixels (xy) and its reciprocal texture size (zw). The texture can be
        /// larger than the viewport, because RTHandles keep their maximum size when the resolution shrinks.
        /// </summary>
        private static Vector4 GetViewport(RTHandle buffer, Vector2Int referenceViewport)
        {
            Vector2Int viewport = buffer.GetScaledSize(referenceViewport);
            return new Vector4(viewport.x, viewport.y, 1f / buffer.rt.width, 1f / buffer.rt.height);
        }

        private static RTHandle AllocateHalfResolutionBuffer(string bufferName) =>
            AllocateBuffer(HalfResolutionScale, GraphicsFormat.B10G11R11_UFloatPack32, bufferName);

        private static RTHandle AllocateBuffer(float scale, GraphicsFormat format, string bufferName)
        {
            // Camera buffers are texture arrays on desktop graphics APIs (TextureXR); the blur helpers expect the same.
            return RTHandles.Alloc(
                Vector2.one * scale,
                TextureXR.slices,
                dimension: TextureXR.dimension,
                colorFormat: format,
                filterMode: FilterMode.Bilinear,
                wrapMode: TextureWrapMode.Clamp,
                useDynamicScale: true,
                name: bufferName);
        }
    }
}
