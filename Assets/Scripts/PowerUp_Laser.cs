using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp_Laser : PowerUp
{
    protected override void ApplyEffect()
    {
        Paddle paddle = FindObjectOfType<Paddle>();
        if (paddle != null)
        {
            // Switch State
            paddle.PickPowerUp(PowerUpType.Laser);
        }
    }
}
