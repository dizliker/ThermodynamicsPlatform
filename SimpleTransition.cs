using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SimpleTransition : MonoBehaviour
{

    public static SimpleTransition instance { get; private set; }

    [Header("Transition Settings")]
    public float fadeDuration = 1f;
    public Color fadeColor = Color.black;

    private Canvas canvas;
    private Image fadeImage;
    private bool isTransitioning = false;

    void Awake()
    {
        // Singleton pattern - только один экземпляр
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SetupCanvas();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void SetupCanvas()
    {
        // Создаем Canvas если его нет
        if (canvas == null)
        {
            // Создаем Canvas
            GameObject canvasObj = new GameObject("TransitionCanvas");
            canvasObj.transform.SetParent(transform);
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999; // Очень высокий порядок, чтобы быть поверх всего

            // Настраиваем CanvasScaler
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // Создаем Image для затемнения
            GameObject imageObj = new GameObject("FadeImage");
            imageObj.transform.SetParent(canvasObj.transform);

            fadeImage = imageObj.AddComponent<Image>();
            fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0); // Начальная прозрачность 0
            fadeImage.raycastTarget = false; // Чтобы не мешал кликам

            // Растягиваем на весь экран
            RectTransform rect = imageObj.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // Скрываем Canvas
            canvasObj.SetActive(false);
        }
    }

    // Публичный метод для запуска перехода
    public static void LoadScene(string sceneName)
    {
        if (instance != null && !instance.isTransitioning)
        {
            instance.StartCoroutine(instance.TransitionCoroutine(sceneName));
        }
        else
        {
            // Если нет инстанса или уже идет переход, загружаем обычным способом
            SceneManager.LoadScene(sceneName);
        }
    }

    IEnumerator TransitionCoroutine(string sceneName)
    {
        if (isTransitioning || canvas == null || fadeImage == null) yield break;

        isTransitioning = true;

        // Активируем Canvas
        canvas.gameObject.SetActive(true);

        // 1. Затемнение (Fade Out)
        yield return StartCoroutine(Fade(0f, 1f, fadeDuration / 2f));

        // 2. Загрузка сцены
        SceneManager.LoadScene(sceneName);

        // Ждем один кадр, чтобы новая сцена инициализировалась
        yield return null;

        // 3. Осветление (Fade In)
        yield return StartCoroutine(Fade(1f, 0f, fadeDuration / 2f));

        // Скрываем Canvas
        canvas.gameObject.SetActive(false);

        isTransitioning = false;
    }

    IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        if (fadeImage == null) yield break;

        float elapsedTime = 0f;
        Color color = fadeImage.color;
        color.a = startAlpha;
        fadeImage.color = color;

        while (elapsedTime < duration)
        {
            if (fadeImage == null) yield break;

            elapsedTime += Time.unscaledDeltaTime; // Используем unscaled, чтобы работало при остановленном времени
            float t = Mathf.Clamp01(elapsedTime / duration);

            color = fadeImage.color;
            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = color;

            yield return null;
        }

        if (fadeImage != null)
        {
            color = fadeImage.color;
            color.a = endAlpha;
            fadeImage.color = color;
        }
    }
}