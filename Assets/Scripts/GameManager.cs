using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public GameObject floatingCircle;
    public float maxDistanceX;
    public float spawnDelay;
    public List<Color> allColors;
    [HideInInspector] public List<Color> currentColors;
    public List<SpriteRenderer> circleSprites;
    public List<GameObject> fails;
    public int failsCount;
    
    [Header("Combo Settings")]
    public GameObject comboTextPrefab;
    public int comboCount;
    
    [SerializeField] private int _score;
    public int score
    {
        get { return _score; }
        set
        {
            if (value > _score)
            {
                comboCount++;
                SpawnComboText(comboCount);
            }
            _score = value;
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateScoreText(_score);
            }
        }
    }

    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;
    }


    void Start()
    {
        SetColors();
        StartCoroutine(SpawnFloatingCircle());
    }

    void SetColors()
    {
        List<Color> shuffledColors = new List<Color>(allColors);
        
        // Fisher-Yates Shuffle Algorithm to randomize colors
        for (int i = shuffledColors.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            Color temp = shuffledColors[i];
            shuffledColors[i] = shuffledColors[rnd];
            shuffledColors[rnd] = temp;
        }

        int count = Mathf.Min(shuffledColors.Count, circleSprites.Count);
        for (int i = 0; i < count; i++)
        {
            circleSprites[i].color = shuffledColors[i];
            currentColors.Add(shuffledColors[i]);
        }
    }
    

    IEnumerator SpawnFloatingCircle()
    {
        while (true)
        {
            GameObject newFloatingCircle =
                Instantiate(floatingCircle, transform.position+RandomSpawnPosition(), Quaternion.identity);
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    Vector3 RandomSpawnPosition()
    {
        
        float radius = maxDistanceX;

        // 0 ile 360 derece arasında rastgele bir açı seç
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        // Açıyı kullanarak daire üzerindeki noktayı hesapla
        float x = Mathf.Cos(angle) * radius;
        float y = Mathf.Sin(angle) * radius;

        return new Vector3(x, y, 0);
    }
    
    
    public void ManageFails()
    {
        failsCount--;
        comboCount = 0; // Reset combo on fail
        AudioManager.Instance.PlaySound("Error");
        if (failsCount == 0) GameOver();
        fails[failsCount].SetActive(false);
    }

    private void SpawnComboText(int currentCombo)
    {
        
        GameObject go = Instantiate(comboTextPrefab, Vector3.zero, Quaternion.identity);
        go.SetActive(true); // Force activate in case prefab is disabled


        ComboText ct = go.GetComponent<ComboText>();
        if (ct != null)
        {
            ct.Setup(currentCombo);
        }
        else
        {
            Debug.LogError("SpawnComboText: Instantiated prefab does not have a ComboText script component!");
        }
    }

    public void RestartGame()
    {
        failsCount = 3;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void GameOver()
    {
        Time.timeScale = 0; // Pause game immediately to stop spawning and object movement during ads
        
        // Show interstitial ad before bringing up the GameOver UI
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitialAd(() =>
            {
                ShowGameOverUI();
            });
        }
        else
        {
            ShowGameOverUI();
        }
    }

    private void ShowGameOverUI()
    {
        if (UIManager.Instance == null)
        {
            Debug.LogError("GameManager: UIManager.Instance is null! Cannot show GameOver UI.");
            Time.timeScale = 0;
            return;
        }

        if (UIManager.Instance.gameOverUI != null)
        {
            UIManager.Instance.gameOverUI.SetActive(true);
        }
        else
        {
            Debug.LogError("GameManager: UIManager.Instance.gameOverUI is null! Please assign it in the UIManager inspector.");
        }

        if (UIManager.Instance.scoreInGameOver != null || UIManager.Instance.highScoreInGameOver != null)
        {
            int highScore = PlayerPrefs.GetInt("HighScore", 0);

            if (score > highScore)
            {
                highScore = score;
                PlayerPrefs.SetInt("HighScore", score);
                PlayerPrefs.Save();
            }

            if (UIManager.Instance.scoreInGameOver != null)
            {
                UIManager.Instance.scoreInGameOver.text = $"Score: {score}";
            }

            if (UIManager.Instance.highScoreInGameOver != null)
            {
                UIManager.Instance.highScoreInGameOver.text = $"High Score: {highScore}";
            }
        }
        else
        {
            Debug.LogError("GameManager: UIManager.Instance.scoreInGameOver is null! Please assign it in the UIManager inspector.");
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound("GameOver");
        }
        else
        {
            Debug.LogWarning("GameManager: AudioManager.Instance is null! Cannot play GameOver sound.");
        }

        Time.timeScale = 0;
    }

}