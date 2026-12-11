using System.Collections.Generic;
using CinematicScreensaver.Core.Screensaver;
using CinematicScreensaver.Core.Screensaver.Shots;
using Colossal.Entities;
using Colossal.Mathematics;
using Game.Common;
using Game.Net;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// The city's public roads as a network of sections (edges) that meet at nodes, read from the game's net entities.
    /// </summary>
    /// <remarks>
    /// Road edges and nodes carry <see cref="Road"/>; tracks, paths, power lines and pipes do not. Roads owned by a
    /// building or another object (<see cref="Owner"/>), such as the lanes of a parking lot, are left out, so drives
    /// keep to the streets. Start sections are weighted by the game's road density (<see cref="RoadActivity"/>). Only
    /// called while a shot is planned.
    /// </remarks>
    internal sealed class RoadNetwork : IRoadNetwork
    {
        /// <summary>An entity's version occupies the upper half of a section or node number.</summary>
        private const int VersionShift = 32;

        private readonly EntityManager m_EntityManager;
        private readonly EntityQuery m_Roads;

        // Reused between picks; grows to the number of road sections once.
        private readonly List<double> m_RunningWeights = new List<double>();

        /// <summary>
        /// Creates the network.
        /// </summary>
        /// <param name="entityManager">The entity manager of the game world.</param>
        /// <param name="roads">
        /// A query for the road edges to start a drive on, with <see cref="Edge"/>, <see cref="Curve"/> and
        /// <see cref="Road"/>, without owned, temporary and deleted ones.
        /// </param>
        public RoadNetwork(EntityManager entityManager, EntityQuery roads)
        {
            m_EntityManager = entityManager;
            m_Roads = roads;
        }

        /// <inheritdoc />
        public bool HasRoads() => !m_Roads.IsEmptyIgnoreFilter;

        /// <inheritdoc />
        public void PickRoads(IRandomSource random, int count, List<RoadSection> roads)
        {
            roads.Clear();

            // Reads every road section once per shot, not per frame; the temporary arrays are freed right away.
            using NativeArray<Entity> edges = m_Roads.ToEntityArray(Allocator.Temp);
            using NativeArray<Curve> curves = m_Roads.ToComponentDataArray<Curve>(Allocator.Temp);
            m_RunningWeights.Clear();
            double total = 0d;
            for (int i = 0; i < edges.Length; i++)
            {
                total += RoadActivity.StartWeight(curves[i].m_Length, GetPeoplePerMeter(edges[i]));
                m_RunningWeights.Add(total);
            }

            for (int i = 0; i < count; i++)
            {
                int index = WeightedSelection.SelectIndexFromRunningTotals(m_RunningWeights, random.NextFraction());
                if (index < 0)
                {
                    return;
                }

                roads.Add(ToSection(edges[index]));
            }
        }

        /// <inheritdoc />
        public void GetRoadsAt(long node, List<RoadSection> roads)
        {
            roads.Clear();
            Entity nodeEntity = ToEntity(node);
            if (!m_EntityManager.Exists(nodeEntity) || !m_EntityManager.HasBuffer<ConnectedEdge>(nodeEntity))
            {
                return;
            }

            DynamicBuffer<ConnectedEdge> connected =
                m_EntityManager.GetBuffer<ConnectedEdge>(nodeEntity, isReadOnly: true);
            for (int i = 0; i < connected.Length; i++)
            {
                Entity edge = connected[i].m_Edge;
                if (IsPublicRoad(edge))
                {
                    roads.Add(ToSection(edge));
                }
            }
        }

        private static long ToNumber(Entity entity) => ((long)entity.Version << VersionShift) | (uint)entity.Index;

        private static Entity ToEntity(long number) =>
            new Entity { Index = (int)(number & uint.MaxValue), Version = (int)(number >> VersionShift) };

        private static System.Numerics.Vector3 ToVector(float3 value) =>
            new System.Numerics.Vector3(value.x, value.y, value.z);

        /// <summary>
        /// The same conditions as the query that start sections are picked from; nodes also list tracks and paths that
        /// end at them.
        /// </summary>
        private bool IsPublicRoad(Entity edge) =>
            m_EntityManager.Exists(edge)
            && m_EntityManager.HasComponent<Road>(edge)
            && m_EntityManager.HasComponent<Edge>(edge)
            && m_EntityManager.HasComponent<Curve>(edge)
            && !m_EntityManager.HasComponent<Owner>(edge)
            && !m_EntityManager.HasComponent<Temp>(edge)
            && !m_EntityManager.HasComponent<Deleted>(edge);

        /// <summary>
        /// Only roads that can be zoned have a density; highways and other roads without zoning count as quiet.
        /// </summary>
        private float GetPeoplePerMeter(Entity edge) =>
            m_EntityManager.TryGetComponent(edge, out Density density) ? density.m_Density : 0f;

        /// <summary>
        /// The curve of an edge runs from its start node to its end node.
        /// </summary>
        private RoadSection ToSection(Entity edge)
        {
            Edge ends = m_EntityManager.GetComponentData<Edge>(edge);
            Bezier4x3 bezier = m_EntityManager.GetComponentData<Curve>(edge).m_Bezier;
            var curve = new CubicBezier(ToVector(bezier.a), ToVector(bezier.b), ToVector(bezier.c), ToVector(bezier.d));
            return new RoadSection(ToNumber(edge), ToNumber(ends.m_Start), ToNumber(ends.m_End), curve);
        }
    }
}
