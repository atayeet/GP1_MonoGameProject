using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FenerKacisi;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // --- Ekran ---
    const int ScreenWidth = 480;
    const int ScreenHeight = 720;

    // --- Kurallar ---
    const int WinScore = 15;           // Bu skora ulaşan kazanır
    const int SpawnInterval = 95;      // Kaç karede bir yeni sütun çifti
    const int GapSize = 190;           // Geçidin yüksekliği
    const float ColumnSpeed = 3f;      // Sütunların sola kayma hızı
    const float BackgroundSpeed = 0.5f; // Arka planın kayma hızı
    const int EndScreenDelay = 30;     // Bitiş ekranında tuşların açılması için beklenen kare

    // --- Görseller ve yazı tipi ---
    Texture2D backgroundTexture;
    Texture2D fenerTexture;
    Texture2D columnTexture;
    Texture2D pixel;                   // Sadece bitiş panelinin koyu zemini için
    SpriteFont font;

    // --- Oyun nesneleri ---
    Fener fener;
    List<ColumnPair> columns;
    Random random = new Random();
    float backgroundX;                 // Kayan arka planın yatay konumu

    // --- Durum ---
    GameState state;
    int score;
    int spawnTimer;
    int endScreenTimer;
    float menuTimer;                   // Menü başlığının süzülme animasyonu için
    Dictionary<GameState, string> hints;

    // --- Girdi ---
    KeyboardState keyboard;
    KeyboardState previousKeyboard;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth = ScreenWidth;
        _graphics.PreferredBackBufferHeight = ScreenHeight;
        _graphics.ApplyChanges();
        Window.Title = "Fener'in Mağara Kaçışı";

        columns = new List<ColumnPair>();

        hints = new Dictionary<GameState, string>
        {
            { GameState.Menu, "SPACE: Başla   ESC: Çıkış" },
            { GameState.Playing, "SPACE: Kanat çırp" },
            { GameState.GameOver, "SPACE: Tekrar dene   M: Menü" },
            { GameState.Win, "SPACE: Tekrar oyna   M: Menü" }
        };

        state = GameState.Menu;

        base.Initialize();   // LoadContent bunun içinden çağrılır
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // İnternetten indirip MGCB Editor ile eklediğimiz dosyalar (uzantısız adlarıyla)
        backgroundTexture = Content.Load<Texture2D>("background");
        fenerTexture = Content.Load<Texture2D>("fener");
        columnTexture = Content.Load<Texture2D>("column");
        font = Content.Load<SpriteFont>("Font");

        // 1x1 beyaz piksel: yarı saydam panel çizmek için
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new Color[] { Color.White });

        ResetGame();
    }

    // Yeni bir tur için her şeyi baştan kurar.
    void ResetGame()
    {
        fener = new Fener(fenerTexture, new Vector2(110, ScreenHeight / 2 - 24));
        columns.Clear();
        score = 0;
        spawnTimer = SpawnInterval;   // İlk sütun hemen gelsin
        endScreenTimer = 0;
    }

    // Tuş bu karede basıldı ama önceki karede basılı değil miydi? (tek basış)
    bool IsPressed(Keys key)
    {
        return keyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
    }

    protected override void Update(GameTime gameTime)
    {
        keyboard = Keyboard.GetState();

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Escape))
            Exit();

        UpdateBackground();
        fener.Animate();

        if (state == GameState.Menu)
        {
            UpdateMenu();
        }
        else if (state == GameState.Playing)
        {
            UpdatePlaying();
        }
        else
        {
            UpdateEndScreen();
        }

        previousKeyboard = keyboard;
        base.Update(gameTime);
    }

    // Arka planı sola kaydırır; bir ekran genişliği kayınca başa sarar.
    void UpdateBackground()
    {
        backgroundX -= BackgroundSpeed;
        if (backgroundX <= -ScreenWidth)
        {
            backgroundX += ScreenWidth;
        }
    }

    void UpdateMenu()
    {
        menuTimer += 0.05f;

        if (IsPressed(Keys.Space))
        {
            ResetGame();
            state = GameState.Playing;
            fener.Flap();
        }
    }

    void UpdatePlaying()
    {
        // 1) Oyuncu girişi
        if (IsPressed(Keys.Space))
        {
            fener.Flap();
        }

        // 2) Fizik
        fener.Update();

        // 3) Yeni sütun üretimi
        spawnTimer++;
        if (spawnTimer >= SpawnInterval)
        {
            spawnTimer = 0;
            int gapY = random.Next(80, ScreenHeight - 80 - GapSize);
            columns.Add(new ColumnPair(columnTexture, ScreenWidth, gapY, GapSize, ScreenHeight, ColumnSpeed));
        }

        // 4) Sütunları hareket ettir, skor ve çarpışma kontrolü
        foreach (ColumnPair pair in columns)
        {
            pair.Update();

            if (!pair.scored && pair.top.position.X + ColumnPair.Width < fener.position.X)
            {
                pair.scored = true;
                score++;
            }

            if (pair.Hits(fener))
            {
                Lose();
            }
        }

        // 5) Tavan ve taban da öldürür
        if (fener.position.Y < 0 || fener.position.Y + fener.size.Y > ScreenHeight)
        {
            Lose();
        }

        // 6) Ekrandan çıkan sütunları at (LINQ)
        columns = columns.Where(c => !c.IsOffScreen()).ToList();

        // 7) Kazanma koşulu
        if (state == GameState.Playing && score >= WinScore)
        {
            state = GameState.Win;
        }
    }

    void Lose()
    {
        if (state != GameState.Playing)
        {
            return;   // Aynı karede iki kez kaybetmeyelim
        }

        state = GameState.GameOver;
        fener.color = Color.Gray;
    }

    void UpdateEndScreen()
    {
        endScreenTimer++;

        // Kaybedince Fener aşağı düşmeye devam etsin (küçük bir "düşme" animasyonu)
        if (state == GameState.GameOver && fener.position.Y + fener.size.Y < ScreenHeight)
        {
            fener.Update();
        }

        if (endScreenTimer < EndScreenDelay)
        {
            return;   // Panikle basılan tuş hemen yeniden başlatmasın
        }

        if (IsPressed(Keys.Space))
        {
            ResetGame();
            state = GameState.Playing;
            fener.Flap();
        }
        else if (IsPressed(Keys.M))
        {
            ResetGame();
            state = GameState.Menu;
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();

        DrawBackground();

        if (state == GameState.Menu)
        {
            DrawMenu();
        }
        else
        {
            DrawGame();
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // Aynı arka plan resmini yan yana iki kez çizer; kayınca boşluk kalmaz.
    void DrawBackground()
    {
        int x = (int)backgroundX;
        _spriteBatch.Draw(backgroundTexture, new Rectangle(x, 0, ScreenWidth, ScreenHeight), Color.White);
        _spriteBatch.Draw(backgroundTexture, new Rectangle(x + ScreenWidth, 0, ScreenWidth, ScreenHeight), Color.White);
    }

    void DrawMenu()
    {
        // Başlık yukarı aşağı süzülür (Animasyon 3)
        float titleY = 170 + (float)Math.Sin(menuTimer) * 12;
        DrawCentered("FENER'İN", titleY, Color.Gold, 2f);
        DrawCentered("MAĞARA KAÇIŞI", titleY + 60, Color.Gold, 2f);

        fener.position = new Vector2(ScreenWidth / 2 - 24, 355);
        fener.Draw(_spriteBatch);

        DrawCentered("Hedef: " + WinScore + " geçitten geç!", 460, Color.White, 1f);
        DrawCentered(hints[state], 600, Color.LightCyan, 1f);
    }

    void DrawGame()
    {
        foreach (ColumnPair pair in columns)
        {
            pair.Draw(_spriteBatch);
        }

        fener.Draw(_spriteBatch);

        // Arayüz: skor ve hedef
        _spriteBatch.DrawString(font, "Skor: " + score + " / " + WinScore, new Vector2(16, 12), Color.White);

        if (state == GameState.Playing)
        {
            DrawCentered(hints[state], ScreenHeight - 40, Color.White * 0.5f, 1f);
        }
        else
        {
            // Bitiş ekranının arkasına yarı saydam koyu bir panel
            _spriteBatch.Draw(pixel, new Rectangle(40, 220, ScreenWidth - 80, 260), Color.Black * 0.7f);

            if (state == GameState.Win)
            {
                DrawCentered("MAĞARADAN ÇIKTIN!", 250, Color.Gold, 1.4f);
            }
            else
            {
                DrawCentered("OYUN BİTTİ", 250, Color.OrangeRed, 1.4f);
            }

            DrawCentered("Skor: " + score, 320, Color.White, 1f);
            if (endScreenTimer >= EndScreenDelay)
            {
                DrawCentered(hints[state], 435, Color.LightCyan, 1f);
            }
        }
    }

    // Metni yatayda ortalayarak çizer.
    void DrawCentered(string text, float y, Color color, float scale)
    {
        Vector2 textSize = font.MeasureString(text) * scale;
        Vector2 position = new Vector2((ScreenWidth - textSize.X) / 2, y);
        _spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}