using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp_Disruption : PowerUp
{
    protected override void ApplyEffect()
    {
        // Reset the paddle state
        Paddle paddle = FindObjectOfType<Paddle>();
        if (paddle != null)
        {
            paddle.PickPowerUp(PowerUpType.Disruption); 
            // In Paddle.cs, "Disruption" basically act like "ResetToDefault"
            // because this is an instant effect, not a persistent state.
            paddle.ResetToDefault(); 
        }

        // Find the current ball to clone
        Ball originalBall = FindObjectOfType<Ball>();
        
        if (originalBall != null)
        {
            // Force the original to launch if it's currently stuck (Catch Power-up)
            if (originalBall.isAttached)
            {
                originalBall.Launch();
            }

            // Spawn 2 new balls
            SpawnClone(originalBall);
            SpawnClone(originalBall);
        }
    }

    private void SpawnClone(Ball original)
    {
        // Instantiate the copy
        GameObject newBallObj = Instantiate(original.gameObject, original.transform.position, Quaternion.identity);
        Ball newBall = newBallObj.GetComponent<Ball>();

        float speed = original.CurrentSpeed;

        float randomX = Random.Range(-0.5f, 0.5f);
        Vector2 direction = new Vector2(randomX, 1).normalized;

        // Launch immediately
        // By setting isBallMoving = true here, we bypass the 'Start()' reset logic above.
        newBall.ManualLaunch(direction * speed);
    }
}
