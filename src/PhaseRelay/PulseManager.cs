using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PhaseRelay
{
    // Handles spawning, updating and removing the active pulses.
    public class PulseManager : DrawableGameComponent
    {
        private Game1 game;
        private Player player;
        private ScoreManager score;
        private List<Pulse> pulses = new List<Pulse>();
        private Random random = new Random();
        private Texture2D circle;
        private Texture2D diamond;
        private float spawnTimer;

        public PulseManager(Game1 game, Player player, ScoreManager score) : base(game)
        {
            this.game = game;
            this.player = player;
            this.score = score;
            UpdateOrder = 2;
            DrawOrder = 1;
        }

        protected override void LoadContent()
        {
            circle = Game.Content.Load<Texture2D>("PulseCircle");
            diamond = Game.Content.Load<Texture2D>("PulseDiamond");
        }

        public void Reset()
        {
            pulses.Clear();
            spawnTimer = 0.5f;
            random = new Random();
        }

        private void SpawnPulse()
        {
            Vector2 start;
            Rectangle arena = game.Arena;
            int side = random.Next(4);

            if (side == 0)
                start = new Vector2(arena.Left, random.Next(arena.Top, arena.Bottom));
            else if (side == 1)
                start = new Vector2(arena.Right, random.Next(arena.Top, arena.Bottom));
            else if (side == 2)
                start = new Vector2(random.Next(arena.Left, arena.Right), arena.Top);
            else
                start = new Vector2(random.Next(arena.Left, arena.Right), arena.Bottom);

            Vector2 direction = player.Position - start;
            if (direction == Vector2.Zero)
                direction = Vector2.UnitY;
            direction.Normalize();

            Phase phase = random.Next(2) == 0 ? Phase.Cyan : Phase.Amber;
            float elapsed = ScoreManager.RoundTime - score.TimeLeft;
            // Each pulse gets its own size and speed.
            int size = random.Next(14, 37);
            float speed = Math.Min(330f, random.Next(100, 241) + elapsed * 1.5f);

            pulses.Add(new Pulse(start, direction, phase, speed, size));
        }

        public override void Update(GameTime gameTime)
        {
            if (game.State != GameState.Playing)
                return;

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            spawnTimer -= dt;
            if (spawnTimer <= 0)
            {
                SpawnPulse();
                float elapsed = ScoreManager.RoundTime - score.TimeLeft;
                spawnTimer = Math.Max(0.35f, 0.9f - elapsed * 0.009f);
            }

            for (int i = pulses.Count - 1; i >= 0; i--)
            {
                Pulse pulse = pulses[i];
                pulse.Update(dt);

                if (pulse.Bounds.Intersects(player.Bounds))
                {
                    score.Collect(player.CurrentPhase, pulse.ColorPhase);
                    pulses.RemoveAt(i);
                    if (score.Won || score.Lost)
                        break;
                }
                else if (!game.Arena.Intersects(pulse.Bounds))
                {
                    pulses.RemoveAt(i);
                }
            }

            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            if (game.State == GameState.Start)
                return;

            foreach (Pulse pulse in pulses)
            {
                if (pulse.ColorPhase == Phase.Cyan)
                    game.SpriteBatch.Draw(circle, pulse.Bounds, Color.Cyan);
                else
                    game.SpriteBatch.Draw(diamond, pulse.Bounds, Color.Orange);
            }
        }
    }
}
