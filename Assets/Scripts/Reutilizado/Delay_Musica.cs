using UnityEngine;

public class MusicFadeOut : MonoBehaviour
{
    public AudioSource musicSource;   // Asigna aquí el audio source
    public float delay = 5f;           // Tiempo antes de empezar a bajar el volumen
    public float fadeDuration = 3f;    // Tiempo que tardará en bajar hasta 0

    private void Start()
    {
        StartCoroutine(FadeOutCoroutine());
    }

    private System.Collections.IEnumerator FadeOutCoroutine()
    {
        // Esperar antes de empezar a bajar volumen
        yield return new WaitForSeconds(delay);

        float startVolume = musicSource.volume;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
            yield return null;
        }

        musicSource.volume = 0f;
        musicSource.Stop();
    }
}