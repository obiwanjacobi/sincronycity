using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SinCronyCity.Core.Isometric;

internal static class DrawExt
{
    public static void DrawRectangle(this SpriteBatch spriteBatch, Rectangle rectangle, Color color)
    {
        Color[] data = new Color[rectangle.Width * rectangle.Height];
        var rectTexture = new Texture2D(spriteBatch.GraphicsDevice, rectangle.Width, rectangle.Height);

        for (int i = 0; i < data.Length; ++i)
            data[i] = color;

        rectTexture.SetData(data);
        var position = new Vector2(rectangle.Left, rectangle.Top);

        spriteBatch.Draw(rectTexture, position, Color.White);
    }
}
