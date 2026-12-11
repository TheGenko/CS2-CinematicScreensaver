using System;
using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class RoadRoutePlannerTests
    {
        private const long Crossing = 0;
        private const long West = 1;
        private const long East = 2;
        private const long North = 3;
        private const long South = 4;

        private static readonly Vector3 s_Crossing = Vector3.Zero;
        private static readonly Vector3 s_West = new Vector3(-100f, 0f, 0f);
        private static readonly Vector3 s_East = new Vector3(100f, 0f, 0f);
        private static readonly Vector3 s_North = new Vector3(0f, 0f, 100f);
        private static readonly Vector3 s_South = new Vector3(0f, 0f, -100f);

        private static readonly RoadSection s_FromWest = Road.Straight(10, West, s_West, Crossing, s_Crossing);
        private static readonly RoadSection s_ToEast = Road.Straight(11, Crossing, s_Crossing, East, s_East);
        private static readonly RoadSection s_ToNorth = Road.Straight(12, Crossing, s_Crossing, North, s_North);
        private static readonly RoadSection s_ToSouth = Road.Straight(13, Crossing, s_Crossing, South, s_South);

        private static readonly FlatGround s_Ground = new FlatGround(0f);

        [Fact]
        public void Plan_GoesStraightAheadAtACrossingMostOfTheTime()
        {
            var roads = new ScriptedRoads(s_FromWest, s_ToNorth, s_ToEast, s_ToSouth);

            // Leaves from the start node, then takes the straightest road.
            RoutePath route = Plan(roads, 150f, 0f, 0f);

            Assert.Equal(200f, route.LengthMeters, 2);
            ShotAssert.Equal(s_East, route.PointAt(route.LengthMeters));
        }

        [Fact]
        public void Plan_OtherwiseTurnsIntoARandomRoad()
        {
            var roads = new ScriptedRoads(s_FromWest, s_ToEast, s_ToNorth, s_ToSouth);

            // Not straight ahead; the middle of the three roads that lead on.
            RoutePath route = Plan(roads, 150f, 0f, RoadRoutePlanner.StraightAheadShare + 0.1f, 0.5f);

            ShotAssert.Equal(s_North, route.PointAt(route.LengthMeters));
        }

        [Fact]
        public void Plan_DrivesAlongTheStartRoadInEitherDirection()
        {
            var roads = new ScriptedRoads(s_ToEast);

            RoutePath route = Plan(roads, 50f, 0.9f);

            ShotAssert.Equal(s_East, route.PointAt(0f));
            ShotAssert.Equal(s_Crossing, route.PointAt(route.LengthMeters));
        }

        [Fact]
        public void Plan_StopsAtTheLengthAskedFor()
        {
            ScriptedRoads roads = Road.AlongZ(sections: 20, sectionLengthMeters: 100f);

            RoutePath route = Plan(roads, 250f, 0f);

            Assert.Equal(300f, route.LengthMeters, 2);
        }

        [Fact]
        public void Plan_KeepsTheLongestRouteWhenNoneIsLongEnough()
        {
            ScriptedRoads roads = Road.AlongZ(sections: 3, sectionLengthMeters: 100f).PickingInOrder(2, 0);

            // From section 2 the road ends after 100 m, from section 0 after 300 m.
            RoutePath route = Plan(roads, 1000f, 0f);

            Assert.Equal(300f, route.LengthMeters, 2);
            Assert.Equal(RoadRoutePlanner.PlanAttempts, roads.PickCount);
        }

        [Fact]
        public void Plan_NeverTurnsBackOrTakesARoadTwice()
        {
            var roads = new ScriptedRoads(s_FromWest);

            RoutePath route = Plan(roads, 1000f, 0f);

            Assert.Equal(100f, route.LengthMeters, 2);
        }

        [Fact]
        public void Plan_LeavesOutTurnsSharperThanTheLimit()
        {
            // Back towards the west at a shallow angle: a turn of about 150°.
            RoadSection hairpin = Road.Straight(14, Crossing, s_Crossing, 5, new Vector3(-100f, 0f, 60f));
            var roads = new ScriptedRoads(s_FromWest, hairpin);

            RoutePath route = Plan(roads, 1000f, 0f);

            Assert.Equal(100f, route.LengthMeters, 2);
        }

        [Fact]
        public void Plan_LeavesOutRoadsInTunnels()
        {
            var roads = new ScriptedRoads(s_FromWest, s_ToEast, s_ToNorth);
            var hillToTheEast = new GroundFunction((x, z) => x > 10f ? 50f : 0f);

            RoutePath route = Plan(roads, 150f, hillToTheEast, 0f, 0f);

            ShotAssert.Equal(s_North, route.PointAt(route.LengthMeters));
        }

        [Fact]
        public void Plan_DrawsAnotherStartForAStartRoadInATunnel()
        {
            var roads = new ScriptedRoads(s_ToEast, s_ToNorth).PickingInOrder(0, 1);
            var hillToTheEast = new GroundFunction((x, z) => x > 10f ? 50f : 0f);

            RoutePath route = Plan(roads, 50f, hillToTheEast, 0f);

            ShotAssert.Equal(s_North, route.PointAt(route.LengthMeters));
        }

        [Fact]
        public void Plan_IgnoresRoadsThatDoNotEndAtTheCrossing()
        {
            RoadSection passingBy = Road.Straight(15, 6, new Vector3(-50f, 0f, 50f), 7, new Vector3(50f, 0f, 50f));
            var roads = new ScriptedRoads(s_FromWest).WithExtraConnection(Crossing, passingBy);

            RoutePath route = Plan(roads, 1000f, 0f);

            Assert.Equal(100f, route.LengthMeters, 2);
        }

        [Fact]
        public void Plan_StartsFromEitherEndOfTheStartRoad()
        {
            var road = new ScriptedRoads(s_ToEast);

            // A fraction of one half or more starts from the end node, against the direction of the curve.
            RoutePath fromStart = Plan(road, 50f, 0f);
            RoutePath fromEnd = Plan(road, 50f, 0.9f);

            ShotAssert.Equal(s_Crossing, fromStart.PointAt(0f));
            ShotAssert.Equal(s_East, fromEnd.PointAt(0f));
            ShotAssert.Equal(s_Crossing, fromEnd.PointAt(fromEnd.LengthMeters));
        }

        [Fact]
        public void Plan_LeavesTheLoopOfAnInterchangeBeforeItTurnsTooFar()
        {
            const float Radius = 50f;
            const int Sections = 8;
            float arcLength = 2f * (float)Math.PI * Radius / Sections;

            RoutePath route = Plan(Loop(Radius, Sections), 1000f, 0f);

            // Three eighths of the circle turn 135°; a fourth would bring the turn to 180°.
            Assert.InRange(route.LengthMeters, (3f * arcLength) - 1f, (3f * arcLength) + 1f);
        }

        [Fact]
        public void Plan_DoesNotTurnTheSameWayTwiceWithinTheWindow()
        {
            var crossingB = new Vector3(0f, 0f, 100f);
            var roads = new ScriptedRoads(
                s_FromWest,
                Road.Straight(12, Crossing, s_Crossing, North, crossingB),
                Road.Straight(14, North, crossingB, 5, new Vector3(-100f, 0f, 100f)));

            RoutePath route = Plan(roads, 1000f, 0f);

            ShotAssert.Equal(crossingB, route.PointAt(route.LengthMeters));
        }

        [Fact]
        public void Plan_TurnsLeftThenRight()
        {
            var crossingB = new Vector3(0f, 0f, 100f);
            var end = new Vector3(100f, 0f, 100f);
            var roads = new ScriptedRoads(
                s_FromWest,
                Road.Straight(12, Crossing, s_Crossing, North, crossingB),
                Road.Straight(14, North, crossingB, 5, end));

            RoutePath route = Plan(roads, 1000f, 0f);

            ShotAssert.Equal(end, route.PointAt(route.LengthMeters));
        }

        [Fact]
        public void Plan_FailsWithoutRoads()
        {
            var planner = new RoadRoutePlanner(new ScriptedRoads(), s_Ground, new SequenceRandom(0f));

            Assert.False(planner.HasRoads());
            Assert.False(planner.TryPlan(100f, out RoutePath? route));
            Assert.Null(route);
        }

        [Fact]
        public void Plan_FailsWhenEveryRoadIsInATunnel()
        {
            var planner = new RoadRoutePlanner(new ScriptedRoads(s_ToEast), new FlatGround(50f), new SequenceRandom(0f));

            Assert.False(planner.TryPlan(100f, out _));
        }

        /// <summary>
        /// A circle of road sections, driven clockwise from the origin heading north, like the loop of a cloverleaf.
        /// </summary>
        private static ScriptedRoads Loop(float radius, int sections)
        {
            var center = new Vector3(radius, 0f, 0f);
            double step = 2d * Math.PI / sections;
            float handle = (float)(4d / 3d * Math.Tan(step / 4d) * radius);
            var roads = new RoadSection[sections];
            for (int i = 0; i < sections; i++)
            {
                double from = Math.PI - (i * step);
                double to = from - step;
                Vector3 start = center + (radius * new Vector3((float)Math.Cos(from), 0f, (float)Math.Sin(from)));
                Vector3 end = center + (radius * new Vector3((float)Math.Cos(to), 0f, (float)Math.Sin(to)));
                var startTangent = new Vector3((float)Math.Sin(from), 0f, (float)-Math.Cos(from));
                var endTangent = new Vector3((float)Math.Sin(to), 0f, (float)-Math.Cos(to));
                var curve = new CubicBezier(start, start + (handle * startTangent), end - (handle * endTangent), end);
                roads[i] = new RoadSection(100 + i, i, (i + 1) % sections, curve);
            }

            return new ScriptedRoads(roads);
        }

        private static RoutePath Plan(ScriptedRoads roads, float minLength, params float[] fractions) =>
            Plan(roads, minLength, s_Ground, fractions);

        private static RoutePath Plan(ScriptedRoads roads, float minLength, IGroundHeightProbe ground, params float[] fractions)
        {
            var planner = new RoadRoutePlanner(roads, ground, new SequenceRandom(fractions));

            Assert.True(planner.TryPlan(minLength, out RoutePath? route));
            Assert.NotNull(route);
            return route!;
        }
    }
}
