using UnityEngine;

namespace TowerDefence.Scripts.Game.Level
{
    public class CameraController
    {
        private readonly Camera _camera;

        public CameraController(Camera camera)
        {
            _camera = camera;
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