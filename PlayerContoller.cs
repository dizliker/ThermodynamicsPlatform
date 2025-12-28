using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float gravity = -20f;

    [Header("Interaction")]
    public float interactionRange = 2f; // Дистанция взаимодействия с плитками
    public LayerMask interactionLayer; // Слой для взаимодействия

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private TemperatureTile nearestTile; // Ближайшая плитка

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
        FindNearestTile();
        HandleInteraction();
    }

    void HandleMovement()
    {
        // Проверка на земле ли персонаж
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Небольшая сила прижимающая к земле
        }

        // ТОЛЬКО ГОРИЗОНТАЛЬНОЕ ДВИЖЕНИЕ (ось X)
        float moveX = Input.GetAxis("Horizontal");

        // Движение по мировой оси X
        Vector3 move = Vector3.right * moveX;
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Прыжок
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        // Гравитация
        velocity.y += gravity * Time.deltaTime;

        // Вертикальное движение (только для прыжка)
        controller.Move(new Vector3(0, velocity.y * Time.deltaTime, 0));

        // Фиксируем позицию по Z (чтобы не уходить в глубину)
        Vector3 pos = transform.position;
        pos.z = 0;
        transform.position = pos;

       
    }

    void FindNearestTile()
    {
        // Находим все плитки в радиусе взаимодействия
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRange, interactionLayer);

        TemperatureTile closestTile = null;
        float closestDistance = Mathf.Infinity;

        foreach (var collider in hitColliders)
        {
            TemperatureTile tile = collider.GetComponent<TemperatureTile>();
            if (tile != null)
            {
                float distance = Vector3.Distance(transform.position, tile.transform.position);
                if (distance < closestDistance) 
                {
                    closestDistance = distance;
                    closestTile = tile;
                }
            }
        }

        nearestTile = closestTile;

        
    }

    void HandleInteraction()
    {
        // При нажатии E меняем температуру ближайшей плитки
        if (Input.GetKeyDown(KeyCode.E) && nearestTile != null)
        {
            if (!(nearestTile.currentState.ToString() == "Neutral"))
            {
                nearestTile.CycleState();
            }
            
        }
    }

}