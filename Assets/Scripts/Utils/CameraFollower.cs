using UnityEngine;

namespace MonopolyGO.Utils
{
    public class CameraFollower : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform _target;

        [Header("Settings")]
        [SerializeField] private Vector3 _offset = new Vector3(0f, 6f, -8f);
        [SerializeField] private Vector3 _lookOffset = new Vector3(0f, 0f, 5f);
        [SerializeField] private float _smoothTime = 0.3f;

        private Vector3 _velocity = Vector3.zero;

        private void LateUpdate()
        {
            if (_target == null) return;

            Vector3 desired = _target.position + _offset;
            transform.position = Vector3.SmoothDamp(
                transform.position, desired, ref _velocity, _smoothTime);

            transform.LookAt(_target.position + _lookOffset);
        }
    }
}