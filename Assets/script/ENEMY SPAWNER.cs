using System.Collections.Generic;
using UnityEngine;

public class ENEMYSPAWNER : MonoBehaviour
{
    public LEVELMANAGER LEVELMANAGER;
    float waveWaitTimeer = 0;
    public float waveWaitTime = 10;
    public List<WAVEDATA> waveData = new List<WAVEDATA>();
    bool isSpawning = false;
    bool isWaitingNextWave = true;
    int enemiesWaveSpawned = 0;

    public int currentWaveIndex = 0;
    List<BASEENEMY> spawnedEnemies =new List<BASEENEMY>();
    float spawnRate = 10f;
    float spawnRateTimer;

    public void Update()
    {
        if(isWaitingNextWave)
        {
            waveWaitTimeer += Time.deltaTime;
            if(waveWaitTimeer > waveWaitTime)
            {
                isWaitingNextWave = false;
                isSpawning = true;
                StartWave();
            }
        }
        if (isSpawning)
        {
            spawnRateTimer += Time.deltaTime;
            if(spawnRateTimer > spawnRate)
            {
                spawnRateTimer = 0;
                
                BASEENEMY enemyToSpawn = waveData[currentWaveIndex].GetRandomEnemy();
                BASEENEMY newEnemy = Instantiate(enemyToSpawn, LEVELMANAGER.pathPoint[0].position, Quaternion.identity);
                spawnedEnemies.Add(newEnemy);
                enemiesWaveSpawned++;
                if (currentWaveIndex < waveData.Count)
                {
                    if (enemiesWaveSpawned >= waveData[currentWaveIndex].enemiesAmount)
                    {
                        isSpawning = false;
                        isWaitingNextWave = true;
                        currentWaveIndex++;
                        enemiesWaveSpawned = 0;
                        waveWaitTimeer = 0;
                    }
                }
            }
        }
    }


    void StartWave()
    {
        spawnRate = waveData[currentWaveIndex].GetSpawnRateTime();
        spawnRateTimer = 0;
    }







}
