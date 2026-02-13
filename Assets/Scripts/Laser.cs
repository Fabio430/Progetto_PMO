using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float speed = 15f;

    void Update()
    {
        // Move straight up
        transform.Translate(Vector2.up * speed * Time.deltaTime);
        
        // Safety cleanup: If it flies off-screen (past Top Wall), destroy it
        if (transform.position.y > 7f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // If we hit a Block
        Block block = other.GetComponent<Block>();
        
        if (block != null)
        {
            block.OnHit();      // Deal damage/Destroy block
            Destroy(gameObject); // Destroy the bullet
        }
        // If we hit the Top Wall
        else if (other.CompareTag("TopWall"))
        {
            Destroy(gameObject);
        }
    }
}
