namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Creates the shots of one shot type.
    /// </summary>
    /// <remarks>
    /// There is one factory per <see cref="ShotType"/>. Adding a shot type means adding a factory; the screensaver
    /// picks among the registered factories and needs no other change.
    /// </remarks>
    public interface IShotFactory
    {
        /// <summary>Gets the shot type this factory creates.</summary>
        ShotType Type { get; }

        /// <summary>
        /// Returns whether a shot of this type can currently be created, e.g. whether the city has a subject for it.
        /// </summary>
        /// <param name="request">What the next shot must fit.</param>
        /// <returns><c>true</c> if <see cref="TryCreate"/> is expected to succeed for this request.</returns>
        bool IsAvailable(in ShotRequest request);

        /// <summary>
        /// Returns how much the user's weight of this shot type counts when the next shot is drawn, e.g. less while
        /// the shot type looks much like another one.
        /// </summary>
        /// <param name="request">What the next shot must fit.</param>
        /// <returns>
        /// The factor the user's weight is multiplied with; <see cref="WeightedSelection.NeutralWeightFactor"/> leaves it
        /// unchanged, 0 or less keeps the type out of the draw.
        /// </returns>
        float GetWeightFactor(in ShotRequest request);

        /// <summary>
        /// Creates a new shot with a randomly chosen subject and perspective.
        /// </summary>
        /// <param name="request">The length of the shot and the camera it is shown with.</param>
        /// <param name="shot">The new shot.</param>
        /// <returns><c>false</c> if no shot could be created.</returns>
        bool TryCreate(in ShotRequest request, out IShot? shot);
    }
}
