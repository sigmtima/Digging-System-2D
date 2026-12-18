using UnityEngine;
using VContainer;

namespace _Project.Scripts.Player.Movement
{
    public class RuntimeMovementData
    {
        [Inject]
        public void Construct(MovementData movementData)
        {
            Debug.Log("Construct у  даты ");
        }

        public void ApplySlow(float multiplier)
        {
        }

        public void RemoveSlow(float defaultSpeed)
        {
        }
    }
}