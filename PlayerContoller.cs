using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Пауза")]
    private PauseMenu pauseMenu;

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
    private GameObject nearestInteractable;
    private Animator animator;
    [Header("References")]
    public Transform modelTransform;

    // Для подсказки перед уровнем
    [System.Serializable]
    public class TaskConfig
    {
        [TextArea(2, 5)]
        public string hintText;
    }

    [Header("Настройки подсказки для этого уровня")]
    public TaskConfig taskConfig;

    [Header("UI References")]
    public GameObject hintPanel;
    public TextMeshProUGUI hintText;
    private bool isHintActive = false;

    public GameObject hint;

    // Для переноса свечей
    private Candle carriedCandle;
    // Для платформы облака
    private Vector3 platformVelocity = Vector3.zero;
    public bool disableGravity = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        // Инициализация UI панели подсказки
        if (hintPanel != null)
        {
            hintPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("HintPanel не назначен!");
        }

        // Проверяем наличие текста подсказки
        if (hintText == null && hintPanel != null)
        {
            hintText = hintPanel.GetComponentInChildren<TextMeshProUGUI>();
        }

        // Показываем подсказку с небольшой задержкой, чтобы все компоненты успели инициализироваться
        Invoke("ShowTask", 0.1f);
        pauseMenu = FindFirstObjectByType<PauseMenu>();
    }

    void Update()
    {
        // Если подсказка активна, обрабатываем только её закрытие
        if (isHintActive)
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
            {
                HideTask();
            }
            return; // Не выполняем игровую логику пока подсказка активна
        }


        // Основная игровая логика
        HandleMovement();
        FindNearestInteractable();
        HandleInteraction();
        if (animator != null)
        {
            // Скорость движения (абсолютное значение горизонтального ввода)
            float moveInput = Input.GetAxis("Horizontal");
            float speed = Mathf.Abs(moveInput);
            animator.SetFloat("Speed_f", speed);

            // Для анимации прыжка/падения
            animator.SetBool("Grounded", isGrounded);
            
        }
        if ((pauseMenu != null && pauseMenu.IsGamePaused()) || isHintActive)
        {
            return;
        }
    }

    void HandleMovement()
    {
        // Проверяем, активен ли контроллер
        if (!controller.enabled) return;

        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float moveX = Input.GetAxis("Horizontal");
        Vector3 move = Vector3.right * moveX;
        controller.Move((move * moveSpeed + platformVelocity) * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            platformVelocity = Vector3.zero;
        }

        if (!disableGravity) 
        {
            velocity.y += gravity * Time.deltaTime;
        }
        controller.Move(new Vector3(0, velocity.y * Time.deltaTime, 0));
        // Фиксируем позицию по Z (для 2D платформера)
        Vector3 pos = transform.position;
        pos.z = 0;
        transform.position = pos;

        // Поворот модели в сторону движения
        if (modelTransform != null)
        {
            if (moveX > 0) // движение вправо
            {
                modelTransform.localEulerAngles = new Vector3(0, 90, 0);
            }
            else if (moveX < 0) // движение влево
            {
                modelTransform.localEulerAngles = new Vector3(0, -90, 0);
            }
            // Если moveX == 0, модель не поворачивается (остаётся последнее направление)
        }
    }
        void FindNearestInteractable()
    {
        if (!controller.enabled) return;

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRange, interactionLayer);

        GameObject closestObj = null;
        float closestDistance = Mathf.Infinity;
        
        foreach (var collider in hitColliders)
        {
            // ИГНОРИРУЕМ свечу, которую несём
            if (carriedCandle != null && collider.gameObject == carriedCandle.gameObject)
                continue;

            TemperatureTile tile = collider.GetComponent<TemperatureTile>();
            Candle candle = collider.GetComponent<Candle>();
            Tank tank = collider.GetComponent<Tank>();
            Mixer mixer = collider.GetComponent<Mixer>();
            IceWaterSteam ice = collider.GetComponent<IceWaterSteam>();
            FuelCanister canister = collider.GetComponent<FuelCanister>();
            HeatEngine engine = collider.GetComponent<HeatEngine>();

            if (tile != null || candle != null || tank != null || mixer != null || ice != null || engine != null)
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
        if (!controller.enabled) return;

        // ВЗЯТИЕ/ПОСТАНОВКА СВЕЧИ (F)
        if (Input.GetKeyDown(KeyCode.F))
        {
            // Если уже несем свечу - пытаемся поставить
            if (carriedCandle != null)
            {
                carriedCandle.Drop();
                carriedCandle = null;
            }
            // Иначе пробуем взять свечу
            else if (nearestInteractable != null)
            {
                Candle candle = nearestInteractable.GetComponent<Candle>();
                if (candle != null && candle.CanBePickedUp())
                {
                    if (candle.TryPickUp(transform))
                    {
                        carriedCandle = candle;
                    }
                }
            }
        }

        // ЗАЖИГАНИЕ/ТУШЕНИЕ СВЕЧИ (E)
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Если несем свечу - работаем с ней
            if (carriedCandle != null)
            {
                carriedCandle.Toggle();
            }
            // Иначе работаем с ближайшей свечой
            else if (nearestInteractable != null)
            {
                Candle candle = nearestInteractable.GetComponent<Candle>();
                if (candle != null)
                {
                    candle.Toggle();
                }
            }
        }

        
        if (Input.GetKeyDown(KeyCode.E) && nearestInteractable != null && carriedCandle == null)
        {
            TemperatureTile tile = nearestInteractable.GetComponent<TemperatureTile>();
            if (tile != null)
            {
                if (!(tile.currentState.ToString() == "Neutral"))
                {
                    tile.CycleState();
                }
                return;
            }

            Mixer mixer = nearestInteractable.GetComponent<Mixer>();
            if (mixer != null)
            {
                mixer.MixLiquids();
                return;
            }

            Tank tank = nearestInteractable.GetComponent<Tank>();
            if (tank != null)
            {
                tank.HeatUp();
                return;
            }

            HeatEngine engine = nearestInteractable.GetComponent<HeatEngine>();
            if (engine != null)
            {
                Debug.Log($"Пытаемся запустить");
                engine.TryIgnite();
                return;
            }

            IceWaterSteam ice = nearestInteractable.GetComponent<IceWaterSteam>();
            if (ice != null)
            {
                Debug.Log($"Текущее состояние: {ice.currentState}");
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.M) && nearestInteractable != null && carriedCandle == null)
        {
            Tank tank = nearestInteractable.GetComponent<Tank>();
            if (tank != null)
            {
                tank.CoolDown();
                return;
            }
        }


    }

    public void ShowTask()
    {
        hint.SetActive(false);
        if (taskConfig == null || string.IsNullOrEmpty(taskConfig.hintText))
        {
            Debug.LogWarning("Текст подсказки не задан или пуст");
            return;
        }

        if (hintText != null)
        {
            hintText.text = taskConfig.hintText;
        }
        else
        {
            Debug.LogError("HintText не назначен!");
            return;
        }

        if (hintPanel != null)
        {
            hintPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("HintPanel не назначен!");
            return;
        }

        isHintActive = true;

        // Останавливаем время игры
        Time.timeScale = 0f;

        // Отключаем управление игроком
        if (controller != null)
        {
            controller.enabled = false;
        }

        Debug.Log("Подсказка показана");
    }

    public void HideTask()
    {
        if (!isHintActive) return;

        isHintActive = false;

        if (hintPanel != null)
        {
            hintPanel.SetActive(false);
        }

        // Восстанавливаем время
        Time.timeScale = 1f;

        // Включаем управление игроком
        if (controller != null)
        {
            controller.enabled = true;
        }
        hint.SetActive(true);
        Debug.Log("Подсказка скрыта");
    }
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        
        // Проверяем, что стоим на облаке
        if (hit.collider.CompareTag("SteamCloud")) 
        {
            
            // Получаем скрипт IceWaterSteam с родительского объекта (т.к. коллайдер на дочернем)
            IceWaterSteam ice = hit.collider.GetComponentInParent<IceWaterSteam>();
            if (ice != null && ice.currentState == IceWaterSteam.State.Steam)
            {
               
                platformVelocity = ice.CurrentVelocity;
            }
        }
        else
        {
            platformVelocity = Vector3.zero;
        }
    }
}