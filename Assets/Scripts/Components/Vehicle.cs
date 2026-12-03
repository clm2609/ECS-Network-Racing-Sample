using Unity.Mathematics;

using Unity.Physics;
using Unity.Vehicles;

namespace Unity.Entities.Racing.Common
{
    /// <summary>
    /// Stores data for the chassis and physics forces.
    /// Quantized or unquantized. Where quantized means a float value is sent as an int with a certain multiplication factor which sets the precision (12.456789 can be sent as 12345 with a quantization factor of 1000).
    /// Smoothing method as clamp or interpolate/extrapolate.Meaning the value can be applied from a snapshot as interpolated/extrapolated or unmodified directly(clamped).
    /// </summary>
    public struct VehicleChassis : IComponentData
    {
        public CollisionCategories CollisionMask;
        [Unity.Netcode.GhostField(Quantization = 10000)] public float DownForce;
    }


    /// <summary>
    /// The ghost variants (VehicleControlData_GhostVariant, WheelOnVehicle_GhostVariant) are required to update wheel visuals.
    /// See: https://docs.unity3d.com/Packages/com.unity.vehicles@0.1/manual/networking.html 
    /// </summary>
    [Unity.Netcode.GhostComponentVariation(typeof(VehicleControlData))]
    public struct VehicleControlData_GhostVariant
    {
        [Unity.Netcode.GhostField()]
        public float SteeringPosition;
        [Unity.Netcode.GhostField()]
        public int TransmissionCurrentGear;
        [Unity.Netcode.GhostField()]
        public float TransmissionCurrentGearRatio;
        [Unity.Netcode.GhostField()]
        public float EngineAngularVelocity;
        [Unity.Netcode.GhostField()]
        public bool EngineIsRunning;
    }

    [Unity.Netcode.GhostComponentVariation(typeof(WheelOnVehicle))]
    public struct WheelOnVehicle_GhostVariant
    {
        [Unity.Netcode.GhostField(SendData = false)]
        public int WheelProtectorChildColliderIndex;
        [Unity.Netcode.GhostField(SendData = false)]
        public RigidTransform SuspensionLocalTransform;
        [Unity.Netcode.GhostField(SendData = false)]
        public Entity AxlePairedWheelEntity;
        [Unity.Netcode.GhostField(SendData = false)]
        public int AxlePairedWheelIndex;
        [Unity.Netcode.GhostField(SendData = false)]
        public Entity Entity;
        [Unity.Netcode.GhostField(SendData = false)]
        public float MotorTorque;
        [Unity.Netcode.GhostField(SendData = false)]
        public float BrakeTorque;
        [Unity.Netcode.GhostField(SendData = false)]
        public float AngularVelocityLimit;

        [Unity.Netcode.GhostField()]
        public float SteerAngle;
        [Unity.Netcode.GhostField()]
        public float AngularVelocity;
        [Unity.Netcode.GhostField()]
        public float RotationAngle;
        [Unity.Netcode.GhostField()]
        public float SuspensionLength;
        [Unity.Netcode.GhostField(SendData = false)]
        public float VisualSuspensionLength;

        [Unity.Netcode.GhostField(SendData = false)]
        public bool IsGrounded;
        [Unity.Netcode.GhostField(SendData = false)]
        public ColliderCastHit WheelHit;
        [Unity.Netcode.GhostField(SendData = false)]
        public float3 SuspensionImpulse;
        [Unity.Netcode.GhostField(SendData = false)]
        public float3 FrictionImpulse;
        [Unity.Netcode.GhostField()]
        public float2 FrictionSlip;
        [Unity.Netcode.GhostField(SendData = false)]
        public float2 FrictionSpeed;

        [Unity.Netcode.GhostField()]
        public bool StaticFrictionReferenceIsSet;
        [Unity.Netcode.GhostField()]
        public float3 StaticFrictionRefPosition;
        [Unity.Netcode.GhostField(SendData = false)]
        public bool DisableStaticFrictionSingleFrame;
    }

}