using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Graphics;

namespace SinCronyCity.Core.Isometric.Tiled;

public sealed class TilemapLoader
{
    private readonly string _contentRoot;
    private readonly GraphicsDevice _graphicDevice;
    private readonly Dictionary<string, Tileset> _tilesets = [];
    private readonly Dictionary<string, Tilemap> _tilemaps = [];
    private readonly Dictionary<string, Texture2D> _images = [];

    public TilemapLoader(GraphicsDevice graphicDevice, string contentRootFolder)
    {
        _graphicDevice = graphicDevice;
        _contentRoot = contentRootFolder;
    }

    private string _subFolder = string.Empty;

    public Tilemap LoadTilemap(string path)
    {
        if (_tilemaps.TryGetValue(path, out var tilemap)) return tilemap;

        _subFolder = Path.GetDirectoryName(path);

        using var stream = OpenStream(path);
        tilemap = TilemapReader.Read(stream, LoadTileset, LoadImage);
        _tilemaps.Add(path, tilemap);
        return tilemap;
    }

    public Tileset LoadTileset(string path)
    {
        if (_tilesets.TryGetValue(path, out Tileset tileset)) return tileset;

        using var stream = OpenStream(Path.Combine(_subFolder, path));
        tileset = TilesetReader.Read(stream, LoadImage);
        _tilesets.Add(path, tileset);
        return tileset;
    }

    private Texture2D LoadImage(string path)
    {
        if (_images.TryGetValue(path, out var image)) return image;

        image = Texture2D.FromFile(_graphicDevice, Path.Combine(_contentRoot, _subFolder, path));
        _images.Add(path, image);
        return image;
    }

    private Stream OpenStream(string path)
        => File.OpenRead(Path.Combine(_contentRoot, path));
}
