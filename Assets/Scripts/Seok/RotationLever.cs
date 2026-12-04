
using UnityEngine;

public class RotationLever : MonoBehaviour
{
    [Header("연결 설정")]
    [SerializeField] private RotationSystem rotationSystem;
    [SerializeField] private Transform targetObject;

    private Player nearbyPlayer;

    private void Update()
    {
        if (nearbyPlayer == null)
            return;

        if (rotationSystem == null || targetObject == null)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            rotationSystem.EnterRotationMode(nearbyPlayer, targetObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();

        if (player != null)
        {
            nearbyPlayer = player;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();

        if (player != null && player == nearbyPlayer)
        {
            nearbyPlayer = null;
        }
    }
}
