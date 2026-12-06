using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Waypoints waypoints;
    
    private LevelData level;
    private float countdown;
    
    private int currentWave = 0;
    private int ennemiesAlive = 0;
    private bool isSpawning = false;

    private void Start()
    {
        level = gameManager.GetLevel();
        countdown = level.GetFirstCountdown();
    }
    public int GetWaveNumber()
    {
        return currentWave;
    }

    public int GetWaveCount()
    {
        return level.GetWaveCount();
    }
    
    public int GetEnemiesAlive()
    {
        return ennemiesAlive;
    }
    
    public float GetCountdown()
    {
        return countdown;
    }

    public void EnemyRemoved()
    {
        ennemiesAlive--;
    }

    private void Update()
    {
        if (gameManager.IsGameOver())  return;
        
        if (isSpawning || ennemiesAlive > 0) return;

        if (currentWave >= level.GetWaveCount())
        {
            gameManager.EndGame(true);
            return;
        }
        
        countdown -= Time.deltaTime;
        if (countdown <= 0f)
        {
            StartCoroutine(SpawnWaves());
            countdown = level.GetTimeBetweenWaves();
        }
    }

    public void StartWavesNow()
    {
        countdown = 0f;
    }
    
    public bool IsWaiting()
    {
        return !isSpawning && ennemiesAlive == 0 && currentWave < level.GetWaveCount();
    }

    private IEnumerator SpawnWaves()
    {
        isSpawning = true;
        WaveData wave = level.GetWaveData(currentWave);
        currentWave++;

        foreach (WaveGroup group in wave.GetGroups())
        {
            for (int i = 0; i < group.GetCount(); i++)
            {
                SpawnEnemy(group.GetEnemy());
                yield return new WaitForSeconds(group.GetSpawnInterval());
            }
        }
        isSpawning = false;
    }

    private void SpawnEnemy(EnemyData data)
    {
        Transform start = waypoints.GetPoint(0);
        GameObject enemyObj = Instantiate(data.GetPrefab(), start.position, start.rotation);

        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.Init(gameManager, this, waypoints, data, 0);
        
        ennemiesAlive++;
    }

    //Permet d'ajouter un ennemi au compte, utiliser pour les ennemis qui se divisent
    public void AddEnemy()
    {
        ennemiesAlive++;
    }
}
