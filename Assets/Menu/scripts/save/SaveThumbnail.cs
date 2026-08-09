using UnityEngine;
using System.Collections;
using System.IO;

public class SaveThumbnail : MonoBehaviour
{
    public static SaveThumbnail Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator CaptureAndSave(int slot)
    {
        yield return new WaitForEndOfFrame();

        Texture2D screenshot =
            ScreenCapture.CaptureScreenshotAsTexture();

        if (screenshot == null)
        {
            Debug.LogError(
                "Capture screenshot thất bại!"
            );

            yield break;
        }

        Texture2D thumbnail =
            CreateThumbnail(
                screenshot,
                320,
                180
            );

        Destroy(screenshot);

        byte[] bytes =
            thumbnail.EncodeToPNG();

        Destroy(thumbnail);

        string folder =
            Path.Combine(
                Application.persistentDataPath,
                "SaveThumbnails"
            );

        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        string path =
            Path.Combine(
                folder,
                $"Save{slot}.png"
            );

        File.WriteAllBytes(
            path,
            bytes
        );

        Debug.Log(
            $"Đã tạo ảnh Save {slot}"
        );

        Debug.Log(path);
    }

    private Texture2D CreateThumbnail(
        Texture2D source,
        int width,
        int height)
    {
        RenderTexture rt =
            RenderTexture.GetTemporary(
                width,
                height,
                0,
                RenderTextureFormat.ARGB32
            );

        Graphics.Blit(
            source,
            rt
        );

        RenderTexture old =
            RenderTexture.active;

        RenderTexture.active = rt;

        Texture2D result =
            new Texture2D(
                width,
                height,
                TextureFormat.RGB24,
                false
            );

        result.ReadPixels(
            new Rect(
                0,
                0,
                width,
                height
            ),
            0,
            0
        );

        result.Apply();

        RenderTexture.active = old;

        RenderTexture.ReleaseTemporary(rt);

        return result;
    }
}