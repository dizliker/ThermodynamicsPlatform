using UnityEngine;

public class FuelCanister : MonoBehaviour
{
    [Header("Настройки")]
    public float fuelAmount = 0.5f; // кг топлива
    public GameObject pickupEffect;
    public AudioClip pickupSound;

    [Header("Визуальные элементы")]
    public GameObject visualModel;
    public ParticleSystem glowParticles;
    public Light glowLight;

    private bool isCollected = false;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (glowParticles != null)
            glowParticles.Play();
    }

    void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            // Ищем все двигатели на сцене
            HeatEngine[] engines = FindObjectsOfType<HeatEngine>();
            foreach (HeatEngine engine in engines)
            {
                if (engine.CanAddFuel())
                {
                    Collect(engine);
                    break; // Нашли подходящий двигатель
                }
            }
        }
    }

    void Collect(HeatEngine engine)
    {
        isCollected = true;
        engine.AddFuel(fuelAmount);

        // Эффекты сбора
        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        if (pickupSound != null)
            audioSource.PlayOneShot(pickupSound);

        // Отключаем визуальные элементы
        if (visualModel != null)
            visualModel.SetActive(false);

        if (glowParticles != null)
            glowParticles.Stop();

        if (glowLight != null)
            glowLight.enabled = false;

        // Отключаем коллайдер
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        // Уничтожаем через 2 секунды (чтобы звук успел проиграться)
        Destroy(gameObject, 2f);

        Debug.Log($"Собрано топливо: {fuelAmount} кг");
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}