
using UnityEngine;

public class HillScroller : MonoBehaviour
{
    [Header("Scrolling")]
    [SerializeField] private float moveSpeed = 0.2f;

    [Header("Looping")]
    [SerializeField] private float segmentWidth = 7f;
    [SerializeField] private float resetThreshold = -7f;

    private void Update()
    {
        if (GameManager.Instance == null ||
            GameManager.Instance.CurrentState !=
            GameManager.GameState.Playing)
        {
            return;
        }

        transform.position +=
            Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x <= resetThreshold)
        {
            Vector3 position = transform.position;

            position.x += segmentWidth * 2f;

            transform.position = position;
        }
    }
}
