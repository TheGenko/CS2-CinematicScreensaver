namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A section of road between two nodes of the road network, e.g. between two crossings.
    /// </summary>
    /// <remarks>
    /// Sections and nodes are identified by opaque numbers chosen by the <see cref="IRoadNetwork"/>; they only need to
    /// stay the same while a shot is planned.
    /// </remarks>
    public readonly struct RoadSection
    {
        /// <summary>
        /// Creates a section.
        /// </summary>
        /// <param name="id">Identifies the section.</param>
        /// <param name="startNode">Identifies the node at the start of the curve.</param>
        /// <param name="endNode">Identifies the node at the end of the curve.</param>
        /// <param name="curve">The shape of the road, from its start node to its end node.</param>
        public RoadSection(long id, long startNode, long endNode, CubicBezier curve)
        {
            Id = id;
            StartNode = startNode;
            EndNode = endNode;
            Curve = curve;
        }

        /// <summary>Gets the number that identifies the section.</summary>
        public long Id { get; }

        /// <summary>Gets the number that identifies the node at the start of the curve.</summary>
        public long StartNode { get; }

        /// <summary>Gets the number that identifies the node at the end of the curve.</summary>
        public long EndNode { get; }

        /// <summary>Gets the shape of the road, from its start node to its end node.</summary>
        public CubicBezier Curve { get; }

        /// <summary>
        /// Returns the curve run away from one of the section's nodes, in either direction; the camera may drive
        /// against the traffic of a one-way road.
        /// </summary>
        /// <param name="node">The node to leave from.</param>
        /// <param name="curve">The curve starting at that node.</param>
        /// <param name="farNode">The node the curve leads to.</param>
        /// <returns><c>false</c> if the section does not end at the node.</returns>
        public bool TryLeaveFrom(long node, out CubicBezier curve, out long farNode)
        {
            if (StartNode == node)
            {
                curve = Curve;
                farNode = EndNode;
                return true;
            }

            if (EndNode == node)
            {
                curve = Curve.Reversed();
                farNode = StartNode;
                return true;
            }

            curve = default;
            farNode = default;
            return false;
        }
    }
}
