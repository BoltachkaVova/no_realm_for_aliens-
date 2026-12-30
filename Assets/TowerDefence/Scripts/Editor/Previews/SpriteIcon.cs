using UnityEngine;

namespace TowerDefence.Scripts.Editor.Previews
{
    internal static class SpriteIcon
    {
        public static void Draw(Rect rect, Sprite sprite)
        {
            if (sprite == null) return;

            var texture = sprite.texture;
            var source = sprite.rect;
            float scale = Mathf.Min(rect.width / source.width, rect.height / source.height);
            var size = new Vector2(source.width, source.height) * scale;
            var area = new Rect(rect.center - size * 0.5f, size);
            GUI.DrawTextureWithTexCoords(area, texture, new Rect(
                source.x / texture.width, source.y / texture.height,
                source.width / texture.width, source.height / texture.height));
        }
    }
}
