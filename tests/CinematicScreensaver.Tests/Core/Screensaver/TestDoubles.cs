using System.Collections.Generic;
using System.Numerics;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Screensaver;
using CinematicScreensaver.Core.Screensaver.Shots;

namespace CinematicScreensaver.Tests.Core.Screensaver
{
    /// <summary>Returns the given fractions in order and starts over when they are used up.</summary>
    internal sealed class SequenceRandom : IRandomSource
    {
        private readonly float[] m_Fractions;
        private int m_Next;

        public SequenceRandom(params float[] fractions)
        {
            m_Fractions = fractions.Length > 0 ? fractions : new[] { 0f };
        }

        public float NextFraction()
        {
            float fraction = m_Fractions[m_Next];
            m_Next = (m_Next + 1) % m_Fractions.Length;
            return fraction;
        }
    }

    /// <summary>Ground at the same height everywhere.</summary>
    internal sealed class FlatGround : IGroundHeightProbe
    {
        public FlatGround(float height)
        {
            Height = height;
        }

        public float Height { get; }

        public float GetGroundHeight(float x, float z) => Height;
    }

    /// <summary>Nothing built anywhere.</summary>
    internal sealed class NoObstacles : IObstacleHeightProbe
    {
        public static readonly NoObstacles Instance = new NoObstacles();

        public bool TryGetHighestTop(Vector3 from, Vector3 to, float radiusMeters, out float topHeight)
        {
            topHeight = 0f;
            return false;
        }
    }

    /// <summary>A single tower, standing at a point, that counts when a path passes within the radius.</summary>
    internal sealed class Tower : IObstacleHeightProbe
    {
        private readonly Vector2 m_Position;

        public Tower(float x, float z, float topHeight)
        {
            m_Position = new Vector2(x, z);
            TopHeight = topHeight;
        }

        public float TopHeight { get; }

        public bool TryGetHighestTop(Vector3 from, Vector3 to, float radiusMeters, out float topHeight)
        {
            topHeight = TopHeight;
            return DistanceToSegment(m_Position, new Vector2(from.X, from.Z), new Vector2(to.X, to.Z)) <= radiusMeters;
        }

        private static float DistanceToSegment(Vector2 point, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lengthSquared = ab.LengthSquared();
            float t = lengthSquared > 0f ? Vector2.Dot(point - a, ab) / lengthSquared : 0f;
            t = t < 0f ? 0f : t > 1f ? 1f : t;
            return Vector2.Distance(point, a + (ab * t));
        }
    }

    /// <summary>Answers every query with the next of the given tops, where <c>null</c> means nothing built.</summary>
    internal sealed class SequenceObstacles : IObstacleHeightProbe
    {
        private readonly float?[] m_Tops;
        private int m_Next;

        public SequenceObstacles(params float?[] tops)
        {
            m_Tops = tops;
        }

        public int QueryCount { get; private set; }

        public bool TryGetHighestTop(Vector3 from, Vector3 to, float radiusMeters, out float topHeight)
        {
            QueryCount++;
            float? top = m_Tops[m_Next];
            m_Next = (m_Next + 1) % m_Tops.Length;
            topHeight = top.GetValueOrDefault();
            return top.HasValue;
        }
    }

    /// <summary>Buildings standing as axis-aligned boxes; a view is blocked where it touches one.</summary>
    internal sealed class BuildingBoxes : ISightLineProbe
    {
        public static readonly BuildingBoxes None = new BuildingBoxes();

        private readonly (Vector3 Min, Vector3 Max)[] m_Boxes;

        public BuildingBoxes(params (Vector3 Min, Vector3 Max)[] boxes)
        {
            m_Boxes = boxes;
        }

        public int QueryCount { get; private set; }

