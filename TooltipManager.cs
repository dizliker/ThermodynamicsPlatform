using UnityEngine;
using TMPro;

public class TooltipManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipText;

    private float currentDuration = 0f;
    private bool autoHide = false;

    void Start()
    {
        // Если ссылки не назначены, пытаемся найти на сцене
        if (tooltipPanel == null)
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
                tooltipPanel = canvas.transform.Find("TooltipPanel")?.gameObject;
        }
        if (tooltipText == null && tooltipPanel != null)
            tooltipText = tooltipPanel.GetComponentInChildren<TextMeshProUGUI>();

        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    public void ShowTooltip(string message, float duration = 3f, bool autoHide = true)
    {
        if (tooltipPanel == null || tooltipText == null) return;

        tooltipText.text = message;
        tooltipPanel.SetActive(true);

        this.autoHide = autoHide;
        if (autoHide)
        {
            currentDuration = duration;
            StartCoroutine(HideAfterDelay(duration));
        }
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);

        StopAllCoroutines();
    }

    private System.Collections.IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HideTooltip();
    }
}