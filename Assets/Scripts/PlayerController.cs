using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    private float elapsedTime = 0f;
    private float score = 0f;
    public float scoreMultiplier = 10f;
    public float thrustForce = 1f;
    public float maxSpeed = 5f;
    public GameObject boosterFlame;

    private Rigidbody2D rb;

    public UIDocument uiDocument;
    private Label scoreText;
    private Label highScoreText;
    private Button restartButton;
    public GameObject explosionEffect;
    private AudioSource audioSource;
    public AudioClip rocketBlast;
    public AudioClip rocketSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        // Grab UI elements
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");

        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;

        // Show stored high score at game start
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + highScore;
    }

    void Update()
    {
        UpdateScore();
    }

    void FixedUpdate()
{
    MovePlayer(); 
}

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        scoreText.text = "Score: " + score;
    }

    void MovePlayer()
    {
        bool isPressing = Mouse.current.leftButton.isPressed;

        if (isPressing)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = (mousePos - transform.position).normalized;
            transform.up = direction;
            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }

            // Play rocket thrust sound only if it's not already playing
            if (!audioSource.isPlaying && rocketSound != null)
            {
                audioSource.clip = rocketSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else
        {
            // Stop thrust sound when mouse is not pressed
            if (audioSource.isPlaying && audioSource.clip == rocketSound)
            {
                audioSource.Stop();
            }
         }

        boosterFlame.SetActive(isPressing);
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        // Play rocket blast sound when crashing
        if (rocketBlast != null)
            AudioSource.PlayClipAtPoint(rocketBlast, transform.position);

        // Save high score
        int previousHigh = PlayerPrefs.GetInt("HighScore", 0);
        if (score > previousHigh)
        {
            PlayerPrefs.SetInt("HighScore", (int)score);
            PlayerPrefs.Save();
        }

        // Explosion effect
        Instantiate(explosionEffect, transform.position, transform.rotation);
        Destroy(gameObject);

        // Show restart button
        restartButton.style.display = DisplayStyle.Flex;

        // Update high score label
        int newHigh = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + newHigh;
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
