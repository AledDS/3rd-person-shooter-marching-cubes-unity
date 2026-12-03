using UnityEngine;
using Unity.Cinemachine;


public class CambioCinemachine : MonoBehaviour
{
    public CinemachineVirtualCamera[] cams;
    private int camActual = 0;

    void Start()
    {
        ActivarCamara(camActual);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            camActual = (camActual + 1) % cams.Length;
            ActivarCamara(camActual);
        }
    }

    void ActivarCamara(int index)
    {
        for (int i = 0; i < cams.Length; i++)
        {
            cams[i].Priority = (i == index) ? 10 : 0;
        }
    }
}

