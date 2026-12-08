
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BirdController : MonoBehaviour
{
    [Header("Bird Movement")]
    [SerializeField] private float flapForce = 5.5f;

    [Header("Bird Rotation")]
    [SerializeField] private float upwardAngle = 20f;
    [SerializeField] private float downwardAngle = -35f;
    [SerializeField] private float rotationSpeed = 4f;
    [SerializeField] private float deathAngle = -90f;

    [Header("Death Physics")]
    [SerializeField] private float deathGravityMultiplier = 1.5f;
    [SerializeField] private float minimumDeathSpeed = -1.5f;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isDead;
    private float originalGravityScale;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        originalGravityScale = rb.gravityScale;
        rb.simulated = false;
    }

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.IsMainMenuOpen)
            return;

        GameManager.GameState state =
            GameManager.Instance.CurrentState;

        if (state != GameManager.GameState.Ready &&
            state != GameManager.GameState.Playing)
            return;

        if (!WasFlapInputPressed())
            return;

        if (state == GameManager.GameState.Ready)
        {
            GameManager.Instance.StartGame();
            rb.simulated = true;
        }

        if (GameManager.Instance.CurrentState ==
            GameManager.GameState.Playing)
        {
            Flap();
        }
    }

    private bool WasFlapInputPressed()
    {
        if (Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (!touch.press.wasPressedThisFrame)
                    continue;

                int pointerId = touch.touchId.ReadValue();

                if (EventSystem.current != null &&
                    EventSystem.current.IsPointerOverGameObject(
                        pointerId))
                {
                    continue;
                }

                return true;
            }
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
            {
                return false;
            }

            return true;
        }

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    private void FixedUpdate()
    {
        if (rb == null || !rb.simulated)
            return;

        float targetAngle = isDead
            ? deathAngle
            : rb.linearVelocity.y > 0
                ? upwardAngle
                : downwardAngle;

        float newAngle = Mathf.LerpAngle(
            rb.rotation,
            targetAngle,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newAngle);
    }

    private void Flap()
    {
        if (isDead)
            return;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            0f
        );

        rb.AddForce(
            Vector2.up * flapForce,
            ForceMode2D.Impulse
        );

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayFlap();
    }

    private void StopFlapping()
    {
        if (animator != null)
            animator.speed = 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.Instance == null)
            return;

        bool hitGround = IsGround(collision);
        bool hitCeiling = IsCeiling(collision);

        GameManager.GameState state =
            GameManager.Instance.CurrentState;

        if (state == GameManager.GameState.Dying)
        {
            if (hitGround)
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayGroundThump();

                rb.linearVelocity = Vector2.zero;

                GameManager.Instance.GameOver();
                rb.simulated = false;
            }

            return;
        }

        if (state != GameManager.GameState.Playing)
            return;

        isDead = true;
        StopFlapping();

        // Ceiling collision: stop the bird and trigger death.
        if (hitCeiling)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPipeImpact();

            GameManager.Instance.BeginDeath();

            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;

            return;
        }

        // Existing ground collision behaviour.
        if (hitGround)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayGroundThump();

            GameManager.Instance.BeginDeath();
            GameManager.Instance.GameOver();

            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;

            return;
        }

        // Existing pipe collision behaviour.
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayPipeImpact();

        GameManager.Instance.BeginDeath();

        rb.gravityScale =
            originalGravityScale * deathGravityMultiplier;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            Mathf.Min(
                rb.linearVelocity.y,
                minimumDeathSpeed
            )
        );
    }

    private bool IsGround(Collision2D collision)
    {
        string objectName =
            collision.collider.gameObject.name;

        return objectName == "Ground" ||
               objectName == "Ground2";
    }

    private bool IsCeiling(Collision2D collision)
    {
        return collision.collider.gameObject.name == "Ceiling";
    }
}
