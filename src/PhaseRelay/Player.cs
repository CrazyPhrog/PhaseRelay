using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PhaseRelay
{
    public class Player : DrawableGameComponent
    {
        private Game1 game;
        private InputHandler input;
        private Texture2D texture;
        private Texture2D cyanIcon;
        private Texture2D amberIcon;
        private float speed = 300f;

        public const float PhaseDuration = 4f;
        public float PhaseTimeLeft { get; private set; }

        public Vector2 Position;
        public Phase CurrentPhase { get; private set; }

        public Rectangle Bounds
        {
            get { return new Rectangle((int)Position.X - 16, (int)Position.Y - 16, 32, 32); }
        }

        public Player(Game1 game, InputHandler input) : base(game)
        {
            this.game = game;
            this.input = input;
            UpdateOrder = 1;
            DrawOrder = 2;
        }

        protected override void LoadContent()
        {
            texture = Game.Content.Load<Texture2D>("Player");
            cyanIcon = Game.Content.Load<Texture2D>("PulseCircle");
            amberIcon = Game.Content.Load<Texture2D>("PulseDiamond");
        }

        public void Reset()
        {
            Position = new Vector2(game.Arena.Center.X, game.Arena.Center.Y);
            CurrentPhase = Phase.Cyan;
            PhaseTimeLeft = PhaseDuration;
        }

        public override void Update(GameTime gameTime)
        {
            if (game.State != GameState.Playing)
                return;

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Vector2 direction = Vector2.Zero;

            if (input.IsKeyDown(Keys.Left) || input.IsKeyDown(Keys.A))
                direction.X -= 1;
            if (input.IsKeyDown(Keys.Right) || input.IsKeyDown(Keys.D))
                direction.X += 1;
            if (input.IsKeyDown(Keys.Up) || input.IsKeyDown(Keys.W))
                direction.Y -= 1;
            if (input.IsKeyDown(Keys.Down) || input.IsKeyDown(Keys.S))
                direction.Y += 1;

            if (direction != Vector2.Zero)
                direction.Normalize();

            Position += direction * speed * dt;
            Position.X = MathHelper.Clamp(Position.X, game.Arena.Left + 16, game.Arena.Right - 16);
            Position.Y = MathHelper.Clamp(Position.Y, game.Arena.Top + 16, game.Arena.Bottom - 16);

            // The player must adapt to the current phase instead of choosing it.
            PhaseTimeLeft -= dt;
            if (PhaseTimeLeft <= 0)
            {
                if (CurrentPhase == Phase.Cyan)
                    CurrentPhase = Phase.Amber;
                else
                    CurrentPhase = Phase.Cyan;

                PhaseTimeLeft += PhaseDuration;
            }

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            if (game.State == GameState.Start)
                return;

            Color color = CurrentPhase == Phase.Cyan ? Color.Cyan : Color.Orange;
            // Flash briefly after losing a life, and warn before a phase change.
            if (game.Scores.IsInvulnerable &&
                (int)(gameTime.TotalGameTime.TotalSeconds * 12) % 2 == 0)
                color = color * 0.4f;

            game.SpriteBatch.Draw(texture, Bounds, color);

            if (PhaseTimeLeft <= 1f)
            {
                Rectangle warning = new Rectangle((int)Position.X - 21, (int)Position.Y - 21, 42, 42);
                game.SpriteBatch.Draw(texture, warning, Color.Yellow * 0.75f);
            }

            Texture2D icon = CurrentPhase == Phase.Cyan ? cyanIcon : amberIcon;
            Rectangle iconBounds = new Rectangle((int)Position.X - 7, (int)Position.Y - 7, 14, 14);
            game.SpriteBatch.Draw(icon, iconBounds, color);
        }
    }
}
