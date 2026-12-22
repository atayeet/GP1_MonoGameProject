using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace BatysEscape;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // Window dimensions
    const int ScreenWidth = 480;
    const int ScreenHeight = 720;

    // Gameplay tuning constants
    const int WinScore = 15;
    const int SpawnInterval = 95;       // Frames between column spawns
    const int GapSize = 190;            // Vertical opening height between columns
    const float ColumnSpeed = 4f;
    const float BackgroundSpeed = 0.5f;
    const int EndScreenDelay = 30;      // Brief input lockout (in frames) on Win/Game Over

    Texture2D backgroundTexture;
    Texture2D batTexture;
    Texture2D columnTexture;
    Texture2D pixel;
    SpriteFont font;

    Bat bat;
    List<ColumnPair> columns;
    Random random = new Random();
    float backgroundX;

    GameState state;
    int score;
    int spawnTimer;
    int endScreenTimer;
    bool newRecord;
    float menuTimer;
    HighScore highScore;
    Dictionary<GameState, string> hints;


    KeyboardState keyboard;
    KeyboardState previousKeyboard;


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
        Window.Title = "Baty's Escape";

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
        batTexture = Content.Load<Texture2D>("bat");
        columnTexture = Content.Load<Texture2D>("column");
        font = Content.Load<SpriteFont>("Font");

        flapSound = Content.Load<SoundEffect>("flap");
        scoreSound = Content.Load<SoundEffect>("score");
        hitSound = Content.Load<SoundEffect>("hit");
        winSound = Content.Load<SoundEffect>("win");
        music = Content.Load<Song>("music");

        // Loop background music at reduced volume
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.4f;
        MediaPlayer.Play(music);

        // 1x1 white pixel texture used for drawing semi-transparent UI panels
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new Color[] { Color.White });

        ResetGame();
    }

    // Resets player, obstacles, score, and timers for a new round.
    void ResetGame()
    {
        bat = new Bat(batTexture, new Vector2(110, ScreenHeight / 2 - 24));
        columns.Clear();
        score = 0;
        spawnTimer = SpawnInterval;
        endScreenTimer = 0;
        newRecord = false;
    }

    // Edge-triggered key check: returns true only on the frame the key is first pressed.
    bool IsPressed(Keys key)
    {
        return keyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
    }

    protected override void Update(GameTime gameTime)
    {
        keyboard = Keyboard.GetState();

        // Allow exiting at any time with Escape or gamepad Back
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Escape))
            Exit();

        UpdateBackground();

        // Dispatch update logic based on the current game state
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

        // Save keyboard state for edge detection on the next frame
        previousKeyboard = keyboard;
        base.Update(gameTime);
    }

    // Scrolls the background continuously and wraps seamlessly at screen width.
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
        bat.AnimateIdle();

        if (IsPressed(Keys.Space))
        {
            ResetGame();
            state = GameState.Playing;
            bat.Flap();
            flapSound.Play();
        }
    }

    void UpdatePlaying()
    {
        if (IsPressed(Keys.Space))
        {
            bat.Flap();
            flapSound.Play();
        }

        bat.Update();
        bat.AnimateFlap();

        // Spawn a new column pair at fixed intervals with a randomized vertical gap
        spawnTimer++;
        if (spawnTimer >= SpawnInterval)
        {
            spawnTimer = 0;
            int gapY = random.Next(80, ScreenHeight - 80 - GapSize);
            columns.Add(new ColumnPair(columnTexture, ScreenWidth, gapY, GapSize, ScreenHeight, ColumnSpeed));
        }

        // Update columns, award points when passed, and check for collisions
        foreach (ColumnPair pair in columns)
        {
            pair.Update();

            if (!pair.scored && pair.top.position.X + ColumnPair.Width < bat.position.X)
            {
                pair.scored = true;
                score++;
                scoreSound.Play();
            }

            if (pair.Hits(bat))
            {
                Lose();
            }
        }

        // Lose if the bat flies above the top or falls below the bottom of the screen
        if (bat.position.Y < 0 || bat.position.Y + bat.size.Y > ScreenHeight)
        {
            Lose();
        }

        // Remove column pairs that have left the screen
        columns = columns.Where(c => !c.IsOffScreen()).ToList();

        // Check win condition
        if (state == GameState.Playing && score >= WinScore)
        {
            state = GameState.Win;
            newRecord = highScore.TrySave(score);
            winSound.Play();
        }
    }

    // Transitions to Game Over once, saves the high score, and triggers loss feedback.
    void Lose()
    {
        if (state != GameState.Playing)
        {
            return;
        }

        state = GameState.GameOver;
        bat.color = Color.Gray;
        bat.StopFlap();
        newRecord = highScore.TrySave(score);
        hitSound.Play();
    }

    void UpdateEndScreen()
    {
        endScreenTimer++;

        // Let the bat fall off the bottom of the screen after losing
        if (state == GameState.GameOver && bat.position.Y < ScreenHeight)
        {
            bat.Update();
        }

        // Ignore restart inputs briefly to prevent accidental instant restarts
        if (endScreenTimer < EndScreenDelay)
        {
            return;
        }

        if (IsPressed(Keys.Space))
        {
            ResetGame();
            state = GameState.Playing;
            bat.Flap();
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

        // First pass: render pixel-art sprites with nearest-neighbor (PointClamp) filtering
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        DrawBackground();

        if (state == GameState.Menu)
        {
            bat.position = new Vector2(ScreenWidth / 2 - 24, 355);
            bat.Draw(_spriteBatch);
        }
        else
        {
            foreach (ColumnPair pair in columns)
            {
                pair.Draw(_spriteBatch);
            }

            bat.Draw(_spriteBatch);
        }

        _spriteBatch.End();

        // Second pass: render UI and text with default smooth filtering
        _spriteBatch.Begin();

        if (state == GameState.Menu)
        {
            DrawMenuUI();
        }
        else
        {
            DrawGameUI();
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // Draws two side-by-side copies of the background for seamless horizontal looping.
    void DrawBackground()
    {
        int x = (int)backgroundX;
        _spriteBatch.Draw(backgroundTexture, new Rectangle(x, 0, ScreenWidth, ScreenHeight), Color.White);
        _spriteBatch.Draw(backgroundTexture, new Rectangle(x + ScreenWidth, 0, ScreenWidth, ScreenHeight), Color.White);
    }

    void DrawMenuUI()
    {
        // Gently bob the title up and down using a sine wave
        float titleY = 165 + (float)Math.Sin(menuTimer) * 12;

        Color titleColor = new Color(204, 82, 0);
        DrawCentered("BATY'S", titleY, titleColor, 2.1f);
        DrawCentered("ESCAPE", titleY + 62, titleColor, 2.1f);

        // High-contrast dark tones for readability over the light sky background
        DrawCentered("Goal: Pass " + WinScore + " gates!", 455, new Color(28, 38, 54), 1.15f);
        DrawCentered("High Score: " + highScore.best, 500, new Color(60, 75, 95), 1.1f);
        DrawCentered(hints[state], 595, new Color(12, 74, 110), 1.15f);
    }

    void DrawGameUI()
    {
        // Top-left score badge
        string scoreText = "Score: " + score + " / " + WinScore;
        Vector2 scoreSize = font.MeasureString(scoreText);
        _spriteBatch.Draw(pixel, new Rectangle(10, 8, (int)scoreSize.X + 16, (int)scoreSize.Y + 8), Color.Black * 0.55f);
        _spriteBatch.DrawString(font, scoreText, new Vector2(18, 12), Color.White);

        if (state == GameState.Playing)
        {
            // Bottom control hint overlay
            string hintText = hints[state];
            Vector2 hintSize = font.MeasureString(hintText);
            int hintX = (int)((ScreenWidth - hintSize.X) / 2);
            int hintY = ScreenHeight - 40;

            _spriteBatch.Draw(pixel, new Rectangle(hintX - 10, hintY - 4, (int)hintSize.X + 20, (int)hintSize.Y + 8), Color.Black * 0.55f);
            DrawCentered(hintText, hintY, Color.White, 1f);
        }
        else
        {
            // Semi-transparent Win / Game Over summary panel
            _spriteBatch.Draw(pixel, new Rectangle(40, 220, ScreenWidth - 80, 260), Color.Black * 0.7f);

            if (state == GameState.Win)
            {
                DrawCentered("YOU ESCAPED!", 250, Color.Gold, 1.4f);
            }
            else
            {
                DrawCentered("GAME OVER", 250, Color.OrangeRed, 1.4f);
            }

            DrawCentered("Score: " + score, 320, Color.White, 1f);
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

    // Draws horizontally centered text at the given vertical position and scale.
    void DrawCentered(string text, float y, Color color, float scale)
    {
        Vector2 textSize = font.MeasureString(text) * scale;
        Vector2 position = new Vector2((ScreenWidth - textSize.X) / 2, y);
        _spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}
