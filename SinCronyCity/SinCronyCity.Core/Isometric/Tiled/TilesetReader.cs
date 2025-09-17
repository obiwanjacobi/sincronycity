using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace SinCronyCity.Core.Isometric.Tiled;

public sealed class TileSetReader : TiledReader
{
    public static TileSet Read(Stream xmlStream, Func<string, Texture2D> loadImage)
    {
        ArgumentNullException.ThrowIfNull(xmlStream);
        ArgumentNullException.ThrowIfNull(loadImage);

        using var reader = new TileSetReader(xmlStream);
        return reader.ReadTileset(loadImage);
    }

    private TileSetReader(Stream xmlStream)
        : base(xmlStream)
    { }

    private TileSet ReadTileset(Func<string, Texture2D> loadImage)
    {
        _reader.MoveToContent();
        ThrowIfElementIsNot("tileset");
        var tileSetAttrs = ReadAttributes();
        var offsetAttrs = ReadTileOffset();
        var gridAttrs = ReadGrid();
        var transAttrs = ReadTransformations();
        var properties = ReadProperties();
        var imageAttrs = ReadImage();

        // ensure GridSize is filled
        if (gridAttrs.Count == 0)
        {
            gridAttrs["width"] = imageAttrs["width"];
            gridAttrs["height"] = imageAttrs["height"];
        }

        var tileSetImage = loadImage(imageAttrs["source"]);

        var orientation = ToOrientation(gridAttrs.Try("orientation"));

        return new TileSet()
        {
            TiledVersion = tileSetAttrs["tiledversion"],
            Version = tileSetAttrs["version"],
            Name = tileSetAttrs["name"],
            TileCount = tileSetAttrs.ToInt("tilecount"),
            TileColumns = tileSetAttrs.ToInt("columns"),
            TileSize = new Size(tileSetAttrs.ToInt("tilewidth"),
                                tileSetAttrs.ToInt("tileheight")),
            TileOffset = new Point(offsetAttrs.TryToInt("x"),
                                   offsetAttrs.TryToInt("y")),
            BackgroundColor = Coerce.ToColor(tileSetAttrs.Try("backgroundcolor")),
            RenderSize = ToRenderSize(tileSetAttrs.Try("tilerendersize")),
            FillMode = ToFillMode(tileSetAttrs.Try("fillmode")),
            Orientation = orientation,
            ObjectAlignment = ToObjectAlignment(tileSetAttrs.Try("objectalignment"), orientation == TileSetOrientation.Isometric),
            GridSize = new Size(gridAttrs.ToInt("width"),
                                gridAttrs.ToInt("height")),
            Transformation = ToTransformation(transAttrs),
            Image = tileSetImage,
            Properties = properties,
        };
    }

    private Attributes ReadImage()
        => ReadAttributes("image");

    private Attributes ReadGrid()
        => ReadAttributes("grid");

    private Attributes ReadTileOffset()
        => ReadAttributes("tileoffset");

    private Attributes ReadTransformations()
        => ReadAttributes("transformations");

    private Attributes ReadAttributes(string elementName)
    {
        if (MoveToElement(elementName))
            return ReadAttributes();
        return [];
    }

    private static Transformation? ToTransformation(Attributes transAttrs)
    {
        if (transAttrs.Count == 0) return null;

        return new Transformation
        {
            PreferUntransformed = transAttrs.ToBool("preferuntransformed"),
            HorizontalFlip = transAttrs.ToBool("hflip"),
            VerticalFlip = transAttrs.ToBool("vflip"),
            Rotate = transAttrs.ToBool("rotate"),
        };
    }

    private static ObjectAlignment ToObjectAlignment(string alignment, bool isIsometric)
        => alignment switch
        {
            "top" => ObjectAlignment.Top,
            "left" => ObjectAlignment.Left,
            "bottom" => ObjectAlignment.Bottom,
            "right" => ObjectAlignment.Right,
            "center" => ObjectAlignment.Center,
            "topleft" => ObjectAlignment.TopLeft,
            "topright" => ObjectAlignment.TopRight,
            "bottomleft" => ObjectAlignment.BottomLeft,
            "bottomright" => ObjectAlignment.BottomRight,
            _ => isIsometric ? ObjectAlignment.Bottom : ObjectAlignment.BottomLeft,
        };

    private static TileSetOrientation ToOrientation(string attrValue)
        => attrValue switch
        {
            "isometric" => TileSetOrientation.Isometric,
            _ => TileSetOrientation.Orthogonal,
        };

    private static FillMode ToFillMode(string attrValue)
        => attrValue switch
        {
            "preserve-aspect-fit" => FillMode.AspectRatio,
            _ => FillMode.Stretch
        };

    private static RenderSize ToRenderSize(string attrValue)
        => attrValue switch
        {
            "grid" => RenderSize.Grid,
            _ => RenderSize.Tile
        };
}
