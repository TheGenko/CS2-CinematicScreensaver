using System;

namespace CinematicScreensaver.Core
{
    /// <summary>
    /// An inclusive range of integer values.
    /// </summary>
    public readonly struct IntRange : IEquatable<IntRange>
    {
        /// <summary>
        /// Creates a new range.
        /// </summary>
        /// <param name="min">The smallest allowed value.</param>
        /// <param name="max">The largest allowed value. Must not be smaller than <paramref name="min"/>.</param>
        /// <exception cref="ArgumentException">Thrown if <paramref name="max"/> is smaller than <paramref name="min"/>.</exception>
        public IntRange(int min, int max)
        {
            if (max < min)
            {
                throw new ArgumentException($"Range maximum ({max}) must not be smaller than its minimum ({min}).", nameof(max));
            }

            Min = min;
            Max = max;
        }

        /// <summary>Gets the smallest allowed value.</summary>
        public int Min { get; }

        /// <summary>Gets the largest allowed value.</summary>
        public int Max { get; }

        /// <summary>
        /// Returns whether <paramref name="value"/> lies within the range.
        /// </summary>
        /// <param name="value">The value to check.</param>
        /// <returns><c>true</c> if the value is between <see cref="Min"/> and <see cref="Max"/> (inclusive).</returns>
        public bool Contains(int value) => value >= Min && value <= Max;

        /// <summary>
        /// Limits <paramref name="value"/> to the range.
        /// </summary>
        /// <param name="value">The value to limit.</param>
        /// <returns>The closest value within the range.</returns>
        public int Clamp(int value) => value < Min ? Min : value > Max ? Max : value;

        /// <inheritdoc />
        public bool Equals(IntRange other) => Min == other.Min && Max == other.Max;

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is IntRange other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => unchecked((Min * 397) ^ Max);

        /// <inheritdoc />
        public override string ToString() => $"[{Min}, {Max}]";
    }
}
