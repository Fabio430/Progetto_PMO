using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp_Break : PowerUp
{
    protected override void ApplyEffect()
    {
        if (GameManager.Instance != null)
        {
            // Award a bonus
            GameManager.Instance.AddScore(10000);

            // Immediately skip the level
            GameManager.Instance.LevelComplete();
        }
    }
}
