using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "Tower Defense/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Départ")]
    [SerializeField] private string levelName = "Niveau 1";
    [SerializeField] private int startMoney = 150;
    [SerializeField] private int startLives = 20;

    [Header("Vagues")] 
    [SerializeField] private float firstCountdown = 5f;
    [SerializeField] private float timeBetweenWaves = 10f;
    [SerializeField] private WaveData[] waves;

    public string GetLevelName()
    {
        return levelName;
    }
    
    public int GetStartMoney()
    {
        return startMoney;
    }

    public int GetStartLives()
    {
        return startLives;
    }
    
    public float GetTimeBetweenWaves()
    {
        return timeBetweenWaves;
    }
    
    public float GetFirstCountdown()
    {
        return firstCountdown;
    }

    public int GetWaveCount()
    {
        return waves.Length;
    }

    public WaveData GetWaveData(int index)
    {
        return waves[index];
    }
}
