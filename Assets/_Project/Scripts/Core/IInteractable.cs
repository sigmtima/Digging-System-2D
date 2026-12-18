using _Project.Scripts.Inventory;
using UnityEngine;

namespace _Project.Scripts.Core
{
    public interface IDamageable
    {
        void TakeDamage(int amount);
    }

    public interface IHealable
    {
        void Heal(int amount);
    }

    public interface IPlayerAction
    {
        void Execute();
    }

    public interface IPlayerPositionProvider
    {
        Vector2 Position { get; }
    }
}