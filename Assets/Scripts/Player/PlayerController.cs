using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float maxSpeed = 3f;
    public float currentSpeed;
    public float acceleration = 2f;
    public float minSpeed = 1.0f;

    [Header("Punch Stats")]
    public float punchCooldown = 0.3f;
    public float punchActiveTime = 0.2f;

    [SerializeField] private GameObject punchHitbox;

    private bool isPunching = false;
    private float punchTimer = 0f;
    private float cooldownTimer = 0f;

    private Rigidbody rb;
    private Animator anim;

    // New Input System
    private PlayerControls controls;

    public bool IsPunching => isPunching;

    void Awake()
    {
        controls = new PlayerControls();   // generated input class
    }

    void OnEnable()
    {
        controls.Enable();
        controls.Player.Punch.performed += OnPunchInput;
    }

    void OnDisable()
    {
        controls.Player.Punch.performed -= OnPunchInput;
        controls.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        currentSpeed = maxSpeed;

        GameManager.Instance.gameTimer.StartTimer();
    }

    void Update()
    {
        transform.Translate(currentSpeed * Time.deltaTime * Vector3.forward);

        // Punch logic
        if (isPunching)
        {
            punchTimer -= Time.deltaTime;
            if (punchTimer <= 0f)
                EndPunch();
        }

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        // Speed recovery
        if (currentSpeed < maxSpeed)
        {
            currentSpeed += acceleration * Time.deltaTime;
            if (currentSpeed > maxSpeed)
                currentSpeed = maxSpeed;
        }

        anim.SetFloat("Speed", currentSpeed);
    }

    // Called when Punch action is tapped
    private void OnPunchInput(InputAction.CallbackContext ctx)
    {
        if (cooldownTimer <= 0f)
        {
            StartPunch();
        }
    }

    void StartPunch()
    {
        isPunching = true;
        punchTimer = punchActiveTime;
        cooldownTimer = punchCooldown;

        anim.SetTrigger("Punch");
        punchHitbox.SetActive(true);
        Debug.Log("Player is punching!");
    }

    void EndPunch()
    {
        isPunching = false;
        punchHitbox.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("WallBlue") && !other.CompareTag("WallRed") && !other.CompareTag("WallGreen"))
            return;

        Wall wall = other.GetComponent<Wall>();
        if (wall == null) return;

        switch (wall.wallType)
        {
            case Wall.WallType.Red:
                if (!isPunching)
                    DestroyedBadWall();
                break;

            case Wall.WallType.Blue:
                if (!isPunching)
                {
                    DestroyedGoodWall();
                    wall.Explode();
                }
                break;

            case Wall.WallType.Green:
                GameManager.Instance.gameTimer.StopTimer();
                wall.Explode();
                SceneManager.LoadScene("Menu");
                break;
        }
    }

    public void DestroyedGoodWall()
    {
        GameManager.Instance.AddScore(1);
        GameManager.Instance.AddCombo(1);
        Debug.Log("Score: " + GameManager.Instance.GetScore() + " | Combo: " + GameManager.Instance.GetCombo());
    }

    public void DestroyedBadWall()
    {
        SlowDown();
        GameManager.Instance.ResetCombo();
    }

    void SlowDown()
    {
        maxSpeed -= 0.4f;
        currentSpeed = Mathf.Max(minSpeed, currentSpeed * 0.5f);
    }
}
