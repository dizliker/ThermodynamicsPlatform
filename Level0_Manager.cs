using UnityEngine;
using UnityEngine.SceneManagement;

public class Level0_Manager : MonoBehaviour
{
    [Header("Tile References")]
    public TemperatureTile tileA;
    public TemperatureTile tileB; // Эталонная
    public TemperatureTile tileC;

    [Header("Bridge Settings")]
    public GameObject bridgePlank;    // Мост между A и B
    public GameObject bridgePlank2;   // Мост между C и B
    public float bridgeRaiseSpeed = 2f;

    private Vector3 bridgeInitialPosition;
    private Vector3 bridgeInitialPosition2;
    private Vector3 bridgeHiddenPosition;
    private Vector3 bridgeHiddenPosition2;

    private bool bridgeIsRaised = false;
    private bool bridge2IsRaised = false;
    private bool taskShown = false;

    void Start()
    {
        if (bridgePlank != null && bridgePlank2 != null)
        {
            bridgeInitialPosition = bridgePlank.transform.position;
            bridgeInitialPosition2 = bridgePlank2.transform.position;

            bridgeHiddenPosition = bridgeInitialPosition - Vector3.up * 4f;
            bridgeHiddenPosition2 = bridgeInitialPosition2 - Vector3.up * 4f;

            bridgePlank.transform.position = bridgeHiddenPosition;
            bridgePlank2.transform.position = bridgeHiddenPosition2;
        }
    }

    void Update()
    {
        // Проверяем и поднимаем мост 1
        if (!bridgeIsRaised && tileA.currentState == tileB.currentState)
        {
            bridgeIsRaised = true;
            Debug.Log($"Мост 1 поднят! A=B={tileA.currentState}");
        }

        // Проверяем и поднимаем мост 2
        if (!bridge2IsRaised && tileC.currentState == tileB.currentState)
        {
            bridge2IsRaised = true;
            Debug.Log($"Мост 2 поднят! C=B={tileC.currentState}");
        }

        // Плавно поднимаем мосты
        if (bridgeIsRaised && bridgePlank != null)
        {
            bridgePlank.transform.position = Vector3.MoveTowards(
                bridgePlank.transform.position,
                bridgeInitialPosition,
                bridgeRaiseSpeed * Time.deltaTime
            );
        }

        if (bridge2IsRaised && bridgePlank2 != null)
        {
            bridgePlank2.transform.position = Vector3.MoveTowards(
                bridgePlank2.transform.position,
                bridgeInitialPosition2,
                bridgeRaiseSpeed * Time.deltaTime
            );
        }

        // Показываем задачу один раз, когда оба моста подняты
        if (!taskShown && bridgeIsRaised && bridge2IsRaised)
        {
            ShowTask();
            taskShown = true;
        }
    }

    void ShowTask()
    {
        ThermalTask task = FindObjectOfType<ThermalTask>();
        if (task != null)
        {
            task.ShowTask();
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}