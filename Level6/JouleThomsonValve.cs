using UnityEngine;
using TMPro;

public class JouleThomsonValve : MonoBehaviour
{
    [Header("Ссылки")]
    public GasTank gasTank;
    public CondensationCollector collector;
    public Candle nearbyCandle;

    [Header("Настройки дросселя")]
    public float maxAngle = 360f;
    public float angleStep = 10f;
    public float flowRatePerDegree = 0.008f;
    public float mu = 0.4f;
    public float ambientPressure = 1f;

    [Header("Заморозка")]
    public float freezeTempThreshold = -15f;
    public float freezeAccumPerSec = 0.15f;
    public float maxFreeze = 1f;
    public float defrostRateFromCandle = 0.5f;
    public float naturalDefrostRate = 0.01f;

    [Header("Конденсация")]
    public float condensationCoeff = 0.002f;

    [Header("Взаимодействие")]
    public float interactionRadius = 2.5f;

    [Header("UI")]
    public TextMeshProUGUI tempText;
    public TextMeshProUGUI angleText;
    public TextMeshProUGUI freezeText;

    [Header("Эффекты")]
    public ParticleSystem freezeParticles; // снежинки

    [Header("Визуальное вращение колеса")]
    public Transform valveWheel;
    public Vector3 wheelRotationAxis = Vector3.right;

    private float currentAngle = 0f;
    private GameObject player;
    private float freezeAmount = 0f;
    private bool isBlockedByCandle = false;
    private float currentOutletTemp = 20f;
    private bool isFrozen = false;

    void Start()
    {
        currentAngle = 0f;
        player = GameObject.FindGameObjectWithTag("Player");
        if (valveWheel != null)
            valveWheel.localEulerAngles = Vector3.zero;
    }

    void Update()
    {
        // 1. Отогрев свечой
        if (nearbyCandle != null && nearbyCandle.currentState == Candle.CandleState.On && freezeAmount > 0f)
        {
            freezeAmount -= defrostRateFromCandle * Time.deltaTime;
            freezeAmount = Mathf.Max(freezeAmount, 0f);
        }

        // 2. Блокировка горящей свечой
        bool candleIsOn = (nearbyCandle != null && nearbyCandle.currentState == Candle.CandleState.On);
        if (candleIsOn)
        {
            if (!isBlockedByCandle) isBlockedByCandle = true;
            collector.AddCondensationRate(0f);
            UpdateUI();
            UpdateFreezeParticles();
            UpdateWheelRotation();
            return;
        }
        else isBlockedByCandle = false;

        isFrozen = freezeAmount >= maxFreeze;

        // 3. Вращение вентиля (только если игрок рядом, не замёрз и не заблокирован свечой)
        if (IsPlayerNearby() && !isFrozen)
        {
            if (Input.GetKeyDown(KeyCode.E))
                currentAngle = Mathf.Min(currentAngle + angleStep, maxAngle);
            if (Input.GetKeyDown(KeyCode.F))
                currentAngle = Mathf.Max(currentAngle - angleStep, 0f);
        }

        float openness = currentAngle / maxAngle;
        float flowRate = openness * flowRatePerDegree;

        if (isFrozen)
        {
            collector.AddCondensationRate(0f);
        }
        else
        {
            if (flowRate > 0f)
                gasTank.ConsumeGas(flowRate * Time.deltaTime);

            if (flowRate > 0f)
            {
                float P_in = gasTank.GetPressure();
                float deltaP_eff = (P_in - ambientPressure) * openness;
                currentOutletTemp = gasTank.gasTemp - mu * deltaP_eff;
                currentOutletTemp = Mathf.Clamp(currentOutletTemp, -30f, 50f);
            }
            else
            {
                currentOutletTemp = Mathf.Lerp(currentOutletTemp, gasTank.gasTemp, Time.deltaTime * 2f);
            }

            if (flowRate > 0f && currentOutletTemp < freezeTempThreshold)
            {
                freezeAmount += freezeAccumPerSec * Time.deltaTime;
                freezeAmount = Mathf.Min(freezeAmount, maxFreeze);
            }
            else if (freezeAmount > 0f)
            {
                freezeAmount -= naturalDefrostRate * Time.deltaTime;
                freezeAmount = Mathf.Max(freezeAmount, 0f);
            }

            if (flowRate > 0f && currentOutletTemp < 0f)
            {
                float condensationRate = condensationCoeff * Mathf.Abs(currentOutletTemp) * flowRate;
                collector.AddCondensationRate(condensationRate);
            }
            else
            {
                collector.AddCondensationRate(0f);
            }
        }

        UpdateUI();
        UpdateFreezeParticles();
        UpdateWheelRotation();

        if (gasTank.currentGas <= 0f && collector.currentLiters < collector.targetLiters)
            RestartLevel();
    }

    private bool IsPlayerNearby()
    {
        if (player == null) return false;
        return Vector3.Distance(transform.position, player.transform.position) <= interactionRadius;
    }

    private void UpdateUI()
    {
        if (tempText != null) tempText.text = $"Текущая температура:{currentOutletTemp:F0}°C";
        if (angleText != null) angleText.text = $"Вентиль повернут на: {(currentAngle / maxAngle * 100):F0}%";
        if (freezeText != null) freezeText.text = $"Вентиль замёрз на: {(freezeAmount / maxFreeze * 100):F0}%";
    }

    private void UpdateFreezeParticles()
    {
        if (freezeParticles == null) return;
        float intensity = freezeAmount / maxFreeze;
        if (intensity > 0.01f)
        {
            if (!freezeParticles.isPlaying) freezeParticles.Play();
            var emission = freezeParticles.emission; // получаем свежий модуль
            var rate = emission.rateOverTime;
            rate.constant = Mathf.Lerp(5f, 40f, intensity);
            emission.rateOverTime = rate;
        }
        else
        {
            if (freezeParticles.isPlaying) freezeParticles.Stop();
        }
    }

    private void UpdateWheelRotation()
    {
        if (valveWheel == null) return;
        float angle = currentAngle % 360;
        valveWheel.localEulerAngles = wheelRotationAxis * angle;
    }

    private void RestartLevel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}