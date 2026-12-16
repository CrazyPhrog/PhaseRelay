# Code review

Game1 owns the state, content and HUD; InputHandler, Player and PulseManager are registered components. PulseManager owns the pulse list and depends on Player and ScoreManager for collision outcomes. Player also controls its automatic phase timer; Pulse stores its individual size and speed, while ScoreManager is engine-independent game logic. This keeps input, objects, scoring and the game loop separate. ScoreManager also saves the high score; a separate persistence class may be useful if that grows. Rectangle collision is intentionally simple and does not exactly match the round sprites.

Peer gameplay reviewer:
Date:
Actual observations and bugs:
Improvement suggestion:

The developer reported successful gameplay testing; actual peer review and peer observations are still pending.
