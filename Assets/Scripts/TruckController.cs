using UnityEngine;
using UnityEngine.InputSystem;

// GrubTrail - Phase 1 truck driving script.
// Put this on the truck body (the object that has the Rigidbody).
// Controls: W/Up = gas, S/Down = brake (then reverse once stopped),
//           A/D or Left/Right = steer, Space = handbrake.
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
    public float motorTorque = 1500f;     // how hard the engine pushes
    public float brakeTorque = 3000f;     // how hard S stops the truck
    public float maxSteerAngle = 30f;     // how far the front wheels turn

    [Header("Braking")]
    public float handbrakeTorque = 6000f; // Space: locks up the rear wheels hard
    public float coastBrake = 250f;       // light drag when you let off the gas, so the truck rolls to a stop
    // Below this speed (meters per second), holding S switches from braking to reversing.
    public float reverseSwitchSpeed = 1f;

    [Header("Steering")]
    // How quickly the wheels turn toward where you're steering (degrees per second).
    // Lower = smoother, heavier steering. Higher = snappier.
    public float steerSpeed = 90f;

    [Header("Stability")]
    // Lowers the center of mass so the truck is less likely to flip in turns.
    public Vector3 centerOfMassOffset = new Vector3(0f, -0.5f, 0f);

    private Rigidbody rb;
    private float throttleInput;   // -1 (S) to 1 (W)
    private float steerInput;      // -1 (A) to 1 (D)
    private bool handbrakeInput;
    private float currentSteerAngle;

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

        handbrakeInput = kb.spaceKey.isPressed;
    }

    // Apply physics on the fixed physics step.
    void FixedUpdate()
    {
        // How fast we're moving along the truck's nose: positive = forward, negative = backward.
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);

        float motor = 0f;
        float brake = 0f;

        if (throttleInput == 0f)
        {
            // No gas: roll gently to a stop instead of coasting forever.
            brake = coastBrake;
        }
        else if (forwardSpeed * throttleInput < 0f && Mathf.Abs(forwardSpeed) > reverseSwitchSpeed)
        {
            // Pressing the opposite direction while still moving: that's braking, not reversing.
            brake = brakeTorque;
        }
        else
        {
            // Same direction as we're moving (or nearly stopped): drive / reverse.
            motor = throttleInput * motorTorque;
        }

        // Rear-wheel drive, like a real food truck.
        rearLeft.motorTorque = motor;
        rearRight.motorTorque = motor;

        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;

        // Handbrake adds extra stopping power to the rear wheels and cuts the engine.
        if (handbrakeInput)
        {
            rearLeft.motorTorque = 0f;
            rearRight.motorTorque = 0f;
            rearLeft.brakeTorque = handbrakeTorque;
            rearRight.brakeTorque = handbrakeTorque;
        }
        else
        {
            rearLeft.brakeTorque = brake;
            rearRight.brakeTorque = brake;
        }

        // Smooth steering: turn the wheels gradually toward the target angle.
        float targetSteer = steerInput * maxSteerAngle;
        currentSteerAngle = Mathf.MoveTowards(currentSteerAngle, targetSteer, steerSpeed * Time.fixedDeltaTime);
        frontLeft.steerAngle = currentSteerAngle;
        frontRight.steerAngle = currentSteerAngle;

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
