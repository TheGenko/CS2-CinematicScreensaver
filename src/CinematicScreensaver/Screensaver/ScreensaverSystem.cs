using System;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Screensaver;
using CinematicScreensaver.Core.Screensaver.Shots;
using CinematicScreensaver.Settings;
using Colossal.Serialization.Entities;
using Game;
using Game.Buildings;
using Game.Common;
using Game.Creatures;
using Game.Net;
using Game.Objects;
using Game.Prefabs;
using Game.Rendering;
using Game.Simulation;
using Game.Tools;
using Game.Vehicles;
using Unity.Entities;
using ObjectTransform = Game.Objects.Transform;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Runs the screensaver: automatic camera shots across the city, started from the mod's panel and ended by the
    /// input the user has chosen.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The order of the steps is kept by a <see cref="ScreensaverFlow"/>; the steps themselves are carried out by a
    /// <see cref="ScreensaverSession"/>. This system connects both to the game's frame and life cycle: it starts the
    /// screensaver on request, feeds the user's input to the flow, and puts everything back at once when a save is
    /// loaded, the mod is unloaded or something fails.
    /// </para>
    /// <para>
    /// The system is created by the game's update system, so its dependencies cannot be passed to a constructor.
    /// <see cref="Initialize"/> must be called once right after creation.
    /// </para>
    /// </remarks>
    public sealed partial class ScreensaverSystem : GameSystemBase, IScreensaverState
    {
        private ScreensaverCamera? m_Camera;
        private ShotDirector? m_Director;
        private UserInputMonitor? m_InputMonitor;
        private SimulationSpeedShortcuts? m_SpeedShortcuts;
        private ModSettings? m_Settings;
        private ScreensaverSession? m_Session;
        private ScreensaverFlow? m_Flow;
        private bool m_IsStartRequested;
        private bool m_IsCityLoaded;

        /// <inheritdoc />
        public bool IsControllingCamera => m_Session?.IsControllingCamera ?? false;

        /// <summary>
        /// Connects the system to the user settings and to the system that hides the world overlay.
        /// </summary>
        /// <param name="settings">The settings that configure the shots.</param>
        /// <param name="worldOverlay">Hides names and icons drawn into the world while the screensaver runs.</param>
        /// <exception cref="InvalidOperationException">Thrown if the system has already been initialized.</exception>
        public void Initialize(ModSettings settings, WorldOverlaySystem worldOverlay)
        {
            if (m_Session != null)
            {
                throw new InvalidOperationException($"{nameof(ScreensaverSystem)} is already initialized.");
            }

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (worldOverlay == null)
            {
                throw new ArgumentNullException(nameof(worldOverlay));
            }

            m_Settings = settings;
            m_Session = new ScreensaverSession(
                settings,
                RequireCamera(),
                RequireDirector(),
                RequireInputMonitor(),
                worldOverlay);
            m_Flow = new ScreensaverFlow(m_Session);
        }

        /// <summary>
        /// Asks the screensaver to start with the next frame. Ignored if it cannot start, e.g. outside of a city.
        /// </summary>
        public void RequestStart()
        {
            if (!Enabled)
            {
                // The system turns itself off after an error (see OnUpdate); say so instead of ignoring the click.
                ModLog.Logger.Warn("The screensaver was disabled after an error and cannot start until the game is restarted.");
                return;
            }

            m_IsStartRequested = true;
        }

        /// <inheritdoc />
        protected override void OnCreate()
        {
            base.OnCreate();

            m_Camera = new ScreensaverCamera(
                World.GetOrCreateSystemManaged<CameraUpdateSystem>(), World.GetOrCreateSystemManaged<PhotoModeRenderSystem>());
            var simulationSystem = World.GetOrCreateSystemManaged<SimulationSystem>();
            m_SpeedShortcuts = new SimulationSpeedShortcuts(simulationSystem);
            m_InputMonitor = new UserInputMonitor(m_SpeedShortcuts);

            EntityQuery buildings = GetEntityQuery(
                ComponentType.ReadOnly<Building>(),
                ComponentType.ReadOnly<ObjectTransform>(),
                ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.Exclude<Temp>(),
                ComponentType.Exclude<Deleted>());
            var targets = new BuildingTargetSource(EntityManager, buildings);
            var ground = new GroundHeightProbe(
                World.GetOrCreateSystemManaged<TerrainSystem>(), World.GetOrCreateSystemManaged<WaterSystem>());
            var objectSearch = World.GetOrCreateSystemManaged<Game.Objects.SearchSystem>();
            var netSearch = World.GetOrCreateSystemManaged<Game.Net.SearchSystem>();
            var clearance = new PathClearance(ground, new ObstacleHeightProbe(objectSearch, netSearch));
            var obstaclesAboveRoads = new ObstacleHeightProbe(objectSearch, netSearch, includeBuildings: false);
            var sightLines = new BuildingSightLineProbe(objectSearch);
            var simulation = new SimulationState(simulationSystem);
            var random = new SystemRandomSource();

            // One factory per shot type.
            m_Director = new ShotDirector(
                new IShotFactory[]
                {
                    new FlyoverShotFactory(targets, clearance, random),
                    new OrbitShotFactory(targets, clearance, random),
                    new FollowShotFactory(
                        ShotType.FollowVehicle,
                        EntitySubjectSource.ForVehicles(EntityManager, CreateVehicleQuery()),
                        FollowProfile.Vehicle,
                        simulation,
                        clearance,
                        ground,
                        sightLines,
                        random),
                    new FollowShotFactory(
                        ShotType.FollowCitizen,
                        EntitySubjectSource.ForCitizens(EntityManager, CreateCitizenQuery()),
                        FollowProfile.Citizen,
                        simulation,
                        clearance,
                        ground,
                        sightLines,
                        random),
                    new StreetDriveShotFactory(
                        new RoadNetwork(EntityManager, CreateRoadQuery()), ground, obstaclesAboveRoads, random),
                },
                random);
        }

        /// <inheritdoc />
        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            base.OnGamePreload(purpose, mode);

            // The camera is about to be reset; never carry the screensaver over into another city or the main menu.
            m_IsCityLoaded = false;
            Abort();
        }

        /// <inheritdoc />
        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            m_IsCityLoaded = mode.IsGame();
        }

        /// <inheritdoc />
        protected override void OnUpdate()
        {
            if (m_Session == null || m_Flow == null || m_InputMonitor == null || m_SpeedShortcuts == null || m_Settings == null)
            {
                return;
            }

            try
            {
                UpdateScreensaver(m_Session, m_Flow, m_InputMonitor, m_SpeedShortcuts, m_Settings);
            }
            catch (Exception exception)
            {
                // A game update may have changed something this system relies on. Give the player their game back and
                // turn the feature off for this session instead of failing every frame.
                ModLog.Logger.Error(exception, "Screensaver failed and is disabled until the game is restarted.");
                Abort();
                Enabled = false;
            }
        }

        /// <inheritdoc />
        protected override void OnDestroy()
        {
            Abort();
            m_Session?.Dispose();
            m_Session = null;
            base.OnDestroy();
        }

        private void UpdateScreensaver(
            ScreensaverSession session,
            ScreensaverFlow flow,
            UserInputMonitor inputMonitor,
            SimulationSpeedShortcuts speedShortcuts,
            ModSettings settings)
        {
            if (m_IsStartRequested)
            {
                m_IsStartRequested = false;
                if (TryStart(session, flow))
                {
                    speedShortcuts.Bind();
                }
            }

            // Real time, so shots keep their pace whatever the simulation speed.
            float deltaSeconds = UnityEngine.Time.unscaledDeltaTime;
            if (flow.IsRunning)
            {
                speedShortcuts.Update();
                UserInputFrame input = inputMonitor.ReadFrame(deltaSeconds);
                flow.Update(deltaSeconds, input.EndsScreensaver(settings.ScreensaverExitInput));
            }

            session.Update(flow);
        }

        private bool TryStart(ScreensaverSession session, ScreensaverFlow flow)
        {
            if (!m_IsCityLoaded || flow.IsRunning || !session.CanStart())
            {
                ModLog.Logger.Warn("The screensaver cannot start now (no city loaded, already running, no shot type enabled, or photo mode is open).");
                return false;
            }

            ModLog.Logger.Info("Screensaver started.");
            return flow.Start(session.TransitionSeconds);
        }

        private void Abort()
        {
            if (m_Flow != null && m_Flow.IsRunning)
            {
                ModLog.Logger.Info("Screensaver stopped at once.");
            }

            m_IsStartRequested = false;
            m_Flow?.Reset();
            m_Session?.Abort();
        }

        /// <summary>
        /// Vehicles out in the city. Parked vehicles have reached their destination; vehicles in a depot or outside the
        /// map are not drawn (<see cref="Unspawned"/>).
        /// </summary>
        private EntityQuery CreateVehicleQuery() =>
            GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Vehicle>(), ComponentType.ReadOnly<ObjectTransform>() },
                None = new[]
                {
                    ComponentType.ReadOnly<ParkedCar>(),
                    ComponentType.ReadOnly<ParkedTrain>(),
                    ComponentType.ReadOnly<Unspawned>(),
                    ComponentType.ReadOnly<Deleted>(),
                    ComponentType.ReadOnly<Temp>(),
                },
            });

        /// <summary>
        /// Citizens walking in the city, residents and tourists alike. Citizens inside buildings or riding in a vehicle
        /// are not drawn (<see cref="Unspawned"/>).
        /// </summary>
        private EntityQuery CreateCitizenQuery() =>
            GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Human>(), ComponentType.ReadOnly<ObjectTransform>() },
                None = new[]
                {
                    ComponentType.ReadOnly<Unspawned>(),
                    ComponentType.ReadOnly<Deleted>(),
                    ComponentType.ReadOnly<Temp>(),
                },
            });

        /// <summary>
        /// Road sections of the public street network: no tracks or paths (they carry no <see cref="Road"/>) and no
        /// roads that belong to a building, such as the lanes of a parking lot (<see cref="Owner"/>).
        /// </summary>
        private EntityQuery CreateRoadQuery() =>
            GetEntityQuery(new EntityQueryDesc
            {
                All = new[]
                {
                    ComponentType.ReadOnly<Road>(),
                    ComponentType.ReadOnly<Edge>(),
                    ComponentType.ReadOnly<Curve>(),
                },
                None = new[]
                {
                    ComponentType.ReadOnly<Owner>(),
                    ComponentType.ReadOnly<Deleted>(),
                    ComponentType.ReadOnly<Temp>(),
                },
            });

        private ScreensaverCamera RequireCamera() =>
            m_Camera ?? throw new InvalidOperationException($"{nameof(ScreensaverSystem)} has not been created.");

        private ShotDirector RequireDirector() =>
            m_Director ?? throw new InvalidOperationException($"{nameof(ScreensaverSystem)} has not been created.");

        private UserInputMonitor RequireInputMonitor() =>
            m_InputMonitor ?? throw new InvalidOperationException($"{nameof(ScreensaverSystem)} has not been created.");
    }
}
