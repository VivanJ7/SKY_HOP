
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [Header("Pipe Settings")]
    [SerializeField] private GameObject pipePrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnX = 3.8f;

    [Header("Height Randomization")]
    [SerializeField] private float minSpawnY = -0.5f;
    [SerializeField] private float maxSpawnY = 1.5f;

    [Header("Difficulty Progression")]
    [SerializeField] private float minimumSpawnInterval = 1.65f;
    [SerializeField] private float initialPipeSpeed = 3.5f;
    [SerializeField] private float maximumPipeSpeed = 4.3f;

    private float spawnTimer;

    private void Start()
    {
        spawnTimer = spawnInterval;
    }

    private void Update()
    {
        if (GameManager.Instance == null ||
            GameManager.Instance.CurrentState !=
            GameManager.GameState.Playing)
        {
            return;
        }

        spawnTimer += Time.deltaTime;

        float currentInterval = GetCurrentSpawnInterval();

        if (spawnTimer >= currentInterval)
        {
            SpawnPipe();
            spawnTimer = 0f;
        }
    }

    private void SpawnPipe()
    {
        if (pipePrefab == null)
        {
            Debug.LogError("Pipe Prefab is not assigned!");
            return;
        }

        int score = GameManager.Instance.Score;

        float currentMinY = minSpawnY;
        float currentMaxY = maxSpawnY;

        float currentSpeed = GetCurrentPipeSpeed();

        if (score >= 6)
        {
            currentMinY = -0.6f;
            currentMaxY = 1.6f;
        }

        if (score >= 11)
        {
            currentMinY = -0.7f;
            currentMaxY = 1.7f;
        }

        if (score >= 21)
        {
            currentMinY = -0.8f;
            currentMaxY = 1.8f;
        }

        float randomY = Random.Range(
            currentMinY,
            currentMaxY
        );

        Vector3 spawnPosition = new Vector3(
            spawnX,
            randomY,
            0f
        );

        GameObject newPipe = Instantiate(
            pipePrefab,
            spawnPosition,
            Quaternion.identity
        );

        PipeMovement movement =
            newPipe.GetComponent<PipeMovement>();

        if (movement != null)
        {
            movement.SetMoveSpeed(currentSpeed);
        }
        else
        {
            Debug.LogError(
                "PipeMovement component missing from PipePair prefab!"
            );
        }

        Debug.Log(
            "PIPE SPAWNED | Score: " + score +
            " | Speed: " + currentSpeed +
            " | Interval: " + GetCurrentSpawnInterval()
        );
    }

    private float GetCurrentSpawnInterval()
    {
        int score = GameManager.Instance.Score;

        if (score >= 31)
            return minimumSpawnInterval;

        if (score >= 21)
            return 1.7f;

        if (score >= 11)
            return 1.8f;

        if (score >= 6)
            return 1.9f;

        return spawnInterval;
    }

    private float GetCurrentPipeSpeed()
    {
        int score = GameManager.Instance.Score;

        if (score >= 31)
            return maximumPipeSpeed;

        if (score >= 21)
            return 4.1f;

        if (score >= 11)
            return 3.9f;

        if (score >= 6)
            return 3.7f;

        return initialPipeSpeed;
    }
}
