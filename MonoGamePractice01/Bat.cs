using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BatysEscape;

// Player-controlled bat with gravity physics and sprite-sheet wing animation.
class Bat : GameObject
{
    // Vertical physics parameters
    public float velocity;              
    public float gravity = 0.4f;        
    public float flapPower = -7.5f;     // Upward velocity impulse applied on flap
    public float maxFallSpeed = 10f;    // Terminal fall speed

    // Sprite-sheet animation settings
    public const int FrameCount = 3;    
    const int GlideFrame = 1;           // Default frame shown while gliding (not flapping)
    static readonly int[] FlapSequence = { 0, 2, 1 }; // Frame order for one flap cycle

    int frame = GlideFrame;            
    int frameTimer = 0;                 
    int framesPerImage = 4;             
    int idleFramesPerImage = 8;         
    bool isFlapping = false;            
    int flapStep = 0;

    public Bat(Texture2D texture, Vector2 position)
        : base(texture, position, new Vector2(48, 48), Color.White)
    {
        velocity = 0f;
    }

    // Shrunk collision box for fairer, more forgiving hit detection.
    public Rectangle Hitbox
    {
        get
        {
            Rectangle r = Rect;
            r.Inflate(-8, -8);
            return r;
        }
    }

    // Applies an upward impulse and restarts the flap animation cycle.
    public void Flap()
    {
        velocity = flapPower;
        isFlapping = true;
        flapStep = 0;
        frameTimer = 0;
        frame = FlapSequence[0];
    }

    // Stops flapping and resets to the glide frame (similar on Game Over).
    public void StopFlap()
    {
        isFlapping = false;
        frameTimer = 0;
        frame = GlideFrame;
    }

    // Applies gravity, clamps fall speed, and updates vertical position.
    public override void Update()
    {
        velocity += gravity;
        if (velocity > maxFallSpeed)
        {
            velocity = maxFallSpeed;
        }
        position.Y += velocity;
    }

    // Advances through FlapSequence once per flap, then returns to the glide frame.
    public void AnimateFlap()
    {
        if (!isFlapping)
        {
            return;
        }

        frameTimer++;
        if (frameTimer >= framesPerImage)
        {
            frameTimer = 0;
            flapStep++;
            if (flapStep >= FlapSequence.Length)
            {
                isFlapping = false;
                frame = GlideFrame;
            }
            else
            {
                frame = FlapSequence[flapStep];
            }
        }
    }

    // Continuous wing-flapping loop used on the main menu.
    public void AnimateIdle()
    {
        frameTimer++;
        if (frameTimer >= idleFramesPerImage)
        {
            frameTimer = 0;
            frame++;
            if (frame >= FrameCount)
            {
                frame = 0;
            }
        }
    }

    // Draws only the active frame sliced from the horizontal sprite sheet.
    public override void Draw(SpriteBatch spriteBatch)
    {
        int frameWidth = texture.Width / FrameCount;
        int frameHeight = texture.Height;
        Rectangle source = new Rectangle(frame * frameWidth, 0, frameWidth, frameHeight);

        spriteBatch.Draw(texture, Rect, source, color);
    }
}
