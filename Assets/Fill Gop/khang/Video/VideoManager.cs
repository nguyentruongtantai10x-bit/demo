using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoSceneManager : MonoBehaviour
{
    [Header("Video")]
    public VideoPlayer videoPlayer;

    [Header("Nhạc")]
    public AudioSource audioSource;

    [Header("Scene sau khi video kết thúc")]
    public string nextSceneName;

    private void Start()
    {
        videoPlayer.loopPointReached += OnVideoFinished;

        videoPlayer.Play();
        audioSource.Play();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        audioSource.Stop();
        SceneManager.LoadScene(nextSceneName);
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}