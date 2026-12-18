using UnityEngine;

namespace _Project.Scripts.DiggingSystems
{
    [CreateAssetMenu(fileName = "HammerData", menuName = "Configs/Digging/Hammer Data")]
    public class HammerData : ScriptableObject
    {
        [field: SerializeField] public LayerMask BlockLayer { get; private set; }
        [field: SerializeField] public float ReachRadius { get; private set; } = 3f;
        [field: SerializeField] public int Power { get; private set; } = 1;

        private void OnValidate()
        {
            if (ReachRadius < 0f) ReachRadius = 0f;
            if (Power < 1) Power = 1;
        }
    }
}