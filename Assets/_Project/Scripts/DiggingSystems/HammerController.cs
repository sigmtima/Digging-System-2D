using _Project.Scripts.Core;
using _Project.Scripts.Input;
using _Project.Scripts.Player.Movement;
using UnityEngine;
using VContainer;

namespace _Project.Scripts.DiggingSystems
{
    public class HammerController : MonoBehaviour, IPlayerAction
    {
        private HammerTargetResult _currentTarget;
        private HammerData _hammerData;
        private InputManager _inputManager;
        private PlayerController _playerController;
        private HammerTargetDetector _targetDetector;
        private HammerTargetVisualizer _targetVisualizer;

        public void Update()
        {
            if (_targetDetector == null) return;
            var newTarget = _targetDetector.Detect();
            if (_currentTarget != newTarget)
            {
                _currentTarget = newTarget;
                _targetVisualizer.UpdateVisual(newTarget);
            }
        }

        public void OnEnable()
        {
            if (_inputManager != null) _inputManager.ShootPressed += Execute;
        }

        private void OnDisable()
        {
            if (_inputManager != null) _inputManager.ShootPressed -= Execute;
        }

        public void Execute()
        {
            if (_playerController == null || !_playerController.CanDig) return;

            if (_currentTarget.Status != TargetStatus.Valid || _currentTarget.Block == null) return;

            _playerController.ChangeState(_playerController.DiggingState);
            _currentTarget.Block.TakeDamage(_hammerData.Power);
        }

        [Inject]
        public void Construct(InputManager inputManager, HammerTargetDetector targetDetector,
            PlayerController playerController, HammerData hammerData, HammerTargetVisualizer targetVisualizer)
        {
            if (inputManager != null && targetDetector != null && playerController != null && hammerData != null &&
                targetVisualizer != null)
            {
                _inputManager = inputManager;
                _playerController = playerController;
                _hammerData = hammerData;
                _targetVisualizer = targetVisualizer;
                _targetDetector = targetDetector;
                if (isActiveAndEnabled)
                {
                    _inputManager.ShootPressed -= Execute;
                    _inputManager.ShootPressed += Execute;
                }
            }
        }
    }
}