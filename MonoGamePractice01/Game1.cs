using System;
using System.Collections.Generic;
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
    const float BackgroundSpeed = 0.5f; // Arka planın kayma hızı

    // --- Görseller ---
    Texture2D backgroundTexture;
    Texture2D fenerTexture;
    Texture2D columnTexture;

    // --- Oyun nesneleri ---
    Fener fener;
    float backgroundX;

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

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        backgroundTexture = Content.Load<Texture2D>("background");
        fenerTexture = Content.Load<Texture2D>("fener");
        columnTexture = Content.Load<Texture2D>("column");

        ResetGame();
    }

    // Yeni bir tur için her şeyi baştan kurar.
    void ResetGame()
    {
        fener = new Fener(fenerTexture, new Vector2(110, ScreenHeight / 2 - 24));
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

        if (IsPressed(Keys.Space))
        {
            fener.Flap();
        }

        fener.Update();

        // Şimdilik: ekrandan çıkarsa baştan başla
        if (fener.position.Y < 0 || fener.position.Y + fener.size.Y > ScreenHeight)
        {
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
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();

        DrawBackground();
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