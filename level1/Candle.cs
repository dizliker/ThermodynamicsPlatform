using UnityEngine;

public class Candle : MonoBehaviour
{
    public enum CandleState { Off, On }
    public CandleState currentState = CandleState.Off;

    [Header("Visuals")]
    public ParticleSystem flameEffect; // Эффект пламени
    public Light candleLight;          // Свет от свечи
    public float heatRange = 3.0f;     // Дистанция, на которую распространяется тепло

    [Header("Temperature Settings")]
    public float heatPower = 15f;      // На сколько градусов повышает температуру

    private void Start()
    {
        SetState(currentState);
    }

    public void Toggle()
    {
        // Переключаем состояние: Вкл <-> Выкл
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

    // Этот метод будет вызываться поршнями, чтобы узнать, греет ли их эта свеча
    public float GetHeatAtPosition(Vector3 position)
    {
        if (currentState != CandleState.On) return 0f;

        float distance = Vector3.Distance(transform.position, position);

        // Если позиция в пределах диапазона, возвращаем тепло (чем ближе, тем сильнее)
        if (distance <= heatRange)
        {
            // Линейное затухание: на максимальном расстоянии = 0, вплотную = heatPower
            return Mathf.Lerp(heatPower, 0f, distance / heatRange);
        }

        return 0f;
    }

    // Визуализация диапазона в редакторе (только для отладки)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, heatRange);
    }
}
