using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.LowLevel;
using UnityEngine.Splines;
using UnityEngine.UIElements;

public class IceSlide : MonoBehaviour
{
    private const float SlopeContactDistance = 0.4f;
    private const float SlopeHitTieTolerance = 0.05f;
    private const float SlideAngleTolerance = 1f;


    [SerializeField] public Rigidbody rb;
    [SerializeField] private EnumList_Player enumList_Player;
    [SerializeField] private IceRotate IceRotate;
    [SerializeField] private InputActionAssetController inputActionAssetController;
    [SerializeField] private SoundEffectManager soundEffectManager;
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Transform visualRoot;
    [SerializeField, Min(0f)] private float slideDetectionGracePeriod = 0.35f;
    [SerializeField, Min(0f)] private float slideAcceleration = 4f;
    [SerializeField, Range(0f, 89f)] private float slideAngle = 15f;
    [SerializeField] private float slideSeInterval = 1.4f;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private float rayDirection;
    [SerializeField] private float slideMaxSpeed;
    private float slideGraceTimer;
    private float slideSeTimer;
    private float slideVelocityLogTimer;
    private const float GroundRayStartOffset = 0.25f;


    public bool isSlide = false;
    private bool wasSliding;
    private bool hasLoggedMissingReference;
    private bool hasGroundHit;
    private bool wasGrounded;
    private bool hasLoggedSlideState;
    private bool previousSlideState;


    private Collider previousHitCollider;
    private Collider[] playerColliders;
    private Quaternion initialVisualRotation;
    private RaycastHit currentGroundHit;


    private Vector3 slideSurfaceNormal = Vector3.up;
    private Vector3 moveDirection;
  

    // Update is called once per frame
    void Update()
    {
        if (inputActionAssetController != null)
        {
            inputActionAssetController.EnableActionAsset();
        }

        moveDirection = Vector3.zero;
        if (rb == null || playerRoot == null || enumList_Player == null)
        {
            isSlide = false;
            wasSliding = false;
            if (!hasLoggedMissingReference)
            {
                hasLoggedMissingReference = true;
            }
            return;
        }
        hasGroundHit = TryGetGroundHit(out currentGroundHit);
        Vector3 groundRayOrigin = playerRoot.position + Vector3.up * GroundRayStartOffset;
        bool isGrounded = hasGroundHit && currentGroundHit.collider.CompareTag("Ground");
        if (enumList_Player.CurrentPlayerState == EnumList_Player.PlayerState.Ice
            && isGrounded && !wasGrounded && soundEffectManager != null)
        {
            soundEffectManager.OnPlayOneShot(SoundEffectManager.SoundEffectName.IceFalling);
        }
        wasGrounded = isGrounded;
        bool detectedSlope = hasGroundHit && currentGroundHit.distance <= SlopeContactDistance &&
                             currentGroundHit.collider.CompareTag("Slope") &&
                             Vector3.Angle(currentGroundHit.normal, Vector3.up) >= Mathf.Max(0f, slideAngle - SlideAngleTolerance) &&
                             enumList_Player.CurrentPlayerState == EnumList_Player.PlayerState.Ice;
        if (detectedSlope)
        {
            slideSurfaceNormal = currentGroundHit.normal;
            slideGraceTimer = slideDetectionGracePeriod;
            isSlide = true;
        }
        else if (!hasGroundHit && wasSliding && enumList_Player.CurrentPlayerState == EnumList_Player.PlayerState.Ice && slideGraceTimer > 0f)
        {
            slideGraceTimer -= Time.deltaTime;
            isSlide = true;
        }
        else
        {
            isSlide = false;
            slideGraceTimer = 0f;
        }
        Collider hitCollider = hasGroundHit ? currentGroundHit.collider : null;
        if (!hasLoggedSlideState || isSlide != previousSlideState || hitCollider != previousHitCollider)
        {
            string hitName = hasGroundHit ? currentGroundHit.collider.name : "<no hit>";
            string hitTag = hasGroundHit ? currentGroundHit.collider.tag : "<none>";
            float hitAngle = hasGroundHit ? Vector3.Angle(currentGroundHit.normal, Vector3.up) : -1f;
            float hitDistance = hasGroundHit ? currentGroundHit.distance : -1f;
            previousSlideState = isSlide;
            previousHitCollider = hitCollider;
            hasLoggedSlideState = true;
        }
        if (isSlide)
        {
            UpdateSlideSe();
            if (inputActionAssetController != null)
            {
                inputActionAssetController.DisableActionAsset();
            }
            RotateVisualToSurface(slideSurfaceNormal);
        }
        else
        {
            wasSliding = false;
            if (hasGroundHit && currentGroundHit.collider.CompareTag("Slope"))
            {
                RotateVisualToSurface(currentGroundHit.normal);
            }
            else
            {
                visualRoot.rotation = Quaternion.Slerp(visualRoot.rotation, initialVisualRotation, rotateSpeed * Time.deltaTime);
            }
        }

        if (isSlide)
        {
            return;
        }
    }

