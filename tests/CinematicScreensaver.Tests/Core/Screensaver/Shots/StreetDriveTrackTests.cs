using System;
using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class StreetDriveTrackTests
    {
        [Fact]
        public void TryCreate_StopsTheLookAheadShortOfTheRouteEnd()
        {
            StreetDriveTrack track = Create(new RoutePath(new[] { Vector3.Zero, new Vector3(0f, 0f, 200f) }));

            Assert.Equal(200f - StreetDriveTrack.LookAheadMeters, track.LengthMeters, 3);
        }

        [Fact]
        public void TryCreate_FailsForARouteShorterThanTheLookAhead()
        {
            var route = new RoutePath(new[] { Vector3.Zero, new Vector3(0f, 0f, StreetDriveTrack.LookAheadMeters) });

            Assert.False(StreetDriveTrack.TryCreate(route, out StreetDriveTrack? track));
            Assert.Null(track);
        }

        [Fact]
        public void Sample_FollowsAStraightRoad()
        {
            StreetDriveTrack track = Create(new RoutePath(new[] { new Vector3(0f, 5f, 0f), new Vector3(300f, 5f, 0f) }));

            track.Sample(101f, out Vector3 position, out float heading, out float slope);

            ShotAssert.Equal(new Vector3(101f, 5f, 0f), position);
            Assert.Equal(90f, heading, 3);
            Assert.Equal(0f, slope, 3);
        }

        [Fact]
        public void Sample_StaysNearTheCrossingAtACornerAndTurnsWithTheRoad()
        {
            StreetDriveTrack track = Create(new RoutePath(new[]
            {
                new Vector3(-200f, 0f, 0f), Vector3.Zero, new Vector3(0f, 0f, 300f),
            }));

            track.Sample(200f, out Vector3 atCorner, out float headingAtCorner, out _);
            track.Sample(0f, out _, out float headingBefore, out _);
            track.Sample(300f, out _, out float headingAfter, out _);

            Assert.InRange(atCorner.Length(), 0f, 8f);
            Assert.Equal(90f, headingBefore, 1);
            Assert.Equal(0f, ExponentialSmoothing.HeadingDifference(0f, headingAfter), 1);
            Assert.InRange(headingAtCorner, 1f, 89f);
        }

        [Fact]
        public void Sample_TurnsThroughSouthWithoutAJump()
        {
            // West, then south: the view turns from 270° through 225° to 180°.
            StreetDriveTrack track = Create(new RoutePath(new[]
            {
                new Vector3(200f, 0f, 0f), Vector3.Zero, new Vector3(0f, 0f, -300f),
            }));

            track.Sample(0f, out _, out float previous, out _);
            for (float distance = 1f; distance < track.LengthMeters; distance += 1f)
            {
                track.Sample(distance, out _, out float heading, out _);
                Assert.InRange(Math.Abs(ExponentialSmoothing.HeadingDifference(previous, heading)), 0f, 5f);
                previous = heading;
            }
        }

        [Fact]
        public void GetTurnPerMeter_IsZeroOnAStraightRoadAndPositiveInABend()
        {
            StreetDriveTrack straight = Create(new RoutePath(new[] { Vector3.Zero, new Vector3(0f, 0f, 300f) }));
            StreetDriveTrack corner = Create(new RoutePath(new[]
            {
                new Vector3(-200f, 0f, 0f), Vector3.Zero, new Vector3(0f, 0f, 300f),
            }));

            Assert.All(straight.GetTurnPerMeter(), turn => Assert.Equal(0f, turn, 4));
            Assert.True(corner.GetTurnPerMeter()[100] > 0.5f);
        }

        private static StreetDriveTrack Create(RoutePath route)
        {
            Assert.True(StreetDriveTrack.TryCreate(route, out StreetDriveTrack? track));
            return track!;
        }
    }
}
