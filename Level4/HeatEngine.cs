using UnityEngine;
using TMPro;

public class HeatEngine : MonoBehaviour
{
    [Header("Компоненты двигателя")]
    public Transform piston;           // Поршень (движущаяся часть)
    public Transform cylinder;         // Цилиндр (стационарная часть)
    public GameObject sparkPlug;       // Свеча зажигания
    public Transform loadPlatform;     // Платформа с грузом

    [Header("Трос (два сегмента)")]
    public LineRenderer ropeLineLeft;   // от поршня до шкива
    public LineRenderer ropeLineRight;  // от шкива до платформы
    public Transform ropePulley;           // точка шкива (объект Pulley)
    public Transform ropeAttachPiston;     // точка крепления на поршне
    public Transform ropeAttachLoad;       // точка крепления на платформе

    [Header("Точки касания троса (дочерние от шкива)")]
    public Transform ropeContactPiston;   // пустышка RopeContact_Piston
    public Transform ropeContactLoad;     // пустышка RopeContact_Load

    [Header("Вращение шкива")]
    public Transform pulleyWheel;        // вращающаяся часть шкива
    public float pulleyRadius = 0.2f;   // радиус шкива в метрах (подбирается под модель)
    public Vector3 pulleyRotationAxis = Vector3.right; // ось вращения (Space.Self)

    [Header("Второй шкив")]
    public Transform pulleyWheel2;           // вращающаяся часть второго шкива
    public Transform ropeContactSecondIn;    // точка входа (RopeContact_Second_In)
    public Transform ropeContactSecondOut;   // точка выхода (RopeContact_Second_Out)
    public LineRenderer ropeLineMiddle;      // сегмент троса между шкивами
    public float pulleyRadius2 = 0.5f;      // радиус второго шкива (можно такой же)
    public Vector3 pulleyRotationAxis2 = Vector3.right; // ось вращения

    [Header("Топливо")]
    public float maxFuel = 2f;         // Максимальное топливо (кг)
    public float currentFuel = 0f;
    public float fuelPerCycle = 0.1f;  // Расход за цикл

    [Header("Энергия и работа")]
    public float totalEnergyInput = 0f;    // Затраченная энергия (Дж)
    public float totalUsefulWork = 0f;     // Полезная работа (Дж)

    [Header("Физические параметры")]
    public float fuelEnergyDensity = 46e6f; // Удельная теплота сгорания (Дж/кг)
    public float efficiency = 0.35f;       // КПД двигателя (35%)
    public float workPerCycle = 11500f;    // Работа за цикл (Дж) при КПД 35%

    [Header("Анимация")]
    public float pistonStroke = 1.5f;      // Ход поршня
    public float cycleDuration = 0.5f;     // Длительность цикла
    public float loadRaisePerCycle = 0.3f; // Подъем груза за цикл
    public float maxLoadHeight = 5f;       // Максимальная высота подъема

    [Header("Визуальные эффекты")]
    public ParticleSystem explosionEffect;
    public ParticleSystem heatWasteEffect; // Красные волны потерь
    public ParticleSystem heatWasteEffect2;
    public Light sparkLight;
    public AudioClip ignitionSound;
    public AudioClip pistonSound;

    [Header("UI References")]
    public GameObject HeatPanel;
    public TextMeshProUGUI fuelText;
    public TextMeshProUGUI energyText;
    public TextMeshProUGUI workText;
    public TextMeshProUGUI efficiencyText;
    public GameObject progressBar;

    [Header("Задача")]
    public float targetWork = 2.3e7f;      // 2.3 * 10^4 кДж = 2.3e7 Дж
    public LevelExit levelExit;

    // Состояние
    private bool isCycling = false;
    private Vector3 pistonStartPos;
    private Vector3 loadStartPos;
    private AudioSource audioSource;
    private float currentLoadHeight = 0f;
    private bool heatpanelactive=false;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (piston != null)
            pistonStartPos = piston.localPosition;

        if (loadPlatform != null)
        {
            loadStartPos = loadPlatform.position;
            currentLoadHeight = 0f;
        }
        if (sparkLight != null) sparkLight.enabled = false;
        UpdateUI();

