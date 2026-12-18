using System;
using _Project.Scripts.DiggingSystems.Blocks;

namespace _Project.Scripts.DiggingSystems
{
    public enum TargetStatus
    {
        /// <summary>No block is targeted.</summary>
        None,

        /// <summary>Target block is within reach and can be broken.</summary>
        Valid,

        /// <summary>Target block is detected, but outside the reach radius.</summary>
        OutOfReach
    }

    public readonly struct HammerTargetResult : IEquatable<HammerTargetResult>
    {
        public readonly Block Block;
        public readonly TargetStatus Status;

        public HammerTargetResult(Block block, TargetStatus status)
        {
            Block = block;
            Status = status;
        }

        public bool Equals(HammerTargetResult other)
        {
            return Block == other.Block && Status == other.Status;
        }

        public override bool Equals(object obj)
        {
            return obj is HammerTargetResult other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Block, Status);
        }

        public static bool operator ==(HammerTargetResult left, HammerTargetResult right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(HammerTargetResult left, HammerTargetResult right)
        {
            return !left.Equals(right);
        }
    }
}