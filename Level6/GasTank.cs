using UnityEngine;
using TMPro;

public class GasTank : MonoBehaviour
{
    [Header("Параметры")]
    public float maxGas = 100f;        // условные единицы
    public float currentGas = 100f;
    public float gasTemp = 20f;        // °C, постоянная для простоты

    [Header("UI")]
    public TextMeshProUGUI gasAmountText;   // 3D текст у баллона

    public float GetPressure()
    {
        return (currentGas / maxGas) * 100f; // 0..100 атм (условно)
    }

    public void ConsumeGas(float amount)
    {
        currentGas = Mathf.Max(0, currentGas - amount);
        UpdateUI();
    }

    public void ResetGas()
    {
        currentGas = maxGas;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (gasAmountText != null)
            gasAmountText.text = $"Газ: {currentGas:F1} / {maxGas:F1} ед.\nДавление: {GetPressure():F0} атм";
    }

    void Start()
    {
        UpdateUI();
    }
}