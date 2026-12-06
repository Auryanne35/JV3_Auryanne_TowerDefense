using UnityEngine;

// La tourelle cherche les ennemis autour d'elle avec Physics.OverlapSphere :
// à chaque image, on demande à Unity tous les colliders dans une sphère invisible
// de rayon "range". Si l'un d'eux est un ennemi, on le vise et on lui tire dessus.
// Sa portée, sa cadence et ses dégâts viennent d'un asset TurretData, donnée par Init()
public class Turret : MonoBehaviour
{
    [Header("Rotation")] [SerializeField] private Transform head;
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] private float angleOffset = 0f;

    private TurretData data;
    private Enemy target;
    private float fireCountdown = 0f;
    
    [Header("Line")]
    private bool LineActive = false;
    private LineRenderer line;
    
    // Appelée par le support juste après avoir posé la tourelle
    public void Init(TurretData newData)
    {
        data = newData;
    }
    
    //Vérifie si il y a un composant line renderer et s'il s'agit d'une tour laser et set la ligne de tir
    void Start()
    {
        if (data.GetProjectilePrefab() == null && GetComponent<LineRenderer>() != null)
        {
            line = GetComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = data.GetLineWidth();
            line.endWidth = data.GetLineWidth();
        }
    }

    private bool GetComponentLineRenderer()
    {
        return GetComponent<LineRenderer>();
    }
    
    //Récupère le prix de la tourelle pour pouvoir savoir à combien la revendre
    public int GetCost()
    {
        return data.GetCost();
    }
    
    private void Update()
    {
        if (data == null) return;
        FindTarget();

        if (target == null)
        {
            if (LineActive)
            {
                LineActive = false;
                line.enabled = false;
            }
            return;
        }

        Aim();
        
        fireCountdown -= Time.deltaTime;
        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1/data.GetFireRate();
        }
    }

    private void FindTarget()
    {
        target = null;
        
        Collider[] colliders = Physics.OverlapSphere(transform.position, data.GetRange());
        foreach (Collider col in colliders)
        {
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null)
            {
                // On vérifie qu'on a déjà enregistré un ennemi, sinon on l'enregistre
                if (target != null)
                {
                    // on ajoute une vérification pour savoir si l'ennemi reconnu est aussi loin que l'ennemi enregistré
                    if (target.GetProgress() == enemy.GetProgress())
                    {
                        // Puis on vérifie si l'ennemi reconnu est moins loin de son point d'arrivé que l'ennemi enregistré
                        if (target.GetDistanceProgress() > enemy.GetDistanceProgress())
                        {
                            //On vérifie si c'est un ennemi volant puis on vérifie si la tour peut attaquer les ennemis qui volent
                            if (enemy.GetFly())
                            {
                                if (data.GetCanAttackFly())
                                {
                                    target = enemy;
                                }
                            }
                            else
                            {
                                target = enemy;
                            }
                        }
                    }
                    
                    // on vérifie si l'ennemi reconnu est plus loin en terme de waypoint que l'ennemi enregistré
                    if (target.GetProgress() < enemy.GetProgress())
                    {
                        if (enemy.GetFly())
                        {
                            if (data.GetCanAttackFly())
                            {
                                target = enemy;
                            }
                        }
                        else
                        {
                            target = enemy;
                        }
                    }
                }
                else
                {
                    if (enemy.GetFly())
                    {
                        if (data.GetCanAttackFly())
                        {
                            target = enemy;
                        }
                    }
                    else
                    {
                        target = enemy;
                    }
                }
            }
        }
    }

    private void Aim()
    {
        if (head == null) return;
        
        Vector3 direction = target.transform.position - head.position;
        direction.y = 0f;
        
        Quaternion targetRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, angleOffset, 0f);
        head.rotation = Quaternion.Slerp(head.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    private void Shoot()
    {
        if (data.GetProjectilePrefab() == null)
        {
            target.TakeDamage(data.GetDamage());
            LineActive = true;
            line.enabled = true;
            line.SetPosition(0, head.transform.position);
            line.SetPosition(1, target.transform.position);
            return;
        }

        Vector3 start = transform.position + Vector3.up;
        if (head != null)
        {
            start = head.position;
        }
        GameObject bullet = Instantiate(data.GetProjectilePrefab(), start, Quaternion.identity);
        Projectile projectile = bullet.GetComponent<Projectile>();
        projectile.Init(target, data.GetDamage());
    }

    // Affiche la portée quand la tourelle est sélectionnée dans la vue Scene
    private void OnDrawGizmosSelected()
    {
        if (data == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, data.GetRange());
    }
}
