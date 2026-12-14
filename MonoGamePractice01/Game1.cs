using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MonoGamePractice01;

public class Game1 : Game
{

    private GraphicsDeviceManager _graphics;

    private SpriteBatch _spriteBatch;
    
    private const int ScreenWidth = 480;
    private const int ScreenHeight = 720;
    private const float BackgroundSpeed = 0.5f;
    
    Texture2D backgroundTexture;
    Texture2D fenerTexture;
    Texture2D columnTexture;

    float backgroundX;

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

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here

        backgroundTexture = Content.Load<Texture2D>("background");
        fenerTexture = Content.Load<Texture2D>("fener");
        columnTexture = Content.Load<Texture2D>("column");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here
        
        UpdateBackground();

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

        _spriteBatch.Begin();

        DrawBackground();

        _spriteBatch.Draw(fenerTexture, new Vector2(20, 300), Color.White);
        _spriteBatch.Draw(columnTexture, new Rectangle(380, 420, 70, 300), Color.White);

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
