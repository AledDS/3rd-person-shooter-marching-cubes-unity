using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public string sceneName; 
    public float delay; // Tiempo de espera antes de cargar la escena automáticamente

    private void Start()
    {
        Invoke(nameof(LoadScene), delay);
    }

    // Esta función la puedes llamar también desde un botón
    public void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
