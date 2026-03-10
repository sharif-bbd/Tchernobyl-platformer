# Architecture

Proposal for the core game architecture. The game must be 100% deterministic so that inputs can be logged, sent to a headless server, and replayed to verify results. A fixed 60Hz timestep is used to guarantee determinism.

## GameState

Static class (could also use singleton instead). Holds all relevant game state and acts as the root of the actor tree.

```csharp
static class GameState {
    private static ulong Frame;     // frame counter
    static Character Alexei, Boris; // holds references to all things relevant to gamestate

    static void Tick();             // iterate the gamestate
    static void Render();           // render the gamestate

    static void Reset();            // restart game
}
```

## IActor

Interface that represents all things that alter the gamestate. Actor methods receive no arguments, they access shared state through static classes. Also relevant inputs are accessed through static classes.

```csharp
interface IActor {
    void Update();  // alter the gamestate in a deterministic way
    void Draw();    // render instance, must not alter gamestate in any way!
}
```

Possible actors are the two characters: alexei and boris. Also moving platforms or other things could be actors, even levels.

## InputHandler

Static class (could also use singleton instead). Manages the input and provides access to a unified InputState. Holds its state until next call to resample.

```csharp
static class InputHandler {
    static void SampleInput();             // set inputs from active readings
    static void SetInputState(InputState); // set inputstate manually

    static InputState GetInputState();     // get currently set inputs

    static void SwapPlayers();             // swaps the player's controllers
    static void ChangeSettings();          // applies possible button rebinds
}

struct InputState {
    GamePadState InputPlayerA;  // input for alexei
    GamePadState InputPlayerB;  // input for boris
}
```

## Possible Game Loops

When running the game normally, the gameloop could look something like this.

```csharp
while (true) {
    InputHandler.SampleInput();
    GameState.Tick();
    GameState.Render();
}
```

When simulating a replay in headless mode, this could look like:

```csharp
foreach (InputState s in inputLog) {
    InputHandler.SetInputState(s);
    GameState.Tick();
}
```
