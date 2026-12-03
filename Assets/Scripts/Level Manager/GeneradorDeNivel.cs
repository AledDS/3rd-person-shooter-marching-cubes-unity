using UnityEngine;
using TMPro;
using System.Collections;

public class GeneradorDeNivel : MonoBehaviour
{
    [Header("Referencias")]
    public Transform objetivo;
    public NoiseDensity noiseDensity;
    public MeshGenerator meshGenerator;
    public GameObject jugador;
    public GameObject mosquitoPrefab;
    public GameObject enemyPrefab;
    public Transform chunkTransform;
    public TextMeshProUGUI puntuacionTexto;

    [Header("Enemigos")]
    public int maxMosquitos = 10;
    public int maxEnemies = 5;

    [Header("Variación de terreno")]
    public float noiseScaleMin = 20f;
    public float noiseScaleMax = 80f;
    public float noiseWeightMin = 1f;
    public float noiseWeightMax = 5f;

    public float alturaSpawn = 10f;
    public float radioSpawn = 50f;

    private int numEnemigos = 0;

    void Start()
    {
        GenerarTerreno();
        ColocarJugador();
        GenerarEnemigos();
    }

    void GenerarTerreno()
    {
        // Cambiar parámetros aleatoriamente
        noiseDensity.seed = Random.Range(0, 10000);
        noiseDensity.lacunarity = Random.Range(1.5f, 4f);
        noiseDensity.persistence = Random.Range(0.3f, 0.6f);
        noiseDensity.noiseScale = Random.Range(noiseScaleMin, noiseScaleMax);
        noiseDensity.noiseWeight = Random.Range(noiseWeightMin, noiseWeightMax);

        // Regenerar el terreno usando MeshGenerator
        meshGenerator.RequestMeshUpdate(); // Asegúrate de tener este método en MeshGenerator
    }

    void ColocarJugador()
    {
        Vector3 centro = chunkTransform.position;
        jugador.transform.position = new Vector3(centro.x, alturaSpawn, centro.z);
    }

    void GenerarEnemigos()
    {
        Vector3 centro = chunkTransform.position;

        int numMosquitos = Random.Range(1, maxMosquitos + 1);
        int numEnemies = Random.Range(1, maxEnemies + 1);

        for (int i = 0; i < numMosquitos; i++)
        {
            Vector3 pos = GenerarPosicionAleatoria(centro);
            GameObject mosquitoGO = Instantiate(mosquitoPrefab, pos, Quaternion.identity);
            mosquitoGO.GetComponent<MosquitoVolador>().Inicializar(objetivo, puntuacionTexto);
        }

        for (int i = 0; i < numEnemies; i++)
        {
            Vector3 pos = GenerarPosicionAleatoria(centro);
            GameObject enemigoGO = Instantiate(enemyPrefab, pos, Quaternion.identity);
            Enemy enemigo = enemigoGO.GetComponent<Enemy>();
            enemigoGO.GetComponent<Enemy>().Inicializar(objetivo, puntuacionTexto);
        }

        numEnemigos += numMosquitos;
        numEnemigos += numEnemies;
    }

    Vector3 GenerarPosicionAleatoria(Vector3 centro)
    {
        Vector2 offset2D = Random.insideUnitCircle * radioSpawn;
        return new Vector3(centro.x + offset2D.x, alturaSpawn, centro.z + offset2D.y);
    }

    public void reducirNumEnemigos()
    {
        numEnemigos--;
        Debug.Log(numEnemigos);
        if (numEnemigos == 0)
            this.Start();
    }

    IEnumerator EjecutarDespuesDeTiempo(float segundos)
    {
        yield return new WaitForSeconds(segundos);
    }
}

