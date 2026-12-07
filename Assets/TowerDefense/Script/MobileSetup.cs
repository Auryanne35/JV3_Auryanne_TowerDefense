using UnityEngine;

// Les réglages propres aux téléphones, appliqués une fois au lancement du jeu
// Classe "static" : elle n'est sur aucun GameObject. Personne ne l'appelle : Unity Apply tout seul
public static class MobileSetup
{
    // Unity appelle cette fonction au lancement du jeu, avant la première scène
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Apply()
    {
        if (!Application.isMobilePlatform) return;
        
        Application.targetFrameRate = 60;
        
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }
    
}
