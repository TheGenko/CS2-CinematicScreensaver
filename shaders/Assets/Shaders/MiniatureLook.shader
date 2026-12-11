// The miniature look of the mod, applied to the finished image:
// - a screen-space tilt-shift: sharp inside a horizontal band, with a lens blur whose radius grows linearly with the
//   distance from the band (the circle of confusion of a tilted focal plane grows the same way); the top and bottom
//   of the image can have different maximum radii. The blur has the polygonal shape of the lens aperture, and bright
//   spots can dominate it like the bokeh of a real lens;
// - local contrast (clarity) on the sharp area, which changes the brightness only and keeps the game's own colors;
// - a vignette like the natural light falloff of a lens.
//
// Pass "Blur" gathers samples over the aperture shape with a per-pixel radius from a slightly prefiltered,
// half-resolution copy of the image. Pass "Composite" adds clarity to a copy of the sharp image, mixes it with the
// blurred one (the sharp one wherever the radius is still below the prefilter's own blur), darkens the corners and
// writes the result back to the camera.
//
// The shader is self-contained on purpose. It does not include HDRP's shader library, so it does not depend on the
// layout of HDRP's global constant buffers, which may differ between the HDRP version of this Unity project and the
// one shipped with the game. Everything it needs is passed in by MiniatureLookPass.
Shader "Hidden/CinematicScreensaver/MiniatureLook"
{
    HLSLINCLUDE
    #pragma target 4.5

    #define PI 3.14159265
    // Angle between consecutive samples of a Vogel spiral (the golden angle), in radians.
    #define GOLDEN_ANGLE 2.39996323
    // Approximate display gamma. Clarity works in this perceptual space so that mid-tones stay in place.
    #define DISPLAY_GAMMA 2.2
    // Rec. 709 luminance weights; the game renders in sRGB primaries.
    #define LUMINANCE_WEIGHTS float3(0.2126, 0.7152, 0.0722)
    // Luminance below which a pixel is treated as black when its brightness is scaled.
    #define MIN_SCALED_LUMINANCE 1e-4
    // Largest factor by which clarity may brighten a pixel; keeps near-black pixels from exploding.
    #define MAX_LUMINANCE_SCALE 4.0
    // Blur radius in pixels below which a pixel is left sharp.
    #define MIN_BLUR_RADIUS 0.5
    // Fewest and most samples gathered per blurred pixel.
    #define MIN_BLUR_SAMPLES 8
    #define MAX_BLUR_SAMPLES 128
    // Luminance range over which a pixel of the tonemapped image turns into a highlight that dominates the blur.
    #define HIGHLIGHT_START 0.6
    #define HIGHLIGHT_FULL 1.0

    // Vertical positions are fractions of the viewport height counted from the bottom.
    // x: band center, y: half height of the sharp band, z: 1 / height of the blur ramp above the band (background),
    // w: 1 / height of the blur ramp below the band (foreground).
    float4 _TiltShift;
    // x: largest blur radius above the band, y: below the band (both in pixels of the half-resolution buffers),
    // z: targeted distance between neighboring blur samples in pixels, w: extra weight of highlights in the blur.
    float4 _Blur;

    struct Varyings
    {
        float4 positionCS : SV_POSITION;
    };

    // A single triangle that covers the whole viewport, generated from the vertex id (no vertex buffer).
    Varyings Vert(uint vertexId : SV_VertexID)
    {
        float2 corner = float2((vertexId << 1) & 2, vertexId & 2);
        Varyings output;
        output.positionCS = float4(corner * 2.0 - 1.0, 0.0, 1.0);
        return output;
    }

    // Blur radius in half-resolution pixels at a vertical viewport position, counted from the bottom. HDRP keeps the
    // game view upside down until its final pass, so pixel row 0 is the bottom of the screen here.
    float BlurRadius(float viewportY)
    {
        float offset = viewportY - _TiltShift.x;
        bool isBackground = offset > 0.0;
        float ramp = saturate((abs(offset) - _TiltShift.y) * (isBackground ? _TiltShift.z : _TiltShift.w));
        return ramp * (isBackground ? _Blur.x : _Blur.y);
    }

    float Luminance(float3 color)
    {
        return dot(color, LUMINANCE_WEIGHTS);
    }

    float ToPerceptual(float luminance)
    {
        return pow(max(luminance, 0.0), 1.0 / DISPLAY_GAMMA);
    }

    float FromPerceptual(float perceptual)
    {
        return pow(max(perceptual, 0.0), DISPLAY_GAMMA);
    }

    // Changes the brightness of a color without changing its hue or its color ratios.
    float3 ScaleLuminance(float3 color, float luminance, float targetLuminance)
    {
        float scale = targetLuminance / max(luminance, MIN_SCALED_LUMINANCE);
        return color * min(scale, MAX_LUMINANCE_SCALE);
    }

    // HDRP allocates its camera buffers as texture arrays on all desktop graphics APIs (TextureXR), so the mod's
    // buffers are arrays as well. Samples are clamped to the viewport, which may be smaller than the texture.
    // viewport.xy: viewport size in pixels, viewport.zw: reciprocal texture size.
    float4 SampleViewport(Texture2DArray<float4> source, SamplerState samplerState, float2 pixel, float4 viewport)
    {
        float2 clamped = clamp(pixel, 0.5, viewport.xy - 0.5);
        return source.SampleLevel(samplerState, float3(clamped * viewport.zw, 0.0), 0.0);
    }
    ENDHLSL

    SubShader
    {
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "Blur"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            Texture2DArray<float4> _SourceTexture;
            SamplerState s_linear_clamp_sampler;
            float4 _SourceViewport;
            // x: half the angle covered by one aperture blade, y: its cosine, z: the full angle of one blade.
            float4 _Aperture;

            // Distance from the center to the edge of a regular polygon with one blade per side and a circumradius of
            // one, in a given direction.
            float ApertureEdge(float angle)
            {
                float angleFromBladeCenter = fmod(angle, _Aperture.z) - _Aperture.x;
                return _Aperture.y / cos(angleFromBladeCenter);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 pixel = input.positionCS.xy;
                float radius = BlurRadius(pixel.y / _SourceViewport.y);
                if (radius < MIN_BLUR_RADIUS)
                {
                    return SampleViewport(_SourceTexture, s_linear_clamp_sampler, pixel, _SourceViewport);
                }

                // Enough samples that neighbors lie about as far apart as the prefilter blurs, so the result looks
                // like one smooth disc rather than many small copies of the image.
                float area = PI * radius * radius;
                int sampleCount = (int)clamp(ceil(area / (_Blur.z * _Blur.z)), MIN_BLUR_SAMPLES, MAX_BLUR_SAMPLES);

                // Samples spread evenly over the aperture: the flat blur of a lens rather than the soft haze of a
                // Gaussian. Bright samples weigh more, so highlights bloom into discs of the aperture's shape.
                float3 sum = 0.0;
                float weightSum = 0.0;
                [loop]
                for (int i = 0; i < sampleCount; i++)
                {
                    float angle = i * GOLDEN_ANGLE;
                    float distance = sqrt((i + 0.5) / sampleCount) * radius * ApertureEdge(angle);
                    float sine;
                    float cosine;
                    sincos(angle, sine, cosine);
                    float3 color = SampleViewport(
                        _SourceTexture, s_linear_clamp_sampler, pixel + float2(cosine, sine) * distance, _SourceViewport).rgb;
                    float weight = 1.0 + _Blur.w * smoothstep(HIGHLIGHT_START, HIGHLIGHT_FULL, Luminance(color));
                    sum += color * weight;
                    weightSum += weight;
                }

                return float4(sum / weightSum, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Composite"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            Texture2DArray<float4> _SharpTexture;
            Texture2DArray<float4> _BlurTexture;
            Texture2DArray<float4> _PrefilteredTexture;
            SamplerState s_linear_clamp_sampler;
            float4 _SharpViewport;
            float4 _BlurViewport;
            float4 _PrefilteredViewport;
            // x: blur radius in half-resolution pixels from which the blurred image fully replaces the sharp one,
            // y: share of the local detail added by clarity, z: distance of the clarity's low-pass samples in
            // half-resolution pixels.
            float4 _Composite;
            // x: darkening of the image corners from 0 to 1, y: viewport aspect ratio (width / height).
            float4 _Vignette;

            // Local contrast: brightens or darkens each pixel by how much it differs from its surroundings. The
            // surroundings are the prefiltered half-resolution image, widened by four bilinear taps.
            float3 AddClarity(float3 color, float2 viewportUv)
            {
                float2 center = viewportUv * _PrefilteredViewport.xy;
                float offset = _Composite.z;
                float3 lowPass = 0.25 * (
                    SampleViewport(_PrefilteredTexture, s_linear_clamp_sampler, center + float2(-offset, -offset), _PrefilteredViewport).rgb +
                    SampleViewport(_PrefilteredTexture, s_linear_clamp_sampler, center + float2(offset, -offset), _PrefilteredViewport).rgb +
                    SampleViewport(_PrefilteredTexture, s_linear_clamp_sampler, center + float2(-offset, offset), _PrefilteredViewport).rgb +
                    SampleViewport(_PrefilteredTexture, s_linear_clamp_sampler, center + float2(offset, offset), _PrefilteredViewport).rgb);

                float luminance = Luminance(color);
                float perceptual = ToPerceptual(luminance);
                float detail = perceptual - ToPerceptual(Luminance(lowPass));

                // Mostly mid-tones: highlights and shadows would clip or show halos.
                float fromMidGray = 2.0 * perceptual - 1.0;
                float midtones = saturate(1.0 - fromMidGray * fromMidGray);

                float target = perceptual + detail * _Composite.y * midtones;
                return ScaleLuminance(color, luminance, FromPerceptual(target));
            }

            // Natural light falloff of a lens: roughly proportional to the squared distance from the image center
            // (the cos^4 law for small angles), with the full strength in the corners.
            float Vignette(float2 viewportUv)
            {
                float2 fromCenter = (viewportUv - 0.5) * float2(_Vignette.y, 1.0);
                float2 corner = 0.5 * float2(_Vignette.y, 1.0);
                return 1.0 - _Vignette.x * dot(fromCenter, fromCenter) / dot(corner, corner);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 pixel = input.positionCS.xy;
                float4 sharp = SampleViewport(_SharpTexture, s_linear_clamp_sampler, pixel, _SharpViewport);
                float2 viewportUv = pixel / _SharpViewport.xy;

                float3 color = sharp.rgb;
                if (_Composite.y > 0.0)
                {
                    // Only the sharp image gets clarity: crisp detail in focus sets it further apart from the blur.
                    color = AddClarity(color, viewportUv);
                }

                float blend = saturate(BlurRadius(viewportUv.y) / _Composite.x);
                if (blend > 0.0)
                {
                    float3 blurred = SampleViewport(
                        _BlurTexture, s_linear_clamp_sampler, viewportUv * _BlurViewport.xy, _BlurViewport).rgb;
                    color = lerp(color, blurred, blend);
                }

                color *= Vignette(viewportUv);
                return float4(color, sharp.a);
            }
            ENDHLSL
        }
    }
}
