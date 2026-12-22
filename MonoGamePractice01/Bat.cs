using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BatysEscape;

class Bat : GameObject
{
    public float velocity;              
    public float gravity = 0.4f;        
    public float flapPower = -7.5f;     
    public float maxFallSpeed = 10f;    

    // Animation
    public const int FrameCount = 3;    
    const int GlideFrame = 1;           // when dont press SPACE
    static readonly int[] FlapSequence = { 0, 2, 1 };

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

    public Rectangle Hitbox
    {
        get
        {
            Rectangle r = Rect;
            r.Inflate(-8, -8);
            return r;
        }
    }

    public void Flap()
    {
        velocity = flapPower;
        isFlapping = true;
        flapStep = 0;
        frameTimer = 0;
        frame = FlapSequence[0];
    }

    public void StopFlap()
    {
        isFlapping = false;
        frameTimer = 0;
        frame = GlideFrame;
    }

    public override void Update()
    {
        velocity += gravity;
        if (velocity > maxFallSpeed)
        {
            velocity = maxFallSpeed;
        }
        position.Y += velocity;
    }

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

    // Ana menüde kanat çırpma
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

    public override void Draw(SpriteBatch spriteBatch)
    {
        
        int frameWidth = texture.Width / FrameCount;
        int frameHeight = texture.Height;
        Rectangle source = new Rectangle(frame * frameWidth, 0, frameWidth, frameHeight);

        spriteBatch.Draw(texture, Rect, source, color);
    }
}
