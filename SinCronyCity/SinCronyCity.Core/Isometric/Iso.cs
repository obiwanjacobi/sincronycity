using Microsoft.Xna.Framework;

namespace SinCronyCity.Core.Isometric;

/* Tutorials
 * 
 * https://code.tutsplus.com/t/tutorials/search/isometric
 * https://code.tutsplus.com/creating-isometric-worlds-a-primer-for-game-developers--gamedev-6511t
 * https://code.tutsplus.com/creating-isometric-worlds-a-primer-for-game-developers-continued--gamedev-9215t
 * https://code.tutsplus.com/creating-isometric-worlds-primer-for-game-developers-updated--cms-28392t
 * https://code.tutsplus.com/updated-primer-for-creating-isometric-worlds-continued--cms-28503t
 * https://code.tutsplus.com/isometric-depth-sorting-for-moving-platforms--cms-30226t
 * 
 * https://www.gamedev.net/articles/programming/general-and-gameplay-programming/isometric-n-hexagonal-maps-part-i-r747/
 * 
 * https://eishiya.com/articles/tiled/
 * https://eishiya.com/articles/tiled/#rendering-isometric
*/

internal sealed class Iso
{
    private readonly int w;
    private readonly int h;
    private readonly Matrix _grid;
    private Matrix _gridInv;
    private Matrix _pixel;
    private Matrix _pixelInv;

    private const float i_x = 1f;
    private const float i_y = 0.5f;
    private const float j_x = -1f;
    private const float j_y = 0.5f;

    private float a => i_x * w * 0.5f;
    private float b => j_x * w * 0.5f;
    private float c => i_y * h * 0.5f;
    private float d => j_y * h * 0.5f;

    public Iso(int width, int height)
    {
        w = width;
        h = height;

        _grid = new(
            a, c, 0, 0,
            b, d, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1
        );
        _gridInv = Matrix.Invert(_grid);

        _pixel = new(
            i_x, i_y, 0, 0,
            j_x, j_y, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1
        );
        _pixelInv = Matrix.Invert(_pixel);
    }

    public Size Size => new Size(w, h);

    public Vector2 WorldPixelToGrid(Vector2 pixel)
    {
        return new Vector2
        {
            X = pixel.X / w * 0.5f,
            Y = pixel.Y / h * 0.5f,
        };
    }

    public Vector2 WorldGridToPixel(Vector2 grid)
    {
        return new Vector2
        {
            X = grid.X * w,
            Y = grid.Y * h
        };
    }

    public Vector2 WorldGridToScreen(Vector2 world)
        => Transform(world, _grid);

    public Vector2 WorldPixelToScreen(Vector2 world)
        => Transform(world, _pixel);

    public Vector2 ScreenToWorldGrid(Vector2 screen)
        => Transform(screen, _gridInv);

    public Vector2 ScreenToWorldPixel(Vector2 screen)
        => Transform(screen, _pixelInv);

    private static Vector2 Transform(Vector2 vector, Matrix matrix)
    {
        var result = Vector3.Transform(new Vector3(vector.X, vector.Y, 0f), matrix);
        return new Vector2(result.X, result.Y);
    }
}
