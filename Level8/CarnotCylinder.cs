using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class CarnotCylinder : MonoBehaviour
{
    [Header("Поршень и геометрия")]
    public Transform piston;
    public float minHeight = 0f;
    public float maxHeight = 2f;
    private float currentHeight;

    [Header("Параметры газа")]
    public float gasTemperature = 300f;
    public float gamma = 1.4f;
    private float currentVolume;

    [Header("Резервуары")]
    private HeatReservoir activeReservoir = null;

    [Header("Цикл Карно")]
    public int currentStep = 1;
    public float[] targetVolumes = { 0.8f, 1.0f, 0.4f, 0.0f };
    public int cyclesCompleted = 0;
    public int requiredCycles = 5;

    [Header("Автоматическое движение поршня")]
    public float autoMoveSpeed = 1.2f;
    private bool isAutoMoving = false;
    private float targetAutoVolume = 0f;

    [Header("Визуализация (труба)")]
    public Transform cylinderConnectionPoint;
    private LineRenderer activePipeLine;
    public Material pipeMaterialHot;
    public Material pipeMaterialCold;

    [Header("Взаимодействие")]
    public float interactionRadius = 2.5f;

    [Header("UI")]
    public TextMeshProUGUI stepText;
    public TextMeshProUGUI tempText;
    public TextMeshProUGUI volumeText;
    public TextMeshProUGUI cyclesText;

    [Header("Визуализация газа (молекулы)")]
    public GameObject gasParticlePrefab;
    public int particleCount = 50;
    public Vector3 spawnAreaMin = new Vector3(-0.8f, 0f, -0.8f);
    public Vector3 spawnAreaMax = new Vector3(0.8f, 2f, 0.8f);
    private List<GasParticle> gasParticles = new List<GasParticle>();

    public event System.Action<int> OnCycleCompleted;
    private GameObject player;

    private Vector3 cylinderLocalMin;
    private Vector3 cylinderLocalMax;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        currentHeight = minHeight;
        UpdateVolumeFromHeight();

        BoxCollider col = GetComponent<BoxCollider>();
        if (col != null)
        {
            cylinderLocalMin = col.center - col.size * 0.5f;
            cylinderLocalMax = col.center + col.size * 0.5f;
        }
        else
        {
            cylinderLocalMin = new Vector3(-0.9f, 0f, -0.9f);
            cylinderLocalMax = new Vector3(0.9f, maxHeight, 0.9f);
        }

        SpawnGasParticles();
        UpdateAllParticlesTemperature();
        UpdateAllParticlesVolume();
        UpdateUI();
    }

    void Update()
    {
        if (Time.timeScale == 0) return;
        HandlePistonInput();
        UpdatePistonVisual();
    }

    public void GetCylinderWorldBounds(out Vector3 minWorld, out Vector3 maxWorld)
    {
        minWorld = transform.TransformPoint(cylinderLocalMin);
        maxWorld = transform.TransformPoint(cylinderLocalMax);
    }

    private void HandlePistonInput()
    {
        if (isAutoMoving) return;
        if (!IsPlayerNearby()) return;

        if (currentStep == 2 || currentStep == 4)
        {
            if (Input.GetKeyDown(KeyCode.R))
                OnDisconnectRequest();
            return;
        }

        float delta = 0f;
        if (Input.GetKey(KeyCode.W)) delta = +2f * Time.deltaTime;
        if (Input.GetKey(KeyCode.S)) delta = -2f * Time.deltaTime;
        if (delta != 0f) MovePiston(delta);
        if (Input.GetKeyDown(KeyCode.R)) OnDisconnectRequest();
    }

    public void MovePiston(float deltaHeight)
    {
        // Запрещаем ручное движение на адиабатических шагах
        if (currentStep == 2 || currentStep == 4) return;

        // Проверка направления движения на изотермических шагах
        if (currentStep == 1 && activeReservoir != null && activeReservoir.type == HeatReservoir.ReservoirType.Heater)
        {
            // Шаг 1: разрешено только расширение (вверх)
            if (deltaHeight < 0)
            {
                Debug.Log("На шаге 1 (изотермическое расширение) нельзя сжимать газ!");
                return;
            }
        }
        else if (currentStep == 3 && activeReservoir != null && activeReservoir.type == HeatReservoir.ReservoirType.Cooler)
        {
            // Шаг 3: разрешено только сжатие (вниз)
            if (deltaHeight > 0)
            {
                Debug.Log("На шаге 3 (изотермическое сжатие) нельзя расширять газ!");
                return;
            }
        }

        float newHeight = currentHeight + deltaHeight;

        // Ограничения по целевым объёмам
        if (currentStep == 1 && activeReservoir != null && activeReservoir.type == HeatReservoir    .ReservoirType.Heater)
        {
            float maxAllowedVolume = targetVolumes[0];
            float maxAllowedHeight = minHeight + (maxHeight - minHeight) * maxAllowedVolume;
            if (newHeight > maxAllowedHeight + 0.01f)
            {
                Debug.Log($"Нельзя поднимать поршень выше {maxAllowedVolume * 100}% объёма (сначала отключи нагреватель).");
                return;
            }
            newHeight = Mathf.Min(newHeight, maxAllowedHeight);
        }
        else if (currentStep == 3 && activeReservoir != null && activeReservoir.type == HeatReservoir.ReservoirType.Cooler)
        {
            float minAllowedVolume = targetVolumes[2];
            float minAllowedHeight = minHeight + (maxHeight - minHeight) * minAllowedVolume;
            if (newHeight < minAllowedHeight - 0.01f)
            {
                Debug.Log($"Нельзя опускать поршень ниже {minAllowedVolume * 100}% объёма (сначала отключи холодильник).");
                return;
            }
            newHeight = Mathf.Max(newHeight, minAllowedHeight);
        }
        else
        {
            newHeight = Mathf.Clamp(newHeight, minHeight, maxHeight);
        }

        if (Mathf.Approximately(newHeight, currentHeight)) return;

        float oldVolume = currentVolume;
        currentHeight = newHeight;
        UpdateVolumeFromHeight();

        if (activeReservoir != null)
        {
            gasTemperature = activeReservoir.temperatureKelvin;
        }
        else
        {
            // Адиабатическое изменение температуры с ограничением
            if (currentVolume > 0f && oldVolume > 0f)
            {
                float newTemp = gasTemperature * Mathf.Pow(oldVolume / currentVolume, gamma - 1f);
                gasTemperature = Mathf.Clamp(newTemp, 100f, 1500f);
            }
        }

        UpdateAllParticlesTemperature();
        UpdateAllParticlesVolume();
        CheckStepCompletion(false);
        UpdateUI();
    }

    private void UpdateVolumeFromHeight()
    {
        currentVolume = (currentHeight - minHeight) / (maxHeight - minHeight);
        currentVolume = Mathf.Clamp01(currentVolume);
    }

    private bool IsStepConditionSatisfied()
    {
        float target = targetVolumes[currentStep - 1];
        bool volumeOk = Mathf.Abs(currentVolume - target) < 0.02f;
        if (!volumeOk) return false;

        switch (currentStep)
        {
            case 1: return activeReservoir != null && activeReservoir.type == HeatReservoir.ReservoirType.Heater;
            case 2: return activeReservoir == null;
            case 3: return activeReservoir != null && activeReservoir.type == HeatReservoir.ReservoirType.Cooler;
            case 4: return activeReservoir == null;
            default: return false;
        }
    }

    private void CheckStepCompletion(bool isAuto)
    {
        if (IsStepConditionSatisfied())
        {
            NextStep();
        }
        else if (currentStep == 2 && Mathf.Approximately(currentVolume, targetVolumes[1]))
        {
            NextStep();
        }
        else if (currentStep == 4 && Mathf.Approximately(currentVolume, targetVolumes[3]))
        {
            NextStep();
        }
    }

    private void NextStep()
    {
        if (currentStep < 4)
        {
            currentStep++;
            Debug.Log($"Шаг {currentStep}: {GetStepDescription()}");
        }
        else
        {
            CompleteCycle();
        }
        UpdateUI();
    }

    private void CompleteCycle()
    {
        cyclesCompleted++;
        OnCycleCompleted?.Invoke(cyclesCompleted);
        Debug.Log($"Цикл Карно #{cyclesCompleted} завершён!");

        currentHeight = minHeight;
        UpdateVolumeFromHeight();
        currentStep = 1;

        if (activeReservoir != null)
        {
            activeReservoir.SetConnected(false);
            activeReservoir = null;
            DestroyPipe();
        }

        // Пересоздаём молекулы для нового цикла (чтобы они не застревали)
        RespawnGasParticles();
        UpdateAllParticlesVolume();
        UpdateAllParticlesTemperature();
        UpdateUI();
    }

    private void OnDisconnectRequest()
    {
        if (currentStep == 1 && activeReservoir != null && activeReservoir.type == HeatReservoir.ReservoirType.Heater)
        {
            if (currentVolume >= 0.78f)
            {
                StartAutoMove(targetVolumes[1]);
                DisconnectAll();
                return;
            }
            else
            {
                Debug.Log($"Сначала поднимите поршень до {targetVolumes[0] * 100}% объёма (сейчас {currentVolume * 100:F0}%).");
                return;
            }
        }
        else if (currentStep == 2)
        {
            if (Mathf.Approximately(currentVolume, targetVolumes[1]))
                NextStep();
            else
                StartAutoMove(targetVolumes[1]);
            DisconnectAll();
            return;
        }
        else if (currentStep == 3 && activeReservoir != null && activeReservoir.type == HeatReservoir.ReservoirType.Cooler)
        {
            if (currentVolume <= 0.42f)
            {
                StartAutoMove(targetVolumes[3]);
                DisconnectAll();
                return;
            }
            else
            {
                Debug.Log($"Сначала опустите поршень до {targetVolumes[2] * 100}% объёма (сейчас {currentVolume * 100:F0}%).");
                return;
            }
        }
        else if (currentStep == 4)
        {
            if (Mathf.Approximately(currentVolume, targetVolumes[3]))
                NextStep();
            else
                StartAutoMove(targetVolumes[3]);
            DisconnectAll();
            return;
        }

        DisconnectAll();
    }

    private void StartAutoMove(float targetVolume)
    {
        if (isAutoMoving) return;
        targetAutoVolume = Mathf.Clamp01(targetVolume);

        // Если начинается адиабатическое сжатие (шаг 4), пересоздаём молекулы, чтобы избежать застревания
        if (currentStep == 4)
        {
            RespawnGasParticles();
        }

        if (Mathf.Approximately(currentVolume, targetAutoVolume))
        {
            CheckStepCompletion(true);
            return;
        }

        isAutoMoving = true;
        StartCoroutine(AutoMovePiston());
    }

    private IEnumerator AutoMovePiston()
    {
        while (isAutoMoving)
        {
            float currentVol = currentVolume;
            float step = autoMoveSpeed * Time.deltaTime;
            float newVol = Mathf.MoveTowards(currentVol, targetAutoVolume, step);
            if (Mathf.Approximately(newVol, currentVol) && Mathf.Approximately(currentVol, targetAutoVolume))
                break;

            float newHeight = minHeight + (maxHeight - minHeight) * newVol;
            float oldVolume = currentVolume;
            currentHeight = newHeight;
            UpdateVolumeFromHeight();

            if (activeReservoir == null && currentVolume > 0f && oldVolume > 0f)
            {
                float newTemp = gasTemperature * Mathf.Pow(oldVolume / currentVolume, gamma - 1f);
                gasTemperature = Mathf.Clamp(newTemp, 100f, 1500f);
            }
            UpdateAllParticlesTemperature();
            UpdateAllParticlesVolume();
            UpdatePistonVisual();
            UpdateUI();
            yield return null;
        }

        isAutoMoving = false;
        CheckStepCompletion(true);
    }

    public void ConnectReservoir(HeatReservoir reservoir)
    {
        if (reservoir == null) return;
        if (currentStep == 2 || currentStep == 4)
        {
            Debug.Log("Сейчас адиабатический процесс — нельзя подключать резервуар.");
            return;
        }
        if (activeReservoir == reservoir) return;
        if (activeReservoir != null)
            activeReservoir.SetConnected(false);
        activeReservoir = reservoir;
        activeReservoir.SetConnected(true);
        CreatePipeToReservoir();
        gasTemperature = activeReservoir.temperatureKelvin;
        UpdateAllParticlesTemperature();
        Debug.Log($"Подключён {reservoir.type}");
        UpdateUI();
    }

    private void DisconnectAll()
    {
        if (activeReservoir != null)
        {
            activeReservoir.SetConnected(false);
            activeReservoir = null;
        }
        DestroyPipe();
        Debug.Log("Резервуары отключены (адиабатический режим)");
        UpdateUI();
    }

    private void CreatePipeToReservoir()
    {
        DestroyPipe();
        if (activeReservoir == null) return;
        GameObject pipeObj = new GameObject("PipeLine");
        pipeObj.transform.SetParent(transform);
        activePipeLine = pipeObj.AddComponent<LineRenderer>();
        activePipeLine.positionCount = 2;
        activePipeLine.startWidth = 0.1f;
        activePipeLine.endWidth = 0.1f;
        UpdatePipeMaterial();
    }

    private void UpdatePipeMaterial()
    {
        if (activePipeLine == null) return;
        if (activeReservoir == null)
        {
            DestroyPipe();
            return;
        }
        activePipeLine.material = (activeReservoir.type == HeatReservoir.ReservoirType.Heater) ? pipeMaterialHot : pipeMaterialCold;
    }

    private void UpdatePipeLine()
    {
        if (activePipeLine == null) return;
        if (activeReservoir == null)
        {
            DestroyPipe();
            return;
        }
        Vector3 start = cylinderConnectionPoint != null ? cylinderConnectionPoint.position : transform.position;
        Vector3 end = activeReservoir.transform.position;
        activePipeLine.SetPosition(0, start);
        activePipeLine.SetPosition(1, end);
        UpdatePipeMaterial();
    }

    private void DestroyPipe()
    {
        if (activePipeLine != null)
            Destroy(activePipeLine.gameObject);
        activePipeLine = null;
    }

    private void UpdatePistonVisual()
    {
        if (piston != null)
        {
            Vector3 pos = piston.localPosition;
            pos.y = currentHeight;
            piston.localPosition = pos;
        }
        if (activePipeLine != null)
            UpdatePipeLine();
    }

    // ========== Управление визуализацией газа ==========
    private void SpawnGasParticles()
    {
        if (gasParticlePrefab == null)
        {
            Debug.LogWarning("Gas Particle Prefab not assigned!");
            return;
        }

        foreach (var p in gasParticles)
            if (p != null) Destroy(p.gameObject);
        gasParticles.Clear();

        for (int i = 0; i < particleCount; i++)
        {
            Vector3 localPos = new Vector3(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y),
                Random.Range(spawnAreaMin.z, spawnAreaMax.z)
            );
            Vector3 worldPos = transform.TransformPoint(localPos);
            GameObject particleObj = Instantiate(gasParticlePrefab, worldPos, Random.rotation);
            particleObj.transform.SetParent(transform);
            GasParticle gp = particleObj.GetComponent<GasParticle>();
            if (gp != null)
            {
                gp.Initialize(this);
                gasParticles.Add(gp);
            }
        }
    }

    // Новый метод: пересоздаёт молекулы (удаляет старые и создаёт новые)
    private void RespawnGasParticles()
    {
        SpawnGasParticles();
        UpdateAllParticlesVolume();    // применить текущий объём к масштабу
        UpdateAllParticlesTemperature(); // применить температуру к цвету/скорости
    }

    private void UpdateAllParticlesTemperature()
    {
        foreach (GasParticle p in gasParticles)
            if (p != null) p.UpdateTemperature(gasTemperature);
    }

    private void UpdateAllParticlesVolume()
    {
        foreach (GasParticle p in gasParticles)
            if (p != null) p.SetVolumeScale(currentVolume);
    }

    private void UpdateUI()
    {
        if (stepText != null) stepText.text = $"Шаг: {currentStep}/4\n{GetStepDescription()}";
        if (tempText != null) tempText.text = $"Температура газа: {gasTemperature:F0} K";
        if (volumeText != null) volumeText.text = $"Объём: {currentVolume * 100:F0}%";
        if (cyclesText != null) cyclesText.text = $"Циклов: {cyclesCompleted}/{requiredCycles}";
    }

    private string GetStepDescription()
    {
        switch (currentStep)
        {
            case 1: return "Изотермическое расширение (подключи нагреватель E, подними до 80%)";
            case 2: return "Адиабатическое расширение (нажми R для автоматического движения до 100%)";
            case 3: return "Изотермическое сжатие (подключи холодильник E, опусти до 40%)";
            case 4: return "Адиабатическое сжатие (нажми R для автоматического движения до 0%)";
            default: return "";
        }
    }

    public bool IsObjectiveComplete() => cyclesCompleted >= requiredCycles;
    public bool IsAutoMoving() => isAutoMoving;

    private bool IsPlayerNearby()
    {
        if (player == null) return false;
        return Vector3.Distance(transform.position, player.transform.position) <= interactionRadius;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);

        Gizmos.color = Color.yellow;
        Vector3 center = (spawnAreaMin + spawnAreaMax) / 2f;
        Vector3 size = spawnAreaMax - spawnAreaMin;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(center, size);
    }
}