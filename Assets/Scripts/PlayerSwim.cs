using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSwim : MonoBehaviour
{
    [Header("Horizontal swimming")]
    public float swimAccel = 30f;       // how hard you paddle sideways
    public float maxSwimSpeed = 3.5f;   // top horizontal speed
    public float waterDrag = 2.5f;      // how fast you coast to a stop

    [Header("Stroke (the 'jump' of swimming)")]
    public float strokeSpeed = 4f;      // upward speed a single stroke gives you
    public float maxRiseSpeed = 5f;     // cap so mashing doesn't launch you
    public float strokeCooldown = 0.12f;

    [Header("Sinking")]
    public float sinkGravity = 0.45f;   // gravityScale while underwater
    public float maxSinkSpeed = 2f;     // terminal sink speed

    Rigidbody2D rb;
    float moveSide;
    bool strokeQueued;
    float lastStrokeTime = -999f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Application.targetFrameRate = 60;

        if (rb == null)
        {
            Debug.Log("can't find the rigidbody on the player gameobject");
            return;
        }

        // water physics: weak gravity + resistance
        rb.gravityScale = sinkGravity;
        rb.linearDamping = waterDrag;   // older Unity versions: rb.drag
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        // sideways input: -1, 0 or 1
        moveSide = 0f;
        if (keyboard.aKey.IsPressed())
        {
            moveSide -= 1f;
        }
        if (keyboard.dKey.IsPressed())
        {
            moveSide += 1f;
        }

        // a stroke happens on the PRESS, not while held.
        // queued here because Update and FixedUpdate run at different rates
        // and a press could otherwise be missed.
        if (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)
        {
            strokeQueued = true;
        }
    }

    private void FixedUpdate()
    {
        if (rb == null)
        {
            return;
        }

        Vector2 velocity = rb.linearVelocity;   // older Unity versions: rb.velocity

        // paddle sideways, but stop pushing once we're at top speed
        if (moveSide != 0f && Mathf.Abs(velocity.x) < maxSwimSpeed)
        {
            rb.AddForce(new Vector2(moveSide * swimAccel, 0f), ForceMode2D.Force);
        }

        // one kick upward per key press
        if (strokeQueued)
        {
            strokeQueued = false;

            if (Time.time - lastStrokeTime >= strokeCooldown)
            {
                lastStrokeTime = Time.time;
                velocity = rb.linearVelocity;
                // Mathf.Max instead of += so repeated strokes hold a steady rise
                // rather than stacking into a rocket
                rb.linearVelocity = new Vector2(velocity.x, Mathf.Max(velocity.y, strokeSpeed));
            }
        }

        // keep vertical speed inside the water limits
        velocity = rb.linearVelocity;
        rb.linearVelocity = new Vector2(
            velocity.x,
            Mathf.Clamp(velocity.y, -maxSinkSpeed, maxRiseSpeed)
        );
    }
}
