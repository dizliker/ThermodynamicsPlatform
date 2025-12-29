using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float gravity = -20f;

    [Header("Interaction")]
    public float interactionRange = 2f;
    public LayerMask interactionLayer;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private GameObject nearestInteractable; // Теперь может быть плиткой ИЛИ свечой

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
        FindNearestInteractable();
        HandleInteraction();
    }

    void HandleMovement()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float moveX = Input.GetAxis("Horizontal");
        Vector3 move = Vector3.right * moveX;
        controller.Move(move * moveSpeed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(new Vector3(0, velocity.y * Time.deltaTime, 0));

        Vector3 pos = transform.position;
        pos.z = 0;
        transform.position = pos;
    }

    void FindNearestInteractable()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRange, interactionLayer);

        GameObject closestObj = null;
        float closestDistance = Mathf.Infinity;

        foreach (var collider in hitColliders)
        {
            // Проверяем, есть ли у объекта компонент TemperatureTile ИЛИ Candle
            TemperatureTile tile = collider.GetComponent<TemperatureTile>();
            Candle candle = collider.GetComponent<Candle>();

            if (tile != null || candle != null)
            {
                float distance = Vector3.Distance(transform.position, collider.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestObj = collider.gameObject;
                }
            }
        }

        nearestInteractable = closestObj;
    }

    void HandleInteraction()
    {
        if (Input.GetKeyDown(KeyCode.E) && nearestInteractable != null)
        {
            // Пробуем взаимодействовать с плиткой
            TemperatureTile tile = nearestInteractable.GetComponent<TemperatureTile>();
            if (tile != null)
            {
                if (!(tile.currentState.ToString() == "Neutral"))
                {
                    tile.CycleState();
                }
                return;
            }

            // Пробуем взаимодействовать со свечой
            Candle candle = nearestInteractable.GetComponent<Candle>();
            if (candle != null)
            {
                candle.Toggle();
                return;
            }
        }
    }
}