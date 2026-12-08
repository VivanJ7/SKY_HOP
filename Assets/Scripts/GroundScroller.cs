
using UnityEngine;

public class GroundScroller : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float groundWidth = 6.3f;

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

        if (transform.position.x <= -groundWidth)
        {
            transform.position +=
                Vector3.right * groundWidth * 2f;
        }
    }
}
