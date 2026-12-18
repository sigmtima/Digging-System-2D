using _Project.Scripts.Core;
using _Project.Scripts.DiggingSystems;
using _Project.Scripts.Input;
using _Project.Scripts.Player.Movement;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace _Project.Scripts.Inventory.Core
{
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private MovementData movementData;
        [SerializeField] private GameObject selectionFrame;
        [SerializeField] private HammerData hammerData;
        [SerializeField] private Camera mainCamera;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<InputManager>();
            builder.RegisterComponentInHierarchy<HammerController>();
            builder.Register<HammerTargetDetector>(Lifetime.Singleton);
            builder.Register<HammerTargetVisualizer>(Lifetime.Singleton);
            builder.Register<RuntimeMovementData>(Lifetime.Singleton);
            builder.RegisterInstance(mainCamera);
            builder.RegisterInstance(movementData);
            builder.RegisterComponentInHierarchy<PlayerController>().AsSelf().As<IPlayerPositionProvider>();
            builder.RegisterInstance(hammerData);
            builder.RegisterInstance(selectionFrame);
        }
    }
}