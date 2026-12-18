using UnityEngine;

namespace _Project.Scripts.Player.Movement
{
    [CreateAssetMenu(fileName = "MovementData", menuName = "Configs/Player/Movement Data")]
    public class MovementData : ScriptableObject
    {
        [field: Header("Walking Settings")]
        [field: SerializeField]
        public float WalkSpeed { get; private set; } = 4f;

        [field: SerializeField] public float Acceleration { get; private set; } = 20f;
        [field: SerializeField] public float Deceleration { get; private set; } = 20f;

        [field: Header("Jump Settings")]
        [field: SerializeField]
        public PlayerJumpData JumpData { get; private set; }

        private void OnValidate()
        {
            if (WalkSpeed < 0f) WalkSpeed = 0f;
            if (Acceleration < 0f) Acceleration = 0f;
            if (Deceleration < 0f) Deceleration = 0f;
        }
    }
}