using _Project.Scripts.Core;
using _Project.Scripts.DiggingSystems.Blocks;
using _Project.Scripts.Input;
using UnityEngine;

namespace _Project.Scripts.DiggingSystems
{
    public class HammerTargetDetector
    {
        private readonly Camera _camera;
        private readonly HammerData _hammerData;

        private readonly InputManager _inputManager;
        private readonly IPlayerPositionProvider _playerPositionProvider;

        public HammerTargetDetector(InputManager inputManager, HammerData data,
            IPlayerPositionProvider playerPositionProvider, Camera mainCamera)
        {
            _camera = mainCamera;
            _inputManager = inputManager;
            _hammerData = data;
            _playerPositionProvider = playerPositionProvider;
        }

        public HammerTargetResult Detect()
        {
            if (_playerPositionProvider == null) Debug.Log("playerPositionProvider == null");
            Block block = null;
            var worldPoint = new Vector2(0, 0);
            if (_camera == null || _inputManager == null || _playerPositionProvider == null || _hammerData == null)
                return new HammerTargetResult(null, TargetStatus.None);

            worldPoint = _camera.ScreenToWorldPoint(_inputManager.MousePosition);
            RaycastHit2D hit;

            hit = Physics2D.Raycast(worldPoint, Vector2.zero, 0f, _hammerData.BlockLayer);
            if (hit.collider == null || !hit.collider.TryGetComponent(out block))
                return new HammerTargetResult(null, TargetStatus.None);

            var distance = Vector2.Distance(_playerPositionProvider.Position, hit.collider.transform.position);

            if (distance <= _hammerData.ReachRadius) return new HammerTargetResult(block, TargetStatus.Valid);
            return new HammerTargetResult(block, TargetStatus.OutOfReach);
        }
    }
}