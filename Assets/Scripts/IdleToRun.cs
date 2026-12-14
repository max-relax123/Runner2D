using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class IdleToRun : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;
    public GameObject idleObject;
    public GameObject runObject;
    public GameObject jumpObject;
    public GameObject duckObject;
    public GameObject gameOverPanel;
    public Collider2D standingCollider;
    public Collider2D duckCollider;
    private bool isJumping;
    private bool isRunning;
    private bool isDucking;
    private bool isGameOver;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Time.timeScale = 1f;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        if (standingCollider != null) standingCollider.enabled = true;
        if (duckCollider != null) duckCollider.enabled = false;
    }

    public void SetRunning(bool running)
    {
        isRunning = running;
    }

    public void StartRunning()
    {
        isRunning = true;
    }

    public void StopRunning()
    {
        isRunning = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Update()
    {
        if (isGameOver)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            isRunning = true;
        }

        if (isRunning && Keyboard.current != null)
        {
            isDucking = !isJumping && (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed);
        }
        else
        {
            isDucking = false;
        }

        if (isRunning && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && !isJumping && !isDucking)
        {
            isJumping = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (isJumping)
        {
            idleObject.SetActive(false);
            runObject.SetActive(false);
            jumpObject.SetActive(true);
            if (duckObject != null) duckObject.SetActive(false);
            if (standingCollider != null) standingCollider.enabled = true;
            if (duckCollider != null) duckCollider.enabled = false;
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        }
        else if (isDucking)
        {
            idleObject.SetActive(false);
            runObject.SetActive(false);
            jumpObject.SetActive(false);
            if (duckObject != null) duckObject.SetActive(true);
            if (standingCollider != null) standingCollider.enabled = false;
            if (duckCollider != null) duckCollider.enabled = true;
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        }
        else if (isRunning)
        {
            idleObject.SetActive(false);
            runObject.SetActive(true);
            jumpObject.SetActive(false);
            if (duckObject != null) duckObject.SetActive(false);
            if (standingCollider != null) standingCollider.enabled = true;
            if (duckCollider != null) duckCollider.enabled = false;
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        }
        else
        {
            idleObject.SetActive(true);
            runObject.SetActive(false);
            jumpObject.SetActive(false);
            if (duckObject != null) duckObject.SetActive(false);
            if (standingCollider != null) standingCollider.enabled = true;
            if (duckCollider != null) duckCollider.enabled = false;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJumping = false;
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            isGameOver = true;
            isRunning = false;
            rb.linearVelocity = Vector2.zero;
            Time.timeScale = 0f;
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }
    }
}
