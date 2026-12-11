using CinematicScreensaver.Core.Screensaver;
using CinematicScreensaver.Core.Screensaver.Shots;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using ObjectTransform = Game.Objects.Transform;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Picks a random building of the city as the subject of a shot, each building with the same probability.
    /// </summary>
    internal sealed class BuildingTargetSource : IShotTargetSource
    {
        private readonly EntityManager m_EntityManager;
        private readonly EntityQuery m_Buildings;

        /// <summary>
        /// Creates the source.
        /// </summary>
        /// <param name="entityManager">The entity manager of the game world.</param>
        /// <param name="buildings">
        /// A query for the buildings to pick from, with their transform and prefab reference.
        /// </param>
        public BuildingTargetSource(EntityManager entityManager, EntityQuery buildings)
        {
            m_EntityManager = entityManager;
            m_Buildings = buildings;
        }

        /// <inheritdoc />
        public bool HasTargets() => !m_Buildings.IsEmptyIgnoreFilter;

        /// <inheritdoc />
        public bool TryPickTarget(IRandomSource random, out ShotTarget target)
        {
            // Allocates a temporary list once per shot, not per frame.
            using NativeArray<Entity> buildings = m_Buildings.ToEntityArray(Allocator.Temp);
            if (buildings.Length == 0)
            {
                target = default;
                return false;
            }

            Entity building = buildings[random.NextIndex(buildings.Length)];
            float3 position = m_EntityManager.GetComponentData<ObjectTransform>(building).m_Position;
            float3 size = GetSize(building);
            target = new ShotTarget(
                new System.Numerics.Vector3(position.x, position.y, position.z),
                size.y,
                math.max(size.x, size.z));
            return true;
        }

        /// <summary>
        /// The size of a building is a property of its prefab. A building without geometry data is treated as a point,
        /// which the shots frame like a small house.
        /// </summary>
        private float3 GetSize(Entity building)
        {
            Entity prefab = m_EntityManager.GetComponentData<PrefabRef>(building).m_Prefab;
            return m_EntityManager.HasComponent<ObjectGeometryData>(prefab)
                ? m_EntityManager.GetComponentData<ObjectGeometryData>(prefab).m_Size
                : float3.zero;
        }
    }
}
