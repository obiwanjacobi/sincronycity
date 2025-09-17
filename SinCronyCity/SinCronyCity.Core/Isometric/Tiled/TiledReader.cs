using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.Xna.Framework;

namespace SinCronyCity.Core.Isometric.Tiled;

public abstract class TiledReader : IDisposable
{
    internal readonly XmlReader _reader;
    internal TiledReader(Stream xmlStream)
    {
        _reader = XmlReader.Create(xmlStream);
    }

    internal Attributes ReadAttributes()
    {
        var attrs = new Attributes();

        if (_reader.MoveToFirstAttribute())
        {
            do
            {
                attrs.Add(_reader.LocalName, _reader.Value);

            } while (_reader.MoveToNextAttribute());
        }

        return attrs;
    }

    internal List<TileMapProperty> ReadProperties()
    {
        if (!MoveToElement("properties")) return [];
        _reader.Read(); // advance

        var properties = new List<TileMapProperty>();

        var elementName = "";

        while (MoveToNextElement(elementName, "property"))
        {
            elementName = _reader.LocalName;

            var attrs = ReadAttributes();
            var prop = new TileMapProperty
            {
                Name = attrs["name"],
                Type = ToPropertyDataType(attrs["type"]),
                Value = attrs["value"]
            };

            properties.Add(prop);
        }

        MovePastElementEnd("properties");
        return properties;
    }

    private static PropertyDataType ToPropertyDataType(string dataType)
        => dataType switch
        {
            "bool" => PropertyDataType.Boolean,
            "color" => PropertyDataType.Color,
            "float" => PropertyDataType.Float,
            "file" => PropertyDataType.File,
            "int" => PropertyDataType.Integer,
            _ => PropertyDataType.String,
        };

    internal bool MoveToElement(params string[] elementNames)
    {
        while (_reader.NodeType != XmlNodeType.Element)
        {
            _reader.Read();
        }
        return elementNames.Contains(_reader.LocalName);
    }

    internal bool MovePastElementEnd(params string[] elementNames)
    {
        while (_reader.NodeType != XmlNodeType.EndElement)
        {
            _reader.Read();
        }

        if (elementNames.Contains(_reader.LocalName))
        {
            _reader.Read();
            return true;
        }

        return false;
    }

    internal bool MoveToNextElement(string lastElementName, params string[] elementNames)
    {
        if (!string.IsNullOrEmpty(lastElementName))
        {
            // find the end of the last element
            while (_reader.NodeType != XmlNodeType.EndElement
                && _reader.NodeType != XmlNodeType.Element)
            {
                _reader.Read();
            }
            if (_reader.LocalName != lastElementName)
                return false;
        }

        while (_reader.NodeType != XmlNodeType.Element)
        {
            _reader.Read();

            if (_reader.NodeType == XmlNodeType.EndElement)
                return false;
        }

        return elementNames.Contains(_reader.LocalName);
    }

    internal void ThrowIfElementIsNot(string elementName)
    {
        if (_reader.LocalName != elementName)
            throw new XmlException($"Expected element '{elementName}', but found '{_reader.LocalName}'.");
    }

    void IDisposable.Dispose()
    {
        _reader.Dispose();
    }
}

internal class Attributes : Dictionary<string, string>
{
    public string Try(string name, string defaultValue = "")
        => TryGetValue(name, out var value) ? value : defaultValue;

    public bool ToBool(string name)
        => Coerce.ToBool(this[name]);

    public bool TryToBool(string name, bool defaultValue = false)
        => Coerce.TryToBool(Try(name), defaultValue);

    public int ToInt(string name)
        => Coerce.ToInt32(this[name]);

    public int TryToInt(string name, int defaultValue = 0)
        => Coerce.TryToInt32(Try(name), defaultValue);

    public float TryToFloat(string name, float defaultValue = 0)
        => Coerce.TryToFloat(Try(name), defaultValue);
}

internal static class Coerce
{
    internal static bool ToBool(string value)
        => value != "0";

    internal static bool TryToBool(string value, bool defaulValue = false)
        => string.IsNullOrEmpty(value) ? defaulValue : ToBool(value);

    internal static int ToInt32(string value)
        => int.Parse(value);

    internal static int TryToInt32(string stringValue, int defaultValue = 0)
        => int.TryParse(stringValue, out int value) ? value : defaultValue;

    internal static float TryToFloat(string stringValue, float defaultValue = 0)
        => float.TryParse(stringValue, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? value : defaultValue;

    internal static Color? ToColor(string colorValue)
    {
        if (string.IsNullOrEmpty(colorValue)) return null;

        // chop off leading '#'
        if (colorValue[0] == '#') colorValue = colorValue[1..];

        var colVal = uint.Parse(colorValue, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return new Color(colVal);
    }
}