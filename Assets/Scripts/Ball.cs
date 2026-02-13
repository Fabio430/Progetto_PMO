using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float autoLaunchDelay = 10f; // Seconds before auto-fire

    [Header("Speed Settings")]
    [SerializeField] private float defaultSpeed = 10f; // The default speed
    [SerializeField] private float speed = 10f; // The current speed
    [SerializeField] private float maxSpeed = 20f;
    [SerializeField] private float minVerticalVelocity = 2.0f;

    [Header("Ramp Up Settings")]
    [SerializeField] private float speedIncrement = 0.5f; // How much to add
    [SerializeField] private int hitsToSpeedUp = 10; // Speed up every 10 bounces

    [SerializeField] private Vector2 startOffset = new Vector2(0, 0.6f); // Distance above paddle

    private int hitCounter = 0;
    private Rigidbody2D rb;
    private bool isBallMoving = false;
    private Paddle paddle;
    private Vector2 currentOffset;
    private Coroutine launchTimer;
    
    public bool isAttached => !isBallMoving;
    public float CurrentSpeed => speed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        paddle = FindObjectOfType<Paddle>(); 
    }

    void Start()
    {
        // Only reset if we are not already moving.
        // This prevents clones (which are launched immediately) from snapping back.
        if (!isBallMoving) 
        {
            speed = defaultSpeed;
            ResetBall();
        }
    }

    void Update()
    {
        // FOLLOW LOGIC
        if (!isBallMoving && paddle != null)
        {
            // Lock position to Paddle + Offset
            Vector2 paddlePos = paddle.transform.position;
            transform.position = paddlePos + currentOffset;
        }

        // If the ball isn't moving yet and we press Space
        if (!isBallMoving && Input.GetKeyDown(KeyCode.Space))
        {
            Launch();
        }
    }

    void FixedUpdate()
    {
        // Force the speed to be constant
        // This prevents the ball from slowing down or speeding up due to glitches
        if (isBallMoving)
        {
            // We keep the direction (velocity.normalized) but force the length to be 'speed'
            rb.velocity = rb.velocity.normalized * speed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isBallMoving && AudioManager.Instance != null)
        {
            if (collision.gameObject.GetComponent<Paddle>())
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.PaddleHit);
            }
        }

        // Count the Hit
        if (isBallMoving)
        {
            hitCounter++;

            // Check if it's time to speed up
            if (hitCounter >= hitsToSpeedUp)
            {
                hitCounter = 0; // Reset counter
                IncreaseSpeed(speedIncrement);
            }
        }

        // Detection: Is vertical speed lower than our limit?
        if (Mathf.Abs(rb.velocity.y) < minVerticalVelocity)
        {
            // Direction: Nudge up or down based on current drift
            // If strictly 0, default to up (1)
            float nudgeDir = (rb.velocity.y >= 0) ? 1 : -1;
            
            // Correction: Set Y velocity exactly to the minimum allowed
            rb.velocity = new Vector2(rb.velocity.x, minVerticalVelocity * nudgeDir);
        }
    }

    public void Launch()
    {
        // Stop the timer so it doesn't fire twice
        if (launchTimer != null) StopCoroutine(launchTimer);

        isBallMoving = true;
        
        // Pick a random direction: Up + slight Left or Right
        float randomX = UnityEngine.Random.Range(-0.5f, 0.5f);
        Vector2 direction = new Vector2(randomX, 1).normalized;

        // Apply velocity
        rb.velocity = direction * speed;
    }

    public void ResetBall()
    {
        isBallMoving = false;
        rb.velocity = Vector2.zero; // Stop physics

        // Default to center
        currentOffset = startOffset;
        
        // Find paddle
        if (paddle == null) paddle = FindObjectOfType<Paddle>();

        if (paddle != null)
        {
            transform.position = (Vector2)paddle.transform.position + currentOffset;
        }
        StartAutoLaunchTimer();
    }

    // Call this when the "Catch" powerup is active
    public void StickToPaddle(Paddle paddleScript)
    {
        isBallMoving = false;
        rb.velocity = Vector2.zero;

        // Calculate where we hit relative to the paddle center
        // So if we hit the left edge, we stick to the left edge
        currentOffset = transform.position - paddleScript.transform.position;

        StartAutoLaunchTimer();
    }

    private void StartAutoLaunchTimer()
    {
        // Always stop old timer first to avoid duplicates
        if (launchTimer != null) StopCoroutine(launchTimer);
        
        launchTimer = StartCoroutine(AutoLaunchRoutine());
    }

    private IEnumerator AutoLaunchRoutine()
    {
        // Wait for X seconds
        yield return new WaitForSeconds(autoLaunchDelay);

        // If we are still here, force launch
        if (!isBallMoving)
        {
            Launch();
        }
    }

    // Allow external scripts (like PowerUps) to launch the ball specifically
    public void ManualLaunch(Vector2 velocity)
    {
        isBallMoving = true;

        // Update the internal 'speed' variable to match the push we just gave it.
        // Otherwise, FixedUpdate will slow it back down instantly.
        speed = velocity.magnitude;

        rb.velocity = velocity;
        
        // Stop any auto-launch timers since we are already moving
        if (launchTimer != null) StopCoroutine(launchTimer);
    }

    public void ResetSpeed()
    {
        speed = defaultSpeed;
        hitCounter = 0;
        
        if (isBallMoving)
        {
            rb.velocity = rb.velocity.normalized * speed;
        }
        // If the ball is currently moving, the FixedUpdate loop 
        // will automatically slow it down in the next frame.
    }

    // To receive the order without triggering a loop
    public void ApplySpeedChange(float newSpeed)
    {
        speed = newSpeed;
        
        hitCounter = 0;

        if (isBallMoving)
        {
            rb.velocity = rb.velocity.normalized * speed;
        }
    }
    
    // Call this from Blocks to make the game harder over time
    public void IncreaseSpeed(float amount)
    {
        speed += amount;
        if (speed > maxSpeed) speed = maxSpeed;

        // 2. Apply to EVERY ball in the scene
        Ball[] allBalls = FindObjectsOfType<Ball>();
        
        foreach (Ball b in allBalls)
        {
            b.ApplySpeedChange(speed);
        }
    }
}
