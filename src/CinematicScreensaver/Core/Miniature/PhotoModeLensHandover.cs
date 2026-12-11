namespace CinematicScreensaver.Core.Miniature
{
    /// <summary>
    /// What has to happen to photo mode's lens settings in the current frame.
    /// </summary>
    public enum PhotoModeLensStep
    {
        /// <summary>Nothing changes.</summary>
        None,

        /// <summary>Remember photo mode's lens settings and set them to the miniature lens.</summary>
        Seed,

        /// <summary>Put back the lens settings photo mode had before they were seeded.</summary>
        Restore,
    }

    /// <summary>
    /// Decides when the miniature lens is handed to photo mode and when photo mode gets its own lens settings back.
    /// </summary>
    /// <remarks>
    /// Photo mode has lens settings of its own that the user can change. Instead of overriding them, the miniature
    /// lens is written into them once per photo mode session as a starting value; from then on they belong to the
    /// user. When photo mode is left or the mod releases the camera, the previous values are put back.
    /// </remarks>
    public sealed class PhotoModeLensHandover
    {
        /// <summary>Gets whether photo mode's lens settings currently hold the seeded miniature lens.</summary>
        public bool IsSeeded { get; private set; }

        /// <summary>
        /// Returns the step for the current frame.
        /// </summary>
        /// <param name="isPhotoModeCameraActive">Whether photo mode is open and its own camera is in use.</param>
        /// <param name="isLensWanted">Whether the miniature mode currently wants its lens in photo mode.</param>
        /// <returns>The step to carry out.</returns>
        public PhotoModeLensStep Update(bool isPhotoModeCameraActive, bool isLensWanted)
        {
            if (!isPhotoModeCameraActive)
            {
                return Release();
            }

            // At most once per photo mode session, so the user's own changes are never overwritten.
            if (IsSeeded || !isLensWanted)
            {
                return PhotoModeLensStep.None;
            }

            IsSeeded = true;
            return PhotoModeLensStep.Seed;
        }

        /// <summary>
        /// Ends the handover regardless of photo mode, for example when a save is unloaded or the mod shuts down.
        /// </summary>
        /// <returns><see cref="PhotoModeLensStep.Restore"/> if the lens settings were seeded; otherwise none.</returns>
        public PhotoModeLensStep Release()
        {
            if (!IsSeeded)
            {
                return PhotoModeLensStep.None;
            }

            IsSeeded = false;
            return PhotoModeLensStep.Restore;
        }
    }
}
