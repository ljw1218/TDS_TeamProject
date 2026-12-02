using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("표시")]
    [SerializeField] private Slider speedSlider;

    [SerializeField] private float acceleration = 5f;  // 가속 (초당 속도 증가량)
    [SerializeField] private float deceleration = 3f;  // 키 뗐을 때 감속
    [SerializeField] private float maxWalkSpeed = 5f;
    [SerializeField] private float maxSpeed = 10f; // 낙하 또는 내리막일때를 포함한 최종 맥스
    [SerializeField] private float extraMax = 0f;

    public Rigidbody rb { get; private set; }
    public float curSpeed;

    private Vector2 moveInput;
    private bool jumpRequested;
    private bool jumping = false;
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
        JumpSequence();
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
        if (!jumpRequested || jumping)
            return;
        
        jumpRequested = false;

    }
    
    private void MoveWASD()
    {
        Vector3 direction = transform.TransformDirection(new Vector3(moveInput.x, 0, moveInput.y).normalized);
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        int runFactor = running ? 2 : 1;

        float currentMax = (maxWalkSpeed + Mathf.Max(extraMax, 0f)) * runFactor;
        Vector3 targetVelocity = direction * currentMax;
        float rate = direction == Vector3.zero ? deceleration : acceleration;

        Vector3 newHorizontal = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(newHorizontal.x, rb.linearVelocity.y, newHorizontal.z);

        curSpeed = newHorizontal.magnitude;
        speedSlider.value = curSpeed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.CompareTag(Define.strGrounTag))
        {
            jumping = false;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.CompareTag(Define.strGrounTag))
        { 
            jumping = true;
        }
    }
}