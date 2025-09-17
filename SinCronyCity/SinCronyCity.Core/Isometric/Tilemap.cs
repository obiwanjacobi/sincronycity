using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SinCronyCity.Core.Isometric;

public sealed class Tilemap
{
    public required string Version { get; init; }
    public required string TiledVersion { get; init; }
    /// <summary>Size in pixels of a single tile.</summary>
    public required Size TileSize { get; init; }
    /// <summary>Number of columns (width) and rows (height) of the tile map grid.</summary>
    public required Size Size { get; init; }
    public required TilemapOrientation Orientation { get; init; }
    public required RenderOrder RenderOrder { get; set; }
    public Color? BackgroundColor { get; set; }

    public required IReadOnlyList<Tileset> Tilesets { get; init; }
    public required IReadOnlyList<TilemapLayer> Layers { get; init; }
    public IEnumerable<TileLayer> TileLayers => Layers.OfType<TileLayer>();
    public IEnumerable<ObjectLayer> ObjectLayers => Layers.OfType<ObjectLayer>();
    public IEnumerable<ImageLayer> ImageLayers => Layers.OfType<ImageLayer>();
}

public enum TilemapOrientation
{
    Orthogonal,
    Isometric,
    IsometricStaggered,
    HexagonalStaggered,
}

public enum RenderOrder
{
    RightDown,
    RightUp,
    LeftDown,
    LeftUp,
}

public abstract class TilemapLayer
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public bool Visible { get; set; }
    public required Vector2 Offset { get; set; }
    public required float Opacity { get; set; }
    public Color? TintColor { get; set; }

    public required IReadOnlyList<TilemapProperty> Properties { get; init; }
}

public sealed class TileLayer : TilemapLayer
{
    public required Size Size { get; init; }
    public required IReadOnlyList<uint> TileIds { get; init; }

    public uint GetTileIdAt(ushort x, ushort y)
    {
        var index = x + y * Size.Width;

        if (index >= 0 && index < TileIds.Count)
            return TileIds[index];

        return Tile.BlankTileId;
    }

    // also return false if tile is blank
    public bool FindTileIdAt(ushort x, ushort y, out uint tileId)
    {
        var index = x + y * Size.Width;

        if (index >= 0 && index < TileIds.Count)
            tileId = TileIds[index];
        else
            tileId = Tile.BlankTileId;

        return !Tile.IsBlank(tileId);
    }
}

public sealed class ObjectLayer : TilemapLayer
{
    public Color? Color { get; set; }
    public required DrawOrder DrawOrder { get; init; }
    public required IReadOnlyList<TilemapObject> Objects { get; init; }
}

public enum DrawOrder
{
    TopDown,
    Manual
}

public sealed class TilemapObject
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required Rectangle Bounds { get; init; }
}

public sealed class ImageLayer : TilemapLayer
{
    public Color? TransparentColor { get; init; }
    public required Texture2D Image { get; init; }
}

public sealed class TilemapProperty
{
    public required PropertyDataType Type { get; init; }
    public required string Name { get; init; }
    public required string Value { get; init; }
}

public enum PropertyDataType
{
    Boolean,
    Color,
    File,
    Float,
    Integer,
    String
}

public static class Tile
{
    public const int BlankTileId = 0;
    public static bool IsBlank(uint rawId) => rawId == BlankTileId;
    public static int IdInTileset(uint rawId) => (int)(rawId & 0x1FFFFFFF);
    public static TileFlip Flip(uint rawId) => (TileFlip)((rawId & 0xE0000000) >> 7);
    public static bool IsHorizontalFlip(uint rawId) => (rawId & 0x80000000) != 0;
    public static bool IsVerticalFlip(uint rawId) => (rawId & 0x40000000) != 0;
    public static bool IsDiagonalFlip(uint rawId) => (rawId & 0x20000000) != 0;
}

[Flags]
public enum TileFlip : byte
{
    None = 0x0,
    Diagonal = 0x2,
    Vertical = 0x4,
    Horizontal = 0x8,
    All = 0xE
}

public static class TilemapExtensions
{
    public static Tileset TilesetFor(this Tilemap tilemap, int tileIdInTileset)
        => tilemap.Tilesets
            .Where(ts => tileIdInTileset >= ts.FirstTileId && tileIdInTileset <= ts.FirstTileId + ts.TileCount)
            .Single();

    public static Rectangle GetBoundsFor(this Tileset tileset, int tileIdInTileset)
    {
        // 0 is reserverd for blank
        tileIdInTileset--;
        int row = tileIdInTileset % tileset.TileColumns;
        int col = tileIdInTileset / tileset.TileColumns;

        return new Rectangle(row * tileset.TileSize.Width, col * tileset.TileSize.Height,
                             tileset.TileSize.Width, tileset.TileSize.Height);
    }
}
