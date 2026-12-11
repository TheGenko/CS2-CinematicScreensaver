using CinematicScreensaver.Core.Screensaver;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver
{
    public class MouseMovementDetectorTests
    {
        private const float Frame = 1f / 60f;

        [Fact]
        public void SensorJitter_IsIgnored()
        {
            var detector = new MouseMovementDetector();

            for (int frame = 0; frame < 600; frame++)
            {
                Assert.False(detector.AddMovement(0.5f, Frame));
            }
        }

        [Fact]
        public void SingleJolt_IsIgnored()
        {
            var detector = new MouseMovementDetector();

            Assert.False(detector.AddMovement(MouseMovementDetector.ThresholdPixels / 2f, Frame));
            for (int frame = 0; frame < 60; frame++)
            {
                Assert.False(detector.AddMovement(0f, Frame));
            }
        }

        [Fact]
        public void DeliberateMovement_IsDetectedWithinAFewFrames()
        {
            var detector = new MouseMovementDetector();

            bool isDetected = false;
            for (int frame = 0; frame < 5 && !isDetected; frame++)
            {
                isDetected = detector.AddMovement(10f, Frame);
            }

            Assert.True(isDetected);
        }

        [Fact]
        public void LargeMovement_IsDetectedAtOnce()
        {
            var detector = new MouseMovementDetector();

            Assert.True(detector.AddMovement(MouseMovementDetector.ThresholdPixels, Frame));
        }

        [Fact]
        public void Reset_ForgetsPastMovement()
        {
            var detector = new MouseMovementDetector();
            detector.AddMovement(MouseMovementDetector.ThresholdPixels - 1f, 0f);

            detector.Reset();

            Assert.False(detector.AddMovement(2f, 0f));
        }
    }
}
