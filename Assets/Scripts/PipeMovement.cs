
using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    [Header("Pipe Movement")]
    [SerializeField] private float moveSpeed = 3.5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetMoveSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance == null ||
            GameManager.Instance.CurrentState !=
            GameManager.GameState.Playing)
        {
            return;
        }

        rb.MovePosition(
            rb.position +
            Vector2.left * moveSpeed * Time.fixedDeltaTime
        );
    }
}
