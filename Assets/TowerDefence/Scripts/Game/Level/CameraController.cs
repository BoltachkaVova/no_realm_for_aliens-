using UnityEngine;

namespace TowerDefence.Scripts.Game.Level
{
    public class CameraController
    {
        private const float MinHeight = 10f;
        private const float MinWidth = MinHeight * 16f / 9f;

        private readonly Camera _camera;

        public CameraController(Camera camera)
        {
            _camera = camera;
            _camera.orthographicSize = Mathf.Max(MinHeight, MinWidth / _camera.aspect) * 0.5f;
        }

        public Rect GetWorldBounds()
        {
            var height = _camera.orthographicSize * 2f;
            var width = height * _camera.aspect;

            var position = _camera.transform.position;

            return new Rect(
                position.x - width * 0.5f,
                position.y - height * 0.5f,
                width,
                height);
        }

        public Rect GetSafeWorldBounds()
        {
            var safeArea = Screen.safeArea;

            var min = _camera.ScreenToWorldPoint(
                new Vector3(safeArea.xMin, safeArea.yMin, 0f));

            var max = _camera.ScreenToWorldPoint(
                new Vector3(safeArea.xMax, safeArea.yMax, 0f));

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}