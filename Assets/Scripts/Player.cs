using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public static Player instance;
    [Header("표시")]
    [SerializeField] private Slider speedSlider;
    [SerializeField] private LayerMask hangMask;

    [Header("속도")]
    [SerializeField] private float acceleration = 10f;  // 가속 (초당 속도 증가량)
    [SerializeField] private float deceleration = 3f;  // 키 뗐을 때 감속
    [SerializeField] private float maxWalkSpeed = 5f;
    [SerializeField] private float maxSpeed = 15f; // 낙하 또는 내리막일때를 포함한 최종 맥스
    [SerializeField] private float extraMax = 0f;
    [SerializeField] private float extraMaxCap = 3f;
    [SerializeField] private float camLerpTime = 0.3f;

    [Header("움직임")]
    [SerializeField] private float jumpPower = 5f;
    [SerializeField] private float standHeight = 2f, standCamY = 0.3f;
    [SerializeField] private float crouchHeight = 1.4f, crouchCamY = -0.1f;
    [SerializeField] private float slideHeight = 0.8f, slideCamY = -0.5f;
    [SerializeField] private float reach = 0.5f;
    [SerializeField] private float grabRange = 0.2f;

    [Header("기타")]
    [SerializeField] private PhysicsMaterial airMat;


    public enum State { Stand, Jump, Crouch, Slide, Hang }

    public Rigidbody rb { get; private set; }
    public CapsuleCollider coll {  get; private set; }
    public float curSpeed;

    private Vector2 moveInput;
    private bool running;
    private bool sliding;
    public State state {  get; private set; }
    private MouseLook camView;
    private Coroutine camYRoutine;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(this.gameObject);
        }
        rb = transform.GetComponent<Rigidbody>();
        coll = transform.GetComponent<CapsuleCollider>();
    }

    void Update()
    {
        ReadInput();
        SetMaxCap();
    }

    void FixedUpdate()
    {
        MoveWASD();
        if(state == State.Jump)
            CheckHang();
        //JumpSequence();
    }

    void Start()
    {
        state = State.Stand;
        camView = MouseLook.instance;
    }
    private void ReadInput()
    {
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        //if (Input.GetKeyDown(KeyCode.Space))
        //    jumpRequested = true;
        //if (Input.GetKeyDown(KeyCode.C))
        //    sitRequested = true;
        //if (Input.GetKeyDown(KeyCode.LeftShift))
        //    running = true;
        //if (Input.GetKeyUp(KeyCode.LeftShift))
        //    running = false;

    }
    private void CheckHang()
    {
        bool canHang = FindLedge(out Vector3 ledgePoint,out Vector3 wallNoraml);
        if(canHang)
        {
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;

            transform.position = ledgePoint + wallNoraml * coll.radius - Vector3.up * 0.2f;
            state = State.Hang;
        }
    }
    public void JumpSequence(InputAction.CallbackContext context)
    {
        if (state == State.Jump)
            return;

        ChangeToJump();
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
    }
    public void RunSequence(InputAction.CallbackContext context)
    {
        if (state == State.Crouch)
            return;

        running = context.ReadValueAsButton() ? true : false;
    }

    public void Slide_Crouch(InputAction.CallbackContext context)
    {
        if (context.started)
            return;
        switch(state)
        {
            case State.Stand:
                if (context.canceled)
                    return;
                if (running && curSpeed > maxWalkSpeed)
                {
                    state = State.Slide;
                    sliding = true;
                    SetY(slideCamY, slideHeight);
                }
                else
                {
                    state = State.Crouch;
                    SetY(crouchCamY, crouchHeight);
                }
                break;
            case State.Crouch:
                if (context.canceled)
                    return;
                SetY(standCamY,standHeight);
                state = State.Stand;
                break;
            
            default:
                break;
        }

    }
    private void MoveWASD()
    {
        if(state == State.Hang)
        {
            rb.linearVelocity = Vector3.zero;
            if (moveInput.y < 0)
            {
                rb.useGravity = true;
                transform.position += -0.5f * transform.forward.normalized;
                ChangeToJump();
            }
            return;
        }
        Vector3 direction = transform.TransformDirection(new Vector3(moveInput.x, 0, moveInput.y).normalized);
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        int runFactor = running ? 2 : 1;
        if (state == State.Crouch)
            runFactor = 1;

        float currentMax = sliding ? maxSpeed : (maxWalkSpeed + Mathf.Max(extraMax, 0f)) * runFactor;
        Vector3 targetVelocity = direction * currentMax;
        float rate = direction == Vector3.zero ? deceleration : acceleration;
        if (sliding)
            rate = deceleration;

        Vector3 newHorizontal = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(newHorizontal.x, rb.linearVelocity.y, newHorizontal.z);

        curSpeed = newHorizontal.magnitude;
        if(curSpeed < maxWalkSpeed && state == State.Slide && sliding)
        {
            sliding = false;
            state = State.Stand;
            SetY(standCamY, standHeight);
        }

        speedSlider.value = curSpeed / maxSpeed;
        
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

    private void SetY(float camY,float collY)
    {
        if (camYRoutine != null)
            StopCoroutine(camYRoutine);
        camYRoutine = StartCoroutine(LerpCamY(camY));
       
        //위에는 캠 아래는 콜라이더

        float coll_Center = collY / 2 - 1;
        Vector3 capPos = new Vector3(0, coll_Center, 0);
        coll.center = capPos;
        coll.height = collY;

    }

    private IEnumerator LerpCamY(float targetY)
    {
        Vector3 start = camView.transform.localPosition;
        Vector3 end = new Vector3(start.x, targetY, start.z);
        float t = 0f;

        while(t < 1f)
        {
            t += Time.deltaTime / camLerpTime;
            camView.transform.localPosition = Vector3.Lerp(start, end, t);
            yield return null;
        }
        camView.transform.localPosition = end;
        camYRoutine = null;
    }
    bool FindLedge(out Vector3 ledgePoint,out Vector3 wallNormal)
    {
        ledgePoint = default;
        wallNormal = default;

        Vector3 fwd = transform.forward;
        Vector3 origin = camView.transform.position + Vector3.down * grabRange;
        // 테스트용
        bool hit = Physics.Raycast(origin, fwd, out RaycastHit Hitt, reach,
                           hangMask, QueryTriggerInteraction.Ignore);
        Debug.DrawRay(origin, fwd * (hit ? Hitt.distance : reach),
              hit ? Color.green : Color.red, 2f);
        // 테스트용

        if (!Physics.Raycast(origin, fwd, out RaycastHit wallHit, reach, hangMask))
            return false;
        wallNormal = wallHit.normal;
        
        if (Mathf.Abs(wallNormal.y) > 0.3f) // 경사벽 제외
            return false;

        Vector3 downCheck = wallHit.point - wallNormal * 0.1f;
        downCheck.y = camView.transform.position.y + (Vector3.up * grabRange).y;
        if (!Physics.Raycast(downCheck, Vector3.down, out RaycastHit topHit, grabRange * 2, hangMask))
            return false;

        if (topHit.normal.y < 0.7f)
            return false;

        ledgePoint = topHit.point;
        return true;
    }

    private void ChangeToJump()
    {
        state = State.Jump;
        coll.sharedMaterial = airMat;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(Define.strGrounTag))
        {
            state = State.Stand;
            coll.sharedMaterial = null;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.CompareTag(Define.strGrounTag))
        {
            ChangeToJump();
        }
    }

    //public void KeyEvent(InputAction.CallbackContext context) //context.started,performed,canceled 순으로 keydown,key,keyup
    //{
    //    switch (context.action.name)
    //    {
    //        case Define.inputKeySpace:
    //            JumpSequence();
    //            break;
    //        case Define.inputKeyLShift:
    //            RunSequence(context.ReadValueAsButton());
    //            break;
    //        case Define.inputKeyC:
    //            Slide_Crouch(context);
    //            break;
    //    }
    //}
}