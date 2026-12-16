using Microsoft.Xna.Framework;

namespace PhaseRelay
{
    public class Pulse
    {
        public Vector2 Position;
        public Vector2 Direction;
        public Phase ColorPhase;
        public float Speed;
        public int Size;

        public Rectangle Bounds
        {
            get { return new Rectangle((int)Position.X - Size / 2, (int)Position.Y - Size / 2, Size, Size); }
        }

        public Pulse(Vector2 position, Vector2 direction, Phase colorPhase, float speed, int size)
        {
            Position = position;
            Direction = direction;
            ColorPhase = colorPhase;
            Speed = speed;
            Size = size;
        }

        public void Update(float dt)
        {
            Position += Direction * Speed * dt;
        }
    }
}
