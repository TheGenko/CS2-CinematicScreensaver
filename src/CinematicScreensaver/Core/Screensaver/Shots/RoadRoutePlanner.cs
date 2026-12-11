using System;
using System.Collections.Generic;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Plans a drive through the road network: from a randomly chosen road section, mostly in a busy part of the city,
    /// from crossing to crossing, the way a driver exploring the city would.
    /// </summary>
    /// <remarks>
    /// <para>
    /// At each crossing the drive mostly goes as straight as possible, otherwise into a random road, also against the
    /// traffic of a one-way road. It never turns back, never takes a road twice, never turns sharper than
    /// <see cref="MaxTurnDegrees"/> and never more than <see cref="MaxTurnWithinWindowDegrees"/> within
    /// <see cref="TurnWindowMeters"/>, which leaves out interchange loops and circling a block. Roads in tunnels are
    /// left out.
    /// </para>
    /// <para>
    /// A drive ends early at a dead end or where no road qualifies. Several starts are tried; the first drive that is
    /// long enough, otherwise the longest, is kept.
    /// </para>
    /// </remarks>
    public sealed class RoadRoutePlanner
    {
        /// <summary>How many start sections are tried for one route at most.</summary>
        public const int PlanAttempts = 8;

        /// <summary>The most road sections one route is made of, which bounds the work for very long routes.</summary>
        public const int MaxSections = 256;

        /// <summary>The largest distance between two points of the route along a road section, in meters.</summary>
        public const float SampleSpacingMeters = 5f;

        /// <summary>The most points taken from one road section, which bounds the work for very long sections.</summary>
        public const int MaxSamplesPerSection = 64;

        /// <summary>
        /// The sharpest turn the route takes at a crossing, in degrees from straight ahead. Allows right-angled turns
        /// and leaves out hairpins and turns back into a road that merges at an acute angle.
        /// </summary>
        public const float MaxTurnDegrees = 100f;

        /// <summary>The length of road over which the turns of the route are added up, in meters.</summary>
        public const float TurnWindowMeters = 300f;

        /// <summary>
        /// The most the route may turn in one direction within <see cref="TurnWindowMeters"/>, in degrees. One right
        /// angle followed by a bend is fine; two right angles the same way, or a loop, are not.
        /// </summary>
        public const float MaxTurnWithinWindowDegrees = 150f;

        /// <summary>The share of crossings at which the route goes on as straight as possible.</summary>
        public const float StraightAheadShare = 0.6f;

        /// <summary>Where along a road section it is checked for being underground, as curve parameters.</summary>
        private static readonly float[] s_UndergroundSamples = { 0f, 0.25f, 0.5f, 0.75f, 1f };

        private readonly IRoadNetwork m_Network;
        private readonly IGroundHeightProbe m_Ground;
        private readonly IRandomSource m_Random;

        // Reused between plans; a route is planned once per shot, not per frame. For each point of the route, its
        // distance from the start and how far the route has turned up to it (clockwise positive).
        private readonly List<RoadSection> m_Starts = new List<RoadSection>();
        private readonly List<RoadSection> m_Connections = new List<RoadSection>();
        private readonly List<Vector3> m_Points = new List<Vector3>();
        private readonly List<float> m_Distances = new List<float>();
        private readonly List<float> m_Turns = new List<float>();
        private readonly HashSet<long> m_Visited = new HashSet<long>();

        /// <summary>
        /// Creates the planner.
        /// </summary>
        /// <param name="network">The roads to drive along.</param>
        /// <param name="ground">Tells which roads are in tunnels.</param>
        /// <param name="random">The random source for the start and the turns.</param>
        public RoadRoutePlanner(IRoadNetwork network, IGroundHeightProbe ground, IRandomSource random)
        {
            m_Network = network ?? throw new ArgumentNullException(nameof(network));
            m_Ground = ground ?? throw new ArgumentNullException(nameof(ground));
            m_Random = random ?? throw new ArgumentNullException(nameof(random));
        }

        /// <summary>
        /// Returns whether the city has roads to plan a route on.
        /// </summary>
        /// <returns><c>true</c> if <see cref="TryPlan"/> may succeed.</returns>
        public bool HasRoads() => m_Network.HasRoads();

        /// <summary>
        /// Plans a route along the roads.
        /// </summary>
        /// <param name="minLengthMeters">How long the route should be at least.</param>
        /// <param name="route">The route; may be shorter than asked if no start leads far enough.</param>
        /// <returns><c>false</c> if no route could be planned at all, e.g. because every road picked was in a tunnel.</returns>
        public bool TryPlan(float minLengthMeters, out RoutePath? route)
        {
            route = null;
            float bestLength = 0f;
            m_Network.PickRoads(m_Random, PlanAttempts, m_Starts);
            foreach (RoadSection start in m_Starts)
            {
                if (IsUnderground(start.Curve))
                {
                    continue;
                }

                float length = Drive(start, minLengthMeters);
                if (length > bestLength)
                {
                    route = new RoutePath(m_Points);
                    bestLength = length;
                }

                if (bestLength >= minLengthMeters)
                {
                    break;
                }
            }

            return route != null;
        }

        /// <summary>
        /// Drives from a start section, in a random direction along it, until the route is long enough or cannot go on.
        /// </summary>
        /// <returns>The length of the route in <see cref="m_Points"/>.</returns>
        private float Drive(RoadSection start, float minLengthMeters)
        {
            m_Points.Clear();
            m_Distances.Clear();
            m_Turns.Clear();
            m_Visited.Clear();

            long startNode = m_Random.NextSign() > 0f ? start.StartNode : start.EndNode;
            start.TryLeaveFrom(startNode, out CubicBezier curve, out long node);

            m_Visited.Add(start.Id);
            Append(curve);

            for (int section = 1; section < MaxSections && Length < minLengthMeters; section++)
            {
                if (!TryChooseNext(node, curve.EndDirection, out RoadSection next))
                {
                    break;
                }

                next.TryLeaveFrom(node, out curve, out node);
                m_Visited.Add(next.Id);
                Append(curve);
            }

            return Length;
        }

        private float Length => m_Distances.Count > 0 ? m_Distances[m_Distances.Count - 1] : 0f;

        /// <summary>
        /// Adds the points of a curve to the route; the first point is left out when it continues the route, since it
        /// is the node the previous curve ended at.
        /// </summary>
        private void Append(in CubicBezier curve)
        {
            int pieces = (int)Math.Ceiling(curve.ControlPolygonLengthMeters / SampleSpacingMeters);
            pieces = Math.Min(Math.Max(pieces, 1), MaxSamplesPerSection);
            for (int i = m_Points.Count == 0 ? 0 : 1; i <= pieces; i++)
            {
                AddPoint(curve.Position(i / (float)pieces));
            }
        }

        private void AddPoint(Vector3 point)
        {
            int count = m_Points.Count;
            if (count == 0)
            {
                m_Points.Add(point);
                m_Distances.Add(0f);
                m_Turns.Add(0f);
                return;
            }

            Vector3 last = m_Points[count - 1];
            float step = Vector3.Distance(last, point);
            if (step < RoutePath.MinPointSpacingMeters)
            {
                return;
            }

            // The turn at the previous point: between the piece that led to it and the piece that leaves it.
            float turn = m_Turns[count - 1];
            if (count >= 2)
            {
                float arriving = CameraGeometry.HeadingOf(last - m_Points[count - 2]);
                float leaving = CameraGeometry.HeadingOf(point - last);
                turn += ExponentialSmoothing.HeadingDifference(arriving, leaving);
            }

            m_Points.Add(point);
            m_Distances.Add(m_Distances[count - 1] + step);
            m_Turns.Add(turn);
        }

        private void RemovePointsFrom(int index)
        {
            int count = m_Points.Count - index;
            m_Points.RemoveRange(index, count);
            m_Distances.RemoveRange(index, count);
            m_Turns.RemoveRange(index, count);
        }

        private bool TryChooseNext(long node, Vector3 arrivalDirection, out RoadSection next)
        {
            m_Network.GetRoadsAt(node, m_Connections);
            float arrivalHeading = CameraGeometry.HeadingOf(arrivalDirection);

            // Sections that do not qualify are removed in place, so the remaining list holds the candidates.
            int straightest = -1;
            float smallestTurn = float.MaxValue;
            for (int i = m_Connections.Count - 1; i >= 0; i--)
            {
                float turn = TurnInto(m_Connections[i], node, arrivalHeading);
                if (turn > MaxTurnDegrees)
                {
                    m_Connections.RemoveAt(i);
                    if (straightest > i)
                    {
                        straightest--;
                    }

                    continue;
                }

                if (turn < smallestTurn)
                {
                    smallestTurn = turn;
                    straightest = i;
                }
            }

            if (m_Connections.Count == 0)
            {
                next = default;
                return false;
            }

            next = m_Random.NextFraction() < StraightAheadShare
                ? m_Connections[straightest]
                : m_Connections[m_Random.NextIndex(m_Connections.Count)];
            return true;
        }

        /// <summary>
        /// Returns how sharply the route turns at a node into a section, or <see cref="float.MaxValue"/> if it may not
        /// take the section at all.
        /// </summary>
        private float TurnInto(in RoadSection candidate, long node, float arrivalHeading)
        {
            if (m_Visited.Contains(candidate.Id)
                || !candidate.TryLeaveFrom(node, out CubicBezier curve, out _)
                || IsUnderground(curve))
            {
                return float.MaxValue;
            }

            float turn = Math.Abs(ExponentialSmoothing.HeadingDifference(
                arrivalHeading, CameraGeometry.HeadingOf(curve.StartDirection)));
            return turn <= MaxTurnDegrees && KeepsTurnWithinWindow(curve) ? turn : float.MaxValue;
        }

        /// <summary>
        /// Tries the curve on the route and takes it off again; returns whether the route then never turns too far
        /// within <see cref="TurnWindowMeters"/>.
        /// </summary>
        private bool KeepsTurnWithinWindow(in CubicBezier curve)
        {
            int firstNew = m_Points.Count;
            Append(curve);

            bool isWithin = true;
            for (int i = firstNew; i < m_Points.Count && isWithin; i++)
            {
                float windowStart = m_Distances[i] - TurnWindowMeters;
                for (int j = i - 1; j >= 0 && m_Distances[j] >= windowStart; j--)
                {
                    if (Math.Abs(m_Turns[i] - m_Turns[j]) > MaxTurnWithinWindowDegrees)
                    {
                        isWithin = false;
                        break;
                    }
                }
            }

            RemovePointsFrom(firstNew);
            return isWithin;
        }

        private bool IsUnderground(in CubicBezier curve)
        {
            foreach (float t in s_UndergroundSamples)
            {
                if (UndergroundCheck.IsUnderground(m_Ground, curve.Position(t)))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
