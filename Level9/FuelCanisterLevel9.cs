using UnityEngine;

public class FuelCanisterLevel9 : MonoBehaviour
{
    public int fuelAmount = 10;
    public GameObject pickupEffect;
    public AudioClip pickupSound;
    [Header("Визуальные элементы")]
    public GameObject visualModel;
    public ParticleSystem glowParticles;
    public Light glowLight;

    private bool isCollected = false;
    private AudioSource audioSource;

    void Start() { 
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) 
            audioSource = gameObject.AddComponent<AudioSource>();
        if (glowParticles != null)
            glowParticles.Play();
    }

    void OnTriggerEnter(Collider other)
    {
        if (isCollected || !other.CompareTag("Player")) return;
        ControlPanelUI panel = FindObjectOfType<ControlPanelUI>();
        if (panel != null)
        {
            isCollected = true;
            panel.AddFuel(fuelAmount);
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
    }
}