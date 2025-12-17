using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class WAVEDATA 
{
    
    public List<BASEENEMY> enemies = new List<BASEENEMY>();
    public int enemiesAmount;
    public float totalSpawnTime = 6;

    public BASEENEMY GetRandomEnemy()
    {
        int randomEnemiesIndex = UnityEngine.Random.Range(0, enemies.Count-1);
        return enemies[randomEnemiesIndex];
    }

    public float GetSpawnRateTime()
    {
        return totalSpawnTime / enemiesAmount;
    }


}
