using System.IO;
using UnityEngine;

public class CaptureToPng : MonoBehaviour
{
    [SerializeField] private Camera captureCamera;
    [SerializeField] private RenderTexture renderTexture;

    [ContextMenu("Capture PNG")]
    private void Capture()
    {
        RenderTexture previous = RenderTexture.active;

        captureCamera.targetTexture = renderTexture;
        RenderTexture.active = renderTexture;

        captureCamera.Render();

        Texture2D texture = new Texture2D(
            renderTexture.width,
            renderTexture.height,
            TextureFormat.RGBA32,
            false
        );

        texture.ReadPixels(
            new Rect(0, 0, renderTexture.width, renderTexture.height),
            0,
            0
        );

        texture.Apply();

        string path = Path.Combine(Application.dataPath, "../CapturedIcon.png");
        File.WriteAllBytes(path, texture.EncodeToPNG());

        RenderTexture.active = previous;

        Debug.Log($"Saved: {path}");
    }
}