using System.Collections.Generic;
using System.Text.Json.Serialization;
using CyberMario.Entities;
using Microsoft.Xna.Framework;

namespace CyberMario.Levels;

public class LevelData
{
    public string Name { get; set; } = "";
    public int SizeX { get; set; }
    public int SizeY { get; set; }
    public TileType[] Tiles { get; set; } = [];
    public Point PlayerStart { get; set; }
    public Point Goal { get; set; }
    public List<EntityData> Entities { get; set; } = [];
}

public class EntityData
{
    [JsonConverter(typeof(JsonStringEnumConverter<EntityType>))]
    public EntityType Type { get; set; }
    public Point Position { get; set; }
}
