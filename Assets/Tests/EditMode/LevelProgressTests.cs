using Juego3D;
using NUnit.Framework;

namespace Juego3D.Tests
{
    public class LevelProgressTests
    {
        [Test]
        public void ScenarioIsClearedOnlyByTheLastCoin()
        {
            var level = new LevelProgress(2);

            Assert.IsFalse(level.IsCleared, "A scenario with coins left must stay locked.");
            Assert.IsFalse(level.CollectCoin());
            Assert.IsTrue(level.CollectCoin(), "The last coin must clear the scenario.");
            Assert.IsTrue(level.IsCleared);
            Assert.AreEqual(0, level.RemainingCoins);
        }

        [Test]
        public void ExtraCoinsDoNotChangeTheClearedScenario()
        {
            var level = new LevelProgress(1);
            Assert.IsTrue(level.CollectCoin());

            Assert.IsFalse(level.CollectCoin());
            Assert.AreEqual(0, level.RemainingCoins);
        }
    }
}
