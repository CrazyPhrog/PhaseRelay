using System;

namespace PhaseRelay
{
    // This class contains the game rules without depending on MonoGame.
    public class ScoreManager
    {
        public const int Goal = 8;
        public const float RoundTime = 30f;
        public int Charge { get; private set; }
        public int Lives { get; private set; }
        public float TimeLeft { get; private set; }
        public int BestScore { get; private set; }
        private float hitTimer;

        public int Score
        {
            get { return Charge * 100; }
        }

        public bool Won
        {
            get { return Charge >= Goal; }
        }

        public bool Lost
        {
            get { return Lives <= 0 || TimeLeft <= 0; }
        }

        public void Reset()
        {
            Charge = 0;
            Lives = 3;
            TimeLeft = RoundTime;
            hitTimer = 0;
        }

        public void Update(float elapsedTime)
        {
            TimeLeft = Math.Max(0, TimeLeft - elapsedTime);
            hitTimer = Math.Max(0, hitTimer - elapsedTime);
        }

        public void Collect(Phase playerPhase, Phase pulsePhase)
        {
            if (playerPhase == pulsePhase)
            {
                if (Charge < Goal)
                    Charge++;
            }
            else if (hitTimer <= 0 && Lives > 0)
            {
                Lives--;
                hitTimer = 0.8f;
            }
        }

        public void FinishRound()
        {
            if (Score > BestScore)
                BestScore = Score;
        }
    }
}
