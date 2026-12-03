using UnityEngine;
using System.Collections;
using TMPro;

public class DialogBox : MonoBehaviour
{
    public TextMeshProUGUI dialogText;                  // El texto en el que aparece el diálogo
    public float typingSpeed = 0.05f;         // Velocidad de aparición de letras
    public float delayBetweenSentences = 1f;  // Tiempo de espera entre frases
    public AudioClip typingSound;             // Sonido por cada letra
    public string[] sentences;                // Las frases que puedes editar desde el Inspector

    private int currentSentenceIndex = 0;
    private AudioSource audioSource;


    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        StartCoroutine(TypeText(sentences[currentSentenceIndex]));
    }

    IEnumerator TypeText(string sentence)
    {
        dialogText.text = "";

        int letterCount = 0;

        foreach (char letter in sentence.ToCharArray())
        {
            dialogText.text += letter;
            letterCount++;

            if (letterCount % 2 == 0)
            {
                // 🎵 Modificamos el pitch aleatoriamente en cada pequeño sonido
                audioSource.pitch = Random.Range(0.8f, 1.2f); // Puedes ajustar el rango como quieras
                audioSource.PlayOneShot(typingSound, 0.5f);   // Volumen 0.5
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        // Restaurar pitch normal al terminar
        audioSource.pitch = 1f;


        yield return new WaitForSeconds(delayBetweenSentences);
        NextSentence();
    }

    void NextSentence()
    {
        currentSentenceIndex++;

        if (currentSentenceIndex < sentences.Length)
        {
            StartCoroutine(TypeText(sentences[currentSentenceIndex]));
        }
        else
        {
            dialogText.text = "";
        }
    }
}