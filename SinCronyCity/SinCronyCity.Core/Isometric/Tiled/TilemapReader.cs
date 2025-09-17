using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SinCronyCity.Core.Isometric.Tiled;

public sealed class TilemapReader : TiledReader
{
    public static Tilemap Read(Stream xmlStream,
        Func<string, Tileset> loadTileset,
        Func<string, Texture2D> loadImage)
    {
        ArgumentNullException.ThrowIfNull(xmlStream);
        ArgumentNullException.ThrowIfNull(loadTileset);
        ArgumentNullException.ThrowIfNull(loadImage);

        using var reader = new TilemapReader(xmlStream);
        return reader.ReadMap(loadTileset, loadImage);
    }

    private TilemapReader(Stream xmlStream)
        : base(xmlStream)
    { }

    private Tilemap ReadMap(Func<string, Tileset> loadTileset, Func<string, Texture2D> loadImage)
    {
        _reader.MoveToContent();
        ThrowIfElementIsNot("map");
        var tilemapAttrs = ReadAttributes();
        var tilesets = ReadTilesets(loadTileset);
        var layers = ReadLayers(loadImage);

        return new Tilemap()
        {
            Version = tilemapAttrs["version"],
            TiledVersion = tilemapAttrs["tiledversion"],
            TileSize = new Size(tilemapAttrs.ToInt("tilewidth"),
                                tilemapAttrs.ToInt("tileheight")),
            Size = new Size(tilemapAttrs.ToInt("width"),
                            tilemapAttrs.ToInt("height")),

            Orientation = ToOrientation(tilemapAttrs["orientation"]),
            RenderOrder = ToRenderOrder(tilemapAttrs["renderorder"]),
            BackgroundColor = Coerce.ToColor(tilemapAttrs.Try("backgroundcolor")),
            Layers = layers,
            Tilesets = tilesets,
        };
    }

    private List<Tileset> ReadTilesets(Func<string, Tileset> loadTileset)
    {
        List<Tileset> tilesets = [];

        var elementName = "";

        while (MoveToNextElement(elementName, "tileset"))
        {
            elementName = _reader.LocalName;

            var tilesetAttrs = ReadAttributes();
            var tileset = loadTileset(tilesetAttrs["source"]);
            tileset.FirstTileId = tilesetAttrs.ToInt("firstgid");
            tilesets.Add(tileset);
        }

        return tilesets;
    }

    private List<TilemapLayer> ReadLayers(Func<string, Texture2D> loadImage)
    {
        List<TilemapLayer> layers = [];

        var elementName = "";

        while (MoveToNextElement(elementName, "layer", "imagelayer", "objectgroup"))
        {
            elementName = _reader.LocalName;
            var layer = elementName switch
            {
                "layer" => ReadTileLayer(),
                "imagelayer" => ReadImageLayer(loadImage),
                "objectgroup" => (TilemapLayer)ReadObjectLayer(),
                _ => null
            };

            if (layer is not null)
                layers.Add(layer);
        }

        return layers;
    }

    private TileLayer ReadTileLayer()
    {
        ThrowIfElementIsNot("layer");
        var attrs = ReadAttributes();
        var properties = ReadProperties();
        if (!MoveToElement("data"))
            throw new XmlException("Expected <data> element not found.");

        var dataAttrs = ReadAttributes();
        var tileIds = ReadTileIds(dataAttrs["encoding"]);

        return new TileLayer
        {
            Id = attrs.ToInt("id"),
            Name = attrs["name"],
            Visible = attrs.TryToBool("visible", true),
            Size = new Size(attrs.ToInt("width"),
                            attrs.ToInt("height")),
            Offset = new Vector2(attrs.TryToFloat("offsetx"), attrs.TryToFloat("offsety")),
            Opacity = attrs.TryToFloat("opacity", 1),
            TintColor = Coerce.ToColor(attrs.Try("tintcolor")),
            TileIds = tileIds,
            Properties = properties,
        };
    }

    private List<uint> ReadTileIds(string dataEncoding)
    {
        _reader.MoveToContent();
        var dataContent = _reader.ReadElementContentAsString();

        return dataEncoding switch
        {
            "csv" => dataContent
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(uint.Parse)
                .ToList(),
            _ => new List<uint>()
        };
    }

    private ImageLayer ReadImageLayer(Func<string, Texture2D> loadImage)
    {
        var attrs = ReadAttributes();
        if (!MoveToElement("image"))
            throw new XmlException("Expected  <image> element not found.");
        var imgAttrs = ReadAttributes();
        var image = loadImage(imgAttrs["source"]);
        var properties = ReadProperties();

        return new ImageLayer
        {
            Id = attrs.ToInt("id"),
            Name = attrs["name"],
            Visible = attrs.TryToBool("visible", true),
            Offset = new Vector2(attrs.TryToFloat("offsetx"), attrs.TryToFloat("offsety")),
            Opacity = attrs.TryToFloat("opacity", 1),
            TintColor = Coerce.ToColor(attrs.Try("tintcolor")),
            TransparentColor = Coerce.ToColor(imgAttrs.Try("trans")),
            Image = image,
            Properties = properties,
        };
    }

    private ObjectLayer ReadObjectLayer()
    {
        var attrs = ReadAttributes();
        var properties = ReadProperties();
        var objects = ReadObjects();

        return new ObjectLayer
        {
            Id = attrs.ToInt("id"),
            Name = attrs["name"],
            Offset = new Vector2(attrs.TryToFloat("offsetx"), attrs.TryToFloat("offsety")),
            Opacity = attrs.TryToFloat("opacity", 1),
            Visible = attrs.TryToBool("visible", true),
            DrawOrder = ToDrawOrder(attrs.Try("draworder")),
            Objects = objects,
            Properties = properties,
        };
    }

    private static DrawOrder ToDrawOrder(string drawOrder)
        => drawOrder switch
        {
            "index" => DrawOrder.Manual,
            _ => DrawOrder.TopDown,
        };

    private List<TilemapObject> ReadObjects()
    {
        var objects = new List<TilemapObject>();

        var elementName = "";

        while (MoveToNextElement(elementName, "object"))
        {
            elementName = _reader.LocalName;

            var attrs = ReadAttributes();
            var obj = new TilemapObject
            {
                Id = attrs.ToInt("id"),
                Name = attrs.Try("name"),
                Bounds = new Rectangle(
                    attrs.ToInt("x"),
                    attrs.ToInt("y"),
                    attrs.TryToInt("width"),
                    attrs.TryToInt("height")
                )
            };

            objects.Add(obj);
        }

        return objects;
    }

    private static RenderOrder ToRenderOrder(string renderOrder)
        => renderOrder switch
        {
            "right-down" => RenderOrder.RightDown,
            "right-up" => RenderOrder.RightUp,
            "left-down" => RenderOrder.LeftDown,
            "left-up" => RenderOrder.LeftUp,
            _ => throw new NotImplementedException($"Tilemap RenderOrder of '{renderOrder}' is not implemented.")
        };

    private static TilemapOrientation ToOrientation(string orientation)
        => orientation switch
        {
            "orthogonal" => TilemapOrientation.Orthogonal,
            "isometric" => TilemapOrientation.Isometric,
            "staggered" => TilemapOrientation.IsometricStaggered,
            "hexagonal" => TilemapOrientation.HexagonalStaggered,
            _ => throw new NotImplementedException($"Tilemap Orientation '{orientation}' is not implemented.")
        };
}
