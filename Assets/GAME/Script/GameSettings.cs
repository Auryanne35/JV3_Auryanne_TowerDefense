using UnityEngine;

public static class GameSettings
{
    private const string QUALITY_KEY = "settings_quality";
    private const string VOLUME_KEY = "settings_volume";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]

    private static void ApplySavedSettings()
    {
        QualitySettings.SetQualityLevel(GetQuality());
        AudioListener.volume = GetVolume();
    }

    public static int GetQuality()
    {
        return PlayerPrefs.GetInt(QUALITY_KEY, QualitySettings.GetQualityLevel());
    }

    public static void SetQuality(int level)
    {
        QualitySettings.SetQualityLevel(level);
        PlayerPrefs.SetInt(QUALITY_KEY, level);
    }
    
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

    public static float GetVolume()
    {
        return PlayerPrefs.GetFloat(VOLUME_KEY, 1f);
    }

    public static void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VOLUME_KEY, volume);
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }
}
