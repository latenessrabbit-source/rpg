using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineFollow))]
public class CameraOrbitInput : MonoBehaviour
{
    [SerializeField] private float horizontalSpeed = 0.2f;
    [SerializeField] private float verticalSpeed = 0.15f;
    [SerializeField] private float minPitch = 10f;
    [SerializeField] private float maxPitch = 80f;

    private CinemachineFollow follow;
    private float radius;
    private float yaw;
    private float pitch;

    private void Awake()
    {
        follow = GetComponent<CinemachineFollow>();

        Vector3 offset = follow.FollowOffset;
        radius = offset.magnitude;
        pitch = Mathf.Asin(Mathf.Clamp(offset.y / radius, -1f, 1f)) * Mathf.Rad2Deg;
        yaw = Mathf.Atan2(offset.x, -offset.z) * Mathf.Rad2Deg;
    }

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.rightButton.isPressed)
            return;

        Vector2 delta = Mouse.current.delta.ReadValue();
        yaw += delta.x * horizontalSpeed;
        pitch = Mathf.Clamp(pitch - delta.y * verticalSpeed, minPitch, maxPitch);

        ApplyOrbit();
    }

    private void ApplyOrbit()
    {
        float pitchRad = pitch * Mathf.Deg2Rad;
        float yawRad = yaw * Mathf.Deg2Rad;

        float height = radius * Mathf.Sin(pitchRad);
        float horizontalDist = radius * Mathf.Cos(pitchRad);

        follow.FollowOffset = new Vector3(
            horizontalDist * Mathf.Sin(yawRad),
            height,
            -horizontalDist * Mathf.Cos(yawRad));
    }
}
