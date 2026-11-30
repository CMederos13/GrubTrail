using UnityEngine;
using UnityEngine.InputSystem;

// GrubTrail - Phase 1 truck driving script.
// Put this on the truck body (the object that has the Rigidbody).
// Controls: W/S or Up/Down = gas and reverse, A/D or Left/Right = steer, Space = brake.
[RequireComponent(typeof(Rigidbody))]
public class TruckController : MonoBehaviour
{
    [Header("Wheel Colliders (drag in from the Hierarchy)")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel Visuals (optional - leave empty for now)")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Driving Feel")]
    public float motorTorque = 1500f;    // how hard the engine pushes
    public float brakeTorque = 3000f;    // how hard Space stops the truck
    public float maxSteerAngle = 30f;    // how far the front wheels turn

    [Header("Stability")]
    // Lowers the center of mass so the truck is less likely to flip in turns.
    public Vector3 centerOfMassOffset = new Vector3(0f, -0.5f, 0f);

    private Rigidbody rb;
    private float throttleInput;
    private float steerInput;
    private bool brakeInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass += centerOfMassOffset;
    }

    // Read the keyboard every frame.
    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        float forward = (kb.wKey.isPressed || kb.upArrowKey.isPressed) ? 1f : 0f;
        float backward = (kb.sKey.isPressed || kb.downArrowKey.isPressed) ? 1f : 0f;
        throttleInput = forward - backward;

        float right = (kb.dKey.isPressed || kb.rightArrowKey.isPressed) ? 1f : 0f;
        float left = (kb.aKey.isPressed || kb.leftArrowKey.isPressed) ? 1f : 0f;
        steerInput = right - left;

        brakeInput = kb.spaceKey.isPressed;
    }

    // Apply physics on the fixed physics step.
    void FixedUpdate()
    {
        // Rear-wheel drive, like a real food truck.
        rearLeft.motorTorque = throttleInput * motorTorque;
        rearRight.motorTorque = throttleInput * motorTorque;

        // Front wheels steer.
        float steer = steerInput * maxSteerAngle;
        frontLeft.steerAngle = steer;
        frontRight.steerAngle = steer;

        // Brakes on all four wheels.
        float brake = brakeInput ? brakeTorque : 0f;
        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;

        // Make the visible wheels follow the physics wheels (if assigned).
        UpdateWheelVisual(frontLeft, frontLeftMesh);
        UpdateWheelVisual(frontRight, frontRightMesh);
        UpdateWheelVisual(rearLeft, rearLeftMesh);
        UpdateWheelVisual(rearRight, rearRightMesh);
    }

    private void UpdateWheelVisual(WheelCollider wheel, Transform mesh)
    {
        if (wheel == null || mesh == null) return;
        wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
        mesh.SetPositionAndRotation(position, rotation);
    }
}