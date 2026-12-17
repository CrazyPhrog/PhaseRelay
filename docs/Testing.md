# Final verification checklist

The POC and Vertical Slice were previously reported working. On December 17 the developer reported that the final version ran successfully after the readability revision. The final Windows ZIP has been uploaded. Items below are a manual regression checklist, not a claim that each was separately reported as passed.

- [x] Title and retro content pipeline assets load (developer screenshot and successful launch report).
- [ ] Pixel sprites stay sharp and the segmented meters, title instructions and HUD text fit the window with clearly separated letters and words.
- [ ] Movement works and stays within the arena.
- [ ] Phase switches automatically every four seconds; countdown and warning ring agree.
- [ ] Variable pulse sizes and speeds are visible and use matching collision bounds.
- [ ] The first three matching pulses give 100, 125 and 150 points; streak increases and longest streak is recorded.
- [ ] Wrong-phase damage costs one life, resets streak and flashes the player for a short cooldown.
- [ ] Incompatible pulses during invulnerability do not take another life.
- [ ] 20 charge wins; three hits or timeout loses.
- [ ] Win bonus is remaining whole seconds × 10 plus remaining lives × 100.
- [ ] Results show score, best, charge, lives, remaining time and longest streak.
- [ ] Pause with P/Escape or focus loss freezes phase, movement and time; resume works.
- [ ] Retry resets lives, phase timer, pulses, score and streak.
- [ ] Return to title works.
- [ ] Best score persists after reopening the final version (separate score-final.txt).
- [ ] Published Windows build works when extracted from the final ZIP.

## Observations and fixes
The first pixel-font version showed cramped, difficult-to-read text in the running game. The fix increased the font size and character spacing, enabled kerning and shortened menu/HUD labels. The developer reported that the game worked after applying the fix. The uploaded ZIP was confirmed present on GitHub; its executable has not been independently run.
