using _Project.Scripts.Inventory;
using UnityEngine;

namespace _Project.Scripts.DiggingSystems.Blocks
{
    [CreateAssetMenu(fileName = "BlockData", menuName = "Configs/Digging/Block Data")]
    public class BlockData : ScriptableObject
    {
        [field: SerializeField] public int HitsToBreak { get; private set; } = 1;
        [field: SerializeField] public GameObject Prefab { get; private set; }

        private void OnValidate()
        {
            if (HitsToBreak < 1) HitsToBreak = 1;
        }
    }
}