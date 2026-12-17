# Phase Relay

**Game Name:** Phase Relay

**Description Short:** Adapt to changing phases, collect pulses, and build a high-scoring streak.

**Description Long:** Phase Relay is a single-player 2D arcade game set in an energy chamber. Move around incoming energy pulses and absorb the ones that match your current phase. The player automatically switches between cyan and amber every four seconds, shown by a phase countdown and warning ring. Pulses spawn at different sizes and speeds, and the pace increases as the round progresses. Collect 20 matching pulses within 60 seconds to charge the relay. Wrong-phase collisions cost a life and reset the scoring streak; three lost lives or a timeout ends the round. Consecutive matches earn increasing bonus points, and winning awards time and remaining-life bonuses. Randomized rounds and a locally saved best score encourage replay.

**Platform:** Windows PC; MonoGame DesktopGL / C# / .NET 8

**Genre:** Action

**Credits:** Axel Carmona, project developer and designer of the original game concept. Source, procedural PNG assets, and documentation developed with AI assistance using ChatGPT. Built using the open-source MonoGame framework and the Microsoft .NET platform. No external music or asset packs are included. The retro artwork uses original low-resolution PNG textures and pixel title lettering; the interface uses an original bundled Phase Relay Pixel TrueType font through MonoGame SpriteFont.

## Controls

- WASD / arrow keys: move.
- Enter: start or retry.
- P / Escape: pause or resume.
- R: restart from pause or results.
- M: return to main menu from pause or results.
- Escape: return to menu from results; exit from title.

## Run from source

Open src/PhaseRelay.sln in Visual Studio 2022. Restore NuGet packages and the MonoGame content tool, then run PhaseRelay. The content pipeline builds the PNG textures and GameFont.spritefont.

This is the final v1.0 source revision. The developer confirmed that the readable-font version ran successfully and uploaded the standalone Windows release. Download the final build from build/3Final/PhaseRelay_Final.zip, extract the entire archive and run PhaseRelay.exe. Earlier POC and Vertical Slice builds are preserved in build/1POC and build/2VS.

## Documentation

- docs/ClassUML.md and docs/ClassUML.png: class relationships.
- docs/DeveloperLog.md: design decisions and technical debt.
- docs/Postmortem.md: architecture, reusability, scope and reflection.
- docs/Testing.md: final testing checklist and recorded observations.
- docs/RubricReview.md: written final rubric review.
- docs/VerticalSliceReview.md: previous code review and peer review form.
