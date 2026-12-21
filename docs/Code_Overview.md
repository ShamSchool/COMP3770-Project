# Timefall code documentation

| Class | Purpose and relationships |
| --- | --- |
| PlayerMovement | Handles player movement and jumping; checks the PauseMenu state. |
| TimeWarpManager | Switches past/present objects and notifies WarpAudio after a successful swap. |
| HazardContact | Requests a respawn through PlayerRespawn when the player touches a hazard. |
| PlayerRespawn | Returns the player to the level start or saved checkpoint and notifies WarpAudio of death. |
| CheckpointTerminal | Updates PlayerRespawn when the player activates a terminal with F. |
| EnemyMovement | Moves an enemy and turns it at obstacles or ledges using Rigidbody2D and SpriteRenderer. |
| WarpAudio | Plays music and effects in response to TimeWarpManager and PlayerRespawn events. |
| MainMenu | Displays menu panels and creates LevelButton instances. |
| LevelButton | Loads the scene selected from MainMenu. |
| PauseMenu | Pauses, resumes, restarts, or returns to the main menu. |
| MovingBackground | Scrolls a UI RawImage background. |
| MovingProps | Moves and wraps UI props using RectTransform. |
| NPCInteraction | Displays DialoguePage text and audio when a nearby player presses F. |
| DialoguePage | Stores dialogue text and optional audio for NPCInteraction. |
| CoinCounter | Creates coin pickups and displays the collected count. |
| CoinPickup | Animates a coin and notifies CoinCounter when the player collects it. |
| FallingPlatform | Drops after player contact and resets after a delay. |
| LevelExitTerminal | Loads the next level or returns to the main menu when the player uses the exit. |
| LevelStats | Displays elapsed level time and the PlayerRespawn death count. |
| MovingPlatform | Travels between endpoints and carries a player standing on it. |
| PlacedTurretLasers | Repeatedly warns and fires straight left from placed turret cells. |
| PlayerAnimation | Updates player animation parameters and handles death animation state. |
| SoundManager | Applies pause-menu volume and mute settings. |
| SwapDistortion | Pulses a post-processing volume after a successful time swap. |
| SwapFailAnimation | Flashes the player and triggers a camera impulse after a failed time swap. |
| LevelProgress | Stores unlocked level progress using PlayerPrefs. |
| MenuAudio | Plays and fades menu music and plays UI sound effects. |
| RobotSound | Plays a movement-dependent robot motor loop with distance and stereo effects. |
| UIButtonSound | Plays menu sounds for pointer and keyboard interactions with UI controls. |
