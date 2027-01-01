using CyberMario.Levels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CyberMario.GameStates;

public class PlayState : GameState
{
    private readonly Level _level;

    public PlayState(GameContext context, string levelId) : base(context)
    {
        LevelData data = context.Levels.Load(levelId);
        _level = new Level(data, context.Texture, context.Input, context.Screen.TileSize);
    }

    public override void Update(GameTime gameTime)
    {
        _level.Update(gameTime);
    }

    public override void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _level.Draw(spriteBatch);
        spriteBatch.End();
    }
}
