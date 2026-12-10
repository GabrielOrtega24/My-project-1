using Juego3D;
using NUnit.Framework;

namespace Juego3D.Tests
{
    public class HudFormatTests
    {
        [Test]
        public void ElapsedTimeIsFormattedAsMinutesAndSeconds()
        {
            Assert.AreEqual("00:00", HudController.FormatTime(0f));
            Assert.AreEqual("00:05", HudController.FormatTime(5f));
            Assert.AreEqual("01:05", HudController.FormatTime(65f));
            Assert.AreEqual("59:59", HudController.FormatTime(3599f));
        }

        [Test]
        public void NegativeTimeIsClampedToZero()
        {
            Assert.AreEqual("00:00", HudController.FormatTime(-3f));
        }
    }
}
