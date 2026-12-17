# Developer log

## v0.1 — Proof of Concept
The first milestone focused on the phase mechanic: movement, switching phases manually, absorbing matching pulses and avoiding mismatches. It used a shorter 8-charge / 30-second round and a repeatable spawn pattern. The source was simplified into a traditional MonoGame project following earlier class assignments: Game1, InputHandler, Player, Pulse, PulseManager and ScoreManager. The developer reported it compiled and played successfully, and the POC build was committed to GitHub.

## v0.2 — Vertical Slice
Manual switching was replaced by automatic phase rotation every four seconds. A countdown helps players plan movement rather than react blindly. Pulse sizes and speeds vary, with increasingly frequent and faster pulses. The goal became 20 charge in 60 seconds. Local best scores and round feedback were added. The developer reported successful gameplay testing and uploaded a Windows release ZIP. Source and build organization was corrected while retaining the POC and vertical-slice build archives.

## v1.0 — Final source revision
The final revision retains the tested vertical-slice core loop and adds replay incentives through streak points, time/life bonuses and a longest-streak result. Hud derives from DrawableGameComponent so Game1 no longer handles all text and interface rendering. Charge, remaining time and phase progress bars help the player plan. The warning ring and damage flash improve feedback, and results show charge, longest streak, score and best score. The final scoring system uses a new local score file rather than comparing incompatible scores against v0.2. Menu navigation and focus-loss pause behavior were refined.

## Final visual polish
The final design uses low-resolution original pixel-art sprites, a dark circuit-board arena, original pixel title art, segmented meters, an original bundled 5x7 pixel TrueType font and nearest-neighbor texture sampling. This is a visual change only: the phase rules, pulse sizes and speeds, scoring, round timing and controls remain unchanged.

## Readability iteration
The initial pixel text was too tightly spaced in a real game screenshot. The final visual patch increases the SpriteFont size to 16 points, restores glyph advance/kerning, adds three pixels of character spacing and shortens HUD and menu labels to improve legibility. The font remains the original bundled arcade-style asset.

## Design decisions and tradeoffs
- Kept the single-screen arena and one primary gameplay verb to meet the available time.
- Used MonoGame's Content.Load and DrawableGameComponents, matching classroom patterns rather than introducing a large engine abstraction.
- Input and rendering are framework-specific, while the scoring and round rules use ordinary C#.
- Rectangle collision is simple and consistent with the sprite bounds, although it overestimates collision around circular and diamond sprites.
- Used shape and color together for phase identification.
- Kept file persistence inside ScoreManager for simplicity; a dedicated storage class would be preferable if the save system grows.
- Added a small Hud class because the game coordinator was carrying too much presentation responsibility.
- The game is keyboard-only, fixed-resolution, and has no audio; these are known limitations.

## Verification status
POC and vertical slice were reported tested by the developer. The developer confirmed that the final readable-font revision ran successfully after correcting tightly spaced text. A standalone Windows x64 build was exported, zipped and uploaded to GitHub. Individual final gameplay checklist items and execution of the extracted release ZIP were not separately confirmed; no independent peer review was supplied.
