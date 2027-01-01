using System.Collections.Generic;
using CyberMario.Entities;
using CyberMario.Graphics;
using CyberMario.Input;
using CyberMario.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.Levels;

public class Level
{
    public string LevelId {get;}
    private readonly MapLayout _layout;
    private readonly TileMap _tileMap;
    private readonly CollisionHandler _collisions;
    private readonly Player _player;
    private readonly Goal _goal;
    private readonly List<GameObject> _objects = new();

    public Level(LevelData data, TextureManager textures, PlayerInputs input, int tileSize)
    {
        EntityFactory factory = new(textures, input, tileSize);
        LevelId = data.Name;
        _layout = new MapLayout(data, tileSize);
        _tileMap = new TileMap(textures.Get("tiles/Tiles"), 16, (TileType.Solid, new(3, 4)));
        _collisions = new CollisionHandler(_layout);
        _goal = factory.CreateGoal(data.Goal);
        _player = factory.CreatePlayer(data.PlayerStart);

        _objects.Add(_goal);
        foreach (EntityData entity in data.Entities)
            _objects.Add(factory.Create(entity));
        _objects.Add(_player);
    }

    public void Update(GameTime gameTime)
    {
        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        foreach (GameObject gameObject in _objects)
        {
            gameObject.Update(gameTime);
            if (gameObject is Actor actor)
                _collisions.Move(actor, elapsed);
        }
        _objects.RemoveAll(gameObject => gameObject.IsRemoved);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _layout.Draw(spriteBatch, _tileMap);
        foreach (GameObject gameObject in _objects)
            gameObject.Draw(spriteBatch);
    }
}
