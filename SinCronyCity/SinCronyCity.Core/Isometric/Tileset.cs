using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SinCronyCity.Core.Isometric;

public sealed class TileSet
{
    public required string TiledVersion { get; init; }
    public required string Version { get; init; }
    public required string Name { get; init; }

    public required int TileCount { get; init; }
    public required int TileColumns { get; init; }
    public required Size TileSize { get; init; }
    public required Point TileOffset { get; init; }
    public required Size GridSize { get; init; }
    public Color? BackgroundColor { get; init; }
    public required RenderSize RenderSize { get; init; }
    public required FillMode FillMode { get; init; }
    public required TileSetOrientation Orientation { get; init; }
    public required ObjectAlignment ObjectAlignment { get; init; }
    public Transformation? Transformation { get; init; }
    public required Texture2D Image { get; init; }
    public required IReadOnlyList<TileMapProperty> Properties { get; init; }

    public int FirstTileId { get; internal set; }
}

public struct Transformation
{
    public bool PreferUntransformed { get; internal set; }
    public bool HorizontalFlip { get; internal set; }
    public bool VerticalFlip { get; internal set; }
    public bool Rotate { get; internal set; }
}

public enum RenderSize
{
    Tile,
    Grid
}

public enum FillMode
{
    Stretch,
    AspectRatio
}

public enum TileSetOrientation
{
    Orthogonal,
    Isometric
}

[Flags]
public enum ObjectAlignment
{
    Top = 0x01,
    Left = 0x02,
    Right = 0x04,
    Bottom = 0x08,
    Center = 0x0F,
    TopLeft = Top | Left,
    TopRight = Top | Right,
    BottomLeft = Bottom | Left,
    BottomRight = Bottom | Right,
}
