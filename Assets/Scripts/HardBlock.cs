using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HardBlock : Block 
{
    private int hitsRemaining; 

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public override void SetData(BlockData newData)
    {
        // 1. Run the parent setup (Sets color, points, sprite)
        base.SetData(newData);

        // 2. Set the HP from the data
        hitsRemaining = data.maxHits;
    }

    public override void OnHit()
    {
        hitsRemaining--;

        if (hitsRemaining > 0)
        {
            // It just darken the color slightly.
            sr.color = new Color(
                sr.color.r * 0.7f, // Reduce Red by 30%
                sr.color.g * 0.7f, // Reduce Green
                sr.color.b * 0.7f, // Reduce Blue
                sr.color.a         // Keep Alpha same
            );
            
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(AudioManager.Instance.BrickHit);
        }
        else
        {
            // It is dead. Run the standard Block logic (Score, Drop, Destroy)
            base.OnHit(); 
        }
    }
}
