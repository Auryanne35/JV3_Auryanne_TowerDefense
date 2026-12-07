using UnityEngine;
using UnityEngine.EventSystems;

// Un joystick à l'écran pour jouer au doigt : on pose le pouce sur le cercle et on le fait glisser
// A mettre sur le fond du joystick (une image ronde); la poignée est une Image enfant, au centre
// IPointDownHandler, IDragHandler, IPointerUpHandler: l'Eventsystem appelle les fonctions ci-dessous
// quand un doigt (ou la souris) appuie, glisse ou lève sur cette Image
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private bool mobileOnly = true;
    
    private RectTransform background;
    private Vector2 direction = Vector2.zero;
    private bool isPressed = false;

    private void Awake()
    {
        background = GetComponent<RectTransform>();
    }

    private void Start()
    {
        if (mobileOnly && !Application.isMobilePlatform)
        {
            gameObject.SetActive(false);
        }
    }

    public Vector2 GetDirection()
    {
        return direction;
    }

    public bool IsPressed()
    {
        return isPressed;
    }

    // Le doigt se pose sur le cercle
    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        OnDrag(eventData);
    }

    // Le doigt glisse (même s'il sort du cercle, tant qu'il ne s'est pas levé)
    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
        float radius = background.rect.width / 2f;
        direction = Vector2.ClampMagnitude(localPoint / radius, 1f);
        
        handle.anchoredPosition = direction * radius;
    }

    // Le doigt se lève : tout revient un centre
    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        direction = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }
}
