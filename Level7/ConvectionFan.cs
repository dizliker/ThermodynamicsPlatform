using UnityEngine;
using UnityEngine.UI;

public class ConvectionFan : MonoBehaviour
{
    [Header("Тепловые параметры")]
    public float maxHeatFlow = 250f;
    public float turbulenceThreshold = 0.7f;
    public float turbulencePenalty = 0.5f;
    public float motorHeatAccumSpeed = 0.4f;

    [Header("Визуализация")]
    public Renderer heaterRenderer;
    public Color emissionColor = Color.red;
    [Range(0f, 10f)] public float maxEmissionIntensity = 6f;
    public FanBladesRotation bladesRotation;
    public ParticleSystem turbulenceParticles;

    [Header("UI слайдеры")]
    public Slider intensitySlider;   // мощность
    public Slider motorHeatSlider;   // нагрев мотора (красный)

    [Header("Взаимодействие")]
    public float interactionRadius = 2.5f;
    public KeyCode increaseKey = KeyCode.Alpha3;
    public KeyCode decreaseKey = KeyCode.Alpha4;

    public float currentIntensity { get; private set; } = 0f;
    public float motorHeat { get; private set; } = 0f;

    private Material mat;
    private float emissionIntensity = 0f;
    private GameObject player;
   

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        
        if (heaterRenderer != null)
        {
            mat = heaterRenderer.material;
            mat.EnableKeyword("_EMISSION");
            SetEmission(0f);
        }
        if (bladesRotation != null) bladesRotation.SetSpeed(0f);
        if (turbulenceParticles != null) turbulenceParticles.Stop();
        if (intensitySlider != null) intensitySlider.value = 0f;
        if (motorHeatSlider != null) motorHeatSlider.value = 0f;
    }

    void Update()
    {
        // Нагрев мотора
        float accumulation = currentIntensity * motorHeatAccumSpeed;
        motorHeat += accumulation * Time.deltaTime;
        motorHeat -= 0.1f * Time.deltaTime; // остывание
        motorHeat = Mathf.Clamp01(motorHeat);

        // Эмиссия трубок
        float targetEmission = currentIntensity * maxEmissionIntensity;
        emissionIntensity = Mathf.Lerp(emissionIntensity, targetEmission, Time.deltaTime * 5f);
        SetEmission(emissionIntensity);

        // Вращение лопастей
        if (bladesRotation != null)
            bladesRotation.SetSpeed(currentIntensity);

        // Турбулентность
        bool isTurbulent = (currentIntensity > turbulenceThreshold && motorHeat < 0.9f);
        if (turbulenceParticles != null)
        {
            if (isTurbulent && !turbulenceParticles.isPlaying)
                turbulenceParticles.Play();
            else if (!isTurbulent && turbulenceParticles.isPlaying)
                turbulenceParticles.Stop();
        }

        // Взаимодействие
        bool nearby = IsPlayerNearby();
        if (nearby && Time.timeScale > 0)
        {
            if (Input.GetKeyDown(increaseKey)) IncreaseIntensity();
            if (Input.GetKeyDown(decreaseKey)) DecreaseIntensity();
        }

       
        // Обновление слайдеров
        if (intensitySlider != null) intensitySlider.value = currentIntensity;
        if (motorHeatSlider != null) motorHeatSlider.value = motorHeat;
    }

    public float GetCurrentHeatFlow()
    {
        if (motorHeat >= 0.9f) return 0f;
        float efficiency = (currentIntensity > turbulenceThreshold) ? turbulencePenalty : 1f;
        float heatFactor = Mathf.Clamp01(1f - motorHeat);
        return maxHeatFlow * currentIntensity * efficiency * heatFactor;
    }

    public void IncreaseIntensity() => currentIntensity = Mathf.Min(1f, currentIntensity + 0.05f);
    public void DecreaseIntensity() => currentIntensity = Mathf.Max(0f, currentIntensity - 0.05f);

    private void SetEmission(float intensity)
    {
        if (mat != null)
            mat.SetColor("_EmissionColor", emissionColor * intensity);
    }

    private bool IsPlayerNearby()
    {
        if (player == null) return false;
        return Vector3.Distance(transform.position, player.transform.position) <= interactionRadius;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}