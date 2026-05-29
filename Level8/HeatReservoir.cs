using UnityEngine;

public class HeatReservoir : MonoBehaviour
{
    public enum ReservoirType { Heater, Cooler }
    public ReservoirType type;
    public float temperatureKelvin = 300f;

    [Header("Визуальные эффекты")]
    public GameObject connectionIndicator;
    public ParticleSystem connectionParticles;

    [Header("Взаимодействие")]
    public float interactionRadius = 2.5f;

    private bool isConnected = false;
    private CarnotCylinder cylinder;
    private GameObject player;

    void Start()
    {
        cylinder = FindObjectOfType<CarnotCylinder>();
        player = GameObject.FindGameObjectWithTag("Player");
        if (connectionIndicator != null) connectionIndicator.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0) return;
        if (IsPlayerNearby() && Input.GetKeyDown(KeyCode.E))
        {
            if (cylinder != null)
                cylinder.ConnectReservoir(this);
        }
    }

    private bool IsPlayerNearby()
    {
        if (player == null) return false;
        return Vector3.Distance(transform.position, player.transform.position) <= interactionRadius;
    }

    public void SetConnected(bool connected)
    {
        isConnected = connected;
        if (connectionIndicator != null)
            connectionIndicator.SetActive(connected);
        if (connectionParticles != null)
        {
            if (connected) connectionParticles.Play();
            else connectionParticles.Stop();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = (type == ReservoirType.Heater) ? Color.red : Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}