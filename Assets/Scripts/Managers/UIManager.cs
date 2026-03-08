using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] Slider healthSlider;
    [SerializeField] TextMeshProUGUI comboText;

    void OnEnable()
    {
        GameEvents.OnHealthChanged += UpdateHealth;
        GameEvents.OnComboChanged += UpdateCombo;
    }

    void OnDisable()
    {
        GameEvents.OnHealthChanged -= UpdateHealth;
        GameEvents.OnComboChanged -= UpdateCombo;
    }

    void UpdateHealth(float current, float max)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = max;
            healthSlider.value = current;
        }
    }

    void UpdateCombo(int combo)
    {
        if (comboText == null) return;

        if (combo <= 0)
        {
            comboText.text = "";
            return;
        }

        comboText.text = $"x{combo}!";
        comboText.fontSize = combo >= 3 ? 48f : 36f;
    }
}