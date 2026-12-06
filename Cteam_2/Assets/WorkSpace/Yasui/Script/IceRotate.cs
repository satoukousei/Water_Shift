using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.UIElements;

public class IceRotate : MonoBehaviour
{

    private const float GroundRayStartOffset = 0.25f;
    private const float SlopeHitTieTolerance = 0.05f;
    [SerializeField] private Transform playerRoot;
    [SerializeField] private float rayDirection;

    private Collider[] playerColliders;
    /// <summary>
    /// Rigidbody本体を回さず、PlayerMoveが付いた見た目側だけを接地面に合わせます。
    /// </summary>

    public bool TryGetGroundHit(out RaycastHit groundHit)
    {
        groundHit = default;
        if (rayDirection <= 0f)
        {
            return false;
        }

        Vector3 rayOrigin = playerRoot.position + Vector3.up * GroundRayStartOffset;
        RaycastHit[] hits = Physics.RaycastAll(
            rayOrigin,
            Vector3.down,
            rayDirection + GroundRayStartOffset,
            ~0,
            QueryTriggerInteraction.Ignore);

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        RaycastHit nearestNonPlayerHit = default;
        RaycastHit nearestSlopeHit = default;
        bool foundNonPlayerHit = false;
        bool foundSlopeHit = false;
        foreach (RaycastHit hit in hits)
        {
            bool isPlayerCollider = false;
            if (playerColliders != null)
            {
                foreach (Collider playerCollider in playerColliders)
                {
                    if (playerCollider == hit.collider)
                    {
                        isPlayerCollider = true;
                        break;
                    }
                }
            }

            if (isPlayerCollider)
            {
                continue;
            }

            if (hit.collider.CompareTag("Slope"))
            {
                if (!foundSlopeHit)
                {
                    nearestSlopeHit = hit;
                    foundSlopeHit = true;
                }
                continue;
            }

            if (!foundNonPlayerHit)
            {
                nearestNonPlayerHit = hit;
                foundNonPlayerHit = true;
            }
        }

        if (foundSlopeHit && (!foundNonPlayerHit || nearestSlopeHit.distance <= nearestNonPlayerHit.distance + SlopeHitTieTolerance))
        {
            groundHit = nearestSlopeHit;
            return true;
        }
        if (!foundNonPlayerHit)
        {
            return false;
        }
        groundHit = nearestNonPlayerHit;
        return true;
    }
}
