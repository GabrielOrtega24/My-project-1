using System.Collections;
using Juego3D;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Juego3D.Tests
{
    /// <summary>
    /// End to end check of the built scenarios: the player really collects the coins, the gateway
    /// really unlocks and the score really survives the transition to the second scenario.
    /// </summary>
    public class GameFlowTests
    {
        private const int FixedStepsPerCoin = 4;

        [TearDown]
        public void TearDown()
        {
            if (GameManager.Instance != null)
            {
                Object.Destroy(GameManager.Instance.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator FirstScenarioLocksTheGatewayUntilEveryCoinIsCollected()
        {
            SceneManager.LoadScene("Escenario1");
            yield return null;
            yield return null;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Coin[] coins = Object.FindObjectsByType<Coin>(FindObjectsSortMode.None);

            Assert.IsNotNull(player, "Escenario1 must contain the player.");
            Assert.AreEqual(SceneBuilderCoins, coins.Length, "Escenario1 must contain exactly its coins.");
            Assert.IsNotNull(GameManager.Instance, "Escenario1 must contain the GameManager.");
            Assert.AreEqual(10, GameManager.Instance.TotalCoins);
            Assert.AreEqual(0, GameManager.Instance.CollectedCoins);
            Assert.IsFalse(LevelController.Instance.IsCleared, "The gateway must start locked.");

            GameObject barrier = GameObject.Find("Acceso bloqueado");
            Assert.IsNotNull(barrier, "The locked gateway barrier must exist.");
            Assert.IsTrue(barrier.activeSelf, "The barrier must block the gateway at the start.");

            for (int i = 0; i < coins.Length; i++)
            {
                yield return Collect(coins[i], player);
                Assert.AreEqual(i + 1, GameManager.Instance.CollectedCoins, "Each coin must raise the counter.");
            }

            Assert.IsTrue(LevelController.Instance.IsCleared, "Collecting every coin must clear the scenario.");
            Assert.IsFalse(barrier.activeSelf, "Clearing the scenario must remove the barrier.");
            Assert.IsNotNull(Object.FindAnyObjectByType<Portal>(), "Escenario1 must contain the gateway.");
        }

        [UnityTest]
        public IEnumerator ScoreAndTimerSurviveTheTransitionToTheSecondScenario()
        {
            SceneManager.LoadScene("Escenario1");
            yield return null;
            yield return null;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Coin[] firstCoins = Object.FindObjectsByType<Coin>(FindObjectsSortMode.None);

            foreach (Coin coin in firstCoins)
            {
                yield return Collect(coin, player);
            }

            int carried = GameManager.Instance.CollectedCoins;
            Assert.AreEqual(5, carried);

            SceneManager.LoadScene("Escenario2");
            yield return null;
            yield return null;

            Coin[] secondCoins = Object.FindObjectsByType<Coin>(FindObjectsSortMode.None);

            Assert.AreEqual(SceneBuilderCoins, secondCoins.Length, "Escenario2 must contain exactly its coins.");
            Assert.AreEqual(carried, GameManager.Instance.CollectedCoins, "The score must survive the scene change.");
            Assert.IsNotNull(GameObject.FindGameObjectWithTag("Player"), "The player must exist in the second scenario.");

            GameObject secondPlayer = GameObject.FindGameObjectWithTag("Player");

            foreach (Coin coin in secondCoins)
            {
                yield return Collect(coin, secondPlayer);
            }

            Assert.IsTrue(GameManager.Instance.IsGameOver, "The last coin must end the game.");
            Assert.AreEqual(10, GameManager.Instance.CollectedCoins);
        }

        private const int SceneBuilderCoins = 5;

        private static IEnumerator Collect(Coin coin, GameObject player)
        {
            var body = player.GetComponent<Rigidbody>();
            body.linearVelocity = Vector3.zero;
            body.position = coin.transform.position + Vector3.up * 0.5f;

            for (int step = 0; step < FixedStepsPerCoin; step++)
            {
                yield return new WaitForFixedUpdate();
            }
        }
    }
}
