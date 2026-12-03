using UnityEngine;
using System;
using System.Threading;


public class MenuIntroAnimator : MonoBehaviour
{
    public AudioSource musicSource;       // Música principal (se empieza a escuchar con el fade)
    public AudioSource effect1Source;      // Efecto ambiente 1
    public AudioSource effect2Source;      // Efecto ambiente 2
    public AudioSource introMelodySource;  // Nueva melodía que suena en la pantalla negra
    public GameObject panelFade;
    public GameObject introText;
    public float fadeDuration = 1f; // Duración del fundido

    private void Start()
    {
        // Iniciar solo la melodía de introducción
        if (introMelodySource != null)
        {
            introMelodySource.volume = 1f;
            introMelodySource.Play();
        }

        Thread.Sleep(500);
        // Empezar el resto después de la melodía
        StartCoroutine(StartFadeAndMusic());
    }

    private System.Collections.IEnumerator StartFadeAndMusic()
    {
        
        // Esperar a que termine la melodía
        if (introMelodySource != null)
        {
            yield return new WaitForSeconds(introMelodySource.clip.length);
        }

        
        // Empezar música y efectos después de la melodía
        musicSource.volume = 0f;
        effect1Source.volume = 0f;
        effect2Source.volume = 0f;

        musicSource.loop = true;
        effect1Source.loop = true;
        effect2Source.loop = true;

        musicSource.Play();
        effect1Source.Play();
        effect2Source.Play();

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float volume = elapsed / fadeDuration;

            musicSource.volume = volume;
            effect1Source.volume = volume * 0.5f;
            effect2Source.volume = volume * 0.08f;

            yield return null;
        }

        musicSource.volume = 1f;
        effect1Source.volume = 0.5f;
        effect2Source.volume = 0.08f;

        // DESACTIVAR el panel
        if (panelFade != null)
        {
            panelFade.SetActive(false);
        }

        if (introText != null)
        {
            introText.SetActive(false);
        }
    }
}