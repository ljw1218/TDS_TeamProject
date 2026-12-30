
using UnityEngine;

public class RotationGuideUI : MonoBehaviour
{
    [Header("━━━━ 조작 안내 패널 ━━━━")]
    [Tooltip("자유 카메라 모드 안내 패널")]
    [SerializeField] private GameObject freeCameraGuide;

    [Tooltip("물체 회전 모드 안내 패널")]
    [SerializeField] private GameObject rotationGuide;

    private void Awake()
    {
        HideGuide();
    }

    public void ShowFreeCameraGuide()
    {
        ShowGuide(freeCameraGuide);
    }

    public void ShowRotationGuide()
    {
        ShowGuide(rotationGuide);
    }

    private void ShowGuide(GameObject activeGuide)
    {
        if (activeGuide == null)
        {
            Debug.LogWarning("표시할 조작 안내 패널이 연결되지 않았습니다.");
            return;
        }

        gameObject.SetActive(true);

        if (freeCameraGuide != null)
            freeCameraGuide.SetActive(activeGuide == freeCameraGuide);

        if (rotationGuide != null)
            rotationGuide.SetActive(activeGuide == rotationGuide);
    }

    public void HideGuide()
    {
        if (freeCameraGuide != null)
            freeCameraGuide.SetActive(false);

        if (rotationGuide != null)
            rotationGuide.SetActive(false);

        gameObject.SetActive(false);
    }
}
