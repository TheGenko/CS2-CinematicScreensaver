using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Tells whether a camera circling a standing subject keeps it in sight, or whether buildings hide it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The camera's path is checked at evenly spread points of its arc, each with the straight line from the subject to
    /// the camera. The camera is raised there as far as the clearance above the city asks, just as it will be during
    /// the shot; a raised camera looks over more of what stands around the subject.
    /// </para>
    /// <para>
    /// A follow camera may stand far away, especially behind the telephoto lens of the miniature mode. A tall building
    /// between it and the subject then fills the image for the whole shot, while the subject itself is never seen.
    /// </para>
    /// </remarks>
    public sealed class CirclingSightCheck
    {
        /// <summary>
        /// The largest turn of the camera between two checked views, in degrees. Fine enough that a building hiding the
        /// subject for more than a moment is not missed between two of them.
        /// </summary>
        public const float SampleSpacingDegrees = 10f;

        /// <summary>
        /// How much of the sight line next to the subject is left out, measured horizontally, in meters. Buildings are
        /// judged by boxes aligned with the world axes, and the box of a building turned against them reaches over the
        /// sidewalk and street beside it; only what hides the subject from farther away counts.
        /// </summary>
        public const float SubjectMarginMeters = 10f;

        /// <summary>A full turn of the compass in degrees.</summary>
        private const float FullTurnDegrees = 360f;

        private readonly ISightLineProbe m_SightLines;
        private readonly PathClearance m_Clearance;

        /// <summary>
        /// Creates the check.
        /// </summary>
        /// <param name="sightLines">Tells whether buildings block a view.</param>
        /// <param name="clearance">Tells how far the camera is raised above the city on its way round.</param>
        public CirclingSightCheck(ISightLineProbe sightLines, PathClearance clearance)
        {
            m_SightLines = sightLines ?? throw new ArgumentNullException(nameof(sightLines));
            m_Clearance = clearance ?? throw new ArgumentNullException(nameof(clearance));
        }

        /// <summary>
        /// Tells whether the subject stays in sight all along the camera's arc around it.
        /// </summary>
        /// <param name="subjectCenter">The subject's center, the point the camera aims at.</param>
        /// <param name="framing">Where the camera stands relative to the subject before any raising.</param>
        /// <param name="startHeadingDegrees">The compass direction the camera looks in at the start.</param>
        /// <param name="sweepDegrees">
        /// How far the camera turns during the shot; positive values turn clockwise seen from above.
        /// </param>
        /// <returns><c>false</c> if a building hides the subject at any checked point of the arc.</returns>
        public bool IsInSight(Vector3 subjectCenter, FollowFraming framing, float startHeadingDegrees, float sweepDegrees)
        {
            if (framing.HorizontalDistanceMeters <= SubjectMarginMeters)
            {
                // The camera looks down on the subject from nearly above; nothing farther away can come between them.
                return true;
            }

            float sweep = Math.Sign(sweepDegrees) * Math.Min(Math.Abs(sweepDegrees), FullTurnDegrees);
            int intervals = Math.Max(1, (int)Math.Ceiling(Math.Abs(sweep) / SampleSpacingDegrees));
            float nearSubjectShare = SubjectMarginMeters / framing.HorizontalDistanceMeters;
            for (int i = 0; i <= intervals; i++)
            {
                float heading = startHeadingDegrees + (sweep * i / intervals);
                Vector3 camera = framing.CameraPosition(subjectCenter, heading);
                camera += new Vector3(0f, m_Clearance.LiftForSegment(camera, camera), 0f);
                Vector3 nearSubject = Vector3.Lerp(subjectCenter, camera, nearSubjectShare);
                if (m_SightLines.IsBlocked(nearSubject, camera))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
