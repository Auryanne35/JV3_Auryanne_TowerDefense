using UnityEngine;
using UnityEngine.SceneManagement;

// Le menu principal : Jouer, Réglages, Quitter
// A mettre sur un objet vide MainMenu, dans la scène du même nom. Les boutons appellent ces fonctions avec leur OnClick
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

    // Bouton "Jouer"
    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // Bouton "Réglages" : on cache les boutons et on montre le panneau
    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    // Bouton "Quitter"
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
