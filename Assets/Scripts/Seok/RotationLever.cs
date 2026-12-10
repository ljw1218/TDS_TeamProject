
using System.Collections.Generic;
using UnityEngine;

public class RotationLever : MonoBehaviour
{
    [Header("━━━━ 연결 설정 ━━━━")]
    [Tooltip("회전 시스템이 있는 RotationManager")]
    [SerializeField] private RotationSystem rotationSystem;

    [Tooltip("레버로 조작할 회전 대상")]
    [SerializeField] private Transform targetObject;

    private Player nearbyPlayer;
    private readonly HashSet<Collider> playerColliders = new HashSet<Collider>();

    private void Update()
    {
        if (!CanInteract())
            return;

        if (Input.GetKeyDown(rotationSystem.InteractionKey))
        {
            StartInteraction();
        }
    }

    private bool CanInteract()
    {
        return nearbyPlayer != null &&
               rotationSystem != null &&
               targetObject != null;
    }

    private void StartInteraction()
    {
        rotationSystem.EnterInteraction(nearbyPlayer, targetObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();

        if (player == null)
            return;

        if (nearbyPlayer == null)
            nearbyPlayer = player;

        if (nearbyPlayer == player)
            playerColliders.Add(other);
    }

    private void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();

        if (player == null || player != nearbyPlayer)
            return;

        playerColliders.Remove(other);

        if (playerColliders.Count == 0)
            nearbyPlayer = null;
    }

    private void OnDisable()
    {
        nearbyPlayer = null;
        playerColliders.Clear();
    }
}
