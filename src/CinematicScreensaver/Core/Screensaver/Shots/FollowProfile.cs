namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// How closely a kind of subject is framed when the camera follows it, and which subjects are worth following.
    /// </summary>
    public sealed class FollowProfile
    {
        /// <summary>
        /// Vehicles fill a sixth to a quarter of the image height, with the street in view; a car is not framed closer
        /// than a crossing, an aircraft not wider than a block. Waiting vehicles are not picked, so the shot starts with
        /// movement. The camera turns with a vehicle within a second or two, sweeping smoothly round corners.
        /// </summary>
        public static readonly FollowProfile Vehicle = new FollowProfile(
            new FloatRange(4f, 7f), new FloatRange(30f, 150f), minStartSpeedMetersPerSecond: 3f, headingSmoothingSeconds: 1.5f);

        /// <summary>
        /// Citizens are framed with the sidewalk and the houses next to them; closer views would bring the camera down
        /// among trees and street lights. Only walking citizens are picked. Pedestrians change direction often and by
        /// small amounts, so the camera turns with them slowly and only follows lasting changes.
        /// </summary>
        public static readonly FollowProfile Citizen = new FollowProfile(
            new FloatRange(10f, 20f), new FloatRange(15f, 40f), minStartSpeedMetersPerSecond: 0.5f, headingSmoothingSeconds: 5f);

        /// <summary>
        /// Creates a profile.
        /// </summary>
        /// <param name="viewHeightPerSubjectSize">The range of image heights at the subject, in multiples of its size.</param>
        /// <param name="viewHeightMeters">The smallest and largest image height at the subject, in meters.</param>
        /// <param name="minStartSpeedMetersPerSecond">The slowest a subject may move to be picked for a shot.</param>
        /// <param name="headingSmoothingSeconds">How sluggishly the camera turns with the subject (time constant).</param>
        public FollowProfile(
            FloatRange viewHeightPerSubjectSize,
            FloatRange viewHeightMeters,
            float minStartSpeedMetersPerSecond,
            float headingSmoothingSeconds)
        {
            ViewHeightPerSubjectSize = viewHeightPerSubjectSize;
            ViewHeightMeters = viewHeightMeters;
            MinStartSpeedMetersPerSecond = minStartSpeedMetersPerSecond;
            HeadingSmoothingSeconds = headingSmoothingSeconds;
        }

        /// <summary>Gets the range of image heights at the subject, in multiples of the subject's size.</summary>
        public FloatRange ViewHeightPerSubjectSize { get; }

        /// <summary>Gets the smallest and largest image height at the subject, in meters.</summary>
        public FloatRange ViewHeightMeters { get; }

        /// <summary>Gets the slowest a subject may move, in meters per second of game time, to be picked for a shot.</summary>
        public float MinStartSpeedMetersPerSecond { get; }

        /// <summary>
        /// Gets how sluggishly a camera behind, ahead of or beside the subject turns with it, as a time constant in
        /// seconds: after this time it has made about two thirds of a turn of the subject.
        /// </summary>
        public float HeadingSmoothingSeconds { get; }
    }
}
