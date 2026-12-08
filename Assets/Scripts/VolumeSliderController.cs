
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Slider))]
public class VolumeSliderController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text percentageText;

    [Header("Volume Type")]
    [SerializeField] private bool controlsMusicVolume = false;

    private Slider volumeSlider;

    private void Start()
    {
        volumeSlider = GetComponent<Slider>();

        if (AudioManager.Instance != null)
        {
            float savedVolume = controlsMusicVolume
                ? AudioManager.Instance.MusicVolume
                : AudioManager.Instance.MasterVolume;

            volumeSlider.SetValueWithoutNotify(savedVolume);
        }

        volumeSlider.onValueChanged.AddListener(UpdatePercentage);

        UpdatePercentage(volumeSlider.value);
    }

    private void UpdatePercentage(float value)
    {
        if (percentageText != null)
        {
            int percentage = Mathf.RoundToInt(value * 100f);
            percentageText.text = percentage + "%";
        }
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(UpdatePercentage);
        }
    }
}
