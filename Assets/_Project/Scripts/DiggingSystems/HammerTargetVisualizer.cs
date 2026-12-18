using UnityEngine;

namespace _Project.Scripts.DiggingSystems
{
    public class HammerTargetVisualizer
    {
        private readonly Color _outOfReachColor = Color.red;
        private readonly GameObject _selectionFrame;
        private readonly SpriteRenderer _lineRenderer;
        private readonly Color _validColor = Color.green;

        public HammerTargetVisualizer(GameObject selectionFrame)
        {
            _selectionFrame = selectionFrame;
            if (_selectionFrame != null)
            {
                _lineRenderer = _selectionFrame.GetComponent<SpriteRenderer>();
                _selectionFrame.SetActive(false);
            }
        }

        public void UpdateVisual(HammerTargetResult result)
        {
            if (_selectionFrame == null) return;

            if (result.Status == TargetStatus.None || result.Block == null)
            {
                _selectionFrame.SetActive(false);
                return;
            }

            _selectionFrame.SetActive(true);
            _selectionFrame.transform.position = result.Block.transform.position;

            if (_lineRenderer != null)
            {
                var targetColor = result.Status == TargetStatus.Valid ? _validColor : _outOfReachColor;
            _lineRenderer.color = targetColor;
            }
        }
    }
}