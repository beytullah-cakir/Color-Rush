using TMPro;
using UnityEngine;

public class ComboText : MonoBehaviour
{
    [Header("Movement Settings")]
    public float floatSpeed = 2f;
    
    [Header("Fade Settings")]
    public float fadeDuration = 1f;
    
    private TextMeshPro tmpText;
    private TextMeshProUGUI tmpTextUGUI;
    private float timer = 0f;
    private Color startColor;

    private void Awake()
    {
        tmpText = GetComponentInChildren<TextMeshPro>();
        tmpTextUGUI = GetComponentInChildren<TextMeshProUGUI>();
        
    }

    public void Setup(int comboVal)
    {
        string comboStr = $"Combo x{comboVal}";
        if (tmpText != null)
        {
            tmpText.text = comboStr;
            startColor = tmpText.color;
        }
        else if (tmpTextUGUI != null)
        {
            tmpTextUGUI.text = comboStr;
            startColor = tmpTextUGUI.color;
        }
        else
        {
            // Fallback: search components again in case Setup is called before Awake
            tmpText = GetComponentInChildren<TextMeshPro>();
            tmpTextUGUI = GetComponentInChildren<TextMeshProUGUI>();
            if (tmpText != null)
            {
                tmpText.text = comboStr;
                startColor = tmpText.color;
            }
            else if (tmpTextUGUI != null)
            {
                tmpTextUGUI.text = comboStr;
                startColor = tmpTextUGUI.color;
            }
        }
    }

    private void Update()
    {
        // Move upwards over time
        transform.Translate(Vector3.up * floatSpeed * Time.deltaTime, Space.World);

        // Fade out color alpha over time
        timer += Time.deltaTime;
        float alpha = Mathf.Clamp01(1f - (timer / fadeDuration));
        
        Color newColor = startColor;
        newColor.a = alpha;

        if (tmpText != null)
            tmpText.color = newColor;
        else if (tmpTextUGUI != null)
            tmpTextUGUI.color = newColor;

        // Destroy the object when fully faded
        if (timer >= fadeDuration)
        {
            Destroy(gameObject);
        }
    }
}
