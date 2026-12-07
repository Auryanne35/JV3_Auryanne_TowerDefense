using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;


// Le panneau des réglages : il remplit les listes, affiche les valeurs actuelles
// et transmet chaque changement à GameSettings. Le même panneau sert au menu principal et à la pause
public class SettingsMenu : MonoBehaviour
{
    [Header("Contrôle du panneau")]
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullScreenToggle;
    [SerializeField] private Slider volumeSlider;

    [Header("seulement sur PC")]
    [SerializeField] private GameObject[] desktopOnlyRows;
    
    [Header("Retour")]
    [SerializeField] private GameObject previousPanel;
    
    private List<Resolution> resolutions = new List<Resolution>();

    // Start n'est appelée qu'à la première ouverture du panneau (il est caché au lancement)
    private void Start()
    {
        if (Application.isMobilePlatform)
        {
            foreach (GameObject row in desktopOnlyRows)
            {
                row.SetActive(false);
            }
        }
        SetupQuality();
        SetupResolution();
        
        fullScreenToggle.SetIsOnWithoutNotify(GameSettings.IsFullScreen());
        volumeSlider.SetValueWithoutNotify(GameSettings.GetVolume());

        qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        fullScreenToggle.onValueChanged.AddListener(OnFullcreenChanged);
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    private void SetupQuality()
    {
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        qualityDropdown.SetValueWithoutNotify(GameSettings.GetQuality());
    }

    private void SetupResolution()
    {
        resolutions.Clear();
        List<string> options = new List<string>();
        int currentIndex = 0;

        foreach (Resolution res in Screen.resolutions)
        {
            string option = res.width + " x " + res.height;
            if (options.Contains(option)) continue;

            if (res.width == Screen.width && res.height == Screen.height)
            {
                currentIndex = options.Count;
            }
            
            options.Add(option);
            resolutions.Add(res);
        }
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.SetValueWithoutNotify(currentIndex);
    }

    // --------- Les événements des contrôles ----------
    private void OnQualityChanged(int index)
    {
        GameSettings.SetQuality(index);
    }

    private void OnResolutionChanged(int index)
    {
        Resolution res = Screen.resolutions[index];
        GameSettings.SetResolution(res.width, res.height);
    }

    private void OnFullcreenChanged(bool isOn)
    {
        GameSettings.SetFullScreen(isOn);
    }

    private void OnVolumeChanged(float value)
    {
        GameSettings.SetVolume(value);
    }

    // Bouton "Retour"
    public void Close()
    {
        GameSettings.Save();
        gameObject.SetActive(false);

        if (previousPanel != null)
        {
            previousPanel.SetActive(true);
        }
    }
}
