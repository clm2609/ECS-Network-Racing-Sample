using Unity.Collections;


namespace Unity.Entities.Racing.Common
{
    /// <summary>
    /// Stores the result to be used in the UI.
    /// </summary>
    public struct LeaderboardData : IBufferElementData
    {
        [Unity.Netcode.GhostField] public int Rank;
        [Unity.Netcode.GhostField] public FixedString128Bytes Name;
        [Unity.Netcode.GhostField] public float Time;
        [Unity.Netcode.GhostField] public int Ping;
    }
}