using UnityEngine;
using UnityEngine.InputSystem;

// Déplacement de la caméra : ZQSD (ou clèche), souris sur les bords de l'écran (optionnel)
// et zoom avec la molette
// le projet utilise le nouvel Input System : Keyboard.current / Mouse.current
// Remarque : wKey correspond à la touche physique en haut à gauche, donc Z sur un clavier AZERTY
public class CameraController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float zoomSpeed = 2f;
    
    [Header("Bords de l'écran")]
    [SerializeField] private bool useScreenEdges = true;
    [SerializeField] private float edgeSize = 20f;
    
    [Header("Limites")]
    [SerializeField] private float minHeight = 6f;
    [SerializeField] private float maxHeight = 30f;
    [SerializeField] private float limitX = 20f;
    [SerializeField] private float minZ = -30f;
    [SerializeField] private float maxZ = 15f;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;
        
        Vector3 direction = Vector3.zero;
        
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.z += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.z -= 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1f;

        if (useScreenEdges)
        {
            Vector2 mousePosition = mouse.position.ReadValue();
            
            if (mousePosition.y >=  Screen.height - edgeSize) direction.z += 1f;
            if (mousePosition.y <= edgeSize) direction.z -= 1f;
            if (mousePosition.x <= edgeSize) direction.x -= 1f;
            if (mousePosition.x >= Screen.width - edgeSize) direction.x += 1f;
        }
        
        Vector3 position = transform.position + direction.normalized * (moveSpeed * Time.unscaledDeltaTime);

        float scroll = mouse.scroll.ReadValue().y;
        if (scroll > 0f) position.y -= zoomSpeed;
        if (scroll < 0f) position.y += zoomSpeed;
        
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        position.y = Mathf.Clamp(position.y, minHeight, maxHeight);
        position.z = Mathf.Clamp(position.z, minZ, maxZ);
        
        transform.position = position;
    }
}
