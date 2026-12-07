using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.InputSystem;

// Gère le choix de la tourelle dans la boutique et la pose sur les supports avec la souris ou au doigt
public class BuildManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private CameraController cameraController;

    private TurretData selectedTurret;
    private TurretSupport hoveredSupport;
    private bool pressOnMap = false;
    
    // Pour vérifier le double clic sur téléphone
    private float lastTapTime = 0f;
    [SerializeField] private float doubleTapDelay = 0.3f;

    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        if (pointer.press.wasPressedThisFrame)
        {
            pressOnMap = true;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            pressOnMap = false;
            SetHoveredSupport(null);
            return;
        }

        if (cameraController.IsPinching())
        {
            pressOnMap = false;
        }
        
        Ray ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        TurretSupport support = null;

        if (Physics.Raycast(ray, out RaycastHit hit, 500f))
        {
            support = hit.collider.GetComponent<TurretSupport>();
        }
        
        SetHoveredSupport(support);

        if (hoveredSupport != null && pressOnMap && pointer.press.wasPressedThisFrame)
        {
            Build(hoveredSupport);
        }
        
        // Si la souris est au-dessus d'un support 
        if (hoveredSupport != null)
        {
            //et que l'on appui sur clic droit, on essai de détruire la tourelle
            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            {
                DestroyTurret(hoveredSupport);
            }

            // ou que l'on double clique sur téléphone
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                if (Time.time - lastTapTime < doubleTapDelay)
                {
                    DestroyTurret(hoveredSupport);
                    lastTapTime = 0f;
                }
                else
                {
                    lastTapTime = Time.time;
                }
            }
        }
    }

    private void SetHoveredSupport(TurretSupport newSupport)
    {
        if (newSupport == hoveredSupport) return;

        if (hoveredSupport != null)
        {
            hoveredSupport.StopHover();
        }
        
        hoveredSupport = newSupport;

        if (hoveredSupport != null)
        {
            hoveredSupport.Hover();
        }
    }

    // Appelé par les boutons de la boutique (ShopButton)
    public void SelectTurret(TurretData data)
    {
        selectedTurret = data;
        uiManager.ShowMessage(data.GetTurretName() + " sélectionnée (" + data.GetCost() + " $)");
    }

    private void Build(TurretSupport support)
    {
        if (selectedTurret == null)
        {
            uiManager.ShowMessage("Choisi d'abord une tourelle !");
            return;
        }

        if (support.HasTurret())
        {
            uiManager.ShowMessage("Il y a déjà une tourelle ici !");
            return;
        }
        
        if (gameManager.Spend(selectedTurret.GetCost()) == false)
        {
            uiManager.ShowMessage("Pas assez d'argent !");
            return;
        }
        
        support.BuildTurret(selectedTurret);
        support.Hover();
    }

    //vérifie si le support a bien une tour puis la vend si c'est le cas
    private void DestroyTurret(TurretSupport support)
    {
        if (support.HasTurret())
        {
            support.SellTurret();
            return;
        }
        uiManager.ShowMessage("Il n'y a pas de tour sur ce support");
    }
}
