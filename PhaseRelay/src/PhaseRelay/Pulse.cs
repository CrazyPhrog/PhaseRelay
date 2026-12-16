using Microsoft.Xna.Framework;

namespace PhaseRelay
{
    public class Pulse
    {
        public Vector2 Position;
        public Vector2 Direction;
        public Phase ColorPhase;
        public float Speed;

        public Rectangle Bounds
        {
            get { return new Rectangle((int)Position.X - 10, (int)Position.Y - 10, 20, 20); }
        }

        public Pulse(Vector2 position, Vector2 direction, Phase colorPhase, float speed)
        {
            Position = position;
            Direction = direction;
            ColorPhase = colorPhase;
            Speed = speed;
        }

        public void Update(float dt)
        {
            Position += Direction * Speed * dt;
        }
    }
}
