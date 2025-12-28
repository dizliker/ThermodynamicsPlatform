using UnityEngine;
using System.Collections;

public class LevelExit : MonoBehaviour
{
    [Header("Exit Settings")]
    public string nextLevelName = "Level1";
    public float delayBeforeTransition = 0.5f;

    [Header("Visuals")]
    public GameObject exitDoor;
    public ParticleSystem particles;
    public AudioClip openSound;

    private bool isExitActive = false;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (exitDoor != null)
        {
            exitDoor.SetActive(false);
        }
    }

    public void ActivateExit()
    {
        isExitActive = true;

        if (exitDoor != null)
        {
            exitDoor.SetActive(true);
            StartCoroutine(AnimateDoor());
        }

        if (particles != null)
        {
            particles.Play();
        }

        if (openSound != null)
        {
            audioSource.PlayOneShot(openSound);
        }

        Debug.Log("Выход на уровень " + nextLevelName + " активирован!");
    }

    IEnumerator AnimateDoor()
    {
        // Простая анимация появления
        Vector3 startScale = Vector3.zero;
        Vector3 endScale = exitDoor.transform.localScale;

        float duration = 0.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            exitDoor.transform.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }

        exitDoor.transform.localScale = endScale;
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerController playerController = other.GetComponent<PlayerController>();
        if (isExitActive && other.CompareTag("Player"))
        {
            StartCoroutine(EnterExit(playerController));
        }
    }

    IEnumerator EnterExit(PlayerController playerController)
    {
        
        // Отключаем управление игроком
       
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Ждем немного перед переходом
        yield return new WaitForSeconds(delayBeforeTransition);

        // Используем SimpleTransition для плавного перехода
        SimpleTransition.LoadScene(nextLevelName);
    }
}