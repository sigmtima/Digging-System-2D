using UnityEngine;

namespace _Project.Scripts.Player
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new(0f, 5f, -7f);
        [SerializeField] private float smoothSpeed = 5f;

        private void FixedUpdate()
        {
            if (target == null) return;

            var desiredPosition = target.position + offset;

            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        }
    }
}