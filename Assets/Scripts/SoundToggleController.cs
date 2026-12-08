
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class SoundToggleController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text buttonText;

    private Button toggleButton;

    private void Start()
    {
        toggleButton = GetComponent<Button>();

        toggleButton.onClick.AddListener(ToggleSound);

        UpdateButtonText();
    }

    private void ToggleSound()
    {
        if (AudioManager.Instance == null)
            return;

        AudioManager.Instance.ToggleMute();

        UpdateButtonText();
    }

    private void UpdateButtonText()
    {
        if (buttonText == null ||
            AudioManager.Instance == null)
            return;

        buttonText.text = AudioManager.Instance.IsMuted
            ? "SOUND: OFF"
            : "SOUND: ON";
    }

    private void OnDestroy()
    {
        if (toggleButton != null)
            toggleButton.onClick.RemoveListener(ToggleSound);
    }
}
