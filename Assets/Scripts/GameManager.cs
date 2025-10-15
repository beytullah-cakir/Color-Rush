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
    public int score;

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
        for (int i = 0; i < shuffledColors.Count; i++)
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
        AudioManager.Instance.PlaySound("Error");
        if (failsCount == 0) GameOver();
        fails[failsCount].SetActive(false);
    }

    public void RestartGame()
    {
        failsCount = 3;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void GameOver()
    {
        UIManager.Instance.gameOverUI.SetActive(true);
        UIManager.Instance.scoreInGameOver.text = $"Score \n {score}";
        AudioManager.Instance.PlaySound("GameOver");
        Time.timeScale = 0;
    }

}