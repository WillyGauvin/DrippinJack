using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioMixer masterMixer;

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayAt(AudioContainer container, Vector3 position, float spacialBlend = 1.0f, float volume = 1f, float minDistance = 1f, float maxDistance = 7f)
    {
        GameObject go = new GameObject("OneShotAudio");
        go.transform.position = position;

        AudioClip clip = container.GetClip();

        AudioSource src = go.AddComponent<AudioSource>();
        src.clip = clip;
        src.outputAudioMixerGroup = GetGroup(container.mixerType);
        src.spatialBlend = spacialBlend;
        src.volume = volume;
        src.minDistance = minDistance;
        src.maxDistance = maxDistance;

        src.Play();
        Object.Destroy(go, clip.length);
    }

    private AudioMixerGroup GetGroup(MixerGroupType type)
    {
        // This returns an array of matching groups
        AudioMixerGroup[] groups = masterMixer.FindMatchingGroups(type.ToString());

        if (groups.Length > 0)
            return groups[0];

        Debug.LogWarning($"AudioMixerGroup '{type.ToString()}' not found!");
        return null;
    }

    public void SetMixerVolume(MixerGroupType type, float value)
    {
        value = Mathf.Clamp01(value);

        float minDb = -40f;
        float maxDb = 0f;

        float dB = Mathf.Lerp(minDb, maxDb, value);

        masterMixer.SetFloat(type.ToString(), dB);
    }

    public float GetMixerVolume(MixerGroupType exposedName)
    {
        if (masterMixer.GetFloat(exposedName.ToString(), out float valueInDb))
        {
            // Convert from decibels to linear 0–1
            return Mathf.Pow(10, valueInDb / 20f);
        }

        Debug.LogWarning($"Mixer parameter '{exposedName}' not found!");
        return 1f; // default
    }
}
