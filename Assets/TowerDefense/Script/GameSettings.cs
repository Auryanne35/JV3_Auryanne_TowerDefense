using UnityEngine;

// les réglages du joueur : qualité graphique, plein écran, résolution et volume
// Classe "static" : elle n'est sur aucun GameObject, on l'appelle de partout avec Gamesettings.Fonction()
// Chaque réglage est sauvegardé avec PlayerPrefs : il est retrouvé au prochain lancement du jeu
public static class GameSettings
{
    private const string QUALITY_KEY = "settings_quality";
    private const string VOLUME_KEY = "settings_volume";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]

    // Unity appelle cette fonction tout seul au lancement du jeu, avant la première scène :
    // Les réglages sauvegardés sont appliqués, quelle que soit la scène de départ
    private static void ApplySavedSettings()
    {
        QualitySettings.SetQualityLevel(GetQuality());
        AudioListener.volume = GetVolume();
    }

    // --------- Qualité -------
    
    // Le niveau choisi dans Project Settings > Quality (0 = le plus bas)
    public static int GetQuality()
    {
        return PlayerPrefs.GetInt(QUALITY_KEY, QualitySettings.GetQualityLevel());
    }

    public static void SetQuality(int level)
    {
        QualitySettings.SetQualityLevel(level);
        PlayerPrefs.SetInt(QUALITY_KEY, level);
    }
    
    // ---------- Écran ---------
    public static bool IsFullScreen()
    {
        return Screen.fullScreen;
    }
    
    public static void SetFullScreen(bool fullscreen)
    {
        if (fullscreen)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
        }
    }

    public static void SetResolution(int width, int height)
    {
        Screen.SetResolution(width, height, Screen.fullScreenMode);
    }

    // ----------- Son -----------
    
    // De 0 (muet) à 1 (Volume maximum)
    public static float GetVolume()
    {
        return PlayerPrefs.GetFloat(VOLUME_KEY, 1f);
    }

    public static void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VOLUME_KEY, volume);
    }

    // PlyerPrefs garde les valeurs en mémoire ; Save() les écrit vraiment sur le disque
    public static void Save()
    {
        PlayerPrefs.Save();
    }
}
