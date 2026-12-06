using UnityEngine;

// A mettre sur les cubes où l'on peut poser une tourelle
// le cube à besoin d'un Collider (pour être cliqué) et d'un Renderer (pour changer de couleur)
public class TurretSupport : MonoBehaviour
{
    [SerializeField] private Color hoverColor = Color.yellow;
    [SerializeField] private Color occupiedColor = Color.red;
    [SerializeField] private GameManager gameManager; //Il faut le manager pour pouvoir revendre la tour en appelant gameManager.AddMoney()
    
    private GameObject turret;
    private Renderer rend;
    private Color baseColor;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    public bool HasTurret()
    {
        return turret != null;
    }

    public void Hover()
    {
        if (turret == null)
        {
            rend.material.color = hoverColor;
        }
        else
        {
            rend.material.color = occupiedColor;
        }
    }

    public void StopHover()
    {
        rend.material.color = baseColor;
    }

    public void BuildTurret(TurretData data)
    {
        Vector3 position = transform.position + Vector3.up * (transform.localScale.y / 2f);
        turret = Instantiate(data.GetPrefab(), position, Quaternion.identity);
        turret.GetComponent<Turret>().Init(data);
    }

    //Permet de revendre la tourelle à la moitié de son prix d'achat
    public void SellTurret()
    {
        gameManager.AddMoney(turret.GetComponent<Turret>().GetCost()/2);
        Destroy(turret);
        turret = null;
    }
}
