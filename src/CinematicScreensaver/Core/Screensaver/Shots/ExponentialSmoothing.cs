using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Frame-rate independent damping: a value moves towards its target by a share that depends only on the elapsed
    /// time, so a camera reacts the same at 30 and at 144 frames per second.
    /// </summary>
    public static class ExponentialSmoothing
    {
        /// <summary>A full turn of the compass in degrees.</summary>
        private const float FullTurnDegrees = 360f;

        /// <summary>Half a turn of the compass in degrees.</summary>
        private const float HalfTurnDegrees = 180f;

        /// <summary>
        /// Moves a value towards a target. After one time constant it has covered about 63 % of the way, after three
        /// about 95 %.
        /// </summary>
        /// <param name="current">The value now.</param>
        /// <param name="target">The value to move towards.</param>
        /// <param name="timeConstantSeconds">How sluggish the movement is; zero or less reaches the target at once.</param>
        /// <param name="deltaSeconds">The time since the last step.</param>
        /// <returns>The new value.</returns>
        public static float Approach(float current, float target, float timeConstantSeconds, float deltaSeconds) =>
            current + ((target - current) * Share(timeConstantSeconds, deltaSeconds));

        /// <summary>
        /// Moves a point or vector towards a target.
        /// </summary>
        /// <param name="current">The value now.</param>
        /// <param name="target">The value to move towards.</param>
        /// <param name="timeConstantSeconds">How sluggish the movement is; zero or less reaches the target at once.</param>
        /// <param name="deltaSeconds">The time since the last step.</param>
        /// <returns>The new value.</returns>
        public static Vector3 Approach(Vector3 current, Vector3 target, float timeConstantSeconds, float deltaSeconds) =>
            current + ((target - current) * Share(timeConstantSeconds, deltaSeconds));

        /// <summary>
        /// Moves a compass heading towards a target heading the shorter way round.
        /// </summary>
        /// <param name="currentDegrees">The heading now.</param>
        /// <param name="targetDegrees">The heading to turn towards.</param>
        /// <param name="timeConstantSeconds">How sluggish the turn is; zero or less reaches the target at once.</param>
        /// <param name="deltaSeconds">The time since the last step.</param>
        /// <returns>The new heading, from 0° (inclusive) to 360° (exclusive).</returns>
        public static float ApproachHeading(
            float currentDegrees, float targetDegrees, float timeConstantSeconds, float deltaSeconds)
        {
            float turn = HeadingDifference(currentDegrees, targetDegrees) * Share(timeConstantSeconds, deltaSeconds);
            return NormalizeHeading(currentDegrees + turn);
        }

        /// <summary>
        /// Returns the shorter turn from one heading to another.
        /// </summary>
        /// <param name="fromDegrees">The heading to turn from.</param>
        /// <param name="toDegrees">The heading to turn to.</param>
        /// <returns>The turn in degrees, from -180° to 180°; positive is clockwise seen from above.</returns>
        public static float HeadingDifference(float fromDegrees, float toDegrees) =>
            NormalizeHeading(toDegrees - fromDegrees + HalfTurnDegrees) - HalfTurnDegrees;

        /// <summary>
        /// Brings a heading into the range from 0° (inclusive) to 360° (exclusive).
        /// </summary>
        /// <param name="degrees">Any heading.</param>
        /// <returns>The same direction within one turn.</returns>
        public static float NormalizeHeading(float degrees)
        {
            float normalized = degrees % FullTurnDegrees;
            return normalized < 0f ? normalized + FullTurnDegrees : normalized;
        }

        private static float Share(float timeConstantSeconds, float deltaSeconds)
        {
            if (deltaSeconds <= 0f)
            {
                return 0f;
            }

            return timeConstantSeconds > 0f ? 1f - (float)Math.Exp(-deltaSeconds / timeConstantSeconds) : 1f;
        }
    }
}
