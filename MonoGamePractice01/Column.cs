using System.ComponentModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FenerKacisi;

class Column : GameObject
{
    public float speed;
    public bool flipped;

    public Column(Texture2D texture, Vector2 position, Vector2 size, float speed, bool flipped)
        : base(texture, position, size, Color.White)
    {
        this.speed = speed;
        this.flipped = flipped;
    }
    public override void Update()
    {
        position.X -= speed;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        SpriteEffects effects = SpriteEffects.None;
        if (flipped)
        {
            effects = SpriteEffects.FlipVertically;
        }

        spriteBatch.Draw(texture, Rect, null, color, 0f, Vector2.Zero, effects, 0f);
    }

}