using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BatysEscape;

class Bat : GameObject
{
    public float velocity;              // Dikey hız (artı = aşağı)
    public float gravity = 0.4f;        // Her karede hıza eklenen yerçekimi
    public float flapPower = -7.5f;     // Kanat çırpınca hızın aldığı değer
    public float maxFallSpeed = 10f;    // Düşüş hızı sınırı

    // Animasyon: 0 = kanatlar yukarıda, 1 = kanatlar açık (süzülme), 2 = kanatlar aşağıda
    public const int FrameCount = 3;    // bat.png'de yan yana kaç kare var?
    const int GlideFrame = 1;           // SPACE'e basılmadığında sabit süzülme karesi
    static readonly int[] FlapSequence = { 0, 2, 1 };

    int frame = GlideFrame;             // Şu an gösterilen kare
    int frameTimer = 0;                 // Kareyi değiştirmek için sayaç
    int framesPerImage = 4;             // Kanat çırparken her karenin ekranda kalma süresi
    int idleFramesPerImage = 8;         // Menüde süzülürken her karenin ekranda kalma süresi
    bool isFlapping = false;            // Şu an tek seferlik kanat çırpma animasyonu oynuyor mu?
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

    // Oynanışta sadece SPACE ile Flap() çağrıldığında tek bir kanat çırpma döngüsü oynatır.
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

    // Ana menüde karakterin canlı görünmesi için döngüsel kanat çırpma.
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
        // Sprite sheet'in içinden sadece şu anki kareyi kesip alıyoruz
        int frameWidth = texture.Width / FrameCount;
        int frameHeight = texture.Height;
        Rectangle source = new Rectangle(frame * frameWidth, 0, frameWidth, frameHeight);

        // 48x48
        spriteBatch.Draw(texture, Rect, source, color);
    }
}
