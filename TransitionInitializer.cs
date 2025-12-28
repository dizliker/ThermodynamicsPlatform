using UnityEngine;

public class TransitionInitializer : MonoBehaviour
{
    public GameObject simpleTransitionPrefab;

    void Start()
    {
        // Проверяем, существует ли уже SimpleTransition
        SimpleTransition existing = FindObjectOfType<SimpleTransition>();

        if (existing == null && simpleTransitionPrefab != null)
        {
            // Создаем экземпляр префаба
            Instantiate(simpleTransitionPrefab);
            Debug.Log("SimpleTransition создан");
        }
        else if (existing != null)
        {
            Debug.Log("SimpleTransition уже существует");
        }
    }
}