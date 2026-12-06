using UnityEngine;
using UnityEngine.SceneManagement;

// Le GameManager gère l'argent, les vies, la vitesse du jeu et la fin de la partie
// Il n'y en a quun dans la scène : les autres scripts le reçoivent par l'inspector
// Les valeurs de départ viennent du niveau (un asset LevelData)
public class GameManager : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;

    [SerializeField] private LevelData level;

    private int money;
    private int lives;

    private bool isGameOver = false;

    // Awake est appelée au chargement de la scène, avant tous les start
    private void Awake()
    {
        Time.timeScale = 1f;
        
        money = level.GetStartMoney();
        lives = level.GetStartLives();
    }

    // Le WaveManager et l'UI lisent le niveau ici : un seul endroit où on le choisit
    public LevelData GetLevel()
    {
        return level;
    }

    // Getters : les autres scripts peuvent LIRE ces valeurs, mais pas les modifier
    public int GetMoney()
    {
        return money;
    }
    
    public int GetLive()
    {
        return lives;
    }
    
    public bool IsGameOver()
    {
        return isGameOver;
    }

    // Renvoie true si on a payé, false si on n'avait pas assez d'argent
    public bool Spend(int cost)
    {
        if (money < cost)
        {
            return false;
        }
        
        money -= cost;
        return true;
    }

    // Appelé quand un ennemi meurt (sa récompense)
    public void AddMoney(int amount)
    {
        money += amount;
    }

    // Appelé quand un ennemi arrive au bout du chemin
    public void LoseLife(int amount)
    {
        if (isGameOver) return;
        
        lives -= amount;
        if (lives <= 0)
        {
            lives = 0;
            EndGame(false);
        }
    }

    // victory = true : on a gagné ; false : on a perde
    public void EndGame(bool victory)
    {
        if (isGameOver) return;
        
        isGameOver = true;
        Time.timeScale = 0f;
        
        uiManager.ShowEndScreen(victory);
    }

    // Bouton "vitesse" : alterne entre x1 et x2
    public void ToggleSpeed()
    {
        if (isGameOver) return;

        if (Time.timeScale == 1f)
        {
            Time.timeScale = 2f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    // Bouton "Rejouer" : on recharge la scène actuelle
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
