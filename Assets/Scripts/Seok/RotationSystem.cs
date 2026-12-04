using UnityEngine;

public class RotationSystem : MonoBehaviour
{
    [Header("카메라 설정")]
    [SerializeField] private Transform cameraObject;
    [SerializeField] private Camera mainCamera;

    [Header("카메라 거리 설정")]
    [SerializeField] private float cameraDistanceMultiplier = 1.5f;
    [SerializeField] private float cameraHeightOffset = 0.5f;

    private Player currentPlayer;
    private MouseLook mouseLook;
    private Transform currentTarget;
    private ObjectRotation objectRotation;

    private Transform originalCameraParent;
    private Vector3 originalCameraLocalPosition;
    private Quaternion originalCameraLocalRotation;

    private Rigidbody playerRigidbody;
    private bool originalIsKinematic;
    private Vector3 originalVelocity;
    private Vector3 originalAngularVelocity;

    private bool isRotationMode;

    public bool IsRotationMode => isRotationMode;

    private void Update()
    {
        if (!isRotationMode)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ExitRotationMode();
        }
    }

    public void EnterRotationMode(Player player, Transform target)
    {
        if (isRotationMode)
            return;

        if (player == null || target == null)
            return;

        if (cameraObject == null || mainCamera == null)
        {
            Debug.LogError("RotationSystem: 카메라 참조가 연결되지 않았습니다.");
            return;
        }

        objectRotation = target.GetComponent<ObjectRotation>();

        if (objectRotation == null)
        {
            Debug.LogError("회전 대상에 ObjectRotation 컴포넌트가 없습니다.");
            return;
        }

        currentPlayer = player;
        currentTarget = target;

        mouseLook = currentPlayer.GetComponentInChildren<MouseLook>();

        // 카메라 원래 위치 저장
        originalCameraParent = cameraObject.parent;
        originalCameraLocalPosition = cameraObject.localPosition;
        originalCameraLocalRotation = cameraObject.localRotation;

        // 플레이어 조작 중지
        currentPlayer.enabled = false;

        // 플레이어 물리 일시 정지
        playerRigidbody = currentPlayer.rb;

        if (playerRigidbody != null)
        {
            originalIsKinematic = playerRigidbody.isKinematic;
            originalVelocity = playerRigidbody.linearVelocity;
            originalAngularVelocity = playerRigidbody.angularVelocity;

            playerRigidbody.isKinematic = true;
        }

        // 기존 마우스 시점 조작 중지
        if (mouseLook != null)
        {
            mouseLook.enabled = false;
        }

        // 카메라를 플레이어에게서 분리
        cameraObject.SetParent(null, true);

        // 회전 대상 바라보기
        SetCameraToTarget();

        // 대상 회전 활성화
        objectRotation.BeginRotation();

        isRotationMode = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("회전 모드 진입");
    }

    private void SetCameraToTarget()
    {
        Bounds bounds = GetTargetBounds();

        float radius = bounds.extents.magnitude;

        float fov = mainCamera.fieldOfView;
        float distance = radius / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);

        distance *= cameraDistanceMultiplier;

        Vector3 direction = new Vector3(1f, 0.5f, -1f).normalized;

        Vector3 cameraPosition =
            bounds.center +
            direction * distance +
            Vector3.up * cameraHeightOffset;

        cameraObject.position = cameraPosition;

        cameraObject.rotation =
            Quaternion.LookRotation(bounds.center - cameraPosition);
    }

    private Bounds GetTargetBounds()
    {
        Renderer[] renderers =
            currentTarget.GetComponentsInChildren<Renderer>();

        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;

            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return bounds;
        }

        Collider targetCollider =
            currentTarget.GetComponentInChildren<Collider>();

        if (targetCollider != null)
        {
            return targetCollider.bounds;
        }

        return new Bounds(currentTarget.position, Vector3.one);
    }

    public void ExitRotationMode()
    {
        if (!isRotationMode)
            return;

        // 대상 회전 중지
        if (objectRotation != null)
        {
            objectRotation.EndRotation();
        }

        // 카메라 원래 부모 복구
        cameraObject.SetParent(originalCameraParent, false);

        cameraObject.localPosition = originalCameraLocalPosition;
        cameraObject.localRotation = originalCameraLocalRotation;

        // 플레이어 Rigidbody 복구
        if (playerRigidbody != null)
        {
            playerRigidbody.isKinematic = originalIsKinematic;

            if (!originalIsKinematic)
            {
                playerRigidbody.linearVelocity = originalVelocity;
                playerRigidbody.angularVelocity = originalAngularVelocity;
            }
        }

        // 플레이어 조작 복구
        if (currentPlayer != null)
        {
            currentPlayer.enabled = true;
        }

        // 기존 마우스 시점 조작 복구
        if (mouseLook != null)
        {
            mouseLook.enabled = true;
        }

        isRotationMode = false;

        currentPlayer = null;
        currentTarget = null;
        playerRigidbody = null;
        mouseLook = null;
        objectRotation = null;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("회전 모드 종료");
    }
}