using UnityEngine;
using System.Collections;
using System;

public class RefrigerationMachine : MonoBehaviour
{
    [System.Serializable]
    public class HeatSink
    {
        public string name;
        public float baseTemperature = 15f;      // Исходная температура в °C
        public float currentTemperature;         // Текущая температура
        public float heatCapacity = 1000f;       // Теплоёмкость (чем больше, тем медленнее нагрев)
        public float recoveryRate = 2f;          // Скорость остывания (°C в секунду)

        public ParticleSystem heatEffect;
        public float efficiencyMultiplier = 1f;

        // Конструктор для инициализации
        public void Init()
        {
            currentTemperature = baseTemperature;
        }
    }

        [Header("Теплоотводы")]
    public HeatSink[] heatSinks;
    public int currentHeatSinkIndex = -1; // -1 означает "не выбран"
    [Header("Динамический нагрев теплоотводов")]
    public float heatingPower = 10f; // Мощность нагрева теплоотвода (условная единица)

    [Header("Параметры машины")]
    public float coolingPower = 85f; // кВт (85 кВт из задачи)
    public float minFreezeRate = 0.5f; // Минимальная скорость заморозки (% в секунду)
    public float maxFreezeRate = 2f;   // Максимальная скорость заморозки

    [Header("Визуальные эффекты")]
    public ParticleSystem evaporatorEffect; // Эффект испарителя (холод)
    public ParticleSystem condenserEffect;  // Эффект конденсатора (тепло)
    public Light machineLight;
    public AudioClip machineStartSound;
    public AudioClip machineLoopSound;
    public AudioClip heatSinkSelectSound;
    [Header("Конденсатор - телепортация")]
    public Transform condenserParent;     // Родительский объект конденсатора
    public Transform[] heatSinkPositions; // Позиции для конденсатора у каждого теплоотвода
    public GameObject teleportEffect;

    [Header("Ссылки")]
    public IceBridge iceBridge;
    public Level5_Manager levelManager;
    [Header("Вентилятор конденсатора")]
    public FanRotation condenserFan; // Ссылка на скрипт вентилятора
    [Header("Рукоятка переключателя")]
    public SwitchLever machineLever; // Ссылка на скрипт рукоятки

