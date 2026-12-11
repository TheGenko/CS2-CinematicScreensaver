using System;
using CinematicScreensaver.Core.Screensaver.Shots;
using Colossal.Collections;
using Colossal.Mathematics;
using Game.Common;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using NetSearchSystem = Game.Net.SearchSystem;
using ObjectSearchSystem = Game.Objects.SearchSystem;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Finds the highest point of anything built near a camera path, from the game's spatial search trees.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The static object tree holds buildings, trees and props, the net tree roads, tracks, bridges and power lines,
    /// each with a world-space bounding box. Only called while a shot is planned, a few times per shot.
    /// </para>
    /// <para>
    /// The boxes are axis-aligned, so the box of a rotated building reaches over a diagonal street next to it. A probe
    /// for drives along the streets therefore leaves buildings out; they never stand on a road.
    /// </para>
    /// </remarks>
    internal sealed class ObstacleHeightProbe : IObstacleHeightProbe
    {
        /// <summary>Paths shorter than this, in meters, are treated as a single point.</summary>
        private const float MinPathLengthMeters = 0.01f;

        /// <summary>The bounds flags of buildings: they occupy zone cells or stand on a lot.</summary>
        internal const BoundsMask BuildingMask = BoundsMask.OccupyZone | BoundsMask.HasLot;

        private readonly ObjectSearchSystem m_ObjectSearch;
        private readonly NetSearchSystem m_NetSearch;
        private readonly BoundsMask m_IgnoredMask;

        /// <summary>
        /// Creates the probe.
        /// </summary>
        /// <param name="objectSearch">The game's search system for objects.</param>
        /// <param name="netSearch">The game's search system for nets.</param>
        /// <param name="includeBuildings">
        /// Whether buildings count as obstacles; <c>false</c> for paths that keep to the streets.
        /// </param>
        public ObstacleHeightProbe(
            ObjectSearchSystem objectSearch, NetSearchSystem netSearch, bool includeBuildings = true)
        {
            m_ObjectSearch = objectSearch ?? throw new ArgumentNullException(nameof(objectSearch));
            m_NetSearch = netSearch ?? throw new ArgumentNullException(nameof(netSearch));
            m_IgnoredMask = includeBuildings ? 0 : BuildingMask;
        }

        /// <inheritdoc />
        public bool TryGetHighestTop(
            System.Numerics.Vector3 from, System.Numerics.Vector3 to, float radiusMeters, out float topHeight)
        {
            var iterator = new HighestTopIterator(
                new float2(from.X, from.Z), new float2(to.X, to.Z), radiusMeters, m_IgnoredMask);

            // The trees are updated by jobs; wait for them before reading on the main thread.
            NativeQuadTree<Entity, QuadTreeBoundsXZ> objects = m_ObjectSearch.GetStaticSearchTree(
                readOnly: true, out JobHandle objectDependencies);
            objectDependencies.Complete();
            if (objects.IsCreated)
            {
                objects.Iterate(ref iterator);
            }

            NativeQuadTree<Entity, QuadTreeBoundsXZ> nets = m_NetSearch.GetNetSearchTree(
                readOnly: true, out JobHandle netDependencies);
            netDependencies.Complete();
            if (nets.IsCreated)
            {
                nets.Iterate(ref iterator);
            }

            topHeight = iterator.Top;
            return iterator.HasFound;
        }

        /// <summary>
        /// Walks the search tree and keeps the highest top of all items whose bounds come within the radius of the
        /// path. Branches that cannot hold anything higher than what was already found are skipped.
        /// </summary>
        private struct HighestTopIterator : INativeQuadTreeIterator<Entity, QuadTreeBoundsXZ>
        {
            private readonly Line2.Segment m_Path;
            private readonly float2 m_Radius;
            private readonly bool m_IsPoint;
            private readonly BoundsMask m_IgnoredMask;

            public HighestTopIterator(float2 from, float2 to, float radiusMeters, BoundsMask ignoredMask)
            {
                m_Path = new Line2.Segment(from, to);
                m_Radius = new float2(radiusMeters);
                m_IsPoint = math.distance(from, to) < MinPathLengthMeters;
                m_IgnoredMask = ignoredMask;
                Top = float.MinValue;
                HasFound = false;
            }

            public float Top { get; private set; }

            public bool HasFound { get; private set; }

            public bool Intersect(QuadTreeBoundsXZ bounds) => IsNear(bounds) && IsHigher(bounds);

            public void Iterate(QuadTreeBoundsXZ bounds, Entity item)
            {
                if (IsCandidate(bounds) && IsHigher(bounds))
                {
                    Top = bounds.m_Bounds.max.y;
                    HasFound = true;
                }
            }

            private bool IsHigher(QuadTreeBoundsXZ bounds) => !HasFound || bounds.m_Bounds.max.y > Top;

            /// <summary>
            /// Only what is drawn in the normal layers counts; markers, invisible items and underground pipes are not.
            /// Ignored kinds, such as buildings, never count, but never cause a branch to be skipped either, since it
            /// may hold other items.
            /// </summary>
            private bool IsCandidate(QuadTreeBoundsXZ bounds) =>
                IsNear(bounds) && (bounds.m_Mask & m_IgnoredMask) == 0;

            private bool IsNear(QuadTreeBoundsXZ bounds)
            {
                if ((bounds.m_Mask & BoundsMask.NormalLayers) == 0)
                {
                    return false;
                }

                Bounds2 area = MathUtils.Expand(bounds.m_Bounds.xz, m_Radius);
                return m_IsPoint ? MathUtils.Intersect(area, m_Path.a) : MathUtils.Intersect(area, m_Path, out _);
            }
        }
    }
}
