
using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    private bool hasScored = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasScored)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.CurrentState !=
            GameManager.GameState.Playing)
            return;

        hasScored = true;

        GameManager.Instance.AddScore();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayScore();
    }
}
