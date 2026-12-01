using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FloorSwap : MonoBehaviour
{
    [Header("tile map Reference")]
    [SerializeField] private Tilemap oldfloorTileMap;
    [SerializeField] private Tilemap newfloorTileMap;
    
    public int SwapTilePerRounds = 1;
    public EnemyWaves enemyWaves;
    private bool isUsingNewMap = false;
    public void tileswaper()
    {
        if (enemyWaves.currentWave > 0 && enemyWaves.currentWave % SwapTilePerRounds == 0)
        {
            swaptilemaps();
        }
    }

    private void Start()
    {
        swaptilemaps();
        Debug.Log("swap");
    }
    void swaptilemaps()
    {
        isUsingNewMap = !isUsingNewMap;

        oldfloorTileMap.gameObject.SetActive(!isUsingNewMap);
        newfloorTileMap.gameObject.SetActive(isUsingNewMap);
    }
}
