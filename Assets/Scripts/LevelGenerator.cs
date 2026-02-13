using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private float startX = -8f;   // Where the first block starts on Left
    [SerializeField] private float startY = 4f;    // Where the first block starts on Top
    [SerializeField] private float spacingX = 1.6f; // Width of block + gap
    [SerializeField] private float spacingY = 0.6f; // Height of block + gap

    private void Start()
    {
        // Ask GameManager for the current level data
        LevelData data = GameManager.Instance.GetCurrentLevel();

        if (data != null)
        {
            // Set it as the level to load
            GenerateLevel(data); 
        }
        else
        {
            Debug.LogError("No Level Data found in GameManager!");
        }
    }

    private void GenerateLevel(LevelData levelData)
    {
        // Loop through every String (Row)
        for (int y = 0; y < levelData.Rows.Count; y++)
        {
            string currentRow = levelData.Rows[y];

            // Loop through every Character in that String (Column)
            for (int x = 0; x < currentRow.Length; x++)
            {
                char tileChar = currentRow[x];

                // Find the data (Red, Blue, Gold...)
                BlockData dataToUse = GetBlockData(tileChar, levelData);

                if (dataToUse != null)
                {
                    Vector2 spawnPos = new Vector2(startX + (x * spacingX), startY - (y * spacingY));

                    // Instantiate the prefab stored inside the Data
                    GameObject newBlock = Instantiate(dataToUse.prefab, spawnPos, Quaternion.identity);

                    // Configure the block (Apply Color, Score, HP)
                    Block blockScript = newBlock.GetComponent<Block>();
                    if (blockScript != null)
                    {
                        blockScript.SetData(dataToUse);
                    }
                }
            }
        }
    }

    BlockData GetBlockData(char c, LevelData levelData)
    {
        foreach (var mapping in levelData.BlockMappings)
        {
            if (mapping.Character == c)
            {
                return mapping.Data;
            }
        }
        return null;
    }
}
