using UnityEngine;

public class ObjectRotation : MonoBehaviour
{
    [Header("회전 설정")]
    [SerializeField] private float rotationSpeed = 3f;

    private bool isRotationActive;
    private bool isConfirmed;

    // 회전 모드 시작
    public void BeginRotation()
    {
        isRotationActive = true;
        isConfirmed = false;
    }

    // 회전 확정
    public void ConfirmRotation()
    {
        isConfirmed = true;
    }

    // 회전 재개
    public void ResumeRotation()
    {
        isConfirmed = false;
    }

    // 회전 모드 종료
    public void EndRotation()
    {
        isRotationActive = false;
        isConfirmed = false;
    }

    private void Update()
    {
        if (!isRotationActive)
            return;

        // 이미 확정된 상태
        if (isConfirmed)
        {
            if (Input.GetMouseButtonDown(1))
            {
                ResumeRotation();
            }

            return;
        }

        // 좌클릭으로 회전 확정
        if (Input.GetMouseButtonDown(0))
        {
            ConfirmRotation();
            return;
        }

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // 휠 버튼을 누른 상태: Z축 회전
        if (Input.GetMouseButton(2))
        {
            transform.Rotate(
                Vector3.forward,
                -mouseY * rotationSpeed,
                Space.World
            );
        }
        // 일반 마우스 이동: X축과 Y축 회전
        else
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
    }
}