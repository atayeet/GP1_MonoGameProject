using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FenerKacisi;

class Fener : GameObject
{
    public float velocity;              // Dikey hız (artı = aşağı)
    public float gravity = 0.4f;        // Her karede hıza eklenen yerçekimi
    public float flapPower = -7.5f;     // Kanat çırpınca hızın aldığı değer
    public float maxFallSpeed = 10f;    // Düşüş hızı sınırı

    // Animasyon: sprite sheet'teki kareler sırayla gösterilir
    public const int FrameCount = 3;    // fener.png'de yan yana kaç kare var?
    int frame = 0;                      // Şu an gösterilen kare
    int frameTimer = 0;                 // Kareyi değiştirmek için sayaç
    int framesPerImage = 5;             // Her kare kaç oyun karesi ekranda kalır

    public Fener(Texture2D texture, Vector2 position)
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

    public void Animate()
    {
        frameTimer++;
        if (frameTimer >= framesPerImage)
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
        // Sprite sheet'in içinden sadece şu anki kareyi kesip alıyoruz
        int frameWidth = texture.Width / FrameCount;
        int frameHeight = texture.Height;
        Rectangle source = new Rectangle(frame * frameWidth, 0, frameWidth, frameHeight);

        //48x48
        spriteBatch.Draw(texture, Rect, source, color);
    }
}