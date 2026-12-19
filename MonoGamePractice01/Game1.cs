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

    const int SpawnInterval = 95; // Kaç karede bir kolon çifti oluşturulur
    const int gapSize = 200; // Kolonlar arasındaki boşluk
    const float ColumnSpeed = 2f; // Kolonların sola kayma hızı
    const float BackgroundSpeed = 0.5f; // Arka planın kayma hızı
    

    // --- Görseller ---
    Texture2D backgroundTexture;
    Texture2D fenerTexture;
    Texture2D columnTexture;

    // --- Oyun nesneleri ---
    Fener fener;
    List<ColumnPair> columns;
    Random random = new Random();
    float backgroundX;

    // --- Oyun durumu ---
    int score;
    int spawnTimer; // Kaç kare geçtiğini sayar, kolon çifti oluşturmak için kullanılır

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
        // TODO: Add your initialization logic here

        _graphics.PreferredBackBufferWidth = ScreenWidth;
        _graphics.PreferredBackBufferHeight = ScreenHeight;
        _graphics.ApplyChanges();

        Window.Title = "Flappy Bird Clone Game";

        columns = new List<ColumnPair>();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here

        backgroundTexture = Content.Load<Texture2D>("background");
        fenerTexture = Content.Load<Texture2D>("fener");
        columnTexture = Content.Load<Texture2D>("column");
        ResetGame();
    }

    // Yeni bir tur için her şeyi baştan kurar.
    void ResetGame()
    {
        fener = new Fener(fenerTexture, new Vector2(110, ScreenHeight / 2 - 24));

        columns.Clear();
        score = 0;
        spawnTimer = SpawnInterval; // İlk kolon çifti hemen gelsin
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

        // TODO: Add your update logic here
        
        UpdateBackground();
        fener.Animate();

        if (IsPressed(Keys.Space))
        {
            fener.Flap();
        }

        fener.Update();

        spawnTimer++;
        if (spawnTimer >= SpawnInterval)
        {
            spawnTimer = 0;
            int gapY = random.Next(80, ScreenHeight - 80 - gapSize); // Kolonlar arasındaki boşluğun üst kenarının Y konumu
            columns.Add(new ColumnPair(columnTexture, ScreenWidth, gapY, gapSize, ScreenHeight, ColumnSpeed));
        }

        bool crashed = false;
        foreach (ColumnPair pair in columns)
        {
            pair.Update();

            if (!pair.scored && pair.top.position.X + ColumnPair.Width < fener.position.X)
            {
                pair.scored = true;
                score++;
                System.Console.WriteLine("Skor: " + score);
            }

            if (pair.Hits(fener))
            {
                crashed = true;
            }
        }

        // Şimdilik: ekrandan çıkarsa baştan başla
        if (fener.position.Y < 0 || fener.position.Y + fener.size.Y > ScreenHeight)
        {
            crashed = true;
        }
        columns = columns.Where(c => !c.IsOffScreen()).ToList();

        if (crashed)
        {
            System.Console.WriteLine("Çarptın! Skorun: " + score);

            ResetGame();
        }

        previousKeyboard = keyboard;
        base.Update(gameTime);
    }

    void UpdateBackground()
    {
        backgroundX -= BackgroundSpeed;
        if (backgroundX <= -ScreenWidth)
        {
            backgroundX += ScreenWidth;
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp); // Küçük pikselleri bulanıklaştırmadan göster

        DrawBackground();

        foreach (ColumnPair pair in columns)
        {
            pair.Draw(_spriteBatch);
        }
        fener.Draw(_spriteBatch);

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    void DrawBackground()
    {
        int x = (int)backgroundX;
        _spriteBatch.Draw(backgroundTexture, new Rectangle(x, 0, ScreenWidth, ScreenHeight), Color.White);
        _spriteBatch.Draw(backgroundTexture, new Rectangle(x + ScreenWidth, 0, ScreenWidth, ScreenHeight), Color.White);
    }
}
