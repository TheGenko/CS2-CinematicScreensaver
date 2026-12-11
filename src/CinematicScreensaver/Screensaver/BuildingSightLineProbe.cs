using System;
using CinematicScreensaver.Core.Screensaver.Shots;
using Colossal.Collections;
using Game.Common;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using ObjectSearchSystem = Game.Objects.SearchSystem;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Tells whether a building stands in the way of a straight view, from the game's search tree for static objects.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Only buildings count. Trees, props and street furniture are small or see-through enough that the camera finds its
    /// subject again a moment later; a building hides it for the whole shot.
    /// </para>
    /// <para>
    /// Buildings are judged by the axis-aligned boxes of the search tree, which is cautious for odd shapes and for
    /// buildings turned against the world axes. Only called while a shot is planned.
    /// </para>
    /// </remarks>
    internal sealed class BuildingSightLineProbe : ISightLineProbe
    {
        private readonly ObjectSearchSystem m_ObjectSearch;

        /// <summary>
        /// Creates the probe.
        /// </summary>
        /// <param name="objectSearch">The game's search system for objects.</param>
        public BuildingSightLineProbe(ObjectSearchSystem objectSearch)
        {
            m_ObjectSearch = objectSearch ?? throw new ArgumentNullException(nameof(objectSearch));
        }

        /// <inheritdoc />
        public bool IsBlocked(System.Numerics.Vector3 from, System.Numerics.Vector3 to)
        {
            var iterator = new BlockingBuildingIterator(from, to);

            // The tree is updated by jobs; wait for them before reading on the main thread.
            NativeQuadTree<Entity, QuadTreeBoundsXZ> objects = m_ObjectSearch.GetStaticSearchTree(
                readOnly: true, out JobHandle dependencies);
            dependencies.Complete();
            if (objects.IsCreated)
            {
                objects.Iterate(ref iterator);
            }

            return iterator.IsBlocked;
        }

        /// <summary>
        /// Walks the search tree into the branches the line passes through and stops looking once a building blocks it.
        /// Branches whose children hold no visible building are skipped by their merged flags.
        /// </summary>
        private struct BlockingBuildingIterator : INativeQuadTreeIterator<Entity, QuadTreeBoundsXZ>
        {
            private readonly System.Numerics.Vector3 m_From;
            private readonly System.Numerics.Vector3 m_To;

            public BlockingBuildingIterator(System.Numerics.Vector3 from, System.Numerics.Vector3 to)
            {
                m_From = from;
                m_To = to;
                IsBlocked = false;
            }

            public bool IsBlocked { get; private set; }

            public bool Intersect(QuadTreeBoundsXZ bounds) => !IsBlocked && IsCrossedBuilding(bounds);

            public void Iterate(QuadTreeBoundsXZ bounds, Entity item)
            {
                if (!IsBlocked && IsCrossedBuilding(bounds))
                {
                    IsBlocked = true;
                }
            }

            private bool IsCrossedBuilding(QuadTreeBoundsXZ bounds) =>
                (bounds.m_Mask & BoundsMask.NormalLayers) != 0
                && (bounds.m_Mask & ObstacleHeightProbe.BuildingMask) != 0
                && AxisAlignedBox.IntersectsSegment(
                    ToVector(bounds.m_Bounds.min), ToVector(bounds.m_Bounds.max), m_From, m_To);

            private static System.Numerics.Vector3 ToVector(float3 value) =>
                new System.Numerics.Vector3(value.x, value.y, value.z);
        }
    }
}
