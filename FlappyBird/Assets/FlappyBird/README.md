# Flappy Bird

Open `Assets/FlappyBird/FlappyBird.iscene` and enter Play. Press Space or Up, or click PLAY, to start. Click or press Space to flap. Use TRY AGAIN, Space or Enter to restart. Press N or click the sun or moon to change lighting.

Open `InnoProject.sln` in Rider. The Editor generates the solution and the Game, Editor and Test script projects from `Assets`. Keep these generated files, `Library` and `Builds` out of Git.

The [Play tests](Tests/FlappyBirdPlay.test.cs) run on a separate preview of the open scene. After stepping, read the controller from the updated scene snapshot. Its phase and score are serialized for the preview and hidden from the Inspector. Starting the game resets both values.

## Rendering and authoring

The project bundles the full Rendering2D package, including its Scene and Game views, asset editors, Inspector controls and project settings. The Canvas on Flappy Bird UI opens its [RML document](UI/FlappyBird.rml) on the session HUD. Leave Screen Space checked so the controls stay aligned to the viewport as the camera moves. The [Flight input profile](Input/Flight.iasset) binds keyboard and pointer controls. HUD buttons consume their clicks before the gameplay tap action runs. To inspect the running scene, open `FlappyBird.iscene`, enter Play from the toolbar and select Game. The Play tests use their own preview and leave the toolbar in Edit mode.

[BirdFlight](Animation/BirdFlight.ianimation) binds the Sprite Renderer’s sprite property to the Idle and Flap motions. The Flying parameter changes state when a run starts or ends. The Animation editor owns playback timing. The [practice tiles](~Authoring/PracticeTiles.iasset) and [isometric practice map](~Authoring/PracticeMap.iasset) demonstrate the brush and neighbor rules without shipping in the Player.

On first open, the Editor discovers script-defined asset types during activation. It retries pending native data assets once those types are available. No source edits or manual reimport are required.

## Structure

- `FlappyBird.iscene` stores the camera, Canvas, backgrounds, ground, bird, one positioned pipe prefab preview, and lights. Named empty objects group the hierarchy. The Canvas references `UI/FlappyBird.rml` directly. The ready screen displays several live prefab pipes and animates the bird beside the start panel; starting a run takes over those pipes without replacing them.
- `Prefabs/PipePair.iprefab` contains the upper and lower sprite objects and their `FlappyBirdPipe` behavior. New obstacles are instantiated from this prefab and destroyed after leaving the screen, keeping the live scene bounded. `Prefabs/Red Pipe Pair.iprefab` uses the red pipe sprites and a nonzero vertical speed range; `FlappyBirdController.movingPipeChance` controls how often it replaces the green pair.
- `Gameplay/FlappyBirdController.cs` is a `GameBehavior` on the Canvas object. It owns game state, flight and collision rules, scoring, audio cues, prefab spawning, and Canvas button events. Scene and audio references are serialized in the Inspector.
- `Gameplay/FlappyBirdBird.cs` drives the Flying parameter in BirdFlight and moves the bird light. `Gameplay/FlappyBirdPipe.cs` controls one prefab instance: each placement samples a vertical speed between `minVerticalSpeed` and `maxVerticalSpeed` and a direction, and the gap bounces inside the same range used for static gaps, so pipe ends never enter the view.
- `UI/FlappyBird.rml` contains the start, score, and death screens.

The game reads and atomically writes the best score as UTF-8 decimal text under `flappy-bird/best-score.txt` using `InnoEngine.Storage.Storage`. Editor Play and the exported Player keep separate storage directories.

The sun shaft uses Style0 for daylight and pipes. Style1 lights the night sky independently. The controller owns day and night switching and high-score persistence.

The camera uses an orthographic size of 5.12. Player output defaults to 1280 × 720. The Canvas uses a 910 × 512 design size.

The original sprites and sounds were selected from [FLwolfy/Flappy-Bird-Plus](https://github.com/FLwolfy/Flappy-Bird-Plus), licensed under the MIT license in `ASSET_LICENSE.txt`. The UI fonts retain their license in `UI/LICENSE.txt`.
