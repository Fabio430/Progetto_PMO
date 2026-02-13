using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paddle : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float xLimit = 7.5f; // Stops paddle leaving screen

    [Header("Visuals")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite wideSprite;   
    [SerializeField] private Sprite laserSprite;

    [Header("Laser Settings")]
    [SerializeField] private GameObject laserPrefab;
    [SerializeField] private float fireRate = 0.3f; // Delay between shots
    [SerializeField] private float shootOffset = 0.6f; // How far apart the guns are

    private float lastShotTime;
    private SpriteRenderer sr;
    private BoxCollider2D boxCol;
    
    // Coroutine variable to handle overlapping power-ups cleanly
    private Coroutine buffCoroutine;

    private PowerUpType currentPowerUp = PowerUpType.None; // Default is none

    public PowerUpType CurrentPowerUp => currentPowerUp;

    private Ball attachedBall;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        boxCol = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        MovePaddle();

        // Shooting input
        if (currentPowerUp == PowerUpType.Laser)
        {
            // Use "Jump" (Space) or "Fire1" (Mouse/Ctrl)
            if (Input.GetButton("Jump") || Input.GetButton("Fire1"))
            {
                if (Time.time >= lastShotTime + fireRate)
                {
                    ShootLaser();
                    lastShotTime = Time.time;
                }
            }
        }
    }

    private void ShootLaser()
    {
        if (laserPrefab == null) return;

        // Spawn 2 bullets (Left and Right side of paddle)
        Vector3 leftGun = transform.position + new Vector3(-shootOffset, 0.4f, 0);
        Vector3 rightGun = transform.position + new Vector3(shootOffset, 0.4f, 0);

        Instantiate(laserPrefab, leftGun, Quaternion.identity);
        Instantiate(laserPrefab, rightGun, Quaternion.identity);
        
        if (AudioManager.Instance != null) 
            AudioManager.Instance.PlaySFX(AudioManager.Instance.LaserShoot, 0.7f); // Lower volume slightly
    }

    // PowerUp scripts calls this function
    public void PickPowerUp(PowerUpType newType)
    {
        // 1. If we are losing the Catch ability, force launch the ball
        if (currentPowerUp == PowerUpType.Catch && newType != PowerUpType.Catch)
        {
            Ball ball = FindObjectOfType<Ball>();
            if (ball != null && ball.isAttached)
            {
                // Force the ball to wake up and fly away
                ball.Launch();
            }
        }

        // If we already have a power-up, get rid of it first
        if (currentPowerUp != PowerUpType.None)
        {
            ResetToDefault();
        }

        // Apply the new one
        currentPowerUp = newType;

        switch (newType)
        {
            case PowerUpType.Expand:
                StartWide();
                break;
            
            case PowerUpType.Laser:
                sr.sprite = laserSprite;
                UpdateColliderSize();
                break;
        }
    }

    private void MovePaddle()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        float movementAmount = moveInput * speed * Time.deltaTime;
        float nextPosition = transform.position.x + movementAmount;

        // Get Standard Limits
        float halfWidth = boxCol.bounds.extents.x;
        float minX = -xLimit + halfWidth;
        float maxX = xLimit - halfWidth;

        // Check for passenger (the ball)
        // Also check 'isAttached' to ensure we clear the reference if the ball launches
        if (attachedBall != null)
        {
            if (attachedBall.isAttached)
            {
                // Get Ball Radius
                float ballRadius = attachedBall.GetComponent<CircleCollider2D>().bounds.extents.x;

                // Calculate Offset (World Pos - Paddle Pos)
                float ballOffset = attachedBall.transform.position.x - transform.position.x;

                // Calculate Protrusion
                
                // CASE 1: Ball is on the RIGHT
                if (ballOffset > 0)
                {
                    float ballRightEdge = ballOffset + ballRadius;
                    float protrusion = ballRightEdge - halfWidth;

                    // If it sticks out, pull the Right Limit (maxX) back
                    if (protrusion > 0)
                    {
                        maxX -= protrusion;
                    }
                }
                // CASE 2: Ball is on the LEFT
                else
                {
                    // Use Abs to get positive distance
                    float ballLeftEdge = Mathf.Abs(ballOffset) + ballRadius;
                    float protrusion = ballLeftEdge - halfWidth;

                    // If it sticks out, push the Left Limit (minX) forward
                    if (protrusion > 0)
                    {
                        minX += protrusion;
                    }
                }
            }
            else
            {
                // The ball launched.
                // Clear the reference so we can move freely again.
                attachedBall = null;
            }
        }

        // Apply the Clamped Position
        float clampedX = Mathf.Clamp(nextPosition, minX, maxX);
        transform.position = new Vector3(clampedX, transform.position.y, 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Ball ball = collision.gameObject.GetComponent<Ball>();

        if (ball != null)
        {
            // We check if the ball is vertically higher than the paddle's center.
            // We add a tiny offset (0.1f) to ensure it's definitely on the top surface.
            bool isHittingTop = ball.transform.position.y > (transform.position.y + 0.1f);

            // CASE 1: catch (Only if hitting the top)
            if (currentPowerUp == PowerUpType.Catch && isHittingTop)
            {
                attachedBall = ball; 
                
                ball.StickToPaddle(this);
                return;
            }

            // Normal bounce (Only if hitting the top)
            // We only want to override the angle if the player hits the ball properly.
            // If they hit the bottom/side, let Unity Physics handle the deflection naturally.
            if (isHittingTop)
            {
                Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();

                // Get the offset (Distance from center)
                float offset = collision.transform.position.x - transform.position.x;
                
                // Get width
                float width = boxCol.bounds.size.x;
                
                // Normalize (-1.0 to 1.0)
                float normalizedHit = (offset / (width / 2)); 

                // Create Direction
                // We force Y to be positive to ensure it launches upwards
                Vector2 newDirection = new Vector2(normalizedHit, 0.5f).normalized;

                // Apply Speed
                float currentSpeed = ballRb.velocity.magnitude; 
                ballRb.velocity = newDirection * currentSpeed;
            }
        }
    }

    private void UpdateColliderSize()
    {
        // This makes the green physics box match the exact size of the current picture
        boxCol.size = sr.sprite.bounds.size;
    }

    public void ResetToDefault()
    {
        // Reset Visuals
        sr.sprite = normalSprite;
        UpdateColliderSize();

        currentPowerUp = PowerUpType.None;
    }

    private void StartWide()
    {
        sr.sprite = wideSprite;
        UpdateColliderSize();
    }

    // Call this from GameManager when life is lost
    public void ResetForNewLife()
    {
        // 1. Reset the power-ups
        ResetToDefault();

        // 2. Reset the position (Center)
        transform.position = new Vector3(0, transform.position.y, 0);
    }
}
