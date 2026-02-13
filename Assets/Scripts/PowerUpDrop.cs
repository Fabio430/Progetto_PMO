using UnityEngine;

[System.Serializable]
public class PowerUpDrop
{
    [SerializeField] private string name;
    
    [SerializeField] private GameObject prefab;     // The actual capsule
    
    [Range(1, 100)] 
    [SerializeField] private int weight = 10; // Higher number = More common

    public string Name => name;
    public GameObject Prefab => prefab;
    public int Weight => weight;
}