    private bool isRunning = false;
    private AudioSource audioSource;
    private float currentEfficiency = 0f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Скрываем все эффекты теплоотводов
        // Инициализация теплоотводов
        foreach (HeatSink sink in heatSinks)
        {
            sink.Init();
            if (sink.heatEffect != null)
                sink.heatEffect.Stop();
        }
    }

    void Update()
    {

        UpdateHeatSinkTemperatures();

        // Проверяем ввод от игрока
        if (Input.GetKeyDown(KeyCode.E) && IsPlayerNearby())
        {
            if (currentHeatSinkIndex >= 0)
            {
                if (!isRunning)
                    StartMachine();
                else
                    StopMachine();
            }
            else
            {
                Debug.Log("Сначала выберите теплоотвод!");
            }
        }

        // Если машина работает, замораживаем мост
        if (isRunning && iceBridge != null)
        {
            float freezeRate = CalculateFreezeRate();
            iceBridge.Freeze(freezeRate * Time.deltaTime);
        }
    }

    bool IsPlayerNearby()
    {
        // Проверяем, находится ли игрок рядом с машиной
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return false;

        float distance = Vector3.Distance(transform.position, player.transform.position);
        
        return distance < 3f;
        
    }

    public void SelectHeatSink(int index)
    {
        if (index < 0 || index >= heatSinks.Length)
        {
            Debug.LogError($"Неверный индекс теплоотвода: {index}");
            return;
        }

        // Выключаем предыдущий теплоотвод
        if (currentHeatSinkIndex >= 0)
        {
            HeatSink prevSink = heatSinks[currentHeatSinkIndex];
            

            if (prevSink.heatEffect != null)
                prevSink.heatEffect.Stop();
        }

        // Включаем новый
        currentHeatSinkIndex = index;
        HeatSink newSink = heatSinks[index];

       
        if (heatSinkSelectSound != null)
            audioSource.PlayOneShot(heatSinkSelectSound);

        // ТЕПЕРЬ ПРОСТО ТЕЛЕПОРТИРУЕМ конденсатор к выбранному теплоотводу
        TeleportCondenserToHeatSink(index);

        // Пересчитываем эффективность
        currentEfficiency = CalculateEfficiency();


        if (levelManager != null)
            levelManager.OnEfficiencyChanged(currentEfficiency);
    }

    void StartMachine()
    {
        if (isRunning) return;

        isRunning = true;

        // Визуальные эффекты
        if (evaporatorEffect != null)
            evaporatorEffect.Play();

        if (condenserEffect != null)
            condenserEffect.Play();

        if (machineLight != null)
            machineLight.enabled = true;

        // Включаем эффект выбранного теплоотвода
        if (currentHeatSinkIndex >= 0)
        {
            HeatSink sink = heatSinks[currentHeatSinkIndex];
            if (sink.heatEffect != null)
                sink.heatEffect.Play();
        }

        // Звуки
        if (machineStartSound != null)
            audioSource.PlayOneShot(machineStartSound);

        if (machineLoopSound != null)
        {
            audioSource.clip = machineLoopSound;
            audioSource.loop = true;
            audioSource.Play();
        }
        if (condenserFan != null)
            condenserFan.SetActive(true);
        // Поворачиваем рукоятку в положение On
        if (machineLever != null)
            machineLever.TurnOn();


        Debug.Log("Холодильная машина запущена!");
    }

    void StopMachine()
    {
        if (!isRunning) return;

        isRunning = false;

        // Останавливаем эффекты
        if (evaporatorEffect != null)
            evaporatorEffect.Stop();

        if (condenserEffect != null)
            condenserEffect.Stop();

        if (machineLight != null)
            machineLight.enabled = false;

        // Останавливаем звук
        if (audioSource.isPlaying)
            audioSource.Stop();

        if (condenserFan != null)
            condenserFan.SetActive(false);
        if (machineLever != null)
            machineLever.TurnOff();


        Debug.Log("Холодильная машина остановлена.");
    }

    float CalculateEfficiency()
    {
        if (currentHeatSinkIndex < 0) return 0f;

        HeatSink sink = heatSinks[currentHeatSinkIndex];

        float T2 = 273.15f; // 0°C
        float T1 = sink.currentTemperature + 273.15f; // Используем текущую температуру!

        // Защита от слишком маленькой разницы (чтобы избежать бесконечности)
        float deltaT = T1 - T2;
        if (deltaT < 0.1f) deltaT = 0.1f;

        float carnotEfficiency = T2 / deltaT;
        return carnotEfficiency * sink.efficiencyMultiplier;
    }

    float CalculateFreezeRate()
    {
        // Базовая скорость * эффективность
        float efficiency = CalculateEfficiency();

        // Нормализуем эффективность для использования в качестве множителя скорости
        // (самая холодная вода +5°C даёт эффективность ~54.6)
        float normalizedEfficiency = Mathf.Clamp01(efficiency / 55f);

        return Mathf.Lerp(minFreezeRate, maxFreezeRate, normalizedEfficiency);
    }

    public float GetCurrentEfficiency()
    {
        return CalculateEfficiency();
    }

    public string GetCurrentHeatSinkName()
    {
        if (currentHeatSinkIndex < 0) return "Не выбран";
        return heatSinks[currentHeatSinkIndex].name;
    }
    void TeleportCondenserToHeatSink(int heatSinkIndex)
    {
        if (condenserParent == null)
        {
            Debug.LogError("Condenser Parent не назначен!");
            return;
        }

        if (heatSinkIndex < 0 || heatSinkIndex >= heatSinkPositions.Length)
        {
            Debug.LogError($"Неверный индекс для телепортации: {heatSinkIndex}");
            return;
        }

        if (heatSinkPositions[heatSinkIndex] == null)
        {
            Debug.LogError($"Позиция для теплоотвода {heatSinkIndex} не назначена!");
            return;
        }

        // Эффект телепортации из старой позиции
        if (teleportEffect != null)
        {
            Instantiate(teleportEffect, condenserParent.position, Quaternion.identity);
        }

        // Телепортируем в новую позицию
        condenserParent.position = heatSinkPositions[heatSinkIndex].position;
        condenserParent.rotation = heatSinkPositions[heatSinkIndex].rotation;

        // Эффект телепортации в новой позиции
        if (teleportEffect != null)
        {
            Instantiate(teleportEffect, condenserParent.position, Quaternion.identity);
        }

        Debug.Log($"Конденсатор телепортирован к теплоотводу {heatSinks[heatSinkIndex].name}");
    }

    void UpdateHeatSinkTemperatures()
    {
        for (int i = 0; i < heatSinks.Length; i++)
        {
            HeatSink sink = heatSinks[i];

            if (i == currentHeatSinkIndex && isRunning)
            {
                // Работает машина – теплоотвод нагревается
                // Чем больше холодопроизводительность, тем сильнее нагрев
                float heat = heatingPower * Time.deltaTime;
                sink.currentTemperature += heat / sink.heatCapacity;

                // Ограничиваем разумным максимумом (например, +50°C от базы)
                sink.currentTemperature = Mathf.Min(sink.baseTemperature + 50f, sink.currentTemperature);
            }
            else
            {
                // Не используется – остывает до базовой температуры
                sink.currentTemperature = Mathf.MoveTowards(sink.currentTemperature, sink.baseTemperature, sink.recoveryRate * Time.deltaTime);
            }
        }
    }

    // Для отображения в редакторе
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 3f);
    }
}