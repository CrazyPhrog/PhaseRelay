# Design
Game1 coordinates states, shared SpriteBatch and HUD. InputHandler is a GameComponent. Player and PulseManager are DrawableGameComponents. Pulse is the small moving object managed by PulseManager. ScoreManager handles charge, lives, time, outcomes and high score without using MonoGame. GameState and Phase are enums. The content pipeline loads the textures and SpriteFont.

This follows the same general component and manager pattern used in the earlier Breakout coursework. ScoreManager and the enums are portable C#; the input, sprite drawing, movement and collision code use MonoGame APIs and would need an adapter or conversion for Unity. Unity has not been tested.

The vertical slice adds automatic phase switching every four seconds, variable-size and variable-speed pulses, increasing difficulty, contact feedback, a score bonus on victory, and local best-score storage. Player owns its phase timer; Game1 displays it. PulseManager chooses each new pulse size (14–36 pixels) and speed (100–240 pixels per second, increasing with elapsed time up to 330). Pulse calculates its drawing and collision bounds from Size. ScoreManager still does not reference MonoGame; persistence is included here because it is small. If this feature expands, extract it into a separate class.

Source prepared with AI assistance. The developer reported successful compilation and playtesting of the vertical slice on Windows; Unity portability has not been tested.
