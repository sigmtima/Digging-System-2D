using UnityEngine;

namespace _Project.Scripts.Player.Movement
{
    [CreateAssetMenu(fileName = "PlayerJumpData", menuName = "Configs/Player/Jump Data")]
    public class PlayerJumpData : ScriptableObject
    {
        [field: SerializeField] public float JumpForce { get; private set; } = 10f;
        [field: SerializeField] public LayerMask GroundLayer { get; private set; }

        private void OnValidate()
        {
            if (JumpForce < 0f) JumpForce = 0f;
        }
    }
}