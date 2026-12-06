using UnityEngine;

// un ennemi suit les points du chemin (Waypoints) les uns après les autres 
// Il a besoin d'un collider pour que les tourelles le détectent (Physics.OverlapSphere)
// C'est un prefab : il ne peut pas avoir de référence vers la scène dans l'inspector,
// C'est le WaveManager qui les lui donne avec Init() quand il le crée
// Ses stats ne sont plus écrites ici : elles viennent d'un asset EnemyData
public class Enemy : MonoBehaviour
{
    private EnemyData data;
    private int health;
    
    private GameManager gameManager;
    private WaveManager waveManager;
    private Waypoints waypoints;
    private int waypointIndex;
    
    private bool isDead = false;

    // Appelé par le WaveManager ou un autre ennemi juste après avoir créé l'ennemi
    //Le waypointIndex est donner au démarage pour que les ennemis créé par d'autres ennemis puisse continuer leur chemin
    public void Init(GameManager newGameManager, WaveManager newWaveManager, Waypoints newWaypoints, EnemyData newData, int newWaypointsIndex)
    {
        gameManager = newGameManager;
        waveManager = newWaveManager;
        waypoints = newWaypoints;
        waypointIndex = newWaypointsIndex;
        
        data = newData;
        health = data.GetMaxHealth();
    }

    private void Update()
    {
        Transform target = waypoints.GetPoint(waypointIndex);
        
        transform.position = Vector3.MoveTowards(transform.position, target.position, data.GetSpeed() * Time.deltaTime);
        transform.LookAt(target.position);

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            waypointIndex++;
            if (waypointIndex >= waypoints.GetCount())
            {
                ReachEnd();
            }
        }
    }

    // Appelée par un projectile (ou une tourelle) qui touche l'ennemi
    public void TakeDamage(int amount)
    {
        if (isDead) return;
        
        health -= amount;
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (data.GetDivision())
        {
            for (int i = 0; i < data.GetNumberDivision(); i++)
            {
                // Le but est de faire apparaître un certain nombre de nouveaux ennemis, mais on veut les faire appaître aléatoirement dans une certaine distance tout en restant sur le chemin
                // On récupère une certaine distance derrière et devant l'ennemi actuel
               Vector3 min = transform.position - transform.forward * data.GetDistanceDivision();
               Vector3 max = transform.position + transform.forward * data.GetDistanceDivision();
               
               // On crée un lerp plus ou moins prononcé (random.range) pour obtenir une nouvelle position où faire spawn notre nouvel ennemi
               Vector3 positionSpawn = Vector3.Lerp(min, max, Random.Range(0f, 1f));
               
               //Instantiate ne peut qu'instancié des GameObject, bien pensé à lui donné le prefab et pas directement le data
               GameObject enemyObj = Instantiate(data.GetDataNewEnemy().GetPrefab(), positionSpawn, transform.rotation);
               
               //On les initialise de la même manière que le wave manager le fait
               Enemy enemy = enemyObj.GetComponent<Enemy>();
               enemy.Init(gameManager, waveManager, waypoints, data.GetDataNewEnemy(), waypointIndex);
               waveManager.AddEnemy();
            }
        }
        isDead = true;
        gameManager.AddMoney(data.GetReward());
        waveManager.EnemyRemoved();
        Destroy(gameObject);   
        
    }

    private void ReachEnd()
    {
        isDead = true;
        gameManager.LoseLife(data.GetDamage());
        waveManager.EnemyRemoved();
        Destroy(gameObject);
    }
    // on renvoie le point de progression actuel de l'ennemi, utile pour les tourelle pour connaître l'avancer des ennemis
    public int GetProgress()
    {
        return waypointIndex;
    }
    
    //on calcul la distance par rapport au waypoint savoir où l'ennemi en est dans son trajet
    public float GetDistanceProgress()
    {
        Transform target = waypoints.GetPoint(waypointIndex);
        return Vector3.Distance(transform.position, target.position);
    }
    
    //Renvoie si l'ennemi vole ou non, utile pour savoir si la tour peut tirer dessus
    public bool GetFly()
    {
        return data.GetFly();
    }
}
