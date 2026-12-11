using CinematicScreensaver.Core.Screensaver;
using CinematicScreensaver.Core.Screensaver.Shots;
using Colossal.Entities;
using Game.Vehicles;
using Unity.Collections;
using Unity.Entities;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Picks a random vehicle or citizen that is out in the city as the subject of a follow shot.
    /// </summary>
    /// <remarks>
    /// The query decides what is out in the city; whether a subject is underground or moving is decided by the shot
    /// factory.
    /// </remarks>
    internal sealed class EntitySubjectSource : IFollowSubjectSource
    {
        /// <summary>
        /// How many entities are drawn at most to find a lead vehicle. Trains count each car as a vehicle, so a city
        /// with long trains needs a few draws.
        /// </summary>
        private const int MaxLeadVehicleDraws = 16;

        private readonly EntityManager m_EntityManager;
        private readonly ParkingGarageLocator m_Garages;
        private readonly EntityQuery m_Subjects;
        private readonly bool m_IsLeadVehicleRequired;

        private EntitySubjectSource(EntityManager entityManager, EntityQuery subjects, bool isLeadVehicleRequired)
        {
            m_EntityManager = entityManager;
            m_Garages = new ParkingGarageLocator(entityManager);
            m_Subjects = subjects;
            m_IsLeadVehicleRequired = isLeadVehicleRequired;
        }

        /// <summary>
        /// Creates a source of vehicles in which each train, or truck with a trailer, counts once.
        /// </summary>
        /// <param name="entityManager">The entity manager of the game world.</param>
        /// <param name="vehicles">A query for the vehicles driving in the city.</param>
        /// <returns>The source.</returns>
        public static EntitySubjectSource ForVehicles(EntityManager entityManager, EntityQuery vehicles) =>
            new EntitySubjectSource(entityManager, vehicles, isLeadVehicleRequired: true);

        /// <summary>
        /// Creates a source of citizens.
        /// </summary>
        /// <param name="entityManager">The entity manager of the game world.</param>
        /// <param name="citizens">A query for the citizens walking in the city.</param>
        /// <returns>The source.</returns>
        public static EntitySubjectSource ForCitizens(EntityManager entityManager, EntityQuery citizens) =>
            new EntitySubjectSource(entityManager, citizens, isLeadVehicleRequired: false);

        /// <inheritdoc />
        public bool HasSubjects() => !m_Subjects.IsEmptyIgnoreFilter;

        /// <inheritdoc />
        public bool TryPickSubject(IRandomSource random, out IFollowSubject? subject)
        {
            subject = null;

            // Allocates a temporary list once per pick, not per frame.
            using NativeArray<Entity> entities = m_Subjects.ToEntityArray(Allocator.Temp);
            if (entities.Length == 0)
            {
                return false;
            }

            // Drawing again until a lead vehicle comes up keeps every train as likely as every car.
            int draws = m_IsLeadVehicleRequired ? MaxLeadVehicleDraws : 1;
            for (int draw = 0; draw < draws; draw++)
            {
                Entity entity = entities[random.NextIndex(entities.Length)];
                if (!m_IsLeadVehicleRequired || IsLeadVehicle(entity))
                {
                    subject = new EntitySubject(m_EntityManager, m_Garages, entity);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The cars of a train and the trailer of a truck point to the vehicle that leads them; the leader points to
        /// itself. Single vehicles have no such link.
        /// </summary>
        private bool IsLeadVehicle(Entity vehicle) =>
            !m_EntityManager.TryGetComponent(vehicle, out Controller controller) || controller.m_Controller == vehicle;
    }
}
