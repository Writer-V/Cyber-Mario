using System.Collections.Generic;
using CyberMario.Entities;
using CyberMario.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Levels;

public class Level
{
    private readonly TileMap _tileMap;
    private readonly Player _player;
    private readonly Goal _goal;
    private readonly List<GameObject> _objects = new();

    public Level(LevelData data, TextureManager textures, int tileSize)
    {
        EntityFactory factory = new(textures, tileSize);
        _tileMap = new TileMap(data, textures, tileSize);
        _goal = factory.CreateGoal(data.Goal);
        _player = factory.CreatePlayer(data.PlayerStart);

        _objects.Add(_goal);
        foreach (EntityData entity in data.Entities)
            _objects.Add(factory.Create(entity));
        _objects.Add(_player);
    }

    public void Update(GameTime gameTime)
    {
        foreach (GameObject gameObject in _objects)
            gameObject.Update(gameTime);
        _objects.RemoveAll(gameObject => gameObject.IsRemoved);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _tileMap.Draw(spriteBatch);
        foreach (GameObject gameObject in _objects)
            gameObject.Draw(spriteBatch);
    }
}
