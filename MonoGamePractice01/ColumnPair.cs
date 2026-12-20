using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FenerKacisi;

class ColumnPair
{
    public Column top;
    public Column bottom;
    public bool scored;
    public const int Width = 70;

    public ColumnPair(Texture2D texture, float x, int gapY, int gapSize, int screenHeight, float speed)
    {
        top = new Column(texture, new Vector2(x, 0), new Vector2(Width, gapY), speed, true);
        
        int bottomY = gapY + gapSize;

        bottom = new Column(texture, new Vector2(x, bottomY), new Vector2(Width, screenHeight - bottomY), speed, false);

        scored = false;
    }

    public void Update()
    {
        top.Update();
        bottom.Update();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        top.Draw(spriteBatch);
        bottom.Draw(spriteBatch);
    }

    public bool Hits(Fener fener)
    {
        return fener.Hitbox.Intersects(top.Rect) || fener.Hitbox.Intersects(bottom.Rect);
    }

    public bool IsOffScreen()
    {
        return top.position.X + Width < 0;
    }
}