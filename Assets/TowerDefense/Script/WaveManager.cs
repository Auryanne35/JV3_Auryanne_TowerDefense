using UnityEngine;
using System.Collections;

// Le WaveManager gère le compte à rebours entre les vagues et fait apparaître les ennemis
// Les vagues ne sont plus réglées ici : il les lit dans le niveau (LevelData) du GameManager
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
    // Getters : les autres scripts peuvent LIRE les valeurs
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

    // Appelée par Enemy quand il meurt ou arrive au bout
    //Pas de "SetEnnemiesAlive" : on ne veut pas qu'un script mette n'importe qu'elle valeur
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

    // Bouton "Lancer la vague" : on saute le compte à rebours
    public void StartWavesNow()
    {
        countdown = 0f;
    }
    
    // Vrai quand on attend entre deux vagues (sert à l'UI)
    public bool IsWaiting()
    {
        return !isSpawning && ennemiesAlive == 0 && currentWave < level.GetWaveCount();
    }

    // Une coroutine peut "attendre" (yield) sans bloquer le jeu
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
