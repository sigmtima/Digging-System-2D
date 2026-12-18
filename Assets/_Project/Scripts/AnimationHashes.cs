using UnityEngine;

namespace _Project.Scripts
{
    public static class AnimationHashes
    {
        public static readonly int Idle = Animator.StringToHash("Idle");
        public static readonly int Walk = Animator.StringToHash("Walk");
        public static readonly int Jump = Animator.StringToHash("Jump");
        public static readonly int Dig = Animator.StringToHash("Dig");
    }
}