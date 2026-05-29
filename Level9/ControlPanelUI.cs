using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ControlPanelUI : MonoBehaviour
{
    public EntropyChamber chamber;
    public GameObject gateVisual;
    public Color gateClosedColor = Color.gray;
    public Color gateOpenMode0Color = Color.red;
    public Color gateOpenMode1Color = Color.blue;

    public TextMeshProUGUI gateStatusText;
    public TextMeshProUGUI fuelText;
    public TextMeshProUGUI modeText;
    public TextMeshProUGUI entropyText;

    public int maxFuel = 100;
    public float fuelConsumptionRate = 25f;
    public float interactionRange = 2.5f;

    public GameObject fuelCanisterPrefab;
    public Transform[] spawnPoints;
    public int respawnCount = 10;

    private float currentFuel = 0f;
    private bool isGateOpen = false;
    private int currentMode = 0;
    private Transform player;
    private Renderer gateRenderer;
    private bool wasFuelPositive = false;  // было ли топливо >0 когда-либо
    private bool respawnRequested = false; // спавн уже вызван в текущем цикле

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
        else Debug.LogError("Player not found!");

        if (gateVisual != null) gateRenderer = gateVisual.GetComponent<Renderer>();
        UpdateGateColor(false, 0);
        SetMode(0);
    }

    void Update()
    {
        if (chamber == null) return;
        bool nearby = IsPlayerNearby();
        UpdateUI();

        if (nearby && !chamber.isIsolated)
        {
            if (Input.GetKey(KeyCode.E))
            {
                if (!isGateOpen && currentFuel > 0f)
                    SetGateOpen(true, currentMode);
            }
            else
            {
                if (isGateOpen)
                    SetGateOpen(false, currentMode);
            }
            if (Input.GetKeyDown(KeyCode.Alpha1)) SetMode(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SetMode(1);
            if (Input.GetKeyDown(KeyCode.R)) RequestIsolate();
        }
        else if (isGateOpen)
        {
            SetGateOpen(false, currentMode);
        }

        if (isGateOpen && !chamber.isIsolated)
        {
            currentFuel -= fuelConsumptionRate * Time.deltaTime;
            if (currentFuel <= 0f)
            {
                currentFuel = 0f;
                SetGateOpen(false, currentMode);
            }
        }

        // Запоминаем, что топливо когда-то было >0
        if (currentFuel > 0f) wasFuelPositive = true;

        // Спавним канистры, только если:
        // - топливо когда-то было >0
        // - сейчас топливо 0
        // - на сцене нет канистр
        // - и мы ещё не спавнили в этом цикле
        if (wasFuelPositive && currentFuel <= 0f && FindObjectsOfType<FuelCanister>().Length == 0 && !respawnRequested)
        {
            RespawnCanisters();
            respawnRequested = true;
        }

        // Если топливо снова стало >0 (игрок собрал канистру), разрешаем спавн при следующем опустошении
        if (currentFuel > 0f && respawnRequested)
        {
            respawnRequested = false;
        }
    }

    bool IsPlayerNearby() => player != null && Vector3.Distance(transform.position, player.position) <= interactionRange;

    void SetGateOpen(bool open, int mode)
    {
        if (open && currentFuel <= 0f)
        {
            Debug.Log("Нет топлива! Соберите канистры.");
            return;
        }
        isGateOpen = open;
        currentMode = mode;
        chamber?.SetGateOpen(open, mode);
        UpdateGateColor(open, mode);
    }

    void SetMode(int mode)
    {
        currentMode = mode;
        if (isGateOpen) chamber?.SetGateOpen(true, mode);
        if (modeText != null)
            modeText.text = (mode == 0) ? "КРАСНЫЕ → ВПРАВО" : "СИНИЕ → ВЛЕВО";
        if (isGateOpen) UpdateGateColor(true, mode);
    }

    void UpdateGateColor(bool open, int mode)
    {
        if (gateRenderer == null) return;
        Color targetColor = gateClosedColor;
        if (open) targetColor = (mode == 0) ? gateOpenMode0Color : gateOpenMode1Color;
        gateRenderer.material.color = targetColor;
    }

    public void AddFuel(int amount)
    {
        currentFuel = Mathf.Min(currentFuel + amount, maxFuel);
    }

    void RequestIsolate()
    {
        if (chamber == null) return;
        float entropy = chamber.GetEntropyPercent();
        if (entropy <= 5f && !chamber.isIsolated)
        {
            chamber.IsolateSystem();
            FindObjectOfType<Level9_Manager>()?.OnIsolateSuccess();
        }
        else
        {
            Debug.Log($"Энтропия {entropy:F1}% > 5% — изоляция невозможна.");
        }
    }

    public float GetCurrentFuel() => currentFuel;

    void UpdateUI()
    {
        if (chamber == null) return;
        float entropy = chamber.GetEntropyPercent();
        if (entropyText != null) entropyText.text = $"Энтропия: {entropy:F1}%";
        if (gateStatusText != null) gateStatusText.text = isGateOpen ? "ДВЕРЦА ОТКРЫТА (удерживайте E)" : "ДВЕРЦА ЗАКРЫТА";
        if (fuelText != null) fuelText.text = $"Топливо: {Mathf.RoundToInt(currentFuel)}%";
    }

    void RespawnCanisters()
    {
        if (fuelCanisterPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("Не задан prefab канистры или точки спавна!");
            return;
        }

        int count = Mathf.Min(respawnCount, spawnPoints.Length);
        List<Transform> available = new List<Transform>(spawnPoints);
        for (int i = 0; i < count && available.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, available.Count);
            Transform point = available[randomIndex];
            available.RemoveAt(randomIndex);
            Instantiate(fuelCanisterPrefab, point.position, point.rotation);
        }
        Debug.Log($"Респавн канистр: {count} шт.");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}