using UnityEngine;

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
