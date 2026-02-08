using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    public float fadeDuration = 1.0f;

    public bool hasGameEnded = false;

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        TimeManager.OnTimeChanged += UpdateAudio;
    }

    private void OnDisable()
    {
        TimeManager.OnTimeChanged -= UpdateAudio;
    }

    private void UpdateAudio()
    {
        if (musicSource == null) return;  //|| hasGameEnded) return;

        float current = TimeManager.Instance.GetTimeScale();

        if (current <= 0f)
        {
            if (musicSource.isPlaying)
                musicSource.Pause();
        }
        else
        {
            if (musicSource.time > 0f)
            {
                musicSource.UnPause();
            }
            else
            {
                musicSource.Play();
            }
        }
    }

    public void LoadSceneWithFade(int buildIndex)
    {
        StartCoroutine(FadeOutAndLoad(buildIndex));
    }

    private IEnumerator FadeOutAndLoad(int buildIndex)
    {
        float startVolume = musicSource.volume;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
        }

        musicSource.volume = 0f;
        SceneManager.LoadScene(buildIndex);
    }
}