    private bool TryGetGroundHit(out RaycastHit groundHit)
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

    private void RotateVisualToSurface(Vector3 surfaceNormal)
    {
        if (surfaceNormal.sqrMagnitude < 0.001f)
        {
            return;
        }
        Quaternion slopeTilt = Quaternion.FromToRotation(Vector3.up, surfaceNormal.normalized);
        visualRoot.rotation = slopeTilt * initialVisualRotation;
    }

    private void UpdateSlideSe()
    {
        isSlide = true;

        if (!wasSliding)
        {
            slideSeTimer = 0f;
        }

        slideSeTimer -= Time.deltaTime;
        if (slideSeTimer <= 0f)
        {
            if (soundEffectManager != null)
            {
                soundEffectManager.OnPlayOneShot(SoundEffectManager.SoundEffectName.IceSlip);
            }

            slideSeTimer = slideSeInterval;
        }

        wasSliding = true;
    }

    /// <summary>
    /// 坂の下方向へ加速し、滑走速度を上限内に保ちます。
    /// </summary>
    private void FixedUpdate()
    {
        if (rb == null || playerRoot == null || enumList_Player == null)
        {
            return;
        }
        if (!isSlide)
        {
            return;
        }

        // Update and FixedUpdate can run at different rates. Recheck the slope here
        // so a stale Update hit cannot keep projecting velocity after leaving the slope.
        bool hasFixedGroundHit = IceRotate.TryGetGroundHit(out RaycastHit fixedGroundHit);
        bool isOnDetectedSlope = hasFixedGroundHit &&
                                 fixedGroundHit.collider.CompareTag("Slope") &&
                                 fixedGroundHit.distance <= SlopeContactDistance &&
                                 Vector3.Angle(fixedGroundHit.normal, Vector3.up) >= Mathf.Max(0f, slideAngle - SlideAngleTolerance) &&
                                 enumList_Player.CurrentPlayerState == EnumList_Player.PlayerState.Ice;
        Vector3 velocity = rb.linearVelocity;
        // Keep the grace period for brief ray misses, but do not apply slope forces in midair.
        if (!isOnDetectedSlope)
        {
            Vector3 lastSlideDirection = Vector3.ProjectOnPlane(Vector3.down, slideSurfaceNormal).normalized;
            float airborneSpeed = lastSlideDirection.sqrMagnitude > 0.001f ? Vector3.Dot(velocity, lastSlideDirection) : 0f;
            LogSlideVelocity(false, airborneSpeed, hasFixedGroundHit ? fixedGroundHit.distance : -1f);
            return;
        }

        slideSurfaceNormal = fixedGroundHit.normal;
        Vector3 slideDirection = Vector3.ProjectOnPlane(Vector3.down, slideSurfaceNormal).normalized;
        if (slideDirection.sqrMagnitude < 0.001f)
        {
            return;
        }

        velocity = Vector3.ProjectOnPlane(velocity, fixedGroundHit.normal);
        velocity += slideDirection * slideAcceleration * Time.fixedDeltaTime;
        float speed = Vector3.Dot(velocity, slideDirection);
        if (slideMaxSpeed > 0f && speed > slideMaxSpeed)
        {
            velocity -= slideDirection * (speed - slideMaxSpeed);
        }
        rb.linearVelocity = velocity;

        LogSlideVelocity(true, speed, fixedGroundHit.distance);
    }

    private void LogSlideVelocity(bool isOnDetectedSlope, float speed, float groundDistance)
    {
        slideVelocityLogTimer -= Time.fixedDeltaTime;
        if (slideVelocityLogTimer <= 0f)
        {
            slideVelocityLogTimer = 0.25f;
        }
    }
}
