using UnityEngine;

namespace LightsPattern.Systems
{
    public sealed class RoomCamera : MonoBehaviour
    {
        [SerializeField] private RoomBounds _roomBounds;
        [SerializeField] private Camera _cam;
        [SerializeField] private Vector2 _padding = new Vector2(0.4f, 0.4f);

        private Camera _camera;

        private void Awake()
        {
            _camera = _cam;

            _camera.orthographic = true;

            FitRoom();
        }

        private void LateUpdate()
        {
            FitRoom();
        }

        private void FitRoom()
        {
            Rect area = _roomBounds.Area;

            float requiredWidth = area.width + Mathf.Max(0f, _padding.x) * 2f;

            float requiredHeight = area.height + Mathf.Max(0f, _padding.y) * 2f;

            float aspect = Mathf.Max(0.01f, _camera.aspect);

            float sizeByHeight = requiredHeight * 0.5f;
            float sizeByWidth = requiredWidth / aspect * 0.5f;

            _camera.orthographicSize = Mathf.Max( 0.01f, Mathf.Max(sizeByHeight, sizeByWidth));

            Vector3 position = transform.position;

            position.x = area.center.x;
            position.y = area.center.y;

            transform.position = position;
        }

        private void OnValidate()
        {
            _padding.x = Mathf.Max(0f, _padding.x);
            _padding.y = Mathf.Max(0f, _padding.y);
        }
    }
}