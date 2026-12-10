using Juego3D;
using NUnit.Framework;

namespace Juego3D.Tests
{
    public class GameStateTests
    {
        [Test]
        public void CollectingEveryCoinEndsTheGame()
        {
            var state = new GameState(3);

            Assert.IsFalse(state.AddCoin(), "The first coin must not end the game.");
            Assert.IsFalse(state.AddCoin(), "The second coin must not end the game.");
            Assert.IsTrue(state.AddCoin(), "The last coin must end the game.");
            Assert.AreEqual(3, state.CollectedCoins);
            Assert.IsTrue(state.IsGameOver);
        }

        [Test]
        public void CollectingAfterVictoryDoesNotChangeTheScore()
        {
            var state = new GameState(1);
            Assert.IsTrue(state.AddCoin());

            Assert.IsFalse(state.AddCoin(), "A coin collected after victory must be ignored.");
            Assert.AreEqual(1, state.CollectedCoins);
        }

        [Test]
        public void EmptyGameDoesNotProduceAVictory()
        {
            var state = new GameState(0);

            Assert.IsFalse(state.AddCoin());
            Assert.IsFalse(state.IsGameOver);
        }
    }
}
