
using UnityEngine;

public class ObjectRotation : MonoBehaviour
{
    [Header("━━━━ 회전 설정 ━━━━")]
    [Tooltip("마우스 이동에 따른 X/Y축 회전 속도")]
    [SerializeField] private float rotationSpeed = 1f;

    [Tooltip("마우스 휠에 따른 Z축 회전 속도")]
    [SerializeField] private float scrollRotationSpeed = 30f;

    [Tooltip("회전 확정 시 정렬할 각도 단위")]
    [SerializeField] private float snapAngle = 45f;

    private bool isRotationActive;

    public void BeginRotation()
    {
        isRotationActive = true;
    }

    public void EndRotation()
    {
        isRotationActive = false;
    }

    public void RotateObject(float mouseX, float mouseY, float scroll)
    {
        if (!isRotationActive)
            return;

        RotateXY(mouseX, mouseY);
        RotateZ(scroll);
    }

    private void RotateXY(float mouseX, float mouseY)
    {
        transform.Rotate(
            Vector3.right,
            -mouseY * rotationSpeed,
            Space.World
        );

        transform.Rotate(
            Vector3.up,
            mouseX * rotationSpeed,
            Space.World
        );
    }

    private void RotateZ(float scroll)
    {
        if (Mathf.Approximately(scroll, 0f))
            return;

        transform.Rotate(
            Vector3.forward,
            scroll * scrollRotationSpeed,
            Space.World
        );
    }

    public void ConfirmRotation()
    {
        if (!isRotationActive)
            return;

        Vector3 currentRotation = transform.eulerAngles;

        Vector3 snappedRotation = new Vector3(
            SnapAngle(currentRotation.x),
            SnapAngle(currentRotation.y),
            SnapAngle(currentRotation.z)
        );

        transform.rotation = Quaternion.Euler(snappedRotation);

        Debug.Log($"회전 확정: {snappedRotation}");
    }

    private float SnapAngle(float angle)
    {
        float safeSnapAngle = Mathf.Max(snapAngle, 0.01f);

        return Mathf.Round(angle / safeSnapAngle) * safeSnapAngle;
    }

    public void ResetRotation()
    {
        if (!isRotationActive)
            return;

        transform.rotation = Quaternion.identity;

        Debug.Log("물체 회전 초기화");
    }
}
