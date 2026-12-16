using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PhaseRelay
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private SpriteFont font;
        private Texture2D background;
        private Texture2D panel;
        private InputHandler input;
        private Player player;
        private PulseManager pulseManager;
        private ScoreManager scoreManager;

        public GameState State { get; private set; }
        public Rectangle Arena = new Rectangle(20, 90, 920, 550);

        public SpriteBatch SpriteBatch
        {
            get { return spriteBatch; }
        }

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = 960;
            graphics.PreferredBackBufferHeight = 660;
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.Title = "Phase Relay";

            input = new InputHandler(this);
            scoreManager = new ScoreManager();
            player = new Player(this, input);
            pulseManager = new PulseManager(this, player, scoreManager);

            Components.Add(input);
            Components.Add(player);
            Components.Add(pulseManager);

            State = GameState.Start;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            font = Content.Load<SpriteFont>("GameFont");
            background = Content.Load<Texture2D>("Arena");
            panel = new Texture2D(GraphicsDevice, 1, 1);
            panel.SetData(new[] { Color.White });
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
            // Update the input, player and pulse components.
            base.Update(gameTime);

            if (State == GameState.Start)
            {
                if (input.KeyPressed(Keys.Enter))
                    StartGame();
                if (input.KeyPressed(Keys.Escape))
                    Exit();
            }
            else if (State == GameState.Playing)
            {
                scoreManager.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

                if (scoreManager.Lives <= 0)
                    State = GameState.Lose;
                else if (scoreManager.Won)
                    State = GameState.Win;
                else if (scoreManager.Lost)
                    State = GameState.Lose;
                else if (input.KeyPressed(Keys.P) || !IsActive)
                    State = GameState.Paused;

                if (State == GameState.Win || State == GameState.Lose)
                    scoreManager.FinishRound();
            }
            else if (State == GameState.Paused)
            {
                if (input.KeyPressed(Keys.P))
                    State = GameState.Playing;
                if (input.KeyPressed(Keys.R))
                    StartGame();
            }
            else
            {
                if (input.KeyPressed(Keys.R) || input.KeyPressed(Keys.Enter))
                    StartGame();
                if (input.KeyPressed(Keys.Escape))
                    State = GameState.Start;
            }
        }

        private void DrawCentered(string text, int y, Color color)
        {
            float x = (graphics.PreferredBackBufferWidth - font.MeasureString(text).X) / 2;
            spriteBatch.DrawString(font, text, new Vector2(x, y), color);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(12, 20, 32));
            spriteBatch.Begin();

            if (State == GameState.Start)
            {
                DrawCentered("PHASE RELAY", 160, Color.Cyan);
                DrawCentered("Move: WASD or arrows", 230, Color.White);
                DrawCentered("Collect " + ScoreManager.Goal + " matching pulses before time runs out.", 270, Color.White);
                DrawCentered("Your phase switches automatically every 4 seconds.", 305, Color.Cyan);
                DrawCentered("Wrong phase costs a life.", 340, Color.Orange);
                DrawCentered("Press ENTER to start", 390, Color.Cyan);
            }
            else
            {
                spriteBatch.Draw(background, Arena, Color.White);
                spriteBatch.DrawString(font, "Charge: " + scoreManager.Charge + "/" + ScoreManager.Goal, new Vector2(20, 20), Color.White);
                spriteBatch.DrawString(font, "Lives: " + scoreManager.Lives, new Vector2(240, 20), Color.White);
                spriteBatch.DrawString(font, "Time: " + Math.Ceiling(scoreManager.TimeLeft), new Vector2(440, 20), Color.White);
                spriteBatch.DrawString(font, "Phase: " + player.CurrentPhase, new Vector2(660, 20), Color.White);
                spriteBatch.DrawString(font, "Score: " + scoreManager.Score + "   Best: " + scoreManager.BestScore + "    P: Pause", new Vector2(20, 52), Color.Silver);

                Color timerColor = player.PhaseTimeLeft <= 1f ? Color.Yellow : Color.White;
                spriteBatch.DrawString(font, "Switch in: " + player.PhaseTimeLeft.ToString("0.0") + "s",
                    new Vector2(660, 52), timerColor);
            }

            // DrawableGameComponents use this same SpriteBatch.
            base.Draw(gameTime);

            if (State == GameState.Playing && !string.IsNullOrEmpty(scoreManager.Feedback))
                DrawCentered(scoreManager.Feedback, 100, Color.White);

            if (State == GameState.Paused || State == GameState.Win || State == GameState.Lose)
                spriteBatch.Draw(panel, new Rectangle(150, 250, 660, 125), new Color(8, 14, 22, 235));

            if (State == GameState.Win)
            {
                DrawCentered("RELAY CHARGED!", 280, Color.Cyan);
                DrawCentered("Press R to play again or ESC for menu", 320, Color.White);
            }
            else if (State == GameState.Lose)
            {
                DrawCentered("SIGNAL LOST", 280, Color.Orange);
                DrawCentered("Press R to try again or ESC for menu", 320, Color.White);
            }
            else if (State == GameState.Paused)
            {
                DrawCentered("PAUSED - P to resume / R to restart", 300, Color.White);
            }

            spriteBatch.End();
        }
    }
}
