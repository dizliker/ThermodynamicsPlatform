using UnityEngine;
using UnityEngine.UI;

public class RadiationLamp : MonoBehaviour
{
    [Header("Тепловые параметры")]
    public float maxHeatFlow = 400f;
    public float overheatThreshold = 0.6f;
    public float overheatAccumSpeed = 0.6f;
    public float coolDownSpeed = 0.3f;

    [Header("Визуализация")]
    public Renderer lampRenderer;
    public Color emissionColor = Color.red;
    [Range(0f, 10f)] public float maxEmissionIntensity = 8f;
    public Light lampLight;
    public float maxLightIntensity = 3f;
    public ParticleSystem heatWaveParticles;
    public float maxParticleRate = 50f;

    [Header("UI слайдеры")]
    public Slider intensitySlider;
    public Slider overheatSlider;

    [Header("Взаимодействие")]
    public float interactionRadius = 2.5f;
    public KeyCode increaseKey = KeyCode.Alpha5;
    public KeyCode decreaseKey = KeyCode.Alpha6;

    public float currentIntensity { get; private set; } = 0f;
    public float lampOverheat { get; private set; } = 0f;

    private Material mat;
    private float emissionIntensity = 0f;
    private GameObject player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        
        if (lampRenderer != null)
        {
            mat = lampRenderer.material;
            mat.EnableKeyword("_EMISSION");
            SetEmission(0f);
        }
        if (lampLight != null) lampLight.intensity = 0f;
        if (heatWaveParticles != null)
        {
            var emission = heatWaveParticles.emission;
            emission.rateOverTime = 0f;
            heatWaveParticles.Stop();
        }
        if (intensitySlider != null) intensitySlider.value = 0f;
        if (overheatSlider != null) overheatSlider.value = 0f;
    }

    void Update()
    {
        // Перегрев
        float accumulation = currentIntensity * overheatAccumSpeed;
        lampOverheat += accumulation * Time.deltaTime;
        lampOverheat -= coolDownSpeed * Time.deltaTime;
        lampOverheat = Mathf.Clamp01(lampOverheat);

        // Эмиссия
        float targetEmission = currentIntensity * maxEmissionIntensity;
        emissionIntensity = Mathf.Lerp(emissionIntensity, targetEmission, Time.deltaTime * 5f);
        SetEmission(emissionIntensity);

        // Свет
        if (lampLight != null)
        {
            float lightIntensity = currentIntensity * maxLightIntensity;
            lampLight.intensity = Mathf.Lerp(lampLight.intensity, lightIntensity, Time.deltaTime * 5f);
        }

        // Волны
        if (heatWaveParticles != null)
        {
            var emission = heatWaveParticles.emission;
            float rate = currentIntensity * maxParticleRate;
            var rateOverTime = emission.rateOverTime;
            rateOverTime.constant = rate;
            emission.rateOverTime = rateOverTime;

            if (rate > 0.1f && !heatWaveParticles.isPlaying)
                heatWaveParticles.Play();
            else if (rate <= 0.1f && heatWaveParticles.isPlaying)
                heatWaveParticles.Stop();
        }

        // Взаимодействие
        bool nearby = IsPlayerNearby();
        if (nearby && Time.timeScale > 0)
        {
            if (Input.GetKeyDown(increaseKey)) IncreaseIntensity();
            if (Input.GetKeyDown(decreaseKey)) DecreaseIntensity();
        }

        
        // Слайдеры
        if (intensitySlider != null) intensitySlider.value = currentIntensity;
        if (overheatSlider != null) overheatSlider.value = lampOverheat;
    }

    public float GetCurrentHeatFlow()
    {
        if (lampOverheat >= 0.9f) return 0f;
        float nonLinear = currentIntensity * currentIntensity;
        float efficiency = Mathf.Clamp01(1f - lampOverheat);
        return maxHeatFlow * nonLinear * efficiency;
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
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}