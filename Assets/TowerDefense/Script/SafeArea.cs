using NUnit.Framework.Internal.Commands;
using UnityEngine;

// Garde l'interface dans la "zone sûre" de l'écran : hors de l'encoche de la caméra et des coins arrondis
// A mettre sur un objet SafeArea, enfant du canvas, qui contient la barre du haut, la boutique et le joystick
public class SafeArea : MonoBehaviour
{
    private RectTransform rectTransform;
    private Rect appliedArea;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // Vérifié à chaque image : si le joueur retourne son téléphone, l'encoche change de côté
    private void Update()
    {
        if (Screen.safeArea != appliedArea)
        {
            Apply();
        }
    }

    private void Apply()
    {
        appliedArea = Screen.safeArea;
        
        Vector2 min = appliedArea.min;
        Vector2 max = appliedArea.max;
        min.x /= Screen.width;
        min.y /= Screen.height;
        max.x /= Screen.width;
        max.y /= Screen.height;
        rectTransform.anchorMin = min;
        rectTransform.anchorMax = max;
    }
}
