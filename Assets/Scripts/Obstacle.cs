using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float minSize = 0.5f;
    public float maxSize = 2.0f;
    public float baseSpeed = 8f;
    public float speedIncreaseRate = 0.5f; // Increases speed over time
    public float maxSpeedLimit = 15f;
    public float maxSpinSpeed = 10f;

    public GameObject bounceEffectPrefab;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Set random size
        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1f);

        // Pick random direction
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        // Calculate base speed
        float initialSpeed = baseSpeed;
        rb.linearVelocity = randomDirection * initialSpeed;

        // Add random torque for spinning
        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        rb.AddTorque(randomTorque);
    }

    void Update()
    {
        float currentSpeed = rb.linearVelocity.magnitude;
        float targetSpeed = Mathf.Min(baseSpeed + (Time.timeSinceLevelLoad * speedIncreaseRate / 20f), maxSpeedLimit);

        if (Mathf.Abs(currentSpeed - targetSpeed) > 0.2f)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * targetSpeed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("obstacle")) return;

        Vector2 contactPoint = collision.GetContact(0).point;
        GameObject effect = Instantiate(bounceEffectPrefab, contactPoint, Quaternion.identity);

        float velocity = rb.linearVelocity.magnitude;
        effect.transform.localScale = Vector3.one * Mathf.Clamp(velocity * 0.05f, 0.5f, 2f);

        Destroy(effect, 1f);
    }
}
