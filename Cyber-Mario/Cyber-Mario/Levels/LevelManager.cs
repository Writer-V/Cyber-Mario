using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Xna.Framework;

namespace CyberMario.Levels;

public class LevelManager
{
    private const string FileExtension = ".json";
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        IncludeFields = true,
        WriteIndented = true
    };
    private readonly string _directory;

    public LevelManager(string directory)
    {
        _directory = directory;
        Directory.CreateDirectory(_directory);
    }

    public IReadOnlyList<string> ListLevels() =>
        Directory.GetFiles(_directory, "*" + FileExtension)
            .Select(Path.GetFileNameWithoutExtension)
            .OfType<string>()
            .Order()
            .ToList();

    public LevelData Load(string levelId)
    {
        string json = File.ReadAllText(GetPath(levelId));
        LevelData data = JsonSerializer.Deserialize<LevelData>(json, _jsonOptions)
            ?? throw new InvalidDataException($"Level '{levelId}' is empty.");
        Validate(data, levelId);
        return data;
    }

    public void Save(string levelId, LevelData data)
    {
        Validate(data, levelId);
        File.WriteAllText(GetPath(levelId), JsonSerializer.Serialize(data, _jsonOptions));
    }

    private string GetPath(string levelId) => Path.Combine(_directory, levelId + FileExtension);

    private static void Validate(LevelData data, string levelId)
    {
        if (data.SizeX <= 0 || data.SizeY <= 0)
            throw new InvalidDataException($"Level '{levelId}' has an invalid size {data.SizeX}x{data.SizeY}.");
        if (data.Tiles.Length != data.SizeX * data.SizeY)
            throw new InvalidDataException(
                $"Level '{levelId}' has {data.Tiles.Length} tiles, expected {data.SizeX * data.SizeY}.");
        ValidateInside(data, levelId, "playerStart", data.PlayerStart);
        ValidateInside(data, levelId, "goal", data.Goal);
        foreach (EntityData entity in data.Entities)
            ValidateInside(data, levelId, $"entity '{entity.Type}'", entity.Position);
    }

    private static void ValidateInside(LevelData data, string levelId, string what, Point tile)
    {
        if (tile.X < 0 || tile.Y < 0 || tile.X >= data.SizeX || tile.Y >= data.SizeY)
            throw new InvalidDataException($"Level '{levelId}': {what} at ({tile.X}, {tile.Y}) is outside the level.");
    }
}
