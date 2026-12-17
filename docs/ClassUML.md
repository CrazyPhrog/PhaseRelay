# Class UML diagram

![Class UML](ClassUML.png)

MonoGame's Game owns a registered collection of components. Game1 coordinates the round and provides a shared SpriteBatch; InputHandler handles keyboard state; Player and PulseManager update during play; Hud draws menus and status last. PulseManager owns the collection of pulses and sends collision outcomes to ScoreManager.

```mermaid
classDiagram
    Game <|-- Game1
    GameComponent <|-- InputHandler
    DrawableGameComponent <|-- Player
    DrawableGameComponent <|-- PulseManager
    DrawableGameComponent <|-- Hud
    Game1 *-- InputHandler
    Game1 *-- Player
    Game1 *-- PulseManager
    Game1 *-- Hud
    Game1 *-- ScoreManager
    Game1 --> GameState
    Player --> InputHandler
    Player --> Phase
    Player ..> ScoreManager : damage flash
    PulseManager --> Player
    PulseManager --> ScoreManager
    PulseManager *-- Pulse
    Pulse --> Phase
    ScoreManager ..> Phase
    Hud --> Player
    Hud --> ScoreManager
    class Game1{
      +State
      +Arena
      -StartGame()
      #Update()
      #Draw()
    }
    class Player{
      +Position
      +CurrentPhase
      +PhaseTimeLeft
      +Reset()
    }
    class Pulse{
      +Position
      +Direction
      +Size
      +Speed
      +Bounds
      +Update()
    }
    class PulseManager{
      -pulses
      -SpawnPulse()
      +Reset()
    }
    class InputHandler{
      +IsKeyDown()
      +KeyPressed()
    }
    class ScoreManager{
      +Charge
      +Lives
      +TimeLeft
      +Streak
      +Score
      +BestScore
      +Collect()
      +Reset()
      +FinishRound()
    }
    class Hud{
      -DrawGameHud()
      -DrawMenu()
      -DrawResults()
    }
```
