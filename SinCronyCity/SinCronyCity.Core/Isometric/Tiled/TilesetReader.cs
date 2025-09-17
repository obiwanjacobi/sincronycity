using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace SinCronyCity.Core.Isometric.Tiled;

public sealed class TilesetReader : TiledReader
{
    public static Tileset Read(Stream xmlStream, Func<string, Texture2D> loadImage)
    {
        ArgumentNullException.ThrowIfNull(xmlStream);
        ArgumentNullException.ThrowIfNull(loadImage);

        using var reader = new TilesetReader(xmlStream);
        return reader.ReadTileset(loadImage);
    }

    private TilesetReader(Stream xmlStream)
        : base(xmlStream)
    { }

    private Tileset ReadTileset(Func<string, Texture2D> loadImage)
    {
        _reader.MoveToContent();
        ThrowIfElementIsNot("tileset");
        var tilesetAttrs = ReadAttributes();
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

        var tilesetImage = loadImage(imageAttrs["source"]);

        var orientation = ToOrientation(gridAttrs.Try("orientation"));

        return new Tileset()
        {
            TiledVersion = tilesetAttrs["tiledversion"],
            Version = tilesetAttrs["version"],
            Name = tilesetAttrs["name"],
            TileCount = tilesetAttrs.ToInt("tilecount"),
            TileColumns = tilesetAttrs.ToInt("columns"),
            TileSize = new Size(tilesetAttrs.ToInt("tilewidth"),
                                tilesetAttrs.ToInt("tileheight")),
            TileOffset = new Point(offsetAttrs.TryToInt("x"),
                                   offsetAttrs.TryToInt("y")),
            BackgroundColor = Coerce.ToColor(tilesetAttrs.Try("backgroundcolor")),
            RenderSize = ToRenderSize(tilesetAttrs.Try("tilerendersize")),
            FillMode = ToFillMode(tilesetAttrs.Try("fillmode")),
            Orientation = orientation,
            ObjectAlignment = ToObjectAlignment(tilesetAttrs.Try("objectalignment"), orientation == TilesetOrientation.Isometric),
            GridSize = new Size(gridAttrs.ToInt("width"),
                                gridAttrs.ToInt("height")),
            Transformation = ToTransformation(transAttrs),
            Image = tilesetImage,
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

    private static TilesetOrientation ToOrientation(string attrValue)
        => attrValue switch
        {
            "isometric" => TilesetOrientation.Isometric,
            _ => TilesetOrientation.Orthogonal,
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
