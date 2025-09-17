using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SinCronyCity.Core.Isometric.Tiled;

public sealed class TilemapRenderer
{
    private readonly Tilemap _tilemap;
    private readonly Vector2 _tileOffset;

    public TilemapRenderer(Tilemap tilemap)
    {
        _tilemap = tilemap;
        ThrowIfUnsupported();

        // for iso
        // -1 because the tiles are drawn to the right and down of its position,
        // which requires one half tile width (less) of adjustment
        _tileOffset = new Vector2(_tilemap.TileSize.Width * 0.5f * (_tilemap.Size.Height - 1), 0);
    }

    /// <summary>Draws visible ImageLayers and TileLayers (in order).
    /// ObjectLayers are ignored.</summary>
    /// <param name="spriteBatch">Must not be null.</param>
    public void Draw(SpriteBatch spriteBatch, Action<DrawEvent> onDraw = null)
    {
        foreach (var layer in _tilemap.Layers.Where(l => l.Visible).OrderBy(l => l.Id))
        {
            Draw(spriteBatch, layer, onDraw);
        }

        // debug: draw small rect at grid position x, y
        var pos = (GridToScreenPixel(0, 0) + _tileOffset).ToPoint();
        //spriteBatch.DrawRectangle(new Rectangle(pos.X, pos.Y, 10, 10), Color.White);
    }

    public void Draw(SpriteBatch spriteBatch, TilemapLayer layer, Action<DrawEvent> onDraw = null)
    {
        switch (layer)
        {
            case TileLayer tileLayer:
                Draw(spriteBatch, tileLayer, onDraw);
                break;
            case ImageLayer imageLayer:
                Draw(spriteBatch, imageLayer);
                break;
        }
    }

    public void Draw(SpriteBatch spriteBatch, TileLayer tileLayer, Action<DrawEvent> onDraw = null)
    {
        if (onDraw is null)
        {
            for (ushort row = 0; row < tileLayer.Size.Width; row++)
            {
                for (ushort col = 0; col < tileLayer.Size.Height; col++)
                {
                    DrawTile(row, col);
                }
            }
        }
        else
        {
            var drawEvent = new DrawEvent(DrawTile)
            {
                LayerId = tileLayer.Id
            };

            for (ushort row = 0; row < tileLayer.Size.Width; row++)
            {
                for (ushort col = 0; col < tileLayer.Size.Height; col++)
                {
                    drawEvent.GridRow = row;
                    drawEvent.GridColumn = col;
                    onDraw(drawEvent);
                }
            }
        }

        void DrawTile(ushort row, ushort col)
        {
            var tileId = tileLayer.GetTileIdAt(row, col);
            if (Tile.IsBlank(tileId)) return;

            var tileIdInTileset = Tile.IdInTileset(tileId);
            var tileset = _tilemap.TilesetFor(tileIdInTileset);

            var tileBounds = tileset.GetBoundsFor(tileIdInTileset);
            var pos = GridToScreenPixel(row, col) + tileLayer.Offset + _tileOffset;

            // not used
            var rotationOrigin = Vector2.Zero;
            var rotation = 0f;
            var scale = 1f;
            var depth = 0f;
            // flipping tiles
            var effects = Tile.IsHorizontalFlip(tileId)
                ? SpriteEffects.FlipHorizontally
                : Tile.IsVerticalFlip(tileId)
                    ? SpriteEffects.FlipVertically
                    : Tile.IsDiagonalFlip(tileId)
                        ? SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically
                        : SpriteEffects.None;

            spriteBatch.Draw(tileset.Image, pos, tileBounds, tileLayer.TintColor ?? Color.White, rotation, rotationOrigin, scale, effects, depth);
        }
    }

    public void Draw(SpriteBatch spriteBatch, ImageLayer imageLayer)
    {
        spriteBatch.Draw(imageLayer.Image, imageLayer.Offset, imageLayer.TintColor ?? Color.White);
    }

    private Vector2 GridToScreenPixel(int row, int col)
    {
        return _tilemap.Orientation == TilemapOrientation.Isometric
            ? GetIsometricPosition(row, col, _tilemap.TileSize.Width, _tilemap.TileSize.Height)
            : GetOrthogonalPosition(row, col, _tilemap.TileSize.Width, _tilemap.TileSize.Height);
    }

    private static Vector2 GetOrthogonalPosition(int gridX, int gridY, int pixelWidth, int pixelHeight)
    {
        var x = gridX * pixelWidth;
        var y = gridY * pixelHeight;
        return new Vector2(x, y);
    }

    private static Vector2 GetIsometricPosition(int gridX, int gridY, int pixelWidth, int pixelHeight)
    {
        var x = (gridX - gridY) * pixelWidth * 0.5f;
        var y = (gridX + gridY) * pixelHeight * 0.5f;
        return new Vector2(x, y);
    }

    private void ThrowIfUnsupported()
    {
        bool orientation = _tilemap.Orientation == TilemapOrientation.HexagonalStaggered ||
                           _tilemap.Orientation == TilemapOrientation.IsometricStaggered;

        if (orientation)
            throw new NotSupportedException("Your Tilemap uses features that are not supported.");
    }
}

public sealed class DrawEvent
{
    private readonly Action<ushort, ushort> _draw;
    public DrawEvent(Action<ushort, ushort> draw)
    {
        _draw = draw;
    }

    public int LayerId { get; internal set; }
    public ushort GridRow { get; internal set; }
    public ushort GridColumn { get; internal set; }

    public void Draw()
    {
        _draw(GridRow, GridColumn);
    }
}