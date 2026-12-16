# Playtest checklist
- [ ] Game launches and all textures/font load.
- [ ] WASD/arrows move the player; movement stays in bounds.
- [ ] The phase switches automatically every four seconds; Space does not change phase.
- [ ] Countdown displays remaining phase time and warns in the last second.
- [ ] Phase countdown pauses with the game and resets on restart.
- [ ] Pulses spawn at visibly different sizes and move at different speeds.
- [ ] Collision rectangles scale with the pulse sizes.
- [ ] A matching pulse adds charge; a mismatch costs a life.
- [ ] Short damage cooldown prevents immediate repeated damage.
- [ ] Goal reached: win screen.
- [ ] Three hits or timer expired: lose screen.
- [ ] Pause freezes gameplay; restart resets round.
- [ ] Build launches from an extracted ZIP.

The developer reported completing the manual gameplay checklist for the vertical slice. The target-environment results have not been independently verified here. Record any further failures and fixes below.
- [ ] Speed and spawn frequency increase as time passes.
- [ ] Contact feedback is shown on damage and collection.
- [ ] Best score persists after closing and reopening.
