using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;


public class BiomeGenerator1 : MonoBehaviour
{
    [System.Serializable]
    public class Biome
    {
        public string biomeName;
        [Range(0f, 1f)] public float minHeight;
        public TileBase[] groundTiles;
        public GameObject[] propPrefabs;
        [Range(0f, 1f)] public float propSpawnChance = 0.05f;
    }

    [Header("Map Settings")]
    public int width = 100;

    public int height = 100;
    public float noiseScale = 15f;
    public int seed;

    [Header("References")]
    public Tilemap groundTilemap;
    public Biome[] biomes;
    // Start is called before the first frame update
    void Start()
    {
        GenerateWorld();
    }

    public void GenerateWorld()
    {
        if (biomes == null || biomes.Length == 0 || groundTilemap == null) return;
        groundTilemap.ClearAllTiles();
        Random.InitState(seed);
        float offsetX = Random.Range(0f, 9999f);
        float offsetY = Random.Range(0f, 9999f);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float xCoord = (float)x / width * noiseScale + offsetX;
                float yCoord = (float)y / height * noiseScale + offsetY;
                float noiseValue = Mathf.PerlinNoise(xCoord, yCoord);

                Biome ChosenBiome = GetBiome(noiseValue);
                PlaceTileAndProps(x, y, ChosenBiome);
            }

        }
    }

    Biome GetBiome(float noiseValue)
    {
        Biome selected = biomes[0];
        for (int i = 0; i < biomes.Length; i++)
        {
            if (noiseValue >= biomes[i].minHeight)
            {
                selected = biomes[i];
            }
        }
        return selected;
    }

    void PlaceTileAndProps(int x, int y, Biome biome)
    {
        if (biome.groundTiles == null || biome.groundTiles.Length == 0) return;
        Vector3Int tilePos = new Vector3Int(x, y, 0);
        TileBase randomTile = biome.groundTiles[Random.Range(0, biome.groundTiles.Length)];
        groundTilemap.SetTile(tilePos, randomTile);

        if (biome.propPrefabs != null && biome.propPrefabs.Length > 0 && Random.value < biome.propSpawnChance)
        {
            Vector3 worldPos = groundTilemap.GetCellCenterWorld(tilePos);
            GameObject prefab = biome.propPrefabs[Random.Range(0, biome.propPrefabs.Length)];
            Instantiate(prefab, worldPos, Quaternion.identity, transform);
        }
    }
}
