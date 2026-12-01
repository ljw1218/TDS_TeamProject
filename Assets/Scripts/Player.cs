using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("표시")]
    [SerializeField] private Slider speedSlider;

    [SerializeField] private float acceleration = 10f;  // 가속 (초당 속도 증가량)
    [SerializeField] private float deceleration = 5f;  // 키 뗐을 때 감속
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float extraMax = 0f;

    public Rigidbody rb { get; private set; }
    public float curSpeed;

    private Vector2 moveInput;
    private bool jumpRequested;
    private bool jumping;
    private bool sitRequested;
    private bool sitting;
    private bool running;

    private void Awake()
    {
        rb = transform.GetComponent<Rigidbody>();
    }

    void Update()
    {
        ReadInput();
    }

    void FixedUpdate()
    {
        MoveWASD();
    }

    private void ReadInput()
    {
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        jumpRequested = Input.GetKeyDown(KeyCode.Space);
        sitRequested = Input.GetKeyDown(KeyCode.LeftControl);
        running = Input.GetKey(KeyCode.LeftShift);
    }
    private void JumpSequence()
    {
        //슬라이딩&&반드시유지해야할떄 , 이미 공중 , 
        if (!jumpRequested)
            return;


    }
    private void Running()
    {
        if (!running)
            return;

    }
    private void MoveWASD()
    {
        Vector3 direction = transform.TransformDirection(new Vector3(moveInput.x, 0, moveInput.y).normalized);
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        float currentMax = maxSpeed + Mathf.Max(extraMax, 0f);
        Vector3 targetVelocity = direction * currentMax;
        float rate = direction == Vector3.zero ? deceleration : acceleration;

        Vector3 newHorizontal = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(newHorizontal.x, rb.linearVelocity.y, newHorizontal.z);

        curSpeed = newHorizontal.magnitude;
        speedSlider.value = curSpeed;
    }
}