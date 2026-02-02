using UnityEngine;

public static class SpriteUtils
{
    public static Color GetSpriteAverageColor(Sprite sprite)
    {
        if (sprite == null || sprite.texture == null)
            return Color.white;

        Texture2D texture = sprite.texture;
        Rect rect = sprite.textureRect;

        // Берём центральный пиксель
        int centerX = (int)(rect.x + rect.width / 2f);
        int centerY = (int)(rect.y + rect.height / 2f);

        // Убедимся, что координаты в пределах текстуры
        centerX = Mathf.Clamp(centerX, 0, texture.width - 1);
        centerY = Mathf.Clamp(centerY, 0, texture.height - 1);

        return texture.GetPixel(centerX, centerY);
    }
}