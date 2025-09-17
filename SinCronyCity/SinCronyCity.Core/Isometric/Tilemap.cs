using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SinCronyCity.Core.Isometric;

public sealed class TileMap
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

    public required IReadOnlyList<TileSet> TileSets { get; init; }
    public required IReadOnlyList<TileMapLayer> Layers { get; init; }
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

public abstract class TileMapLayer
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public bool Visible { get; set; }
    public required Vector2 Offset { get; set; }
    public required float Opacity { get; set; }
    public Color? TintColor { get; set; }

    public required IReadOnlyList<TileMapProperty> Properties { get; init; }
}

public sealed class TileLayer : TileMapLayer
{
    public required Size Size { get; init; }
    public required IReadOnlyList<uint> TileIds { get; init; }

    public uint GetTileIdAt(ushort gridX, ushort gridY)
    {
        var index = gridX + gridY * Size.Width;
        return GetTileId(index);
    }

    // returns false if tile is blank
    public bool FindTileIdAt(ushort x, ushort y, out uint tileId)
    {
        var index = x + y * Size.Width;
        tileId = GetTileId(index);
        return !Tile.IsBlank(tileId);
    }

    // returns 'blank' if index is out of bounds
    private uint GetTileId(int index)
    {
        if (index >= 0 && index < TileIds.Count)
            return TileIds[index];
        return Tile.BlankTileId;
    }
}

public sealed class ObjectLayer : TileMapLayer
{
    public Color? Color { get; set; }
    public required DrawOrder DrawOrder { get; init; }
    public required IReadOnlyList<TileMapObject> Objects { get; init; }
}

public enum DrawOrder
{
    TopDown,
    Manual
}

public sealed class TileMapObject
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required Rectangle Bounds { get; init; }
}

public sealed class ImageLayer : TileMapLayer
{
    public Color? TransparentColor { get; init; }
    public required Texture2D Image { get; init; }
}

public sealed class TileMapProperty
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

public static class TileMapExtensions
{
    public static TileSet TileSetFor(this TileMap tileMap, int tileIdInTileSet)
        => tileMap.TileSets
            .Where(ts => tileIdInTileSet >= ts.FirstTileId && tileIdInTileSet <= ts.FirstTileId + ts.TileCount)
            .Single();

    public static Rectangle GetBoundsFor(this TileSet tileSet, int tileIdInTileSet)
    {
        // 0 is reserved for blank
        tileIdInTileSet--;
        int row = tileIdInTileSet % tileSet.TileColumns;
        int col = tileIdInTileSet / tileSet.TileColumns;

        return new Rectangle(row * tileSet.TileSize.Width, col * tileSet.TileSize.Height,
                             tileSet.TileSize.Width, tileSet.TileSize.Height);
    }
}
