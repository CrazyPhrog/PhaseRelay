# Design
Game1 coordinates states, shared SpriteBatch and HUD. InputHandler is a GameComponent. Player and PulseManager are DrawableGameComponents. Pulse is the small moving object managed by PulseManager. ScoreManager handles charge, lives, time, outcomes and high score without using MonoGame. GameState and Phase are enums. The content pipeline loads the textures and SpriteFont.

This follows the same general component and manager pattern used in the earlier Breakout coursework. ScoreManager and the enums are portable C#; the input, sprite drawing, movement and collision code use MonoGame APIs and would need an adapter or conversion for Unity. Unity has not been tested.

The POC uses a repeatable seed, fixed speed, alternating phases and a short round; the vertical slice extends these systems.

Source prepared with AI assistance. Compile and playtest before asserting functionality.
