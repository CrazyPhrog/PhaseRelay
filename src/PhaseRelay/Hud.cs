using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PhaseRelay
{
    // Draws the menu, round information and results.
    public class Hud : DrawableGameComponent
    {
        private Game1 game;
        private Player player;
        private ScoreManager score;
        private SpriteFont font;
        private Texture2D pixel;
        private Texture2D logo;

        public Hud(Game1 game, Player player, ScoreManager score) : base(game)
        {
            this.game = game;
            this.player = player;
            this.score = score;
            DrawOrder = 3;
        }

        protected override void LoadContent()
        {
            font = Game.Content.Load<SpriteFont>("GameFont");
            font.Spacing = 3f;
            logo = Game.Content.Load<Texture2D>("TitleLogo");
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
        }

        protected override void UnloadContent()
        {
            if (pixel != null)
                pixel.Dispose();
        }

        private void DrawText(string text, int x, int y, Color color)
        {
            game.SpriteBatch.DrawString(font, text, new Vector2(x, y), color);
        }

        private void DrawCentered(string text, int y, Color color)
        {
            int x = (int)((GraphicsDevice.Viewport.Width - font.MeasureString(text).X) / 2);
            DrawText(text, x, y, color);
        }

        private void DrawBar(Rectangle bar, float amount, Color color)
        {
            // Chunky segments are styled like old arcade meters.
            const int segments = 12;
            int width = bar.Width / segments;
            int filled = (int)Math.Ceiling(MathHelper.Clamp(amount, 0, 1) * segments);

            for (int i = 0; i < segments; i++)
            {
                Rectangle part = new Rectangle(bar.X + i * width, bar.Y, width - 3, bar.Height);
                game.SpriteBatch.Draw(pixel, part, i < filled ? color : new Color(34, 41, 65));
            }
        }

        private void DrawPanel(Rectangle bounds, Color border)
        {
            game.SpriteBatch.Draw(pixel, bounds, border);
            Rectangle inner = new Rectangle(bounds.X + 2, bounds.Y + 2,
                bounds.Width - 4, bounds.Height - 4);
            game.SpriteBatch.Draw(pixel, inner, new Color(12, 15, 32));
        }

        private void DrawMenu()
        {
            DrawPanel(new Rectangle(120, 84, 720, 510), new Color(47, 78, 105));
            DrawCentered("SYSTEM ONLINE", 104, Color.Silver);
            game.SpriteBatch.Draw(logo, new Rectangle(208, 145, 544, 104), Color.White);
            DrawCentered("WASD / ARROWS: MOVE", 265, Color.White);
            DrawCentered("COLLECT 20 PULSES IN 60 SECONDS.", 300, Color.White);
            DrawCentered("PHASE CHANGES EVERY 4 SECONDS.", 335, Color.Cyan);
            DrawCentered("MATCH PULSES TO BUILD A STREAK.", 370, Color.White);
            DrawCentered("WRONG PHASE COSTS A LIFE.", 405, Color.Orange);
            DrawPanel(new Rectangle(320, 462, 320, 52), Color.Cyan);
            DrawCentered("ENTER  //  START", 478, Color.Cyan);
            DrawCentered("HIGH SCORE  " + score.BestScore, 545, Color.Silver);
        }

        private void DrawGameHud()
        {
            DrawPanel(new Rectangle(8, 5, 944, 98), new Color(47, 78, 105));
            Color phaseColor = player.CurrentPhase == Phase.Cyan ? Color.Cyan : Color.Orange;
            Color timerColor = player.PhaseTimeLeft <= 1f ? Color.Yellow : phaseColor;
            Color timeColor = score.TimeLeft <= 10f ? Color.Orange : Color.White;

            DrawText("CHG " + score.Charge + "/" + ScoreManager.Goal, 20, 10, Color.White);
            DrawText("LIVES " + score.Lives, 240, 10, Color.White);
            DrawText("TIME " + Math.Ceiling(score.TimeLeft) + "S", 405, 10, timeColor);
            DrawText("PHASE " + player.CurrentPhase, 640, 10, phaseColor);

            DrawBar(new Rectangle(20, 43, 192, 8), (float)score.Charge / ScoreManager.Goal, Color.Cyan);
            for (int i = 0; i < 3; i++)
            {
                Color color = i < score.Lives ? Color.Orange : new Color(34, 41, 65);
                game.SpriteBatch.Draw(pixel, new Rectangle(240 + i * 31, 42, 23, 10), color);
            }

            DrawBar(new Rectangle(405, 43, 170, 8), score.TimeLeft / ScoreManager.RoundTime, timeColor);
            DrawBar(new Rectangle(640, 43, 300, 8), player.PhaseTimeLeft / Player.PhaseDuration, timerColor);

            DrawText("SCORE " + score.Score + "  BEST " + score.BestScore, 20, 70, Color.Silver);
            DrawText("STREAK " + score.Streak, 440, 70, Color.White);
            DrawText("NEXT " + (player.CurrentPhase == Phase.Cyan ? "Amber" : "Cyan")
                + "  " + player.PhaseTimeLeft.ToString("0.0") + "s", 640, 70, timerColor);

            if (game.State == GameState.Playing && !string.IsNullOrEmpty(score.Feedback))
                DrawCentered(score.Feedback, 124, score.FeedbackIsDamage ? Color.Orange : Color.Cyan);
        }

        private void DrawResults()
        {
            DrawPanel(new Rectangle(140, 202, 680, 270), game.State == GameState.Lose ? Color.Orange : Color.Cyan);
            if (game.State == GameState.Paused)
            {
                DrawCentered("PAUSED", 250, Color.White);
                DrawCentered("P / ESC: RESUME", 310, Color.Cyan);
                DrawCentered("R: RESTART   M: MENU", 355, Color.White);
                return;
            }

            bool won = game.State == GameState.Win;
            DrawCentered(won ? "RELAY CHARGED!" : "SIGNAL LOST", 225, won ? Color.Cyan : Color.Orange);
            DrawCentered("SCORE " + score.Score + "   BEST " + score.BestScore, 278, Color.White);
            DrawCentered("CHARGE " + score.Charge + "/" + ScoreManager.Goal + "   BEST STREAK " + score.LongestStreak, 315, Color.Silver);
            DrawCentered("LIVES " + score.Lives + "   TIME LEFT " + Math.Ceiling(score.TimeLeft) + "S", 350, Color.Silver);
            if (score.NewBest)
                DrawCentered("NEW BEST SCORE!", 388, Color.Yellow);
            DrawCentered("ENTER/R: RETRY   M/ESC: MENU", 430, Color.White);
        }

        public override void Draw(GameTime gameTime)
        {
            if (game.State == GameState.Start)
                DrawMenu();
            else
            {
                DrawGameHud();
                if (game.State != GameState.Playing)
                    DrawResults();
            }
        }
    }
}
