using UnityEngine;
using UnityEngine.UI;

public class ConductionPlate : MonoBehaviour
{
    [Header("“епловые параметры")]
    public float maxHeatFlow = 300f;
    public float overheatThreshold = 0.8f;
    public float overheatAccumSpeed = 0.5f;
    public float coolDownSpeed = 0.2f;

    [Header("¬изуализаци€ (эмисси€)")]
    public Renderer plateRenderer;
    public Color emissionColor = Color.red;
    [Range(0f, 10f)] public float maxEmissionIntensity = 5f;
    public ParticleSystem overheatParticles;

    [Header("UI слайдеры")]
    public Slider intensitySlider;   // синий/зелЄный Ц мощность
    public Slider overheatSlider;    // красный Ц перегрев

    [Header("¬заимодействие")]
    public float interactionRadius = 2.5f;
    public KeyCode increaseKey = KeyCode.Alpha1;
    public KeyCode decreaseKey = KeyCode.Alpha2;

    public float currentIntensity { get; private set; } = 0f;
    public float overheat { get; private set; } = 0f;

    private Material mat;
    private float emissionIntensity = 0f;
    private GameObject player;
 

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
       
        if (plateRenderer != null)
        {
            mat = plateRenderer.material;
            mat.EnableKeyword("_EMISSION");
            SetEmission(0f);
        }
        if (overheatParticles != null) overheatParticles.Stop();
        if (intensitySlider != null) intensitySlider.value = 0f;
        if (overheatSlider != null) overheatSlider.value = 0f;
    }

    void Update()
    {
        // ѕерегрев
        float accumulation = currentIntensity * overheatAccumSpeed;
        overheat += accumulation * Time.deltaTime;
        overheat -= coolDownSpeed * Time.deltaTime;
        overheat = Mathf.Clamp01(overheat);

        // Ёмисси€
        float targetEmission = currentIntensity * maxEmissionIntensity;
        emissionIntensity = Mathf.Lerp(emissionIntensity, targetEmission, Time.deltaTime * 5f);
        SetEmission(emissionIntensity);

        // Ёффекты перегрева
        if (overheat >= 0.9f && overheatParticles != null && !overheatParticles.isPlaying)
            overheatParticles.Play();
        else if (overheat < 0.5f && overheatParticles != null && overheatParticles.isPlaying)
            overheatParticles.Stop();

        // ¬заимодействие
        bool nearby = IsPlayerNearby();
        if (nearby && Time.timeScale > 0)
        {
            if (Input.GetKeyDown(increaseKey)) IncreaseIntensity();
            if (Input.GetKeyDown(decreaseKey)) DecreaseIntensity();
        }

        // ќбновление слайдеров
        if (intensitySlider != null) intensitySlider.value = currentIntensity;
        if (overheatSlider != null) overheatSlider.value = overheat;
    }

    public float GetCurrentHeatFlow()
    {
        if (overheat >= 0.9f) return 0f;
        float efficiency = Mathf.Clamp01(1f - overheat);
        return maxHeatFlow * currentIntensity * efficiency;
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
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}