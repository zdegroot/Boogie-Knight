using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    public Tilemap GrassTilemap;
    public GameObject EnemyPrefab;   
    
    private bool isWaitingToSpawn = false;
    
    
    void Update()
    {
        if (AreAllEnemiesGone() && !isWaitingToSpawn)
        {
            StartCoroutine(SpawnAfterDelay());
        }
    }

    private IEnumerator SpawnAfterDelay()
    {
        isWaitingToSpawn = true;
        float delay = Random.Range(GameParameters.EnemyMinimumSpawnDelay, GameParameters.EnemyMaximumSpawnDelay);
        yield return new WaitForSeconds(delay);
        
        Spawn();
        isWaitingToSpawn = false;
    }

    private void Spawn()
    {
        Vector3 spawnPosition = GetRandomGrassPosition();
        
        Instantiate(EnemyPrefab, spawnPosition, Quaternion.identity);
    }

    private Vector3 GetRandomGrassPosition()
    {
        while (true)
        {
            Vector3 randomWorldPosition = SpawnTools.RandomLocationWorldSpace();
            
            Vector3Int cell = GrassTilemap.WorldToCell(randomWorldPosition);

            if (GrassTilemap.HasTile(cell))
            {
                return GrassTilemap.GetCellCenterWorld(cell);
            }
        }
    }

    private bool AreAllEnemiesGone()
    {
        List<GameObject> enemies = GameObject.FindGameObjectsWithTag("Enemy").ToList();
        if (enemies.Count == 0)
            return true;
        return false;
    }
}
