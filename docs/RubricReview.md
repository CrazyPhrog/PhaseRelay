# Phase Relay — Final Rubric Review

December 17, 2026

This review is based on the final source and the developer's reported successful launch. The POC and vertical slice were reported playtested; individual final regression checks and an independent peer review have not been supplied.

## Win, lose and restart
Game1 uses the GameState enum to distinguish Start, Playing, Paused, Win and Lose. ScoreManager tracks the charge goal, lives and time. Collecting 20 matching pulses wins; running out of time or losing all three lives loses. Pressing Enter or R on the results screen starts a fresh round by resetting the score, player position, phase timer and active pulses. The source implements all required states.

## Replay value
The early prototype used a repeatable sequence, but the final version spawns randomized pulse phases, positions, sizes and speeds. Automatic phase changes every four seconds encourage players to plan interceptions. Consecutive correct matches increase the streak bonus, while damage resets the streak. A saved best score, time bonus and life bonus encourage players to try improving their previous result.

## Separation of concerns
Game1 manages the game loop and screen states. Player handles movement and phase timing; Pulse stores individual pulse data; PulseManager controls spawning, updating, collision and removal; ScoreManager owns scores, lives and time; InputHandler reads keys; and Hud displays the title, status, feedback and results. Hud was separated from Game1 during final development to keep rendering and game-state coordination distinct.

## Single responsibility principle
The classes have small, recognizable jobs. The main limitation is that ScoreManager also handles high-score storage and PulseManager combines spawning, collision and drawing. These choices keep the classroom-style project straightforward, but a larger game could split persistence, spawners and collision resolution into separate classes. Short comments and the developer log explain important decisions.

## GameComponents and dependency management
InputHandler inherits GameComponent. Player, PulseManager and Hud inherit DrawableGameComponent. Game1 constructs them, passes the small number of required dependencies through their constructors and registers them in Components. UpdateOrder makes input available before player movement and pulse collision; DrawOrder draws the HUD above the entities. A shared SpriteBatch avoids multiple redundant drawing systems. MonoGame DesktopGL, MGCB and .NET are declared in the project and tool manifest. The published executable bundles its runtime. ScoreManager and the state/phase enums do not depend on MonoGame and can be reused in another compatible C# environment; movement, collision, content loading and input would need adaptation to Unity.

## Documentation
The README contains the official game name, a short description under 80 characters, long description, credits, genre and controls. DeveloperLog.md records the reasoning and technical debt. Postmortem.md answers the architecture, portability, maintainability, scope and lessons-learned questions. ClassUML.png and ClassUML.md document the class structure. Testing.md records the observed readability issue and the developer's successful launch report.

## Final deliverables
- Source: src/PhaseRelay.sln and src/PhaseRelay/
- Final playable archive: build/3Final/PhaseRelay_Final.zip
- Final release notes: build/3Final/ReleaseNotes.txt
- POC and vertical slice archives: build/1POC/ and build/2VS/
