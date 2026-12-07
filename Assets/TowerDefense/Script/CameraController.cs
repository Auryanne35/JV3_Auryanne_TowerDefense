using UnityEngine;
using UnityEngine.InputSystem;

// Déplacement de la caméra : ZQSD (ou clèche), souris sur les bords de l'écran (optionnel)
// et zoom avec la molette. Sur téléphone : le joystick à l'écran, et le zoom en pinçant avec deux doifts
// le projet utilise le nouvel Input System : Keyboard.current / Mouse.current / Touchscreen.current
// Remarque : wKey correspond à la touche physique en haut à gauche, donc Z sur un clavier AZERTY
public class CameraController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float zoomSpeed = 2f;
    
    [Header("Bords de l'écran")]
    [SerializeField] private bool useScreenEdges = true;
    [SerializeField] private float edgeSize = 20f;
    
    [Header("Téléphone")]
    [SerializeField] private VirtualJoystick joystick;

    [SerializeField] private float pinchSpeed = 25f;
    
    [Header("Limites")]
    [SerializeField] private float minHeight = 6f;
    [SerializeField] private float maxHeight = 30f;
    [SerializeField] private float limitX = 20f;
    [SerializeField] private float minZ = -30f;
    [SerializeField] private float maxZ = 15f;

    private bool isPinching = false;
    private float lastPinchDistance = 0f;
    
    //Le BuildManager s'en sert : pendant un pincement, on ne pose pas de tourelle
    public bool IsPinching()
    {
        return isPinching;
    }

    private void Update()
    {
        Vector3 direction = Vector3.zero;
        float zoom = 0f;
        Keyboard keyboard = Keyboard.current;
        
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.z += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.z -= 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1f;
        }
        
        Mouse mouse = Mouse.current;

        if (mouse != null)
        {
            if (useScreenEdges && !Application.isMobilePlatform)
            {
                Vector2 mousePosition = mouse.position.ReadValue();
            
                if (mousePosition.y >=  Screen.height - edgeSize) direction.z += 1f;
                if (mousePosition.y <= edgeSize) direction.z -= 1f;
                if (mousePosition.x <= edgeSize) direction.x -= 1f;
                if (mousePosition.x >= Screen.width - edgeSize) direction.x += 1f;
            }
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll > 0f) zoom += zoomSpeed;
            if (scroll < 0f) zoom -= zoomSpeed;
        }

        if (joystick != null)
        {
            Vector2 stick = joystick.GetDirection();
            direction.x = stick.x;
            direction.z = stick.y;
        }

        zoom += ReadPinch();
        
        Vector3 position = transform.position + Vector3.ClampMagnitude(direction, 1f) * (moveSpeed * Time.unscaledDeltaTime);
        position.y -= zoom;
        
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        position.y = Mathf.Clamp(position.y, minHeight, maxHeight);
        position.z = Mathf.Clamp(position.z, minZ, maxZ);
        
        transform.position = position;
    }

    private float ReadPinch()
    {
        Touchscreen touchscreen = Touchscreen.current;

        if (touchscreen == null || !touchscreen.touches[0].isInProgress || !touchscreen.touches[1].isInProgress)
        {
            isPinching = false;
            return 0f;
        }

        if (joystick != null && joystick.IsPressed())
        {
            isPinching = false;
            return 0f;
        }
        
        Vector2 finger0 = touchscreen.touches[0].position.ReadValue();
        Vector2 finger1 = touchscreen.touches[1].position.ReadValue();
        float distance = Vector2.Distance(finger0, finger1);

        if (!isPinching)
        {
            isPinching = true;
            lastPinchDistance = distance;
            return 0f;
        }

        float zoom = (distance - lastPinchDistance) / Screen.height * pinchSpeed;
        lastPinchDistance = distance;
        return zoom;
    }
}
