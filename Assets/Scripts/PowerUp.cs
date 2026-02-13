using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 'abstract' means you cannot put this script directly on an object.
// You must create a child script (like WidePowerUp) to use it.
public abstract class PowerUp : MonoBehaviour
{
    [SerializeField] private PowerUpType type;
    [SerializeField] private float fallSpeed = 3f;

    public PowerUpType Type => type;

    private void Update()
    {
        // Basic Falling Logic (Shared by all powerups)
        // Space.World forces it to fall towards the Earth, no matter how it's rotated
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime, Space.World);

        // Destroy if it falls off screen
        if (transform.position.y < -9f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Paddle paddle = other.GetComponent<Paddle>();

        if (paddle != null)
        {
            ApplyEffect();
            Destroy(gameObject);
        }
        // If 'collision' is a Laser, we do nothing
    }

    // When this object leaves the game (Destroyed by player or falling), unlock the manager
    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.IsPowerUpFalling = false;
        }
    }

    // The Abstract Method
    // This forces every child script to invent its own version of this function.
    protected abstract void ApplyEffect();
}
