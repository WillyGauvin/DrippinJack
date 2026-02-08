using System;
using UnityEngine;

public enum MixerGroupType
{
    Master,
    Music,
    SFX,
    UI
}

[Serializable]
public class AudioContainer
{
    public AudioClip[] audioClips;

    public MixerGroupType mixerType = MixerGroupType.SFX;

    public float volume = 1.0f;

    public AudioClip GetClip(int index = -1)
    {
        AudioClip clip = null;

        if (index == -1)
            clip = audioClips[UnityEngine.Random.Range(0, audioClips.Length)];
        else if (index >= 0 && index < audioClips.Length)
            clip = audioClips[index];
        else
        {
            Debug.LogWarning("Index out of range: " + index);
            return null;
        }

        if (clip == null)
        {
            Debug.LogWarning($"Audio clip at {index} is null");
            return null;
        }

        return clip;
    }

}
public class AudioEvents : MonoBehaviour
{
    [field: Header("Music")]
    [field: SerializeField] public AudioContainer gameMusic { get; private set; }
    [field: SerializeField] public AudioContainer menuMusic { get; private set; }
    [field: SerializeField] public AudioContainer gameEndMusic { get; private set; }

    [field: Header("Environment")]
    [field: SerializeField] public AudioContainer environment_shatterVase { get; private set; }
    [field: SerializeField] public AudioContainer environment_alarm { get; private set; }
    [field: SerializeField] public AudioContainer environment_sweatDroplets { get; private set; }
    [field: SerializeField] public AudioContainer environment_sweatPuddle { get; private set; }
    [field: SerializeField] public AudioContainer environment_hitWall { get; private set; }
    [field: SerializeField] public AudioContainer environment_deliverItem { get; private set; }
    [field: SerializeField] public AudioContainer environment_pickupVase { get; private set; }

    [field: Header("Voices")]
    [field: SerializeField] public AudioContainer voices_fallDown { get; private set; }
    [field: SerializeField] public AudioContainer voices_pickUp { get; private set; }
    [field: SerializeField] public AudioContainer voices_drop { get; private set; }
    [field: SerializeField] public AudioContainer voices_slipping { get; private set; }
    [field: SerializeField] public AudioContainer voices_aboutToDrop { get; private set; }

    [field: Header("UI")]
    [field: SerializeField] public AudioContainer ui_Click { get; private set; }

    public static AudioEvents Instance { get; private set; }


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
}