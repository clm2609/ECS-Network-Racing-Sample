using Unity.Collections;
using Unity.Mathematics;

using Unity.Physics;
using Unity.Properties;
using Unity.Transforms;

#pragma warning disable CS0414

namespace Unity.Entities.Racing.Common
{
    /// <summary>
    /// Added to a player who already has a name
    /// </summary>
    public struct PlayerNameTag : IComponentData
    {
    }

    /// <summary>
    /// Stores the player's name
    /// </summary>
    public struct PlayerName : IComponentData
    {
        [Unity.Netcode.GhostField] public FixedString64Bytes Name;
    }

    /// <summary>
    /// Tags the local player for filtering
    /// </summary>
    public struct LocalUser : IComponentData
    {
    }

    public enum PlayerState
    {
        None,
        Lobby,
        ReadyToRace,
        StartingRace,
        Countdown,
        Race,
        CelebrationIdle,
        Finished,
        Leaderboard
    }

    /// <summary>
    /// Stores the initial player values
    /// </summary>
    public struct Reset : IComponentData
    {
        [Unity.Netcode.GhostField] public float3 TargetPosition;
        [Unity.Netcode.GhostField] public quaternion TargetRotation;
        [Unity.Netcode.GhostField] public bool Wheels;
        [Unity.Netcode.GhostField] public bool Transform;
        
        public void ResetVehicle()
        {
            Transform = true;
            Wheels = true;
        }

        public void SetTargetTransform(float3 position, quaternion rotation)
        {
            TargetPosition = position;
            TargetRotation = rotation;
        }
    }

    /// <summary>
    /// Access the player's parameters in the race.
    /// </summary>
    public struct Player : IComponentData
    {
        [Unity.Netcode.GhostField] public PlayerState State;
        public bool StartingRace => State == PlayerState.StartingRace;
        public bool InRace => State == PlayerState.Race;
        public bool HasFinished => State == PlayerState.Finished;
        public bool IsCelebrating => State == PlayerState.CelebrationIdle;
    }
}