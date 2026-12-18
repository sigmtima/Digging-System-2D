using _Project.Scripts.Core;
using UnityEngine;

namespace _Project.Scripts.DiggingSystems.Blocks
{
    public class Block : MonoBehaviour, IDamageable
    {
        [SerializeField] private BlockData blockData;
        private int _currentHitsToBreak;
        private GameObject _gameObject;
        private bool _isBroken;

        private void Start()
        {
            _currentHitsToBreak = blockData.HitsToBreak;
            PrewarmDroop();
        }

        private void Update()
        {
        }

        public void TakeDamage(int amount)
        {
            _currentHitsToBreak -= amount;
            if (_currentHitsToBreak <= 0) SpawnDrop();
        }

        private void PrewarmDroop()
        {
            _gameObject = Instantiate(blockData.Prefab);
            _gameObject.transform.position = transform.position;
            _gameObject.transform.rotation = transform.rotation;
            _gameObject.SetActive(false);
        }

        private void SpawnDrop()
        {
            if (_isBroken) return;
            _gameObject.SetActive(true);
            _gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector2(-0.5f, 1.35f) * 4, ForceMode2D.Impulse);

            gameObject.SetActive(false);
            _isBroken = true;
        }
    }
}