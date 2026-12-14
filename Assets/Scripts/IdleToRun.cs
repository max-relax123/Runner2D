using UnityEngine;
using UnityEngine.InputSystem;

public class IdleToRun : MonoBehaviour
{
    public float speed = 5f;
    public GameObject idleObject;
    public GameObject runObject;
    private bool isRunning;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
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

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isRunning = !isRunning;
        }

        if (isRunning)
        {
            idleObject.SetActive(false);
            runObject.SetActive(true);
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        }
        else
        {
            idleObject.SetActive(true);
            runObject.SetActive(false);
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }
}