        public bool IsBlocked(Vector3 from, Vector3 to)
        {
            QueryCount++;
            foreach ((Vector3 min, Vector3 max) in m_Boxes)
            {
                if (AxisAlignedBox.IntersectsSegment(min, max, from, to))
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Every view is blocked.</summary>
    internal sealed class BlockedSight : ISightLineProbe
    {
        public static readonly BlockedSight Instance = new BlockedSight();

        public bool IsBlocked(Vector3 from, Vector3 to) => true;
    }

    internal static class Clearance
    {
        /// <summary>Flat ground and nothing built.</summary>
        public static PathClearance OverGround(float groundHeight) =>
            new PathClearance(new FlatGround(groundHeight), NoObstacles.Instance);
    }

    /// <summary>Always offers the same target, or none.</summary>
    internal sealed class FixedTargets : IShotTargetSource
    {
        private readonly ShotTarget? m_Target;

        public FixedTargets(ShotTarget? target)
        {
            m_Target = target;
        }

        public bool HasTargets() => m_Target.HasValue;

        public bool TryPickTarget(IRandomSource random, out ShotTarget target)
        {
            target = m_Target.GetValueOrDefault();
            return m_Target.HasValue;
        }
    }

    /// <summary>A moving subject whose state the test sets, or that has disappeared.</summary>
    internal sealed class ScriptedSubject : IFollowSubject
    {
        public ScriptedSubject(SubjectState state)
        {
            State = state;
        }

        public SubjectState State { get; set; }

        public bool IsGone { get; set; }

        public static ScriptedSubject At(Vector3 basePosition, float headingDegrees = 0f, float sizeMeters = 5f, float speed = 10f) =>
            new ScriptedSubject(Subject.State(basePosition, headingDegrees, sizeMeters, speed));

        public bool TryGetState(out SubjectState state)
        {
            state = State;
            return !IsGone;
        }
    }

    internal static class Subject
    {
        /// <summary>A subject whose center is one meter above its base.</summary>
        public static SubjectState State(Vector3 basePosition, float headingDegrees = 0f, float sizeMeters = 5f, float speed = 10f) =>
            new SubjectState(basePosition, basePosition + new Vector3(0f, 1f, 0f), headingDegrees, sizeMeters, speed);
    }

    /// <summary>Offers the given subjects in order, then nothing.</summary>
    internal sealed class SubjectSequence : IFollowSubjectSource
    {
        private readonly IFollowSubject[] m_Subjects;
        private int m_Next;

        public SubjectSequence(params IFollowSubject[] subjects)
        {
            m_Subjects = subjects;
        }

        public int PickCount { get; private set; }

        public bool HasSubjects() => m_Next < m_Subjects.Length;

        public bool TryPickSubject(IRandomSource random, out IFollowSubject? subject)
        {
            PickCount++;
            subject = m_Next < m_Subjects.Length ? m_Subjects[m_Next++] : null;
            return subject != null;
        }
    }

    internal sealed class FixedSimulation : ISimulationState
    {
        public static readonly FixedSimulation Running = new FixedSimulation(isPaused: false);

        public static readonly FixedSimulation Paused = new FixedSimulation(isPaused: true);

        private FixedSimulation(bool isPaused)
        {
            IsPaused = isPaused;
        }

        public bool IsPaused { get; }
    }

    /// <summary>A shot that stands still and counts how often it was created.</summary>
    internal sealed class StubShotFactory : IShotFactory
    {
        public StubShotFactory(ShotType type, bool isAvailable = true, bool canCreate = true)
        {
            Type = type;
            Available = isAvailable;
            CanCreate = canCreate;
        }

        public ShotType Type { get; }

        public bool Available { get; set; }

        public bool CanCreate { get; set; }

        public float WeightFactor { get; set; } = WeightedSelection.NeutralWeightFactor;

        public int CreateCount { get; private set; }

        public ShotRequest LastRequest { get; private set; }

        public bool IsAvailable(in ShotRequest request) => Available;

        public float GetWeightFactor(in ShotRequest request) => WeightFactor;

        public bool TryCreate(in ShotRequest request, out IShot? shot)
        {
            CreateCount++;
            LastRequest = request;
            shot = CanCreate ? new FlyoverShot(Vector3.Zero, Vector3.Zero, 0f, 0f, request.DurationSeconds) : null;
            return CanCreate;
        }
    }

    /// <summary>Records the calls of the screensaver flow and answers them as configured.</summary>
    internal sealed class RecordingHost : IScreensaverHost
    {
        public List<string> Calls { get; } = new List<string>();

        public bool IsSettled { get; set; } = true;

        public bool CanStartShot { get; set; } = true;

        public float ShotDurationSeconds { get; set; } = 10f;

        public void HideInterface() => Calls.Add(nameof(HideInterface));

        public void TakeOverCamera() => Calls.Add(nameof(TakeOverCamera));

        public bool IsCameraSettled() => IsSettled;

        public bool TryStartNextShot(out float durationSeconds)
        {
            Calls.Add(nameof(TryStartNextShot));
            durationSeconds = ShotDurationSeconds;
            return CanStartShot;
        }

        public void ReleaseCamera() => Calls.Add(nameof(ReleaseCamera));

        public void RestoreInterface() => Calls.Add(nameof(RestoreInterface));

        public void RestoreWorldOverlay() => Calls.Add(nameof(RestoreWorldOverlay));
    }

    internal static class ShotTypeSettings
    {
        public static ShotTypeSetting[] Of(params (ShotType Type, bool IsEnabled, int Weight)[] settings)
        {
            var result = new ShotTypeSetting[settings.Length];
            for (int i = 0; i < settings.Length; i++)
            {
                result[i] = new ShotTypeSetting(settings[i].Type, settings[i].IsEnabled, settings[i].Weight);
            }

            return result;
        }
    }

    /// <summary>Ground whose height is given by a function of the position.</summary>
    internal sealed class GroundFunction : IGroundHeightProbe
    {
        private readonly System.Func<float, float, float> m_Height;

        public GroundFunction(System.Func<float, float, float> height)
        {
            m_Height = height;
        }

        public float GetGroundHeight(float x, float z) => m_Height(x, z);
    }

    /// <summary>
    /// A fixed set of road sections. Start sections are picked in the given order, starting over at the end; nodes list
    /// every section that ends at them plus any extra connections.
    /// </summary>
    internal sealed class ScriptedRoads : IRoadNetwork
    {
        private readonly RoadSection[] m_Sections;
        private readonly List<(long Node, RoadSection Section)> m_ExtraConnections = new List<(long, RoadSection)>();
        private int[] m_PickOrder;
        private int m_NextPick;

        public ScriptedRoads(params RoadSection[] sections)
        {
            m_Sections = sections;
            m_PickOrder = new[] { 0 };
        }

        public int PickCount { get; private set; }

        /// <summary>Sets which sections, by position in the list, are picked as start sections.</summary>
        public ScriptedRoads PickingInOrder(params int[] indexes)
        {
            m_PickOrder = indexes;
            return this;
        }

        /// <summary>Lists a section at a node it does not end at, e.g. one the node lies in the middle of.</summary>
        public ScriptedRoads WithExtraConnection(long node, RoadSection section)
        {
            m_ExtraConnections.Add((node, section));
            return this;
        }

        public bool HasRoads() => m_Sections.Length > 0;

        public void PickRoads(IRandomSource random, int count, List<RoadSection> roads)
        {
            roads.Clear();
            for (int i = 0; i < count && m_Sections.Length > 0; i++)
            {
                PickCount++;
                roads.Add(m_Sections[m_PickOrder[m_NextPick]]);
                m_NextPick = (m_NextPick + 1) % m_PickOrder.Length;
            }
        }

        public void GetRoadsAt(long node, List<RoadSection> roads)
        {
            roads.Clear();
            foreach (RoadSection section in m_Sections)
            {
                if (section.StartNode == node || section.EndNode == node)
                {
                    roads.Add(section);
                }
            }

            foreach ((long extraNode, RoadSection section) in m_ExtraConnections)
            {
                if (extraNode == node)
                {
                    roads.Add(section);
                }
            }
        }
    }

    internal static class Road
    {
        /// <summary>A straight road section between two nodes.</summary>
        public static RoadSection Straight(long id, long startNode, Vector3 start, long endNode, Vector3 end) =>
            new RoadSection(
                id,
                startNode,
                endNode,
                new CubicBezier(start, Vector3.Lerp(start, end, 1f / 3f), Vector3.Lerp(start, end, 2f / 3f), end));

        /// <summary>
        /// A road made of straight sections through the given points, in order. Section i runs from node i to node
        /// i + 1.
        /// </summary>
        public static ScriptedRoads Through(params Vector3[] points)
        {
            var roads = new RoadSection[points.Length - 1];
            for (int i = 0; i < roads.Length; i++)
            {
                roads[i] = Straight(i, i, points[i], i + 1, points[i + 1]);
            }

            return new ScriptedRoads(roads);
        }

        /// <summary>
        /// A straight road along +Z made of sections of equal length, starting at the origin. Section i runs from node
        /// i to node i + 1.
        /// </summary>
        public static ScriptedRoads AlongZ(int sections, float sectionLengthMeters, float height = 0f)
        {
            var roads = new RoadSection[sections];
            for (int i = 0; i < sections; i++)
            {
                roads[i] = Straight(
                    i,
                    i,
                    new Vector3(0f, height, i * sectionLengthMeters),
                    i + 1,
                    new Vector3(0f, height, (i + 1) * sectionLengthMeters));
            }

            return new ScriptedRoads(roads);
        }
    }
}
