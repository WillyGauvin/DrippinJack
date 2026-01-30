using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    [Header("Type")]
    [SerializeField] MixerGroupType groupType;

    [SerializeField] private TMP_Text sliderLabel;
    [SerializeField] private Slider volumeSlider;

    private void Start()
    {
        volumeSlider.value = AudioManager.Instance.GetMixerVolume(groupType);
    }

    private void Awake()
    {
        volumeSlider.onValueChanged.AddListener(OnSliderValueChanged);
        sliderLabel.text = groupType.ToString();
    }

    public void OnSliderValueChanged(float value)
    {
        AudioManager.Instance.SetMixerVolume(groupType, value);
    }
}
