# Phase Relay

Game Name: Phase Relay

Description Short: Adapt to automatic phase changes and collect matching energy pulses.

Description Long: Move around the arena as your energy phase automatically alternates between cyan and amber every four seconds. Incoming pulses vary in size and speed; collect matching pulses while avoiding mismatches. Reach the charge goal within the time limit. Losing all three lives or running out of time ends the round.

Genre: Action / Arcade

Platform: Windows PC / MonoGame

Credits: Original game, code and assets created with AI assistance using ChatGPT. Built with the MonoGame framework. Arial is used as a system font.

## Run

Open src/PhaseRelay.sln using Visual Studio 2022 and run the PhaseRelay project. The MonoGame content pipeline builds PNG textures and GameFont.spritefont. Restore NuGet packages and the local MGCB tool if required.

## Controls

WASD / arrows: Move. Phase switches automatically every four seconds. Enter: Start. P: Pause/resume. R: Restart after pause or end screen. Escape: menu from end screen or exit from title.

## Milestone

0.2 Vertical Slice — 20 charge in 60 seconds, automatic phase switching, randomized pulse phases, sizes and speeds, increasing difficulty, contact feedback and a saved best score.

The developer reported successful compilation and gameplay testing of this vertical slice on Windows. The playable Windows ZIP is in build/2VS. Peer review is pending.
