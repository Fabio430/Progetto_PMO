using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp_Slow : PowerUp
{
    protected override void ApplyEffect()
    {
        // Reset the Paddle
        Paddle paddle = FindObjectOfType<Paddle>();
        if (paddle != null)
        {
            // Picking up "Slow" cancels Wide/Laser/Catch power-up
            paddle.PickPowerUp(PowerUpType.Slow);
            paddle.ResetToDefault();
        }

        // Slow down all active balls
        Ball[] allBalls = FindObjectsOfType<Ball>();
        foreach (Ball ball in allBalls)
        {
            ball.ResetSpeed();
        }
    }
}