        if (ropeLineLeft != null)
            ropeLineLeft.positionCount = 2;
        if (ropeLineRight != null)
            ropeLineRight.positionCount = 2;
        if (ropeLineMiddle != null)
            ropeLineMiddle.positionCount = 2;
        UpdateRope();
    }

    void Update()
    {
        // Проверка завершения уровня
        if (totalUsefulWork >= targetWork && levelExit != null)
        {
            if (!levelExit.isActiveAndEnabled)
            {
                levelExit.ActivateExit();
                Debug.Log("Целевая работа достигнута! Выход открыт.");
            }
        }
    }

    public bool CanAddFuel()
    {
        return currentFuel < maxFuel;
    }

    public void AddFuel(float amount)
    {
        currentFuel = Mathf.Min(currentFuel + amount, maxFuel);
        UpdateUI();
        Debug.Log($"Топливо добавлено. Текущее: {currentFuel} кг / {maxFuel} кг");
    }

    // Вызывается из PlayerController по нажатию клавиши
    public void TryIgnite()
    {
        if (HeatPanel != null && !heatpanelactive)
        {
            HeatPanel.SetActive(true);
            heatpanelactive = true;

        }
        if (isCycling)
        {
            Debug.Log("Двигатель уже работает!");
            return;
        }

        if (currentFuel < fuelPerCycle)
        {
            // Можно добавить звуковой/визуальный сигнал недостатка топлива
            Debug.Log("Недостаточно топлива!");
            return;
        }

        StartCoroutine(IgnitionCycle());
    }

    System.Collections.IEnumerator IgnitionCycle()
    {
        isCycling = true;

        // Шаг 1: Сжигание топлива
        currentFuel -= fuelPerCycle;
        float energyFromFuel = fuelPerCycle * fuelEnergyDensity;
        totalEnergyInput += energyFromFuel;

        // Визуализация вспышки
        if (sparkPlug != null)
        {
            if (sparkLight != null) sparkLight.enabled = true;
            if (explosionEffect != null) explosionEffect.Play();
            if (ignitionSound != null) audioSource.PlayOneShot(ignitionSound);
        }

        yield return new WaitForSeconds(0.1f);

        // Шаг 2: Рабочий ход — поршень движется вверх, платформа поднимается
        float usefulEnergy = energyFromFuel * efficiency;
        totalUsefulWork += usefulEnergy;

        if (piston != null)
        {
            Vector3 pistonUpPos = pistonStartPos + Vector3.up * pistonStroke;
            float startHeight = currentLoadHeight;
            float targetHeight = Mathf.Min(startHeight + loadRaisePerCycle, maxLoadHeight);
            float upDuration = cycleDuration * 0.3f;
            float elapsed = 0f;

            while (elapsed < upDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / upDuration;

                // Движение поршня вверх
                piston.localPosition = Vector3.Lerp(pistonStartPos, pistonUpPos, t);

                // Синхронный подъём платформы
                if (loadPlatform != null)
                {
                    currentLoadHeight = Mathf.Lerp(startHeight, targetHeight, t);
                    loadPlatform.position = loadStartPos + Vector3.up * currentLoadHeight;
                }

                // Обновляем трос каждый кадр
                UpdateRope();
                yield return null;

                // Вращаем шкив пропорционально текущему подъёму за этот кадр
                if (pulleyWheel != null && pulleyRadius > 0f)
                {
                    // Приращение угла за кадр (радианы) = вертикальная скорость платформы / радиус
                    float verticalSpeed = loadRaisePerCycle / upDuration; // средняя скорость подъёма
                    float angularSpeed = verticalSpeed / pulleyRadius;    // рад/с
                    float angleDelta = angularSpeed * Time.deltaTime * Mathf.Rad2Deg;
                    pulleyWheel.Rotate(pulleyRotationAxis, angleDelta, Space.Self);
                }
                // Вращаем второй шкив
                if (pulleyWheel2 != null && pulleyRadius2 > 0f)
                {
                    float verticalSpeed = loadRaisePerCycle / (cycleDuration * 0.3f);
                    float angularSpeed = verticalSpeed / pulleyRadius2;
                    float angleDelta = angularSpeed * Time.deltaTime * Mathf.Rad2Deg;
                    pulleyWheel2.Rotate(pulleyRotationAxis2, angleDelta, Space.Self);
                }
            }

            // Фиксируем конечные позиции
            piston.localPosition = pistonUpPos;
            if (loadPlatform != null)
            {
                currentLoadHeight = targetHeight;
                loadPlatform.position = loadStartPos + Vector3.up * currentLoadHeight;
            }
            UpdateRope();

            if (pistonSound != null) audioSource.PlayOneShot(pistonSound);
        }

        // Шаг 3: Потери тепла (визуализация)
        if (heatWasteEffect != null)
            heatWasteEffect.Play();
        if (heatWasteEffect2 != null)
            heatWasteEffect2.Play();

        // Шаг 4: Возврат поршня вниз (платформа не опускается)
        if (piston != null)
        {
            float elapsed = 0f;
            Vector3 currentPos = piston.localPosition;
            float downDuration = cycleDuration * 0.7f;

            while (elapsed < downDuration)
            {
                elapsed += Time.deltaTime;
                piston.localPosition = Vector3.Lerp(currentPos, pistonStartPos, elapsed / downDuration);
                UpdateRope(); // трос будет визуально реагировать на движение поршня
                yield return null;
            }

            piston.localPosition = pistonStartPos;
            UpdateRope();
        }

        // Завершение
        if (sparkLight != null) sparkLight.enabled = false;

        UpdateUI();
        isCycling = false;

        Debug.Log($"Цикл завершен. Работа: {totalUsefulWork:F0} Дж, Энергия: {totalEnergyInput:F0} Дж");
    }


    void UpdateUI()
    {
        if (fuelText != null)
            fuelText.text = $"Топливо: {currentFuel:F1} / {maxFuel:F1} кг";

        if (energyText != null)
            energyText.text = $"Затрачено энергии: {totalEnergyInput / 1000:F0} кДж";

        if (workText != null)
            workText.text = $"Полезная работа: {totalUsefulWork / 1000:F0} кДж";

        if (efficiencyText != null)
        {
            float currentEfficiency = totalEnergyInput > 0 ? (totalUsefulWork / totalEnergyInput) * 100 : 0;
            efficiencyText.text = $"Текущий КПД: {currentEfficiency:F1}%";
        }

        if (progressBar != null)
        {
            float progress = Mathf.Clamp01(totalUsefulWork / targetWork);
            progressBar.transform.localScale = new Vector3(progress, 1, 1);
        }
    }

    void UpdateRope()
    {
        // Сегмент 1: поршень -> первый шкив (точка входа)
        if (ropeLineLeft != null && ropeAttachPiston != null && ropeContactPiston != null)
        {
            ropeLineLeft.SetPosition(0, ropeAttachPiston.position);
            ropeLineLeft.SetPosition(1, ropeContactPiston.position);
        }

        // Сегмент 2: первый шкив (точка выхода) -> второй шкив (точка входа)
        if (ropeLineMiddle != null && ropeContactLoad != null && ropeContactSecondIn != null)
        {
            ropeLineMiddle.SetPosition(0, ropeContactLoad.position);
            ropeLineMiddle.SetPosition(1, ropeContactSecondIn.position);
        }

        // Сегмент 3: второй шкив (точка выхода) -> платформа
        if (ropeLineRight != null && ropeContactSecondOut != null && ropeAttachLoad != null)
        {
            ropeLineRight.SetPosition(0, ropeContactSecondOut.position);
            ropeLineRight.SetPosition(1, ropeAttachLoad.position);
        }
    }
    // Для вычисления данных задачи
    public float GetTotalFuelUsed()
    {
        return maxFuel - currentFuel;
    }

    public float GetAchievedWork()
    {
        return totalUsefulWork;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;
        if (ropePulley == null || ropeAttachPiston == null || ropeAttachLoad == null) return;

        Vector3 pistonPos = ropeAttachPiston.position;
        Vector3 loadPos = ropeAttachLoad.position;
        Vector3 pulleyCenter = ropePulley.position;

        Vector3 dirToPiston = (pistonPos - pulleyCenter).normalized;
        Vector3 dirToLoad = (loadPos - pulleyCenter).normalized;

        Vector3 contactPiston = pulleyCenter + dirToPiston * pulleyRadius;
        Vector3 contactLoad = pulleyCenter + dirToLoad * pulleyRadius;

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(contactPiston, 0.05f);
        Gizmos.DrawSphere(contactLoad, 0.05f);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(pistonPos, contactPiston);
        Gizmos.DrawLine(loadPos, contactLoad);
    }

}