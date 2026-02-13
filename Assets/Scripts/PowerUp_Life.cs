using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp_Life : PowerUp
{
    protected override void ApplyEffect()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddLife();
        }
    }
}
