using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ImageSpawner : MonoBehaviour
{
    private ARTrackedImageManager m_imageManager;
    [SerializeField] private GameObject prefabCubo;
    [SerializeField] private GameObject prefabEsfera;
    [SerializeField] private TextMeshProUGUI deteccion;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Awake()
    {
        m_imageManager = GetComponent<ARTrackedImageManager>();
    }

    private void OnEnable()
    {
        m_imageManager.trackablesChanged.AddListener(imagenTrackeada);
    }

    private void OnDisable()
    {
        m_imageManager.trackablesChanged.RemoveListener(imagenTrackeada);
    }

    void imagenTrackeada(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (ARTrackedImage trackingImage in eventArgs.added)
        {
            if (trackingImage.referenceImage.name == "Cubo")
            {
                Instantiate(prefabCubo, trackingImage.transform);
                deteccion.text = "Detectado Cubo";
            }
            else if (trackingImage.referenceImage.name == "Esfera")
            {
                Instantiate(prefabEsfera, trackingImage.transform);
                deteccion.text = "Detectada Esfera";
            }
        }
    }
}
