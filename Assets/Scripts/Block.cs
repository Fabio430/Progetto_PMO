using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] protected int points = 10;

    protected BlockData data;

    private bool isDestroyed = false;

    public virtual void SetData(BlockData newData)
    {
        data = newData;

        // 1. Update Points from the Data file
        points = data.scoreValue;

        // 2. Update Visuals
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = data.sprite;
        sr.color = data.color;
    } 

    protected virtual void Start()
    {
        // Tell the manager to add 1 to the count
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterBlock();
        }
    }

    // 'virtual' allows child classes (like HardBlock) to change how this function works
    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        // We check if this object have the Ball script attached
        Ball ball = collision.gameObject.GetComponent<Ball>();

        if (ball != null)
        {
            OnHit();
        }
    }

    // This is the function children will Override
    public virtual void OnHit()
    {
        // If we are already dead, ignore this hit
        if (isDestroyed) return;

        // Check for indestructible
        if (data.isUnbreakable)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(AudioManager.Instance.BrickHit);
            
            return;
        }
        else
        {
            isDestroyed = true;

            if (GameManager.Instance != null)
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.BrickDestroy);

                GameManager.Instance.AddScore(points);

                // Tell the manager one block is gone
                GameManager.Instance.BlockDestroyed();

                // Only try to spawn if this specific block type allows it
                if (data.canDropPowerUp)
                {
                    GameManager.Instance.TrySpawnPowerUp(transform.position);
                }
            }

            // Destroy the block
            Destroy(gameObject);
        }
    }
}
