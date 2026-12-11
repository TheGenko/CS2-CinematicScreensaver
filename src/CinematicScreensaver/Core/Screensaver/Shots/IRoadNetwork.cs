using System.Collections.Generic;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// The city's roads as a network of sections that meet at nodes, for shots that travel along them.
    /// </summary>
    public interface IRoadNetwork
    {
        /// <summary>
        /// Returns whether the city has any road at the moment.
        /// </summary>
        /// <returns><c>true</c> if <see cref="PickRoads"/> can pick any.</returns>
        bool HasRoads();

        /// <summary>
        /// Picks road sections at random to start a drive on. Busy roads are picked far more often than quiet ones
        /// (<see cref="RoadActivity"/>); a section may be picked more than once.
        /// </summary>
        /// <param name="random">The random source to pick with.</param>
        /// <param name="count">How many sections to pick.</param>
        /// <param name="roads">Cleared, then filled with the picked sections; empty if there is no road.</param>
        void PickRoads(IRandomSource random, int count, List<RoadSection> roads);

        /// <summary>
        /// Lists the road sections connected to a node.
        /// </summary>
        /// <param name="node">The node, as named by a <see cref="RoadSection"/>.</param>
        /// <param name="roads">Cleared, then filled with the sections; empty if the node no longer exists.</param>
        void GetRoadsAt(long node, List<RoadSection> roads);
    }
}
