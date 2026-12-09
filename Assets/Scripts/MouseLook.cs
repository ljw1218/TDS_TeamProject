using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public static MouseLook instance;
    [SerializeField] Transform playerBody;
    [SerializeField] float sensitivity = 2f;
    [SerializeField] float maxPitch = 85f;

    float pitch; // 위아래 각도 누적값

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(this.gameObject);
        }
    }

    void Start()
    {
        SetCursorLock(true);
    }
    void Update()
    {
        if (Player.instance.state == Player.State.Hang)
            return;
        HandleCursorLock();
        if (Cursor.lockState != CursorLockMode.Locked) 
            return; // 커서가 풀려 있으면 시점 고정

        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        pitch = Mathf.Clamp(pitch - mouseY, -maxPitch, maxPitch);
        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }

    void HandleCursorLock()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            SetCursorLock(false);
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            SetCursorLock(true);
    }

    void SetCursorLock(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}