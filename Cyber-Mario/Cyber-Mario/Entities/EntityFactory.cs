using System.IO;
using CyberMario.Graphics;
using CyberMario.Input;
using CyberMario.Levels;
using Microsoft.Xna.Framework;

namespace CyberMario.Entities;

public class EntityFactory
{
    private readonly TextureManager _textures;
    private readonly PlayerInputs _input;
    private readonly int _tileSize;

    public EntityFactory(TextureManager textures, PlayerInputs input, int tileSize)
    {
        _textures = textures;
        _input = input;
        _tileSize = tileSize;
    }

    private AnimationSet CreatePlayerAnimations(TextureManager textures) => 
        new AnimationSet(textures.Get("player/player"), 48, 48, false, AnimSequenceType.IdleRight,
                (AnimSequenceType.IdleRight,  new(0, 0),   4, 12, true, new(13, 47)),
                (AnimSequenceType.MoveRight,  new(0, 48),  6, 12, true, new(13, 47)),
                (AnimSequenceType.JumpRight,  new(0, 96),  4, 12, false, new(13, 47)),
                (AnimSequenceType.HitRight,   new(0, 144), 2, 12, true, new(13, 47)),
                (AnimSequenceType.DeathRight, new(0, 192), 6, 12, false, new(13, 47)));
    
    private AnimationSet CreateEnemyAnimations(TextureManager textures, EntityType enemyType) =>  // Should take enemy typ as an argument and use a switch.
        new AnimationSet(textures.Get("enemies/robot1"), 96, 96, false, AnimSequenceType.IdleRight,
                (AnimSequenceType.IdleRight,  new(0, 0),   4, 12, true, new(27, 95)),
                (AnimSequenceType.MoveRight,  new(0, 96),  6, 12, true, new(27, 95)),
                (AnimSequenceType.MeleeRight, new(0, 192), 6, 12, true, new(27, 95)),
                (AnimSequenceType.HitRight,   new(0, 384), 2, 12, true, new(27, 95)),
                (AnimSequenceType.DeathRight, new(0, 480), 6, 12, false, new(27, 95) ));

    public Player CreatePlayer(Point tile) => Place(new Player(CreatePlayerAnimations(_textures), _input), tile);

    public Goal CreateGoal(Point tile) => Place(new Goal(_textures), tile);

    public GameObject Create(EntityData data)
    {
        GameObject entity = data.Type switch
        {
            EntityType.Robot => new Enemy(data.Type, CreateEnemyAnimations(_textures, data.Type)),
            _ => throw new InvalidDataException($"Unknown entity type '{data.Type}'.")
        };
        return Place(entity, data.Position);
    }

    private T Place<T>(T entity, Point tile) where T : GameObject
    {
        entity.PlaceOnTile(tile, _tileSize);
        return entity;
    }
}
