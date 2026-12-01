using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class floorSwap : MonoBehaviour
{
    [Header("tile map Reference")]
    [SerializeField] private Tilemap floorTileMap;
    [Header("tile swap")]
    [SerializeField] private TileBase oldTile;
    [SerializeField] private TileBase newTile;
    public int SwapTilePerRounds = 5;
    void SwapMapTiles()
    {
        floorTileMap.SwapTile(oldTile, newTile);
        TileBase temp = oldTile;
        oldTile = newTile;
        newTile = temp;
    }
}
