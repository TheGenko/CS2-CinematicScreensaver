using CinematicScreensaver.Core.Screensaver.Shots;
using Colossal.Entities;
using Colossal.Mathematics;
using Game.Common;
using Game.Creatures;
using Game.Net;
using Game.Objects;
using Game.UI.InGame;
using Game.Vehicles;
using Unity.Entities;
using Unity.Mathematics;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// A vehicle or citizen of the city that a follow shot travels with.
    /// </summary>
    /// <remarks>
    /// The position is read like the game's own follow camera does: interpolated between simulation steps, so the
    /// camera moves smoothly at any frame rate, and resolved to the vehicle a citizen rides in. Read once per frame.
    /// </remarks>
    internal sealed class EntitySubject : IFollowSubject
    {
        private readonly EntityManager m_EntityManager;
        private readonly ParkingGarageLocator m_Garages;
        private readonly Entity m_Entity;

        // The subject stays on a lane for many frames, so the building lookup is only repeated when the lane changes.
        private Entity m_LastLane = Entity.Null;
        private bool m_IsLastLaneInGarage;

        /// <summary>
        /// Creates the subject.
        /// </summary>
        /// <param name="entityManager">The entity manager of the game world.</param>
        /// <param name="garages">Tells which lanes lie in a parking garage.</param>
        /// <param name="entity">The vehicle or citizen to follow.</param>
        public EntitySubject(EntityManager entityManager, ParkingGarageLocator garages, Entity entity)
        {
            m_EntityManager = entityManager;
            m_Garages = garages;
            m_Entity = entity;
        }

        /// <inheritdoc />
        public bool TryGetState(out SubjectState state)
        {
            state = default;
            if (!m_EntityManager.Exists(m_Entity) || m_EntityManager.HasComponent<Deleted>(m_Entity))
            {
                // A citizen who has arrived in a building, or a vehicle that has left the city, is removed.
                return false;
            }

            int elementIndex = -1;
            if (!SelectedInfoUISystem.TryGetPosition(
                    m_Entity,
                    m_EntityManager,
                    ref elementIndex,
                    out Entity location,
                    out float3 position,
                    out Bounds3 bounds,
                    out quaternion rotation,
                    reinterpolate: true)
                || !IsVisibleAt(location))
            {
                return false;
            }

            float3 forward = math.forward(rotation);
            float headingDegrees = math.degrees(math.atan2(forward.x, forward.z));
            float3 center = MathUtils.Center(bounds);
            float3 size = MathUtils.Size(bounds);
            float speed = m_EntityManager.TryGetComponent(location, out Moving moving)
                ? math.length(moving.m_Velocity)
                : 0f;

            state = new SubjectState(
                new System.Numerics.Vector3(position.x, position.y, position.z),
                new System.Numerics.Vector3(center.x, center.y, center.z),
                headingDegrees,
                math.cmax(size),
                speed);
            return true;
        }

        /// <summary>
        /// The game resolves a subject that is not out in the city to where it is: a citizen in a vehicle to that
        /// vehicle, which the shot keeps following, but a citizen inside a building or a vehicle in a depot to the
        /// building. A parked vehicle has reached its destination.
        /// </summary>
        private bool IsVisibleAt(Entity location)
        {
            if (location != m_Entity && !m_EntityManager.HasComponent<Vehicle>(location))
            {
                return false;
            }

            return !m_EntityManager.HasComponent<Unspawned>(location)
                && !m_EntityManager.HasComponent<ParkedCar>(location)
                && !m_EntityManager.HasComponent<ParkedTrain>(location)
                && !IsInsideBuilding(location);
        }

        /// <summary>
        /// Citizens entering a building walk along lanes inside it before they disappear, and cars in a parking garage
        /// drive along its ramps, hidden by walls and floors. Such a subject is as good as arrived. Surface parking lots
        /// are no garages, so a car searching a space there is still followed.
        /// </summary>
        private bool IsInsideBuilding(Entity location)
        {
            Entity lane;
            if (m_EntityManager.TryGetComponent(location, out HumanCurrentLane humanLane))
            {
                lane = humanLane.m_Lane;
            }
            else if (m_EntityManager.TryGetComponent(location, out CarCurrentLane carLane))
            {
                lane = carLane.m_Lane;
            }
            else
            {
                return false;
            }

            return IsInsideConnection(lane) || IsInParkingGarage(lane);
        }

        private bool IsInsideConnection(Entity lane) =>
            m_EntityManager.TryGetComponent(lane, out ConnectionLane connection)
            && (connection.m_Flags & ConnectionLaneFlags.Inside) != 0;

        private bool IsInParkingGarage(Entity lane)
        {
            if (lane != m_LastLane)
            {
                m_LastLane = lane;
                m_IsLastLaneInGarage = m_Garages.IsInParkingGarage(lane);
            }

            return m_IsLastLaneInGarage;
        }
    }
}
