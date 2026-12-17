using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PhaseRelay
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private Texture2D background;
        private InputHandler input;
        private Player player;
        private PulseManager pulseManager;
        private ScoreManager scoreManager;
        private Hud hud;

        public GameState State { get; private set; }
        public Rectangle Arena = new Rectangle(20, 110, 920, 550);

        public SpriteBatch SpriteBatch
        {
            get { return spriteBatch; }
        }

        public ScoreManager Scores
        {
            get { return scoreManager; }
        }

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = 960;
            graphics.PreferredBackBufferHeight = 680;
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.Title = "Phase Relay";

            input = new InputHandler(this);
            scoreManager = new ScoreManager();
            player = new Player(this, input);
            pulseManager = new PulseManager(this, player, scoreManager);
            hud = new Hud(this, player, scoreManager);

            Components.Add(input);
            Components.Add(player);
            Components.Add(pulseManager);
            Components.Add(hud);

            State = GameState.Start;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            background = Content.Load<Texture2D>("Arena");
        }

        private void StartGame()
        {
            scoreManager.Reset();
            player.Reset();
            pulseManager.Reset();
            State = GameState.Playing;
        }

        protected override void Update(GameTime gameTime)
        {
            // Stop the round before components update if the window loses focus.
            if (State == GameState.Playing && !IsActive)
                State = GameState.Paused;

            base.Update(gameTime);

            if (State == GameState.Start)
            {
                if (input.KeyPressed(Keys.Enter))
                    StartGame();
                else if (input.KeyPressed(Keys.Escape))
                    Exit();
            }
            else if (State == GameState.Playing)
            {
                // Freeze the final score once a round ends.
                if (!scoreManager.Won && !scoreManager.Lost)
                    scoreManager.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

                if (scoreManager.Lives <= 0)
                    State = GameState.Lose;
                else if (scoreManager.Won)
                    State = GameState.Win;
                else if (scoreManager.Lost)
                    State = GameState.Lose;
                else if (input.KeyPressed(Keys.P) || input.KeyPressed(Keys.Escape))
                    State = GameState.Paused;

                if (State == GameState.Win || State == GameState.Lose)
                    scoreManager.FinishRound();
            }
            else if (State == GameState.Paused)
            {
                if (!IsActive)
                    return;

                if (input.KeyPressed(Keys.P) || input.KeyPressed(Keys.Escape))
                    State = GameState.Playing;
                else if (input.KeyPressed(Keys.R))
                    StartGame();
                else if (input.KeyPressed(Keys.M))
                    State = GameState.Start;
            }
            else
            {
                if (input.KeyPressed(Keys.R) || input.KeyPressed(Keys.Enter))
                    StartGame();
                else if (input.KeyPressed(Keys.Escape) || input.KeyPressed(Keys.M))
                    State = GameState.Start;
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(8, 10, 22));
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            if (State == GameState.Start)
                spriteBatch.Draw(background, new Rectangle(20, 20, 920, 640), Color.White);
            else
                spriteBatch.Draw(background, Arena, Color.White);

            // Draw the player, pulses, and HUD in their DrawOrder.
            base.Draw(gameTime);

            spriteBatch.End();
        }
    }
}
