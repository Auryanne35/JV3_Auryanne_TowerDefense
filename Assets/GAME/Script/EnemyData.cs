using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Tower Defense/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Apparence")] 
    [SerializeField] private string enemyName = "Ennemi";
    [SerializeField] private GameObject prefab;
    
    [Header("Stats")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private int reward = 10;
    [SerializeField] private int damage = 1;
    
    //Un champ pour mettre les différentes spécificité des monstres
    [Header("Competence")]
    [SerializeField] private bool fly = false;
    [SerializeField] private bool division = false;
    
    //Un champ qui regroupe uniquement les valeur pour la spécificité de division
    [Header("Division")]
    [SerializeField] private EnemyData dataNewEnemy;
    [SerializeField] private int numberDivision = 3;
    [SerializeField] private float distanceDivision = 10f;

    public string GetEnemyName()
    {
        return enemyName;
    }

    public GameObject GetPrefab()
    {
        return prefab;
    }

    public float GetSpeed()
    {
        return speed;
    }
    
    public int GetMaxHealth()
    {
        return maxHealth;
    }
    
    public int GetReward()
    {
        return reward;
    }
    
    public int GetDamage()
    {
        return damage;
    }

    // Récupère si l'ennemi vol ou non
    public bool GetFly()
    {
        return fly;
    }

    //Récupère si l'ennemi peut se diviser en mourant
    public bool GetDivision()
    {
        return division;
    }

    // Récupère le data asset de l'ennemi qui apparaîtra à la mort de l'ennemi qui doit le créer
    public EnemyData GetDataNewEnemy()
    {
        return dataNewEnemy; 
    }
    
    // Récupère le nombre d'ennemi à créer lorsqu'il se divise
    public int GetNumberDivision()
    {
        return numberDivision;
    }

    // Récupère la distance dans laquelle on peut faire apparître les nouveaux ennemis
    public float GetDistanceDivision()
    {
        return distanceDivision;
    }
}
