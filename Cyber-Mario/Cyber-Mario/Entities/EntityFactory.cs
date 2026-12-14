using System.IO;
using CyberMario.Graphics;
using CyberMario.Levels;
using Microsoft.Xna.Framework;

namespace CyberMario.Entities;

public class EntityFactory
{
    private readonly TextureManager _textures;
    private readonly int _tileSize;

    public EntityFactory(TextureManager textures, int tileSize)
    {
        _textures = textures;
        _tileSize = tileSize;
    }

    private AnimationSet CreatePlayerAnimations(TextureManager textures) => 
        new AnimationSet(textures.Get("player/player"), 48, 48, false, AnimSequenceType.IdleRight,
                (AnimSequenceType.IdleRight,  new(0, 0),   4, 12, true, new(13, 47)),
                (AnimSequenceType.MoveRight,  new(0, 48),  6, 12, true, new(13, 47)),
                (AnimSequenceType.JumpRight,  new(0, 96),  4, 12, true, new(13, 47)),
                (AnimSequenceType.HitRight,   new(0, 144), 4, 12, true, new(13, 47)),
                (AnimSequenceType.DeathRight, new(0, 192), 6, 12, true, new(13, 47)));
    
    private AnimationSet CreateEnemyAnimations(TextureManager textures, EntityType enemyType) =>  // Should take enemy typ as an argument and use a switch.
        new AnimationSet(textures.Get("enemies/robot1"), 96, 96, false, AnimSequenceType.IdleRight,
                (AnimSequenceType.IdleRight,  new(0, 0),   4, 12, true, new(13, 47)),
                (AnimSequenceType.MoveRight,  new(0, 96),  6, 12, true, new(13, 47)),
                (AnimSequenceType.MeleeRight,new(0, 192), 4, 12, true, new(13, 47)),
                (AnimSequenceType.HitRight,   new(0, 384), 4, 12, true, new(13, 47)),
                (AnimSequenceType.DeathRight, new(0, 480), 6, 12, true, new(13, 47) ));

    public Player CreatePlayer(TilePoint tile) => Place(new Player(CreatePlayerAnimations(_textures)), tile.X, tile.Y);

    public Goal CreateGoal(TilePoint tile) => Place(new Goal(_textures), tile.X, tile.Y);

    public GameObject Create(EntityData data)
    {
        GameObject entity = data.Type switch
        {
            EntityType.Robot => new Enemy(_textures, CreateEnemyAnimations(_textures, EntityType.Robot)),
            _ => throw new InvalidDataException($"Unknown entity type '{data.Type}'.")
        };
        return Place(entity, data.X, data.Y);
    }

    private T Place<T>(T entity, int x, int y) where T : GameObject
    {
        entity.PlaceOnTile(new Point(x, y), _tileSize);
        return entity;
    }
}
