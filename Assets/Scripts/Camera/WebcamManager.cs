using UnityEngine;
using UnityEngine.UI;

public class WebcamManager : MonoBehaviour
{
    [SerializeField] private RawImage webcamDisplay;

    private WebCamTexture webcamTexture;

    private void Start()
    {
        StartWebcam();
    }

    private void StartWebcam()
    {
        WebCamDevice[] devices = WebCamTexture.devices;

        if (devices.Length == 0)
        {
            Debug.LogError("Kamera bulunamadý.");
            return;
        }

        foreach (WebCamDevice device in devices)
        {
            Debug.Log($"Kamera: {device.name}");
        }

        string cameraName = devices[0].name;

        webcamTexture = new WebCamTexture(
            cameraName,
            1280,
            720,
            30
        );

        webcamDisplay.texture = webcamTexture;

        webcamTexture.Play();
    }

    private void OnDestroy()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
        {
            webcamTexture.Stop();
        }
    }
}