using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BatysEscape;

// Pair of top and bottom columns forming a vertical gate with a passable gap.
class ColumnPair
{
    public Column top;
    public Column bottom;
    public bool scored; // Prevents awarding more than one point per gate
    public const int Width = 70;

    public ColumnPair(Texture2D texture, float x, int gapY, int gapSize, int screenHeight, float speed)
    {
        // Top column spans from the top edge down to the start of the gap
        top = new Column(texture, new Vector2(x, 0), new Vector2(Width, gapY), speed, true);
        
        // Bottom column spans from the end of the gap down to the bottom edge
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

    // Returns true if the bat's hitbox collides with either column.
    public bool Hits(Bat bat)
    {
        return bat.Hitbox.Intersects(top.Rect) || bat.Hitbox.Intersects(bottom.Rect);
    }

    // Returns true once the column pair has scrolled completely past the left edge.
    public bool IsOffScreen()
    {
        return top.position.X + Width < 0;
    }
}