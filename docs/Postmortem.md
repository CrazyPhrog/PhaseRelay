# Phase Relay — Final Project Postmortem

## Class UML diagram
See ClassUML.png and ClassUML.md in this folder.

## What dependencies does the game have, and how were they handled?
The game depends on MonoGame DesktopGL, the MonoGame Content Builder Task/MGCB tool and .NET 8. Dependencies are declared in the project file and local tool manifest. Textures and the SpriteFont are built with Content.mgcb. Game1 constructs and registers its components, sharing one SpriteBatch. ScoreManager and the Phase/GameState enums contain ordinary C# without MonoGame references. The published Windows build includes the required runtime, so a player can run it without separately installing .NET.

## How did the class/component design work? What would change if starting over?
The design follows previous Breakout coursework: Game1 handles the application and state, InputHandler reads keys, Player controls movement and the phase timer, Pulse holds data, PulseManager controls spawning and collision, ScoreManager handles round rules, and Hud displays information. Components are updated and drawn through MonoGame rather than each being manually called by a large game loop. The Hud was split out of Game1 in the final revision. If starting over, separating engine-independent movement/collision from drawing and moving persistence into a dedicated class would improve portability further.

## How reusable is the code?
The source contains nine C# files. ScoreManager and GameState/Phase are directly portable ordinary C# (154 out of 757 physical C# lines, about 20%). The remaining 80% lives in files that reference or directly launch MonoGame; this is a conservative file-level measurement, not a claim that all of those lines are impossible to reuse. By design judgment, approximately 40% is game-specific rules and presentation and approximately 60% is platform-oriented code or integration. These estimates are not mutually exclusive with the 21% directly portable measurement, because game rules can be portable even when specific to this game. A Unity port would reuse the score logic and enums, but require new input, rendering, movement and collision adapters.

## How maintainable is the code?
The source has clearly named classes and configurable constants for the goal and phase interval. Adding a pulse type would primarily affect Pulse and PulseManager; adding score bonuses affects ScoreManager; changing the HUD affects Hud. Additional levels would require an arena/level manager because the current project intentionally has one arena. Rectangle collision, file persistence in the score class, fixed resolution and the lack of audio are technical debt or deliberately deferred features.

## Did the game finish? How did scope match the time?
The POC and vertical slice were implemented and tested by the developer. The final implementation includes the full gameplay loop and planned polish features. The developer reported that it ran successfully after fixing pixel-font readability and uploaded a standalone Windows build. The scope remained modest: one arena, controllable movement, automatic phase changes, variable pulses, clear outcomes and replay through high scores. The planned game scope was completed. Future improvements include sound, controller support and additional arenas. Individual final checklist items and the extracted release program have not been independently verified; actual peer feedback is still pending.

## If the proposal could be redone, what would change?
Plan the automatic phase switching and its HUD warning earlier, establish the scoring rules before saving high scores, and reserve dedicated time for playtesting and release packaging. Additional arenas, sound, controller support and more exact collision could be future work rather than requirements for the initial project.
