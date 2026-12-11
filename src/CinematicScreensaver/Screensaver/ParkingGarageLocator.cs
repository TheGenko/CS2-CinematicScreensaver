using Colossal.Entities;
using Colossal.Mathematics;
using Game.Buildings;
using Game.Common;
using Game.Net;
using Game.Prefabs;
using Unity.Entities;
using ParkingFacility = Game.Buildings.ParkingFacility;
using ParkingLane = Game.Net.ParkingLane;
using SubLane = Game.Net.SubLane;
using SubNet = Game.Net.SubNet;
using Transform = Game.Objects.Transform;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Tells whether a lane lies in a parking garage, where the building around a vehicle hides it.
    /// </summary>
    /// <remarks>
    /// A parking facility is a garage if it parks cars on garage lanes (its prefab or an upgrade provides garage
    /// capacity) or on parking spaces on floors above the ground. Surface parking lots have neither, so vehicles
    /// searching a space there stay worth following.
    /// </remarks>
    internal sealed class ParkingGarageLocator
    {
        /// <summary>
        /// How many levels of owners or sub-elements are followed at most between a lane and its building. Real chains
        /// are a few levels deep; the limit only guards against a malformed one.
        /// </summary>
        private const int MaxHierarchyDepth = 8;

        /// <summary>
        /// Height in meters above the building's base from which a parking space counts as on an upper floor: below a
        /// storey height of about 3 m, above the unevenness of a surface lot.
        /// </summary>
        private const float UpperFloorMinHeightMeters = 2.5f;

        /// <summary>Curve parameter of a lane's middle, where its height is read.</summary>
        private const float LaneMiddle = 0.5f;

        private readonly EntityManager m_EntityManager;

        /// <summary>
        /// Creates the locator.
        /// </summary>
        /// <param name="entityManager">The entity manager of the game world.</param>
        public ParkingGarageLocator(EntityManager entityManager)
        {
            m_EntityManager = entityManager;
        }

        /// <summary>
        /// Tells whether the lane belongs to a parking garage, including its driveways and ramps.
        /// </summary>
        /// <param name="lane">The lane a vehicle or citizen is on.</param>
        /// <returns><c>true</c> if the lane's building is a parking garage.</returns>
        public bool IsInParkingGarage(Entity lane)
        {
            Entity building = FindOutermostBuilding(lane);
            return building != Entity.Null
                && m_EntityManager.HasComponent<ParkingFacility>(building)
                && (HasGarageCapacity(building) || HasUpperFloorSpaces(building));
        }

        /// <summary>
        /// The game attributes parking to the outermost building that owns a lane, so lanes of an upgrade count for
        /// the main building.
        /// </summary>
        private Entity FindOutermostBuilding(Entity lane)
        {
            Entity building = Entity.Null;
            Entity current = lane;
            for (int depth = 0;
                depth < MaxHierarchyDepth && m_EntityManager.TryGetComponent(current, out Owner owner);
                depth++)
            {
                current = owner.m_Owner;
                if (m_EntityManager.HasComponent<Building>(current))
                {
                    building = current;
                }
            }

            return building;
        }

        private bool HasGarageCapacity(Entity building)
        {
            if (HasGarageMarkerCapacity(building))
            {
                return true;
            }

            if (!m_EntityManager.TryGetBuffer(building, isReadOnly: true, out DynamicBuffer<InstalledUpgrade> upgrades))
            {
                return false;
            }

            for (int i = 0; i < upgrades.Length; i++)
            {
                InstalledUpgrade upgrade = upgrades[i];
                if (!BuildingUtils.CheckOption(upgrade, BuildingOption.Inactive)
                    && HasGarageMarkerCapacity(upgrade.m_Upgrade))
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasGarageMarkerCapacity(Entity building) =>
            m_EntityManager.TryGetComponent(building, out PrefabRef prefabRef)
            && m_EntityManager.TryGetComponent(prefabRef.m_Prefab, out ParkingFacilityData parkingFacility)
            && parkingFacility.m_GarageMarkerCapacity > 0;

        /// <summary>
        /// Multi-storey car parks of the base game park cars on ordinary parking lanes, like surface lots, but on
        /// several floors. Their lanes are searched the way the game adds up a building's parking: its own lanes and
        /// those of its sub-nets and sub-objects.
        /// </summary>
        private bool HasUpperFloorSpaces(Entity building)
        {
            if (!m_EntityManager.TryGetComponent(building, out Transform transform))
            {
                return false;
            }

            float upperFloorHeight = transform.m_Position.y + UpperFloorMinHeightMeters;
            return HasSpacesAbove(building, upperFloorHeight, 0);
        }

        private bool HasSpacesAbove(Entity element, float height, int depth)
        {
            if (HasLaneSpacesAbove(element, height))
            {
                return true;
            }

            if (m_EntityManager.TryGetBuffer(element, isReadOnly: true, out DynamicBuffer<SubNet> subNets))
            {
                for (int i = 0; i < subNets.Length; i++)
                {
                    if (HasLaneSpacesAbove(subNets[i].m_SubNet, height))
                    {
                        return true;
                    }
                }
            }

            if (depth >= MaxHierarchyDepth
                || !m_EntityManager.TryGetBuffer(
                    element, isReadOnly: true, out DynamicBuffer<Game.Objects.SubObject> subObjects))
            {
                return false;
            }

            for (int i = 0; i < subObjects.Length; i++)
            {
                if (HasSpacesAbove(subObjects[i].m_SubObject, height, depth + 1))
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasLaneSpacesAbove(Entity owner, float height)
        {
            if (!m_EntityManager.TryGetBuffer(owner, isReadOnly: true, out DynamicBuffer<SubLane> lanes))
            {
                return false;
            }

            for (int i = 0; i < lanes.Length; i++)
            {
                Entity lane = lanes[i].m_SubLane;

                // Virtual parking lanes have no visible spaces; the game skips them when it counts a lot's spaces.
                if (m_EntityManager.TryGetComponent(lane, out ParkingLane parkingLane)
                    && (parkingLane.m_Flags & ParkingLaneFlags.VirtualLane) == 0
                    && m_EntityManager.TryGetComponent(lane, out Curve curve)
                    && MathUtils.Position(curve.m_Bezier, LaneMiddle).y > height)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
