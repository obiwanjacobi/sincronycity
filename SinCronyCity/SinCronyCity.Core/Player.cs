using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Graphics;
using SinCronyCity.Core.Isometric;

namespace SinCronyCity.Core;

internal sealed class Player
{
    private Texture2DAtlas _playerAtlas;
    private SpriteSheet _spriteSheet;
    private AnimatedSprite _spriteSW;
    private AnimatedSprite _spriteSE;
    private AnimatedSprite _spriteNW;
    private AnimatedSprite _spriteNE;
    private AnimatedSprite _sprite;
    private Vector2 _moveVector;
    private Vector2 _scale = new Vector2(1, 1);

    public Vector2 Position { get; set; }

    public void LoadContent(ContentManager content)
    {
        var charTexture = content.Load<Texture2D>("naked_alien");
        _playerAtlas = Texture2DAtlas.Create("player", charTexture, 32, 44);
        _spriteSheet = new SpriteSheet("player", _playerAtlas);
        _spriteSheet.DefineAnimation("sw", builder => AddAnimationFrames(builder, 0));
        _spriteSheet.DefineAnimation("se", builder => AddAnimationFrames(builder, 6));
        _spriteSheet.DefineAnimation("nw", builder => AddAnimationFrames(builder, 3));
        _spriteSheet.DefineAnimation("ne", builder => AddAnimationFrames(builder, 9));

        static void AddAnimationFrames(SpriteSheetAnimationBuilder builder, int startRegionIndex)
        {
            var interval = TimeSpan.FromMilliseconds(100);

            builder.IsLooping(true);
            builder.AddFrame(startRegionIndex++, interval);
            builder.AddFrame(startRegionIndex++, interval);
            builder.AddFrame(startRegionIndex++, interval);
        }

        _spriteSW = new AnimatedSprite(_spriteSheet, "sw");
        _spriteSE = new AnimatedSprite(_spriteSheet, "se");
        _spriteNW = new AnimatedSprite(_spriteSheet, "nw");
        _spriteNE = new AnimatedSprite(_spriteSheet, "ne");
        _sprite = _spriteSW;
    }

    public void Move()
    {
        Position += _moveVector;
    }

    public void Update(GameTime gameTime)
    {
        _moveVector = MoveVector(gameTime);

        if (_moveVector != Vector2.Zero)
        {
            _spriteSW.Update(gameTime);
            _spriteSE.Update(gameTime);
            _spriteNW.Update(gameTime);
            _spriteNE.Update(gameTime);
        }
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 posOffset)
    {
        if (_moveVector != Vector2.Zero)
        {
            if (_moveVector.X > 0 && _moveVector.Y > 0)
                _sprite = _spriteSE;
            if (_moveVector.X < 0 && _moveVector.Y > 0)
                _sprite = _spriteSW;
            if (_moveVector.X > 0 && _moveVector.Y < 0)
                _sprite = _spriteNE;
            if (_moveVector.X < 0 && _moveVector.Y < 0)
                _sprite = _spriteNW;
        }

        var playerOffset = new Vector2(-14, -40) * _scale;
        var pos = new Iso(64, 64).WorldGridToScreen(Position) + posOffset;
        spriteBatch.Draw(_sprite, pos + playerOffset, 0, _scale);

        //spriteBatch.DrawCircle(pos, 4, 10, Color.White, 10);

        //var isoRect = Iso.WorldGridToScreenRectangle((int)Math.Floor(Position.X), (int)Math.Floor(Position.Y));
        //isoRect.Draw(spriteBatch, Vector2.Zero);
    }

    private Vector2 GetMovementDirection()
    {
        var movementDirection = Vector2.Zero;
        var state = Keyboard.GetState();

        if (state.IsKeyDown(Keys.Down))
            movementDirection += Vector2.UnitY;

        if (state.IsKeyDown(Keys.Up))
            movementDirection -= Vector2.UnitY;

        if (state.IsKeyDown(Keys.Left))
            movementDirection -= Vector2.UnitX;

        if (state.IsKeyDown(Keys.Right))
            movementDirection += Vector2.UnitX;

        // Normalize to prevent faster diagonal movement
        if (movementDirection != Vector2.Zero)
            movementDirection.Normalize();

        return movementDirection;
    }

    private Vector2 MoveVector(GameTime gameTime)
    {
        float speed = 2f;
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Vector2 movementDirection = GetMovementDirection();

        return speed * movementDirection * deltaTime;
    }
}
