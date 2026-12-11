using CinematicScreensaver.Core.Screensaver;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver
{
    public class UserInputFrameTests
    {
        private static readonly UserInputFrame s_None = new UserInputFrame(false, false, false, false);
        private static readonly UserInputFrame s_Escape = new UserInputFrame(true, false, false, false);
        private static readonly UserInputFrame s_Key = new UserInputFrame(false, true, false, false);
        private static readonly UserInputFrame s_Mouse = new UserInputFrame(false, false, true, false);
        private static readonly UserInputFrame s_Gamepad = new UserInputFrame(false, false, false, true);

        [Theory]
        [InlineData(ScreensaverExitInput.EscapeOnly)]
        [InlineData(ScreensaverExitInput.Keyboard)]
        [InlineData(ScreensaverExitInput.Mouse)]
        [InlineData(ScreensaverExitInput.Everything)]
        public void Escape_AlwaysEnds_NothingNeverEnds(ScreensaverExitInput exitInput)
        {
            Assert.True(s_Escape.EndsScreensaver(exitInput));
            Assert.False(s_None.EndsScreensaver(exitInput));
        }

        [Fact]
        public void EscapeOnly_IgnoresEverythingElse()
        {
            Assert.False(s_Key.EndsScreensaver(ScreensaverExitInput.EscapeOnly));
            Assert.False(s_Mouse.EndsScreensaver(ScreensaverExitInput.EscapeOnly));
            Assert.False(s_Gamepad.EndsScreensaver(ScreensaverExitInput.EscapeOnly));
        }

        [Fact]
        public void Keyboard_EndsOnKeysOnly()
        {
            Assert.True(s_Key.EndsScreensaver(ScreensaverExitInput.Keyboard));
            Assert.False(s_Mouse.EndsScreensaver(ScreensaverExitInput.Keyboard));
            Assert.False(s_Gamepad.EndsScreensaver(ScreensaverExitInput.Keyboard));
        }

        [Fact]
        public void Mouse_EndsOnTheMouseOnly()
        {
            Assert.True(s_Mouse.EndsScreensaver(ScreensaverExitInput.Mouse));
            Assert.False(s_Key.EndsScreensaver(ScreensaverExitInput.Mouse));
            Assert.False(s_Gamepad.EndsScreensaver(ScreensaverExitInput.Mouse));
        }

        [Fact]
        public void Everything_EndsOnAnyDevice()
        {
            Assert.True(s_Key.EndsScreensaver(ScreensaverExitInput.Everything));
            Assert.True(s_Mouse.EndsScreensaver(ScreensaverExitInput.Everything));
            Assert.True(s_Gamepad.EndsScreensaver(ScreensaverExitInput.Everything));
        }
    }
}
