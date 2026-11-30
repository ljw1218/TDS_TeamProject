using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    private Rigidbody rb;
    public Rigidbody Rb => rb;

    [Header("표시")]
    [SerializeField] private Slider speedSlider;

    [Header("조작")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float jumpPower = 2f;
    [SerializeField] private float stopDegree = 0.9f;
    [SerializeField] private float extraMax = 0;
    [SerializeField] private float extraMaxCap = 3f;
    public float curSpeed;

    private bool isJump;
    private bool isSit;
    private bool isSlide;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        speedSlider.maxValue = maxSpeed;
    }

    void Update()
    {
        SetMaxCap();

    }

    private void FixedUpdate()
    {
        MoveWASD();
        HandleInput();
    }

    private void HandleInput()
    {
        isJump = Input.GetKeyDown(KeyCode.Space);
        isSit = Input.GetKeyDown(KeyCode.LeftControl);
    }
    private void MoveWASD()
    {
        float hor = Input.GetAxisRaw("Horizontal");
        float ver = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(hor, 0, ver).normalized;
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        if (horizontalVelocity.sqrMagnitude < Mathf.Pow(maxSpeed, 2) + extraMaxCap)
        {
            rb.AddForce(direction * speed * Time.fixedDeltaTime, ForceMode.Impulse);

            if (Mathf.Abs(rb.linearVelocity.x) > Mathf.Abs(direction.x * maxSpeed))
            {
                Vector3 velocity = rb.linearVelocity;
                velocity.Scale(new Vector3(0.8f, 1f, 1f));
                rb.linearVelocity = velocity;
            }
            if (Mathf.Abs(rb.linearVelocity.z) > Mathf.Abs(direction.z * maxSpeed))
            {
                Vector3 velocity = rb.linearVelocity;
                velocity.Scale(new Vector3(1f, 1f, 0.8f));
                rb.linearVelocity = velocity;
            }

            if (rb.linearVelocity.x * hor < 0)
                rb.AddForce(hor * Vector3.right * speed * Time.fixedDeltaTime, ForceMode.Impulse);
            if (rb.linearVelocity.z * ver < 0)
                rb.AddForce(ver * Vector3.forward * speed * Time.fixedDeltaTime, ForceMode.Impulse);
        }

        if (hor == 0)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x * stopDegree, rb.linearVelocity.y, rb.linearVelocity.z);
        if (ver == 0)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, rb.linearVelocity.z * stopDegree);

        curSpeed = rb.linearVelocity.magnitude;
        speedSlider.value = curSpeed;
    }

    private void SetMaxCap()
    {
        if (extraMax > 0)
            extraMax -= extraMaxCap * Time.deltaTime;

        if ((Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S)) && (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D)))
            extraMax = extraMaxCap;

        if ((Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D)) && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S)))
            extraMax = extraMaxCap;
    }
}