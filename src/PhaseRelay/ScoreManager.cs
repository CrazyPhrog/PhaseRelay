using System;
using System.IO;

namespace PhaseRelay
{
    // This class contains the game rules without depending on MonoGame.
    public class ScoreManager
    {
        public const int Goal = 20;
        public const float RoundTime = 60f;
        public int Charge { get; private set; }
        public int Lives { get; private set; }
        public float TimeLeft { get; private set; }
        public int BestScore { get; private set; }
        private float hitTimer;
        private float feedbackTimer;
        public string Feedback { get; private set; }
        private string savePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PhaseRelay", "score.txt");

        public ScoreManager()
        {
            try
            {
                if (File.Exists(savePath))
                {
                    int saved;
                    if (int.TryParse(File.ReadAllText(savePath), out saved) && saved >= 0)
                        BestScore = saved;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        public int Score
        {
            get
            {
                if (Won && Lives > 0)
                    return Charge * 100 + (int)TimeLeft * 10 + Lives * 100;
                return Charge * 100;
            }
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
            feedbackTimer = 0;
            Feedback = "";
        }

        public void Update(float elapsedTime)
        {
            TimeLeft = Math.Max(0, TimeLeft - elapsedTime);
            hitTimer = Math.Max(0, hitTimer - elapsedTime);
            feedbackTimer = Math.Max(0, feedbackTimer - elapsedTime);
            if (feedbackTimer == 0)
                Feedback = "";
        }

        public void Collect(Phase playerPhase, Phase pulsePhase)
        {
            if (playerPhase == pulsePhase)
            {
                if (Charge < Goal)
                    {
                        Charge++;
                        Feedback = "+1 charge";
                        feedbackTimer = 0.6f;
                    }
            }
            else if (hitTimer <= 0 && Lives > 0)
            {
                Lives--;
                hitTimer = 0.8f;
                Feedback = "Wrong phase!";
                feedbackTimer = 0.6f;
            }
        }

        public void FinishRound()
        {
            if (Score <= BestScore)
                return;

            BestScore = Score;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(savePath));
                File.WriteAllText(savePath, BestScore.ToString());
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
