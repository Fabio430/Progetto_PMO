using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if it's a ball
        Ball ball = other.GetComponent<Ball>();
        
        if (ball != null)
        {
            // Don't just destroy it; ask the Manager what to do
            GameManager.Instance.OnBallMissed(ball.gameObject);
        }
        else
        {
            // Destroy power-ups or falling debris immediately
            Destroy(other.gameObject);
        }
    }
}
