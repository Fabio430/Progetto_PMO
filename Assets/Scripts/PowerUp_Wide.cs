using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp_Wide : PowerUp
{
    protected override void ApplyEffect()
    {
        Paddle paddle = FindObjectOfType<Paddle>();
        
        if (paddle != null)
        {
            paddle.PickPowerUp(PowerUpType.Expand);
        }
    }
}
