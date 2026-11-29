using UnityEngine;
using System.Collections;

public class Bird_AI : MonoBehaviour
{
    public Game_Manager gameManager;

    [Header("Auto Restart")]
    [SerializeField] private float restartDelay = 2f;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool isCrashed;

    [Header("Bird Settings")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float jumpForce = 5f;

    [Header("AI Settings")]
    [SerializeField] private float cruiseHeight = 0f;
    [SerializeField] private float lookAheadDistance = 6f;
    [SerializeField] private float verticalTolerance = 0.35f;
    [SerializeField] private float jumpCooldown = 0.35f;
    [SerializeField] private float maxCruiseHeight = 1.5f;
    [SerializeField] private float minCruiseHeight = -1.5f;
    [SerializeField] private float fallSpeed = 3f;

    [Header("Obstacle Detection")]
    [SerializeField] private string obstacleTag = "MenuObstacle";
    [SerializeField] private float scanInterval = 0.15f;
    [SerializeField] private float obstacleSpeed = 5f;

    [Header("Demo Settings")]
    [SerializeField] private float crashAfterSeconds = 18f;

    private Transform nextObstacle;
    private float scanTimer;
    private float elapsedTime;
    private float nextJumpTime;
    private bool stopFlapping;

    private void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void Update()
    {     
        // Stop controlling the bird after the demo duration.
        elapsedTime += Time.deltaTime;

        if (elapsedTime >= crashAfterSeconds)
        {
            stopFlapping = true;
        }

        if (stopFlapping)
        {
            return;
        }

        // Search for the next obstacle periodically.
        scanTimer -= Time.deltaTime;

        if (scanTimer <= 0f)
        {
            nextObstacle = FindNextObstacle();
            scanTimer = scanInterval;

            if (nextObstacle != null)
            {
                Debug.Log(
                    $"Detected: {nextObstacle.name} | Gap Y: {nextObstacle.position.y}"
                );
            }
            else
            {
                Debug.Log("AI: No obstacle detected!");
            }
        }

        float targetY = cruiseHeight;
        bool approachingObstacle = false;

        if (nextObstacle != null)
        {
            float distanceX = nextObstacle.position.x - transform.position.x;

            if (distanceX > 0f && distanceX <= lookAheadDistance)
            {
                targetY = nextObstacle.position.y;
                approachingObstacle = true;
            }
        }

        if (approachingObstacle)
        {
            // Calculate the time remaining before reaching the pipe.
            float timeToReach =
                (nextObstacle.position.x - transform.position.x) / obstacleSpeed;

            // Calculate the bird's predicted height without jumping.
            float gravity = Physics2D.gravity.y * rb.gravityScale;

            float predictedY =
                transform.position.y +
                rb.linearVelocity.y * timeToReach +
                0.5f * gravity * timeToReach * timeToReach;

            // Calculate the predicted height if the bird jumps now.
            float jumpVelocity = jumpForce / rb.mass;

            float predictedAfterJump =
                predictedY + jumpVelocity * timeToReach;

            // Decide whether jumping can help the bird reach the gap.
            if (predictedY < targetY - verticalTolerance &&
                predictedAfterJump <= targetY + verticalTolerance &&
                rb.linearVelocity.y <= 0f &&
                Time.time >= nextJumpTime)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                nextJumpTime = Time.time + jumpCooldown;
            }
        }
        else
        {
            // Maintain normal cruising height between obstacles.
            if (transform.position.y < cruiseHeight - verticalTolerance &&
                rb.linearVelocity.y <= 0f &&
                Time.time >= nextJumpTime)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                nextJumpTime = Time.time + jumpCooldown;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCrash();
    }

    private void HandleCrash()
    {
        if (isCrashed)
            return;

        isCrashed = true;
        stopFlapping = true;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.simulated = false;

        ClearBackgroundObstacles();

        StartCoroutine(RestartAfterDelay());
    }

    private void ClearBackgroundObstacles()
    {
        Menu_Obstacle_Gap[] gaps =
            FindObjectsByType<Menu_Obstacle_Gap>(FindObjectsSortMode.None);

        foreach (Menu_Obstacle_Gap gap in gaps)
        {
            if (gap != null && gap.transform.parent != null)
            {
                Destroy(gap.transform.parent.gameObject);
            }
        }
    }
    
    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(restartDelay);

        transform.SetPositionAndRotation(startPosition, startRotation);

        rb.simulated = true;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        elapsedTime = 0f;
        scanTimer = 0f;
        nextJumpTime = Time.time;

        nextObstacle = null;

        stopFlapping = false;
        isCrashed = false;
        gameManager.currentState = Game_Manager.GameState.Playing;
    }

    private Transform FindNextObstacle()
    {
        Menu_Obstacle_Gap[] gaps =
            FindObjectsByType<Menu_Obstacle_Gap>(FindObjectsSortMode.None);

        Transform nearestGap = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Menu_Obstacle_Gap gap in gaps)
        {
            float distanceX =
                gap.transform.position.x - transform.position.x;

            if (distanceX > 0f && distanceX < nearestDistance)
            {
                nearestDistance = distanceX;
                nearestGap = gap.transform;
            }
        }

        return nearestGap;
    }
}
