# Design

Phase Relay uses one traditional MonoGame project with the standard content pipeline. Game1 coordinates the screen states and shared SpriteBatch. InputHandler is a GameComponent. Player, PulseManager and Hud are DrawableGameComponents. Pulse stores individual movement data; PulseManager spawns, updates, draws and removes the pulses. ScoreManager controls charge, lives, score, time, streak, round outcomes and local best-score persistence without referencing MonoGame.

The final game has:
- Retro pixel-art sprites and a circuit-board arena, segmented HUD meters, a pixel title image and an original pixel font.
- A 20-charge, 60-second objective and three lives.
- An automatic four-second phase timer with a countdown and warning ring.
- Random pulse phases, sizes of 14–36 pixels and variable speeds.
- Difficulty escalation through rising speed and spawn frequency.
- A streak bonus: +100 points for the first match, then an additional 25 per consecutive match up to +100 bonus per match. Actual damage resets the streak.
- Victory bonus for remaining time and lives.
- Win/lose/pause/retry states, title and results screen, and persistent score.
- A separate score-final.txt file because the final scoring rules differ from v0.2.

The code follows the component and manager organization of previous MonoGame coursework. Portability is demonstrated by the engine-independent score rules and state enums; MonoGame rendering and input would require a Unity adapter. No Unity implementation is supplied or tested.
