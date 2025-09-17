using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Graphics;

namespace SinCronyCity.Core.Isometric.Tiled;

public sealed class TileMapLoader
{
    private readonly string _contentRoot;
    private readonly GraphicsDevice _graphicDevice;
    private readonly Dictionary<string, TileSet> _tileSets = [];
    private readonly Dictionary<string, TileMap> _tileMaps = [];
    private readonly Dictionary<string, Texture2D> _images = [];

    public TileMapLoader(GraphicsDevice graphicDevice, string contentRootFolder)
    {
        _graphicDevice = graphicDevice;
        _contentRoot = contentRootFolder;
    }

    private string _subFolder = string.Empty;

    public TileMap LoadTileMap(string path)
    {
        if (_tileMaps.TryGetValue(path, out var tileMap)) return tileMap;

        _subFolder = Path.GetDirectoryName(path);

        using var stream = OpenStream(path);
        tileMap = TileMapReader.Read(stream, LoadTileSet, LoadImage);
        _tileMaps.Add(path, tileMap);
        return tileMap;
    }

    public TileSet LoadTileSet(string path)
    {
        if (_tileSets.TryGetValue(path, out TileSet tileSet)) return tileSet;

        using var stream = OpenStream(Path.Combine(_subFolder, path));
        tileSet = TileSetReader.Read(stream, LoadImage);
        _tileSets.Add(path, tileSet);
        return tileSet;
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
