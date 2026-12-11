using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A drive through the streets like an action camera: low above the road, looking ahead along it, fast on the
    /// straight and slower through bends.
    /// </summary>
    public sealed class StreetDriveShot : IShot
    {
        private readonly StreetDriveTrack m_Track;
        private readonly SpeedProfile m_Speed;
        private readonly LiftProfile m_Lift;

        /// <summary>
        /// Creates a street drive.
        /// </summary>
        /// <param name="track">The course along the road.</param>
        /// <param name="speed">How fast the camera travels along the course.</param>
        /// <param name="lift">How far the camera is raised along its travel to keep clear of what stands above the road.</param>
        /// <param name="heightAboveRoadMeters">How high above the road the camera flies where nothing is in its way.</param>
        /// <param name="pitchDegrees">How far the camera looks down on level road, also while raised.</param>
        /// <param name="durationSeconds">How long the drive takes.</param>
        public StreetDriveShot(
            StreetDriveTrack track,
            SpeedProfile speed,
            LiftProfile lift,
            float heightAboveRoadMeters,
            float pitchDegrees,
            float durationSeconds)
        {
            m_Track = track ?? throw new ArgumentNullException(nameof(track));
            m_Speed = speed ?? throw new ArgumentNullException(nameof(speed));
            m_Lift = lift ?? throw new ArgumentNullException(nameof(lift));
            HeightAboveRoadMeters = heightAboveRoadMeters;
            PitchDegrees = pitchDegrees;
            DurationSeconds = durationSeconds;
        }

        /// <summary>Gets how high above the road the camera flies where nothing is in its way, in meters.</summary>
        public float HeightAboveRoadMeters { get; }

        /// <summary>Gets how far the camera looks down on level road, in degrees.</summary>
        public float PitchDegrees { get; }

        /// <summary>Gets how fast the camera travels along the course.</summary>
        public SpeedProfile Speed => m_Speed;

        /// <inheritdoc />
        public float DurationSeconds { get; }

        /// <inheritdoc />
        public bool TryEvaluate(float elapsedSeconds, out CameraPose pose)
        {
            float elapsed = elapsedSeconds < 0f ? 0f : elapsedSeconds > DurationSeconds ? DurationSeconds : elapsedSeconds;
            float distance = m_Speed.DistanceAt(elapsed);
            m_Track.Sample(distance, out Vector3 road, out float heading, out float slope);
            float lift = m_Lift.LiftAt(distance);

            // On a climbing road the camera looks up with it. While raised above an obstacle it keeps its pitch, since
            // tilting down and back up makes the image restless.
            float pitch = PitchDegrees - slope;
            var position = new Vector3(road.X, road.Y + HeightAboveRoadMeters + lift, road.Z);
            pose = new CameraPose(position, pitch, heading);
            return true;
        }
    }
}
