using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject gameOverUI;
    public TextMeshProUGUI scoreInGame,scoreInGameOver;
    
    public static UIManager Instance;

    void Awake()
    {
        Instance = this;
    }
    
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        scoreInGame.text = $"Score: {GameManager.Instance.score}";
    }


    public void ManageMenu(GameObject menu)
    {
        if(menu.activeInHierarchy) menu.SetActive(false);
        else menu.SetActive(true);
        Time.timeScale = Time.timeScale == 0 ? 1 : 0;
    }
}
