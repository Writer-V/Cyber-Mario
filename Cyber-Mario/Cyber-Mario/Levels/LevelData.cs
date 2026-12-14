using System.Collections.Generic;
using CyberMario.Entities;

namespace CyberMario.Levels;

public class LevelData
{
    public string Name { get; set; } = "";
    public int SizeX { get; set; }
    public int SizeY { get; set; }
    public TileType[] Tiles { get; set; } = [];
    public TilePoint PlayerStart { get; set; } = new();
    public TilePoint Goal { get; set; } = new();
    public List<EntityData> Entities { get; set; } = [];
}

public class TilePoint
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class EntityData
{
    public EntityType Type { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
}
