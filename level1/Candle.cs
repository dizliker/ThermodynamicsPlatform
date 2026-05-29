using UnityEngine;

public class Candle : MonoBehaviour
{
    public enum CandleState { Off, On }
    public CandleState currentState = CandleState.Off;

    [Header("Визуальные элементы")]
    public ParticleSystem flameEffect;
    public Light candleLight;
    public float heatRange = 3.0f;

    [Header("Настройки температуры")]
    public float heatPower = 15f;

    [Header("Перенос")]
    public bool isBeingCarried = false;
    public float pickupDistance = 1.5f;
    private Transform carrier;
    private Vector3 holdOffset = new Vector3(0, 0.5f, 0.8f);
   
    private Collider col;

    void Start()
    {
        SetState(currentState);

        

        col = GetComponent<Collider>();
        if (col == null)
        {
            col = gameObject.AddComponent<BoxCollider>();
        }
    }

    void Update()
    {
        // Если свечу несут, обновляем её позицию
        if (isBeingCarried && carrier != null)
        {
            UpdateCarryPosition();
        }
    }

    void UpdateCarryPosition()
    {
        Vector3 targetPosition = carrier.position +
                               carrier.forward * holdOffset.z +
                               carrier.right * holdOffset.x +
                               Vector3.up * holdOffset.y;

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 15f);
    }

    public void Toggle()
    {
        if (currentState == CandleState.Off)
        {
            SetState(CandleState.On);
        }
        else
        {
            SetState(CandleState.Off);
        }
    }

    void SetState(CandleState newState)
    {
        currentState = newState;

        if (flameEffect != null)
        {
            if (newState == CandleState.On)
                flameEffect.Play();
            else
                flameEffect.Stop();
        }

        if (candleLight != null)
        {
            candleLight.enabled = (newState == CandleState.On);
        }
    }

    // === МЕТОДЫ ПЕРЕНОСА ===

    // Попытка взять свечу
    public bool TryPickUp(Transform player)
    {
        if (isBeingCarried || player == null) return false;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > pickupDistance) return false;

        carrier = player;
        isBeingCarried = true;

        

        if (col != null)
        {
            col.isTrigger = true;
        }
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        Debug.Log("Свеча подобрана");
        return true;
    }


    // Бросить свечу (с физикой)
    public void Drop()
    {
        if (!isBeingCarried) return;
        Transform player = carrier;
        isBeingCarried = false;
        carrier = null;


        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
        if (col != null)
        {
            col.isTrigger = false;
        }

        Debug.Log("Свеча брошена");
    }

    // Можно ли подобрать свечу?
    public bool CanBePickedUp()
    {
        return !isBeingCarried;
    }

    // Этот метод будет вызываться льдом для получения тепла
    public float GetHeatAtPosition(Vector3 position)
    {
        if (currentState != CandleState.On || isBeingCarried)
            return 0f;

        float distance = Vector3.Distance(transform.position, position);

        if (distance <= heatRange)
        {
            return Mathf.Lerp(heatPower, 0f, distance / heatRange);
        }

        return 0f;
    }


    void OnDrawGizmosSelected()
    {
        // Радиус нагрева
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, heatRange);

        // Радиус подбора
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, pickupDistance);
    }
}