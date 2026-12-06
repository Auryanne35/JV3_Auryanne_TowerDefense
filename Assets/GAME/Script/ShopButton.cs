using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text label;
    
    private TurretData data;
    private BuildManager buildManager;
    private GameManager gameManager;

    public void Setup(TurretData newData, BuildManager newBuildManager, GameManager newGameManager)
    {
        data = newData;
        buildManager = newBuildManager;
        gameManager = newGameManager;
        
        label.text = data.GetTurretName() + "\n<size=24>" + data.GetCost() + " $</size>";
        background.color = data.GetButtonColor();

        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        buildManager.SelectTurret(data);
    }

    private void Update()
    {
        button.interactable = gameManager.GetMoney() >= data.GetCost();
    }
}
