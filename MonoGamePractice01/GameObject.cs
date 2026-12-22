using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BatysEscape;

// Base class for all drawable and updatable game entities.
abstract class GameObject
{
    public Vector2 position;
    public Vector2 size;
    public Texture2D texture;
    public Color color;

    public GameObject(Texture2D texture, Vector2 position, Vector2 size, Color color)
    {
        this.texture = texture;
        this.position = position;
        this.size = size;
        this.color = color;
    }

    // Bounding rectangle used for rendering and collision checks.
    public Rectangle Rect
    {
        get { return new Rectangle((int)position.X, (int)position.Y, (int)size.X, (int)size.Y); }
    }

    public virtual void Update()
    {
        
    }
    public virtual void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(texture, Rect, color);
    }
}
