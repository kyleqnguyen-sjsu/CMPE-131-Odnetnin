using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

// Chase camera extras for the kart:
//   1. Speed FOV    - the view widens as the kart goes faster. The
//                     minimum and maximum FOV come from the player's
//                     settings (see CameraSettings).
//   2. Look around  - hold Left or Right arrow to swing the camera
//                     around the kart (up to 90 degrees). Let go and it
//                     eases back behind the kart.
//   3. Respawn fix  - when the kart respawns, the camera snaps to the
//                     new spot instead of swooping across the track.
//
// NOTE: the Cinemachine Follow "Binding Mode" must be one of the
// "Lock To Target ..." modes (recommended: Lock To Target With World Up).
// Lazy Follow cannot swing around the kart.
public class SpeedFov : MonoBehaviour
{
    public CinemachineCamera cam;
    public KartController kart;


    [Header("Speed FOV")]

    // Speed (mph) where the FOV reaches its maximum
    public float maxFovSpeedMph = 120f;

    // How fast the FOV follows changes (higher = snappier)
    public float response = 5f;


    [Header("Look Around (Left / Right arrow)")]

    // Furthest the camera swings from behind the kart, in degrees
    public float maxLookAngleDeg = 90f;

    // Degrees per second while the key is held
    public float lookSpeedDegPerSec = 120f;

    // Degrees per second when coming back after the key is released
    public float returnSpeedDegPerSec = 240f;

    // Tick this if Right swings the camera the wrong way
    public bool invertLook = false;


    private const float MphToMps = 0.44704f;

    private CinemachineFollow follow;
    private Vector3 baseOffset;
    private float lookAngle;


    void Start()
    {
        if (cam != null)
            follow = cam.GetComponent<CinemachineFollow>();

        if (follow != null)
            baseOffset = follow.FollowOffset;
        else
            Debug.LogWarning("SpeedFov: no CinemachineFollow on the camera, so look-around is off.");
    }

    void OnEnable()
    {
        if (kart != null)
            kart.Respawned += OnKartRespawned;
    }

    void OnDisable()
    {
        if (kart != null)
            kart.Respawned -= OnKartRespawned;
    }

    void LateUpdate()
    {
        if (!cam || !kart)
            return;

        UpdateLookAround();
        UpdateFov();
    }


    // ---------- Respawn fix ----------

    // The kart just teleported. Throw away the camera's old smoothing
    // memory so it snaps straight to the right spot behind the kart.
    void OnKartRespawned(Vector3 movedBy)
    {
        lookAngle = 0f;

        if (follow != null)
            follow.FollowOffset = baseOffset;

        if (cam != null)
            cam.PreviousStateIsValid = false;
    }


    // ---------- Look around ----------

    void UpdateLookAround()
    {
        if (follow == null)
            return;

        float input = 0f;

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            bool left = keyboard.leftArrowKey.isPressed;
            bool right = keyboard.rightArrowKey.isPressed;

            // Both keys cancel out
            if (right && !left)
                input = 1f;

            if (left && !right)
                input = -1f;
        }

        if (invertLook)
            input = -input;

        float targetAngle = input * maxLookAngleDeg;

        // Swing out at one speed, come back at another
        float speed = input != 0f ? lookSpeedDegPerSec : returnSpeedDegPerSec;

        lookAngle = Mathf.MoveTowards(
            lookAngle,
            targetAngle,
            speed * Time.deltaTime
        );

        // Turn the camera's spot around the kart (the camera's own
        // damping makes this smooth)
        follow.FollowOffset =
            Quaternion.AngleAxis(lookAngle, Vector3.up) * baseOffset;
    }


    // ---------- Speed FOV ----------

    void UpdateFov()
    {
        float minFov = CameraSettings.MinFov;
        float maxFov = CameraSettings.MaxFov;

        float t = Mathf.Clamp01(
            kart.CurrentSpeed / Mathf.Max(0.1f, maxFovSpeedMph * MphToMps)
        );

        float target = Mathf.Lerp(minFov, maxFov, t);

        // Unscaled time, so changing the FOV in the pause menu
        // shows up right away behind the menu
        float step = response * Time.unscaledDeltaTime;

        LensSettings lens = cam.Lens;
        lens.FieldOfView = Mathf.Lerp(lens.FieldOfView, target, step);
        cam.Lens = lens;
    }
}