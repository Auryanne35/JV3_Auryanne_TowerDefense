using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Level_01_Plains";

    [Header("Panneaux")] 
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingPanel;

    private void Start()
    {
        Time.timeScale = 1f;
        mainPanel.SetActive(true);
        settingPanel.SetActive(false);
    }

    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
