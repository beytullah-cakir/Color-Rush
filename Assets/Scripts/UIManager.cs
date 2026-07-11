using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject gameOverUI;
    public TextMeshProUGUI scoreInGame, scoreInGameOver, highScoreInGameOver;
    
    public static UIManager Instance;

    void Awake()
    {
        Instance = this;
    }
    
    
    void Start()
    {
        if (GameManager.Instance != null)
        {
            UpdateScoreText(GameManager.Instance.score);
        }
        else
        {
            UpdateScoreText(0);
        }
    }

    public void UpdateScoreText(int newScore)
    {
        if (scoreInGame != null)
        {
            scoreInGame.text = $"Score: {newScore}";
        }
    }


    public void ManageMenu(GameObject menu)
    {
        if(menu.activeInHierarchy) menu.SetActive(false);
        else menu.SetActive(true);
        Time.timeScale = Time.timeScale == 0 ? 1 : 0;
    }
}
