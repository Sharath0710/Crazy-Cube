using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MovementController : MonoBehaviour
{
    Rigidbody2D rb;

    [SerializeField] int speed;
    float speedMultiplier;
    [Range(0, 10)]
    [SerializeField] float acceleration;
    [SerializeField] float jumpForce = 5f;

    bool isMoving;
    bool isWallTouch;
    public LayerMask WallLayer;
    public Transform wallCheckPoint;

    Vector2 relativeTransform;

    public bool isOnPlatform;
    public Rigidbody2D platformRb;

    Camera mainCamera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    private void Start()
    {
        UpdateRelativeTransform();
    }

    private void Update()
    {
        // Check for the left arrow key press to rotate
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            Flip();
        }

        // Check for the up arrow key press to jump
        if (Keyboard.current.upArrowKey.wasPressedThisFrame && rb.linearVelocity.y == 0)
        {
            Jump();
        }

        // Check for the right arrow key press to move
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            StartMoving();
        }
        else if (Keyboard.current.rightArrowKey.wasReleasedThisFrame)
        {
            StopMoving();
        }

        // Check if the player is out of camera view
        if (!IsInView())
        {
            GameOver();
        }
    }

    private void FixedUpdate()
    {
        UpdateSpeedMultiplier();
        float targetSpeed = speed * speedMultiplier * relativeTransform.x;

        if (isOnPlatform)
        {
            rb.linearVelocity = new Vector2(targetSpeed + platformRb.linearVelocity.x, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);
        }

        isWallTouch = Physics2D.OverlapBox(wallCheckPoint.position, new Vector2(0.05f, 0.6f), 0, WallLayer);
        if (isWallTouch)
        {
            Flip();
        }
    }

    public void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        UpdateRelativeTransform();
    }

    public void StartMoving()
    {
        isMoving = true;
    }

    public void StopMoving()
    {
        isMoving = false;
    }

    void UpdateRelativeTransform()
    {
        relativeTransform = transform.InverseTransformVector(Vector2.one);
    }

    void UpdateSpeedMultiplier()
    {
        if (isMoving && speedMultiplier < 1)
        {
            speedMultiplier += Time.deltaTime * acceleration;
        }
        else if (!isMoving && speedMultiplier > 0)
        {
            speedMultiplier -= Time.deltaTime * acceleration;
            if (speedMultiplier < 0) speedMultiplier = 0;
        }
    }

    bool IsInView()
    {
        Vector3 screenPoint = mainCamera.WorldToViewportPoint(transform.position);
        return screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;
    }

    void GameOver()
    {
        Debug.Log("Game Over!");
        SceneManager.LoadSceneAsync("Main Menu");
    }
}
