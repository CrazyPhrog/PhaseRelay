using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace PhaseRelay
{
    public class InputHandler : GameComponent
    {
        private KeyboardState current;
        private KeyboardState previous;

        public InputHandler(Game game) : base(game)
        {
            UpdateOrder = 0;
        }

        public override void Update(GameTime gameTime)
        {
            previous = current;
            current = Keyboard.GetState();
            base.Update(gameTime);
        }

        public bool IsKeyDown(Keys key)
        {
            return current.IsKeyDown(key);
        }

        public bool KeyPressed(Keys key)
        {
            return current.IsKeyDown(key) && previous.IsKeyUp(key);
        }
    }
}
