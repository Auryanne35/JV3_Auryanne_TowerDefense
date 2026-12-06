using UnityEngine;

// Construit la boutique tout seul : un bouton par tourelle de la liste
// Ajoute une tourelle au jeu = ajouter son asset dans "turrets". Aucun bouton à placer à la main
public class ShopUI : MonoBehaviour
{
    [SerializeField] private TurretData[] turrets;
    [SerializeField] private ShopButton buttonPrefab;
    [SerializeField] private Transform buttonParent;
    
    [Header("Managers")]
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        for (int i = 0; i < turrets.Length; i++)
        {
            ShopButton button = Instantiate(buttonPrefab, buttonParent);
            button.Setup(turrets[i], buildManager, gameManager);
            button.transform.SetSiblingIndex(i);
        }
    }
}
