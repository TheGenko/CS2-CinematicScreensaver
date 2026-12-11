using System;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Weighs road sections as starting points of a street drive, so that drives mostly start where the city is busy.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The game measures how busy a road is as its density: the residents and workplaces of the buildings along it per
    /// meter. Downtown streets reach tens of people per meter, residential streets about one, highways none.
    /// </para>
    /// <para>
    /// The weight grows with the section's length, so areas are picked by road length rather than by how finely their
    /// roads are divided, and with the square root of the density, so downtown dominates without crowding out the
    /// rest. Quiet roads keep a small weight.
    /// </para>
    /// </remarks>
    public static class RoadActivity
    {
        /// <summary>
        /// The weight per meter of a road without residents or workplaces, on the same scale as the square root of
        /// people per meter: a quiet road counts about a third as much as a street of houses with one person per meter.
        /// </summary>
        public const float QuietRoadWeightPerMeter = 0.3f;

        /// <summary>
        /// Returns how likely a road section is to be picked as the start of a drive, relative to other sections.
        /// </summary>
        /// <param name="lengthMeters">The length of the section; negative values count as zero.</param>
        /// <param name="peoplePerMeter">
        /// Residents and workplaces along the section per meter of road; zero for roads the game does not count, such
        /// as highways. Negative values count as zero.
        /// </param>
        /// <returns>A weight of zero or more; zero only for a section without length.</returns>
        public static float StartWeight(float lengthMeters, float peoplePerMeter) =>
            Math.Max(lengthMeters, 0f) * (QuietRoadWeightPerMeter + (float)Math.Sqrt(Math.Max(peoplePerMeter, 0f)));
    }
}
