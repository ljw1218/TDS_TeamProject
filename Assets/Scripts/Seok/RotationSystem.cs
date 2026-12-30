
using UnityEngine;

public class RotationSystem : MonoBehaviour
{
    private enum InteractionState
    {
        None,
        FreeCamera,
        ObjectRotation
    }

    [Header("━━━━ 카메라 연결 ━━━━")]
    [Tooltip("기존 MouseLook이 붙어 있는 CameraObject")]
    [SerializeField] private Transform cameraObject;

    [Tooltip("Main Camera")]
    [SerializeField] private Camera mainCamera;

    [Header("━━━━ UI 연결 ━━━━")]
    [Tooltip("조작키 안내 UI")]
    [SerializeField] private RotationGuideUI rotationGuideUI;

    [Header("━━━━ 상호작용 키 설정 ━━━━")]
    [Tooltip("레버 상호작용 키")]
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    [Tooltip("상호작용 종료 키")]
    [SerializeField] private KeyCode exitKey = KeyCode.Escape;

    [Tooltip("물체 회전 초기화 키")]
    [SerializeField] private KeyCode resetKey = KeyCode.Q;

    [Tooltip("회전 확정 키")]
    [SerializeField] private KeyCode confirmKey = KeyCode.Mouse0;

    [Tooltip("물체 회전 모드 진입 키")]
    [SerializeField] private KeyCode rotationModeKey = KeyCode.Mouse1;

    [Header("━━━━ 자유 카메라 이동 키 ━━━━")]
    [Tooltip("카메라 앞으로 이동")]
    [SerializeField] private KeyCode forwardKey = KeyCode.W;

    [Tooltip("카메라 뒤로 이동")]
    [SerializeField] private KeyCode backwardKey = KeyCode.S;

    [Tooltip("카메라 왼쪽 이동")]
    [SerializeField] private KeyCode leftKey = KeyCode.A;

    [Tooltip("카메라 오른쪽 이동")]
    [SerializeField] private KeyCode rightKey = KeyCode.D;

    [Tooltip("카메라 위로 이동")]
    [SerializeField] private KeyCode upKey = KeyCode.Space;

    [Tooltip("카메라 아래로 이동")]
    [SerializeField] private KeyCode downKey = KeyCode.LeftControl;

    [Header("━━━━ 자유 카메라 설정 ━━━━")]
    [Tooltip("카메라 이동 속도")]
    [SerializeField] private float cameraMoveSpeed = 5f;

    [Tooltip("카메라 마우스 감도")]
    [SerializeField] private float cameraLookSensitivity = 2f;

    [Tooltip("물체와 카메라 사이의 거리 배율")]
    [SerializeField] private float cameraDistanceMultiplier = 1.5f;

    [Tooltip("카메라 높이 보정값")]
    [SerializeField] private float cameraHeightOffset = 0.5f;

    private InteractionState currentState = InteractionState.None;

    private Player currentPlayer;
    private Rigidbody playerRigidbody;
    private MouseLook playerMouseLook;

    private ObjectRotation objectRotation;
    private Transform targetObject;

    private Transform originalCameraParent;
    private Vector3 originalCameraLocalPosition;
    private Quaternion originalCameraLocalRotation;

    private bool originalPlayerEnabled;
    private bool originalMouseLookEnabled;
    private bool originalRigidbodyKinematic;

    private Vector3 originalVelocity;
    private Vector3 originalAngularVelocity;

    private float cameraPitch;
    private float cameraYaw;

    public KeyCode InteractionKey => interactionKey;

    private void Update()
    {
        if (currentState == InteractionState.None)
            return;

        if (Input.GetKeyDown(exitKey))
        {
            ExitInteraction();
            return;
        }

        switch (currentState)
        {
            case InteractionState.FreeCamera:
                HandleFreeCamera();
                break;

            case InteractionState.ObjectRotation:
                HandleObjectRotation();
                break;
        }
    }

    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    // 상호작용 시작
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

    public void EnterInteraction(Player player, Transform target)
    {
        if (currentState != InteractionState.None)
            return;

        if (!ValidateReferences(player, target))
            return;

        SavePlayerState();
        SaveCameraState();

        DisablePlayerControl();

        cameraObject.SetParent(null, true);

        SetCameraToTarget();

        cameraPitch = NormalizeAngle(cameraObject.eulerAngles.x);
        cameraYaw = NormalizeAngle(cameraObject.eulerAngles.y);

        currentState = InteractionState.FreeCamera;

        rotationGuideUI?.ShowFreeCameraGuide();

        LockCursor();

        Debug.Log("레버 상호작용 시작");
    }

    private bool ValidateReferences(Player player, Transform target)
    {
        if (player == null || target == null || cameraObject == null)
        {
            Debug.LogWarning(
                "플레이어, 회전 대상 또는 CameraObject가 연결되지 않았습니다."
            );

            return false;
        }

        if (player.rb == null)
        {
            Debug.LogWarning("플레이어 Rigidbody를 찾을 수 없습니다.");
            return false;
        }

        ObjectRotation rotation = target.GetComponent<ObjectRotation>();

        if (rotation == null)
        {
            Debug.LogWarning("회전 대상에 ObjectRotation이 없습니다.");
            return false;
        }

        currentPlayer = player;
        playerRigidbody = player.rb;
        targetObject = target;
        objectRotation = rotation;

        playerMouseLook =
            cameraObject.GetComponentInChildren<MouseLook>(true);

        return true;
    }

    private void SavePlayerState()
    {
        originalPlayerEnabled = currentPlayer.enabled;

        originalRigidbodyKinematic = playerRigidbody.isKinematic;
        originalVelocity = playerRigidbody.linearVelocity;
        originalAngularVelocity = playerRigidbody.angularVelocity;

        if (playerMouseLook != null)
            originalMouseLookEnabled = playerMouseLook.enabled;
    }

