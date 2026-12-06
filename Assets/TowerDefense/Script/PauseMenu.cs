using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Le menu pause de la scène jeu : Échap ouvre et ferme le panneau
// Il permet aussi d'ouvrir les réglages et de revenir au menu principal
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private string menuSceneName = "MainMenu";
    
    [Header("Panneaux")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingPanel;
    
    private bool isPaused = false;
    private float previousTimeScale = 1f;

    private void Start()
    {
        pausePanel.SetActive(false);
        settingPanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    // Bouton "Pause" (ou touche Échap)
    public void Pause()
    {
        if (gameManager.IsGameOver()) return;
        
        isPaused = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0;
        pausePanel.SetActive(true);
    }

    // Bouton "Reprendre" (ou touche Échap)
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = previousTimeScale;
        pausePanel.SetActive(false);
        settingPanel.SetActive(false);
    }

    // Bouton "Réglages"
    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingPanel.SetActive(true);
    }

    // Bouton "Menu Principal" (dans la pause et sur l'écran de fin)
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    //Permet de recharger le jeu quand on appuie sur le bouton recommencer
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
