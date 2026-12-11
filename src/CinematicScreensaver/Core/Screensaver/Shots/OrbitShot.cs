using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A circle around a subject at constant speed and height, with the camera always aimed at the subject.
    /// </summary>
    public sealed class OrbitShot : IShot
    {
        /// <summary>
        /// Creates an orbit.
        /// </summary>
        /// <param name="aimPoint">The point the camera circles around and looks at.</param>
        /// <param name="horizontalRadiusMeters">The camera's distance from the aim point in the ground plane.</param>
        /// <param name="heightAboveAimMeters">How far the camera is above the aim point.</param>
        /// <param name="startHeadingDegrees">The compass direction the camera looks in at the start.</param>
        /// <param name="headingSpeedDegreesPerSecond">
        /// How fast the camera circles; positive values turn clockwise seen from above.
        /// </param>
        /// <param name="durationSeconds">How long the shot lasts.</param>
        public OrbitShot(
            Vector3 aimPoint,
            float horizontalRadiusMeters,
            float heightAboveAimMeters,
            float startHeadingDegrees,
            float headingSpeedDegreesPerSecond,
            float durationSeconds)
        {
            AimPoint = aimPoint;
            HorizontalRadiusMeters = horizontalRadiusMeters;
            HeightAboveAimMeters = heightAboveAimMeters;
            StartHeadingDegrees = startHeadingDegrees;
            HeadingSpeedDegreesPerSecond = headingSpeedDegreesPerSecond;
            DurationSeconds = durationSeconds;
            PitchDegrees = CameraGeometry.PitchTowards(heightAboveAimMeters, horizontalRadiusMeters);
        }

        /// <summary>Gets the point the camera circles around and looks at.</summary>
        public Vector3 AimPoint { get; }

        /// <summary>Gets the camera's distance from the aim point in the ground plane.</summary>
        public float HorizontalRadiusMeters { get; }

        /// <summary>Gets how far the camera is above the aim point.</summary>
        public float HeightAboveAimMeters { get; }

        /// <summary>Gets the compass direction the camera looks in at the start.</summary>
        public float StartHeadingDegrees { get; }

        /// <summary>Gets how fast the camera circles; positive values turn clockwise seen from above.</summary>
        public float HeadingSpeedDegreesPerSecond { get; }

        /// <summary>Gets how far the camera looks down, which follows from its radius and height.</summary>
        public float PitchDegrees { get; }

        /// <inheritdoc />
        public float DurationSeconds { get; }

        /// <summary>
        /// Returns the camera position for a heading: on the circle, opposite the direction it looks in.
        /// </summary>
        /// <param name="headingDegrees">The compass direction the camera looks in.</param>
        /// <returns>The camera position in world space.</returns>
        public Vector3 PositionAt(float headingDegrees) =>
            AimPoint
            - (CameraGeometry.HorizontalDirection(headingDegrees) * HorizontalRadiusMeters)
            + new Vector3(0f, HeightAboveAimMeters, 0f);

        /// <inheritdoc />
        public bool TryEvaluate(float elapsedSeconds, out CameraPose pose)
        {
            float time = elapsedSeconds < 0f ? 0f : elapsedSeconds > DurationSeconds ? DurationSeconds : elapsedSeconds;
            float heading = StartHeadingDegrees + (HeadingSpeedDegreesPerSecond * time);
            pose = new CameraPose(PositionAt(heading), PitchDegrees, heading);
            return true;
        }
    }
}
