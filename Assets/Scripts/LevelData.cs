using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// CreateAssetMenu allows us to right-click and create this file in Unity
[CreateAssetMenu(fileName = "NewLevel", menuName = "Arkanoid/Level")]
public class LevelData : ScriptableObject
{
    [Header("Level Settings")]
    [SerializeField] private string levelName = "Level 1";
    
    // The Map: A list of strings. Each string is a horizontal row.
    // Example: "GGGGG" is a row of 5 green blocks.
    [TextArea]
    [SerializeField] private List<string> rows = new List<string>();

    // The Legend: Mapping characters to Prefabs
    [SerializeField] private List<BlockMapping> blockMappings = new List<BlockMapping>();

    public string LevelName => levelName;
    public List<string> Rows => rows;
    public List<BlockMapping> BlockMappings => blockMappings;

    [System.Serializable]
    public struct BlockMapping
    {
        [SerializeField] private char character;
        [SerializeField] private BlockData data;

        public char Character => character;
        public BlockData Data => data;
    }
}


