
using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 0.35f;
    [SerializeField] private float leftLimit = -3.8f;
    [SerializeField] private float rightLimit = 3.8f;

    private void Update()
    {
        transform.Translate(
            Vector3.left * moveSpeed * Time.deltaTime
        );

        if (transform.position.x < leftLimit)
        {
            Vector3 position = transform.position;
            position.x = rightLimit;
            transform.position = position;
        }
    }
}