    private void SaveCameraState()
    {
        originalCameraParent = cameraObject.parent;
        originalCameraLocalPosition = cameraObject.localPosition;
        originalCameraLocalRotation = cameraObject.localRotation;
    }

    private void DisablePlayerControl()
    {
        currentPlayer.enabled = false;
        playerRigidbody.isKinematic = true;

        if (playerMouseLook != null)
            playerMouseLook.enabled = false;
    }

    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    // 자유 카메라 모드
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

    private void HandleFreeCamera()
    {
        if (Input.GetKeyDown(rotationModeKey))
        {
            EnterObjectRotationMode();
            return;
        }

        MoveCamera();
        RotateCamera();
    }

    private void MoveCamera()
    {
        float horizontal = GetAxisInput(leftKey, rightKey);
        float vertical = GetAxisInput(backwardKey, forwardKey);
        float height = GetAxisInput(downKey, upKey);

        Vector3 direction =
            cameraObject.right * horizontal +
            cameraObject.forward * vertical +
            Vector3.up * height;

        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        cameraObject.position +=
            direction * cameraMoveSpeed * Time.deltaTime;
    }

    private float GetAxisInput(KeyCode negativeKey, KeyCode positiveKey)
    {
        float value = 0f;

        if (Input.GetKey(negativeKey))
            value -= 1f;

        if (Input.GetKey(positiveKey))
            value += 1f;

        return value;
    }

    private void RotateCamera()
    {
        float mouseX =
            Input.GetAxis("Mouse X") * cameraLookSensitivity;

        float mouseY =
            Input.GetAxis("Mouse Y") * cameraLookSensitivity;

        cameraYaw += mouseX;
        cameraPitch -= mouseY;

        cameraPitch = Mathf.Clamp(cameraPitch, -85f, 85f);

        cameraObject.rotation = Quaternion.Euler(
            cameraPitch,
            cameraYaw,
            0f
        );
    }

    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    // 물체 회전 모드
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

    private void EnterObjectRotationMode()
    {
        objectRotation.BeginRotation();

        currentState = InteractionState.ObjectRotation;

        rotationGuideUI?.ShowRotationGuide();

        Debug.Log("물체 회전 모드 진입");
    }

    private void HandleObjectRotation()
    {
        if (Input.GetKeyDown(resetKey))
        {
            objectRotation.ResetRotation();
            return;
        }

        if (Input.GetKeyDown(confirmKey))
        {
            ConfirmObjectRotation();
            return;
        }

        RotateTargetObject();
    }

    private void RotateTargetObject()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        objectRotation.RotateObject(mouseX, mouseY, scroll);
    }

    private void ConfirmObjectRotation()
    {
        objectRotation.ConfirmRotation();
        objectRotation.EndRotation();

        currentState = InteractionState.FreeCamera;

        rotationGuideUI?.ShowFreeCameraGuide();

        Debug.Log("회전 확정 및 자유 카메라 모드 복귀");
    }

    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    // 카메라 초기 배치
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

    private void SetCameraToTarget()
    {
        Bounds bounds = GetTargetBounds();

        float radius = bounds.extents.magnitude;
        float distance = radius * cameraDistanceMultiplier;

        if (mainCamera != null)
        {
            float halfFov =
                mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad;

            distance =
                radius / Mathf.Tan(halfFov) * cameraDistanceMultiplier;
        }

        Vector3 direction =
            new Vector3(1f, 0.5f, -1f).normalized;

        cameraObject.position =
            bounds.center +
            direction * distance +
            Vector3.up * cameraHeightOffset;

        cameraObject.LookAt(bounds.center);
    }

    private Bounds GetTargetBounds()
    {
        Renderer[] renderers =
            targetObject.GetComponentsInChildren<Renderer>();

        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;

            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            return bounds;
        }

        Collider[] colliders =
            targetObject.GetComponentsInChildren<Collider>();

        if (colliders.Length > 0)
        {
            Bounds bounds = colliders[0].bounds;

            for (int i = 1; i < colliders.Length; i++)
                bounds.Encapsulate(colliders[i].bounds);

            return bounds;
        }

        return new Bounds(targetObject.position, Vector3.one);
    }

    private float NormalizeAngle(float angle)
    {
        if (angle > 180f)
            angle -= 360f;

        return angle;
    }

    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
    // 상호작용 종료 및 상태 복구
    // ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

    private void ExitInteraction()
    {
        if (objectRotation != null)
            objectRotation.EndRotation();

        RestoreCamera();
        RestorePlayer();

        rotationGuideUI?.HideGuide();

        currentState = InteractionState.None;

        ClearReferences();

        LockCursor();

        Debug.Log("레버 상호작용 종료");
    }

    private void RestoreCamera()
    {
        if (cameraObject == null)
            return;

        cameraObject.SetParent(originalCameraParent);

        cameraObject.localPosition = originalCameraLocalPosition;
        cameraObject.localRotation = originalCameraLocalRotation;
    }

    private void RestorePlayer()
    {
        if (playerRigidbody != null)
        {
            playerRigidbody.isKinematic = originalRigidbodyKinematic;

            if (!originalRigidbodyKinematic)
            {
                playerRigidbody.linearVelocity = originalVelocity;
                playerRigidbody.angularVelocity = originalAngularVelocity;
            }
        }

        if (currentPlayer != null)
            currentPlayer.enabled = originalPlayerEnabled;

        if (playerMouseLook != null)
            playerMouseLook.enabled = originalMouseLookEnabled;
    }

    private void ClearReferences()
    {
        currentPlayer = null;
        playerRigidbody = null;
        playerMouseLook = null;

        objectRotation = null;
        targetObject = null;
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
