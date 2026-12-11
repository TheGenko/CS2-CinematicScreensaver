using System;

namespace CinematicScreensaver.Core
{
    /// <summary>
    /// An inclusive range of floating-point values.
    /// </summary>
    public readonly struct FloatRange : IEquatable<FloatRange>
    {
        /// <summary>
        /// Creates a new range.
        /// </summary>
        /// <param name="min">The smallest allowed value.</param>
        /// <param name="max">The largest allowed value. Must not be smaller than <paramref name="min"/>.</param>
        /// <exception cref="ArgumentException">
        /// Thrown if a bound is not a finite number or <paramref name="max"/> is smaller than <paramref name="min"/>.
        /// </exception>
        public FloatRange(float min, float max)
        {
            if (!IsFinite(min) || !IsFinite(max))
            {
                throw new ArgumentException($"Range bounds must be finite numbers, got [{min}, {max}].");
            }

            if (max < min)
            {
                throw new ArgumentException($"Range maximum ({max}) must not be smaller than its minimum ({min}).", nameof(max));
            }

            Min = min;
            Max = max;
        }

        /// <summary>Gets the smallest allowed value.</summary>
        public float Min { get; }

        /// <summary>Gets the largest allowed value.</summary>
        public float Max { get; }

        /// <summary>
        /// Returns whether <paramref name="value"/> lies within the range.
        /// </summary>
        /// <param name="value">The value to check.</param>
        /// <returns><c>true</c> if the value is between <see cref="Min"/> and <see cref="Max"/> (inclusive).</returns>
        public bool Contains(float value) => value >= Min && value <= Max;

        /// <summary>
        /// Limits <paramref name="value"/> to the range.
        /// </summary>
        /// <param name="value">The value to limit. <see cref="float.NaN"/> becomes <see cref="Min"/>.</param>
        /// <returns>The closest value within the range.</returns>
        public float Clamp(float value) => float.IsNaN(value) || value < Min ? Min : value > Max ? Max : value;

        /// <summary>
        /// Returns a range spanning two values in either order, e.g. a minimum and maximum read from a settings file
        /// that was edited by hand.
        /// </summary>
        /// <param name="first">One end of the range.</param>
        /// <param name="second">The other end of the range.</param>
        /// <returns>The range from the smaller to the larger value.</returns>
        public static FloatRange Spanning(float first, float second) =>
            first <= second ? new FloatRange(first, second) : new FloatRange(second, first);

        /// <summary>
        /// Returns a copy with a new minimum. A maximum below it is raised to it, as when a "from" slider pushes its
        /// "to" slider along.
        /// </summary>
        /// <param name="min">The new minimum.</param>
        /// <returns>The adjusted range.</returns>
        public FloatRange WithMin(float min) => new FloatRange(min, Math.Max(min, Max));

        /// <summary>
        /// Returns a copy with a new maximum. A minimum above it is lowered to it, as when a "to" slider pushes its
        /// "from" slider along.
        /// </summary>
        /// <param name="max">The new maximum.</param>
        /// <returns>The adjusted range.</returns>
        public FloatRange WithMax(float max) => new FloatRange(Math.Min(Min, max), max);

        /// <inheritdoc />
        public bool Equals(FloatRange other) => Min.Equals(other.Min) && Max.Equals(other.Max);

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is FloatRange other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => unchecked((Min.GetHashCode() * 397) ^ Max.GetHashCode());

        /// <inheritdoc />
        public override string ToString() => $"[{Min}, {Max}]";

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
