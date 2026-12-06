using UnityEngine;

[System.Serializable]
public class WaveGroup
{
    [SerializeField] private EnemyData enemy;
    [SerializeField] private int count = 5;
    [SerializeField] private float spawnInterval = 1f;

    public EnemyData GetEnemy()
    {
        return enemy;
    }

    public int GetCount()
    {
        return count;
    }

    public float GetSpawnInterval()
    {
        return spawnInterval;
    }
}
[CreateAssetMenu(fileName = "Wave", menuName = "Tower Defense/Wave Data")]
public class WaveData : ScriptableObject
{
    [SerializeField] private WaveGroup[] groups;

    public WaveGroup[] GetGroups()
    {
        return groups;
    }
}
