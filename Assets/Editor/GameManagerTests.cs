using NUnit.Framework;
using UnityEngine;

public class GameManagerTests
{
    // TEST 1: Verify Score Increment
    [Test]
    public void Test_ScoreIncrement()
    {
        // 1. Setup
        GameObject go = new GameObject("GM_Test_Score");
        GameManager gm = go.AddComponent<GameManager>();

        // 2. Initial Check
        Assert.AreEqual(0, gm.Score, "Score should start at 0");

        // 3. Action
        gm.AddScore(100);

        // 4. Final Check
        Assert.AreEqual(100, gm.Score, "Score should be 100 after addition");

        // 5. Cleanup
        Object.DestroyImmediate(go);
    }

    // TEST 2: Verify Game Reset
    [Test]
    public void Test_GameReset()
    {
        // 1. Setup
        GameObject go = new GameObject("GM_Test_Reset");
        GameManager gm = go.AddComponent<GameManager>();

        // 2. Modify State (Simulate gameplay)
        gm.AddScore(500);
        
        // Verify state before reset
        Assert.AreEqual(500, gm.Score, "Score should be 500 before reset");

        // 3. Action: RESET
        gm.ResetGame();

        // 4. Verification: Score must be 0 again
        Assert.AreEqual(0, gm.Score, "Score should reset to 0");
        
        // Verification: Lives must be default (3)
        Assert.AreEqual(3, gm.Lives, "Lives should reset to default (3)");

        // 5. Cleanup
        Object.DestroyImmediate(go);
    }
}
