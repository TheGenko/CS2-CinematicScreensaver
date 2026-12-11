using System;

namespace CinematicScreensaver.Core.Miniature
{
    /// <summary>
    /// The camera lens of the miniature mode: by default a telephoto lens, whose narrow view compresses the city
    /// like a photo of a model railway.
    /// </summary>
    /// <remarks>
    /// The values correspond to the lens settings of the game's photo mode. Their defaults and limits are defined in
    /// <see cref="SettingsSchema"/>.
    /// </remarks>
    public readonly struct MiniatureLens
    {
        /// <summary>
        /// The sensor height in millimeters assumed when the camera provides none: the height of a full-frame
        /// (35 mm film) sensor.
        /// </summary>
        public const float DefaultSensorHeightMillimeters = 24f;

        private const double DegreesPerRadian = 180d / Math.PI;

        /// <summary>
        /// Creates a lens.
        /// </summary>
        /// <param name="focalLengthMillimeters">
        /// The focal length. Zero or negative values fall back to
        /// <see cref="SettingsSchema.DefaultLensFocalLengthMillimeters"/>.
        /// </param>
        /// <param name="horizontalShift">The horizontal lens shift, as a fraction of the sensor width.</param>
        /// <param name="verticalShift">The vertical lens shift, as a fraction of the sensor height.</param>
        public MiniatureLens(int focalLengthMillimeters, float horizontalShift, float verticalShift)
        {
            FocalLengthMillimeters = focalLengthMillimeters > 0
                ? focalLengthMillimeters
                : SettingsSchema.DefaultLensFocalLengthMillimeters;
            HorizontalShift = horizontalShift;
            VerticalShift = verticalShift;
        }

        /// <summary>Gets the focal length in millimeters.</summary>
        public int FocalLengthMillimeters { get; }

        /// <summary>Gets the horizontal lens shift, as a fraction of the sensor width.</summary>
        public float HorizontalShift { get; }

        /// <summary>Gets the vertical lens shift, as a fraction of the sensor height.</summary>
        public float VerticalShift { get; }

        /// <summary>
        /// Returns the vertical field of view of the lens on a sensor.
        /// </summary>
        /// <param name="sensorHeightMillimeters">
        /// The height of the camera's sensor. Zero, negative or non-finite values fall back to
        /// <see cref="DefaultSensorHeightMillimeters"/>.
        /// </param>
        /// <returns>The vertical field of view in degrees.</returns>
        public float VerticalFieldOfViewDegrees(float sensorHeightMillimeters)
        {
            float sensorHeight = sensorHeightMillimeters > 0f && !float.IsInfinity(sensorHeightMillimeters)
                ? sensorHeightMillimeters
                : DefaultSensorHeightMillimeters;

            // Pinhole camera model: half the sensor height and the focal length span half the field of view.
            double halfAngleRadians = Math.Atan(sensorHeight / (2d * FocalLengthMillimeters));
            return (float)(2d * halfAngleRadians * DegreesPerRadian);
        }
    }
}
