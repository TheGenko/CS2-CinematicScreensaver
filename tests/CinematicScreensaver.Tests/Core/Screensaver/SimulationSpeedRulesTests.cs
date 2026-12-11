using CinematicScreensaver.Core.Screensaver;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver
{
    public class SimulationSpeedRulesTests
    {
        [Theory]
        [InlineData(SimulationSpeedCommand.NormalSpeed, 1f)]
        [InlineData(SimulationSpeedCommand.DoubleSpeed, 2f)]
        [InlineData(SimulationSpeedCommand.QuadrupleSpeed, 4f)]
        public void SpeedKeys_SetTheirSpeed_AlsoWhilePaused(SimulationSpeedCommand command, float expected)
        {
            Assert.Equal(expected, SimulationSpeedRules.Apply(command, currentSpeed: 2f, speedBeforePause: 2f));
            Assert.Equal(expected, SimulationSpeedRules.Apply(command, currentSpeed: 0f, speedBeforePause: 2f));
        }

        [Fact]
        public void TogglePause_PausesAndResumesAtThePreviousSpeed()
        {
            Assert.Equal(0f, SimulationSpeedRules.Apply(SimulationSpeedCommand.TogglePause, 4f, 4f));
            Assert.Equal(4f, SimulationSpeedRules.Apply(SimulationSpeedCommand.TogglePause, 0f, 4f));
        }

        [Fact]
        public void TogglePause_ResumesAtNormalSpeedWithoutAPreviousSpeed()
        {
            Assert.Equal(1f, SimulationSpeedRules.Apply(SimulationSpeedCommand.TogglePause, 0f, 0f));
        }

        [Theory]
        [InlineData(0f, 1f)]
        [InlineData(1f, 2f)]
        [InlineData(2f, 4f)]
        [InlineData(4f, 0f)]
        public void SwitchSpeed_StepsUpThenPauses(float current, float expected)
        {
            Assert.Equal(expected, SimulationSpeedRules.Apply(SimulationSpeedCommand.SwitchSpeed, current, 2f));
        }
    }
}
