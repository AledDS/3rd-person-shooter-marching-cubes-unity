using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

public class PantallaVictoria : MonoBehaviour
{
    public TextMeshProUGUI puntuacionTexto;
    public Transform tablaRecords; // Contenedor para la tabla de récords
    public GameObject filaRecordPrefab; // Prefab con dos TextMeshProUGUI (nombre y puntaje)
    public TMP_InputField inputNombre;
    public Button botonGuardar;

    private int puntuacionActual;
    private List<EntradaRecord> topRecords = new List<EntradaRecord>();
    private const int maxRecords = 10;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        puntuacionActual = PlayerPrefs.GetInt("Puntuacion", 0);
        puntuacionTexto.text = "Tu puntuación: " + puntuacionActual;

        Debug.Log(puntuacionActual);

        CargarRecords();
        MostrarRecords();

        if (EsNuevoRecord(puntuacionActual))
        {
            Debug.Log("nuevo record");
            inputNombre.gameObject.SetActive(true);
            botonGuardar.gameObject.SetActive(true);
            botonGuardar.onClick.AddListener(GuardarNuevoRecord);
        }
        else
        {
            Debug.Log("no record");
            inputNombre.gameObject.SetActive(false);
            botonGuardar.gameObject.SetActive(false);
        }
    }

    void CargarRecords()
    {
        topRecords.Clear();
        for (int i = 0; i < maxRecords; i++)
        {
            string nombre = PlayerPrefs.GetString($"RecordNombre{i}", "");
            int puntuacion = PlayerPrefs.GetInt($"RecordPuntuacion{i}", -1);
            if (puntuacion >= 0)
            {
                topRecords.Add(new EntradaRecord(nombre, puntuacion));
            }
        }
    }

    void GuardarNuevoRecord()
    {
        
        string nombreJugador = inputNombre.text;
        if (string.IsNullOrEmpty(nombreJugador)) return;

        Debug.Log($"Guardando nuevo record: {nombreJugador} - {puntuacionActual}");

        // Añadir nuevo record y ordenar
        topRecords.Add(new EntradaRecord(nombreJugador, puntuacionActual));
        topRecords = topRecords.OrderByDescending(r => r.puntuacion).Take(maxRecords).ToList();

        // Guardar en PlayerPrefs
        for (int i = 0; i < topRecords.Count; i++)
        {
            PlayerPrefs.SetString($"RecordNombre{i}", topRecords[i].nombre);
            PlayerPrefs.SetInt($"RecordPuntuacion{i}", topRecords[i].puntuacion);
        }

        PlayerPrefs.Save();

        // Actualizar tabla
        MostrarRecords();
        Debug.Log("Tabla actualizada.");

        // Ocultar input y botón
        inputNombre.gameObject.SetActive(false);
        botonGuardar.gameObject.SetActive(false);
    }

    bool EsNuevoRecord(int nuevaPuntuacion)
    {
        return topRecords.Count < maxRecords || nuevaPuntuacion > topRecords.Last().puntuacion;
    }

    void MostrarRecords()
    {
        // Limpiar la tabla actual
        foreach (Transform child in tablaRecords)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < topRecords.Count; i++)
        {
            GameObject fila = Instantiate(filaRecordPrefab, tablaRecords);
            var textos = fila.GetComponentsInChildren<TextMeshProUGUI>();
            textos[0].text = $"{i + 1}. {topRecords[i].nombre}";
            textos[1].text = topRecords[i].puntuacion.ToString();
        }
    }

    [System.Serializable]
    public class EntradaRecord
    {
        public string nombre;
        public int puntuacion;

        public EntradaRecord(string nombre, int puntuacion)
        {
            this.nombre = nombre;
            this.puntuacion = puntuacion;
        }
    }

    public void Volver()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}
