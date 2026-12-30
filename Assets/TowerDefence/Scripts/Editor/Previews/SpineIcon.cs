using Spine.Unity;
using Spine.Unity.Editor;
using UnityEditor;
using UnityEngine;

namespace TowerDefence.Scripts.Editor.Previews
{
    internal static class SpineIcon
    {
        private const int Size = 128;
        private const float CameraDistance = 10f;
        private const float Padding = 1.1f;

        public static Texture2D Create(GameObject prefab, string skin)
        {
            var source = prefab == null ? null : prefab.GetComponentInChildren<SkeletonAnimation>(true);
            return source == null ? null : Create(source.skeletonDataAsset, skin);
        }

        public static Texture2D Create(SkeletonDataAsset asset, string skin)
        {
            var data = asset == null ? null : asset.GetSkeletonData(true);
            if (data == null) return null;

            var preview = new PreviewRenderUtility();
            try
            {
                var skeleton = EditorInstantiation.InstantiateSkeletonAnimation(asset,
                    data.FindSkin(skin) ?? data.DefaultSkin, useObjectFactory: false);
                skeleton.gameObject.hideFlags = HideFlags.HideAndDontSave;
                preview.AddSingleGO(skeleton.gameObject);
                skeleton.LateUpdate();

                var bounds = skeleton.GetComponent<Renderer>().bounds;
                var camera = preview.camera;
                camera.orthographic = true;
                camera.orthographicSize = Mathf.Max(bounds.extents.x, bounds.extents.y) * Padding;
                camera.nearClipPlane = 0.01f;
                camera.farClipPlane = CameraDistance * 2f;
                camera.transform.position = bounds.center + Vector3.back * CameraDistance;
                camera.transform.rotation = Quaternion.identity;

                preview.BeginStaticPreview(new Rect(0f, 0f, Size, Size));
                camera.Render();
                var texture = preview.EndStaticPreview();
                texture.hideFlags = HideFlags.HideAndDontSave;
                return texture;
            }
            finally
            {
                preview.Cleanup();
            }
        }
    }
}
