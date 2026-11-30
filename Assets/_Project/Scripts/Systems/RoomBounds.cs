using UnityEngine;

namespace LightsPattern.Systems
{
    public sealed class RoomBounds : MonoBehaviour
    {
        [Header("World Coordinates")]
        [SerializeField]private Rect _area = new Rect(-9.2f, -5f, 18.4f, 10f);

        public Rect Area => _area;

        public Vector2 ConstrainPosition(Vector2 position, Vector2 halfSize)
        {
            Rect innerArea = GetInnerArea(halfSize);

            return new Vector2(Mathf.Clamp(position.x, innerArea.xMin, innerArea.xMax), Mathf.Clamp( position.y, innerArea.yMin, innerArea.yMax));
        }

        public Vector2 GetRandomPosition(Vector2 halfSize)
        {
            Rect innerArea = GetInnerArea(halfSize);

            return new Vector2(Random.Range(innerArea.xMin, innerArea.xMax), Random.Range(innerArea.yMin, innerArea.yMax));
        }

        private Rect GetInnerArea(Vector2 halfSize)
        {
            float horizontalMargin = Mathf.Clamp(halfSize.x, 0f, _area.width * 0.5f);

            float verticalMargin = Mathf.Clamp(halfSize.y, 0f, _area.height * 0.5f);

            return new Rect(_area.xMin + horizontalMargin, _area.yMin + verticalMargin, _area.width - horizontalMargin * 2f, _area.height - verticalMargin * 2f);
        }

        private void OnValidate()
        {
            _area.width = Mathf.Max(0.1f, _area.width);
            _area.height = Mathf.Max(0.1f, _area.height);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireCube(new Vector3(_area.center.x, _area.center.y, 0f), new Vector3(_area.width, _area.height, 0f));
        }
    }
}