using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Block Data", menuName = "Block Data")]
public class BlockData : ScriptableObject
{
    [Header("Visuals")]
    public Sprite sprite;
    public Color color = Color.white;

    [Header("Stats")]
    public int scoreValue = 100; 
    public int maxHits = 1;   
    public GameObject prefab; 

    [Header("Special")]
    public bool isUnbreakable = false;
    public bool canDropPowerUp = true;
}
