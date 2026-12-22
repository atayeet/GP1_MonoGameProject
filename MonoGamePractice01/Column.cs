using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BatysEscape;
// Single scrolling obstacle column (either top or bottom).
class Column : GameObject
{
    public float speed;
    public bool flipped; // True for top columns that hang upside down

    public Column(Texture2D texture, Vector2 position, Vector2 size, float speed, bool flipped)
        : base(texture, position, size, Color.White)
    {
        this.speed = speed;
        this.flipped = flipped;
    }

    // Moves the column horizontally from right to left.
    public override void Update()
    {
        position.X -= speed;
    }

    // Splits the texture into a fixed-proportion cap and a stretchable body
    // so columns of any height render without distorting the cap.
    public override void Draw(SpriteBatch spriteBatch)
    {
        int capSourceHeight = texture.Height / 3;
        int bodySourceHeight = texture.Height - capSourceHeight;

        Rectangle capSource = new Rectangle(0, 0, texture.Width, capSourceHeight);
        Rectangle bodySource = new Rectangle(0, capSourceHeight, texture.Width, bodySourceHeight);

        float scale = size.X / texture.Width;
        int capDrawHeight = Math.Min((int)(capSourceHeight * scale), Rect.Height);
        int bodyDrawHeight = Rect.Height - capDrawHeight;

        if (!flipped)
        {
            // Bottom column: cap at the top, body extending downward
            Rectangle capDest = new Rectangle(Rect.X, Rect.Y, Rect.Width, capDrawHeight);
            Rectangle bodyDest = new Rectangle(Rect.X, Rect.Y + capDrawHeight, Rect.Width, bodyDrawHeight);

            spriteBatch.Draw(texture, bodyDest, bodySource, color);
            spriteBatch.Draw(texture, capDest, capSource, color);
        }
        else
        {
            // Top column: body at the top, vertically flipped cap at the bottom edge
            Rectangle bodyDest = new Rectangle(Rect.X, Rect.Y, Rect.Width, bodyDrawHeight);
            Rectangle capDest = new Rectangle(Rect.X, Rect.Bottom - capDrawHeight, Rect.Width, capDrawHeight);

            spriteBatch.Draw(texture, bodyDest, bodySource, color, 0f, Vector2.Zero, SpriteEffects.FlipVertically, 0f);
            spriteBatch.Draw(texture, capDest, capSource, color, 0f, Vector2.Zero, SpriteEffects.FlipVertically, 0f);
        }
    }
}