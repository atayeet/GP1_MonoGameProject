using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace FenerKacisi;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // Ekran 
    const int ScreenWidth = 480;
    const int ScreenHeight = 720;

    // Kurallar 
    const int WinScore = 15;           
    const int SpawnInterval = 95;      
    const int GapSize = 190;           
    const float ColumnSpeed = 4f;      
    const float BackgroundSpeed = 0.5f; 
    const int EndScreenDelay = 30;     

    // --- Görseller ve yazı tipi ---
    Texture2D backgroundTexture;
    Texture2D fenerTexture;
    Texture2D columnTexture;
    Texture2D pixel;                   
    SpriteFont font;

    // --- Oyun nesneleri ---
    Fener fener;
    List<ColumnPair> columns;
    Random random = new Random();
    float backgroundX;                 

    // --- Durum ---
    GameState state;
    int score;
    int spawnTimer;
    int endScreenTimer;
    bool newRecord;
    float menuTimer;                   
    HighScore highScore;
    Dictionary<GameState, string> hints;

    // --- Girdi ---
    KeyboardState keyboard;
    KeyboardState previousKeyboard;

    // --- Ses ---
    SoundEffect flapSound;
    SoundEffect scoreSound;
    SoundEffect hitSound;
    SoundEffect winSound;
    Song music;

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
        Window.Title = "Baty's Cave Escape";

        columns = new List<ColumnPair>();
        highScore = new HighScore();

        hints = new Dictionary<GameState, string>
        {
            { GameState.Menu, "SPACE: Start   ESC: Quit" },
            { GameState.Playing, "SPACE: Flap your wings" },
            { GameState.GameOver, "SPACE: Restart   M: Menu" },
            { GameState.Win, "SPACE: Restart   M: Menu" }
        };

        state = GameState.Menu;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        backgroundTexture = Content.Load<Texture2D>("background");
        fenerTexture = Content.Load<Texture2D>("fener");
        columnTexture = Content.Load<Texture2D>("column");
        font = Content.Load<SpriteFont>("Font");

        flapSound = Content.Load<SoundEffect>("flap");
        scoreSound = Content.Load<SoundEffect>("score");
        hitSound = Content.Load<SoundEffect>("hit");
        winSound = Content.Load<SoundEffect>("win");
        music = Content.Load<Song>("music");

        // Arka plan müziği: MediaPlayer döngüde çalar
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.4f;
        MediaPlayer.Play(music);

        // 1x1 beyaz piksel: yarı saydam panel çizmek için
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new Color[] { Color.White });

        ResetGame();
    }

    // Yeni tur
    void ResetGame()
    {
        fener = new Fener(fenerTexture, new Vector2(110, ScreenHeight / 2 - 24));
        columns.Clear();
        score = 0;
        spawnTimer = SpawnInterval;   // İlk sütun hemen gelsin
        endScreenTimer = 0;
        newRecord = false;
    }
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
            flapSound.Play();
        }
    }

    void UpdatePlaying()
    {
        if (IsPressed(Keys.Space))
        {
            fener.Flap();
            flapSound.Play();
        }

        fener.Update();

        // 3) Yeni sütun üretimi
        spawnTimer++;
        if (spawnTimer >= SpawnInterval)
        {
            spawnTimer = 0;
            int gapY = random.Next(80, ScreenHeight - 80 - GapSize);
            columns.Add(new ColumnPair(columnTexture, ScreenWidth, gapY, GapSize, ScreenHeight, ColumnSpeed));
        }

        // skor ve çarpışma kontrolü
        foreach (ColumnPair pair in columns)
        {
            pair.Update();

            if (!pair.scored && pair.top.position.X + ColumnPair.Width < fener.position.X)
            {
                pair.scored = true;
                score++;
                scoreSound.Play();
            }

            if (pair.Hits(fener))
            {
                Lose();
            }
        }

        if (fener.position.Y < 0 || fener.position.Y + fener.size.Y > ScreenHeight)
        {
            Lose();
        }

        columns = columns.Where(c => !c.IsOffScreen()).ToList();

        // 7) Kazanma koşulu
        if (state == GameState.Playing && score >= WinScore)
        {
            state = GameState.Win;
            newRecord = highScore.TrySave(score);
            winSound.Play();
        }
    }

    void Lose()
    {
        if (state != GameState.Playing)
        {
            return;
        }

        state = GameState.GameOver;
        fener.color = Color.Gray;
        newRecord = highScore.TrySave(score);
        hitSound.Play();
    }

    void UpdateEndScreen()
    {
        endScreenTimer++;

        // Kaybetme animasyonu
        if (state == GameState.GameOver && fener.position.Y + fener.size.Y < ScreenHeight)
        {
            fener.Update();
        }

        if (endScreenTimer < EndScreenDelay)
        {
            return;
        }

        if (IsPressed(Keys.Space))
        {
            ResetGame();
            state = GameState.Playing;
            fener.Flap();
            flapSound.Play();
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
    void DrawBackground()
    {
        int x = (int)backgroundX;
        _spriteBatch.Draw(backgroundTexture, new Rectangle(x, 0, ScreenWidth, ScreenHeight), Color.White);
        _spriteBatch.Draw(backgroundTexture, new Rectangle(x + ScreenWidth, 0, ScreenWidth, ScreenHeight), Color.White);
    }

    void DrawMenu()
    {
        float titleY = 165 + (float)Math.Sin(menuTimer) * 12;

        Color titleColor = new Color(204, 82, 0);
        DrawCentered("BATY'S", titleY, titleColor, 2.1f);
        DrawCentered("CAVE ESCAPE", titleY + 62, titleColor, 2.1f);

        fener.position = new Vector2(ScreenWidth / 2 - 24, 355);
        fener.Draw(_spriteBatch);

        // Açık mavi/beyaz zeminde yüksek kontrastlı koyu tonlar
        DrawCentered("Goal: Pass " + WinScore + " gates!", 455, new Color(28, 38, 54), 1.15f);
        DrawCentered("High Score: " + highScore.best, 500, new Color(60, 75, 95), 1.1f);
        DrawCentered(hints[state], 595, new Color(12, 74, 110), 1.15f);
    }

    void DrawGame()
    {
        foreach (ColumnPair pair in columns)
        {
            pair.Draw(_spriteBatch);
        }

        fener.Draw(_spriteBatch);

        // Arayüz: sol üstteki skor
        string scoreText = "Score: " + score + " / " + WinScore;
        Vector2 scoreSize = font.MeasureString(scoreText);
        _spriteBatch.Draw(pixel, new Rectangle(10, 8, (int)scoreSize.X + 16, (int)scoreSize.Y + 8), Color.Black * 0.55f);
        _spriteBatch.DrawString(font, scoreText, new Vector2(18, 12), Color.White);

        if (state == GameState.Playing)
        {
            // Alt ortadaki ipucu
            string hintText = hints[state];
            Vector2 hintSize = font.MeasureString(hintText);
            int hintX = (int)((ScreenWidth - hintSize.X) / 2);
            int hintY = ScreenHeight - 40;

            _spriteBatch.Draw(pixel, new Rectangle(hintX - 10, hintY - 4, (int)hintSize.X + 20, (int)hintSize.Y + 8), Color.Black * 0.55f);
            DrawCentered(hintText, hintY, Color.White, 1f);
        }
        else
        {
            // Bitiş ekranıkoyu bir panel
            _spriteBatch.Draw(pixel, new Rectangle(40, 220, ScreenWidth - 80, 260), Color.Black * 0.7f);

            if (state == GameState.Win)
            {
                DrawCentered("YOU ESCAPED!", 250, Color.Gold, 1.4f);
            }
            else
            {
                DrawCentered("GAME OVER", 250, Color.OrangeRed, 1.4f);
            }

            DrawCentered("Skor: " + score, 320, Color.White, 1f);
            DrawCentered("Best: " + highScore.best, 355, Color.White, 1f);
            if (newRecord)
            {
                DrawCentered("New Record!", 390, Color.Gold, 1f);
            }
            if (endScreenTimer >= EndScreenDelay)
            {
                DrawCentered(hints[state], 435, Color.LightCyan, 1f);
            }
        }
    }

    void DrawCentered(string text, float y, Color color, float scale)
    {
        Vector2 textSize = font.MeasureString(text) * scale;
        Vector2 position = new Vector2((ScreenWidth - textSize.X) / 2, y);
        _spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}