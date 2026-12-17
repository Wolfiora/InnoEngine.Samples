# Flappy Bird

在 Inno Editor 中打开项目资产 `Assets/FlappyBird/FlappyBird.iscene`，点击顶部 Play。Game 面板运行的就是该场景；Player 也以同一个场景为启动场景。点击 **PLAY** 或按 **Space** / **Up Arrow** 开始；游戏中按键或点击拍翅；死亡后点击 **TRY AGAIN** 或按 **Space** / **Enter** 重开。点击画面右上角的月亮或太阳，或按 **N**，切换昼夜。

项目的场景、prefab、脚本、美术、音频和 UI 源文件均位于 `Assets/FlappyBird`。`Plugins/*.iplugin` 是 Rendering2D 与 Canvas 的引擎扩展安装包，不是游戏场景的来源。Inspector 中组件的 `Source: InnoPlugin/Runtime` 指组件类型的程序集来源。Play 时可编辑独立的运行副本，但不能保存它；退出 Play 后所有临时修改消失，原场景保持原样。

Open `InnoProject.sln` in Rider. The Editor generates the solution and the Game, Editor and Test script projects from `Assets`. Keep these generated files, `Library` and `Builds` out of Git.

The [Play tests](Tests/FlappyBirdPlay.test.cs) run on a separate preview of the open scene. After stepping, read the controller from the updated scene snapshot. Its phase and score are serialized for the preview and hidden from the Inspector. Starting the game resets both values.

## Rendering and authoring

The sample bundles a focused Rendering2D package with the runtime, Game viewport and camera gizmos. Open the Game viewport to see the 2D camera output. The custom Scene viewport, asset editors, Inspector drawers and project settings panels from the [previous authoring package](https://github.com/Wolfiora/InnoEngine.Samples/blob/6f31d39545d19e44338d89fdd550646fa7a7f8fc/FlappyBird/Plugins/rendering-2d.iplugin) depend on older Editor APIs and are unavailable in this package. The separate Canvas package renders the game's RML interface.

The animation clip [BirdFlight](~Authoring/BirdFlight.iasset), [practice tiles](~Authoring/PracticeTiles.iasset) and [tilemap](~Authoring/PracticeMap.iasset) retain their original data and asset IDs. They use the engine's native `.iasset` importer. These exercises stay in `~Authoring` and are excluded from the Player.

On a cold import with InnoEngine `d5b24a73d`, the Editor can report `ASSET-IMPORT` for these three exercises before the Rendering2D script types are available. The same files import successfully after script activation. The playable scene has no dependency on the exercises.

## Structure

- `FlappyBird.iscene` stores the camera, Canvas, backgrounds, ground, bird, one positioned pipe prefab preview, and lights. Named empty objects group the hierarchy. The Canvas references `UI/FlappyBird.rml` directly. The ready screen displays several live prefab pipes and animates the bird beside the start panel; starting a run takes over those pipes without replacing them.
- `Prefabs/PipePair.iprefab` contains the upper and lower sprite objects and their `FlappyBirdPipe` behavior. New obstacles are instantiated from this prefab and destroyed after leaving the screen, keeping the live scene bounded. `Prefabs/Red Pipe Pair.iprefab` uses the red pipe sprites and a nonzero vertical speed range; `FlappyBirdController.movingPipeChance` controls how often it replaces the green pair.
- `Gameplay/FlappyBirdController.cs` is a `GameBehavior` on the Canvas object. It owns game state, flight and collision rules, scoring, audio cues, prefab spawning, and Canvas button events. Scene and audio references are serialized in the Inspector.
- `Gameplay/FlappyBirdBird.cs` animates three serialized sprite references and moves the bird light. `Gameplay/FlappyBirdPipe.cs` controls one prefab instance: each placement samples a vertical speed between `minVerticalSpeed` and `maxVerticalSpeed` and a direction, and the gap bounces inside the same range used for static gaps, so pipe ends never enter the view.
- `UI/FlappyBird.rml` contains the start, score, and death screens.

最高分通过脚本公开的 `InnoEngine.Storage.Storage` 保存为 UTF-8 十进制文本，键为 `flappy-bird/best-score.txt`。首次启动没有存档时按 0 分处理；每次刷新最高分都会立即原子写入，下一次启动读取。Editor Play 的存档位于项目的 `Library/PersistentData/inno.editor.play/Storage/flappy-bird/best-score.txt`；导出的 macOS Player 使用系统用户数据目录下的 `InnoEngine/flappybird/Storage/flappy-bird/best-score.txt`。两者是独立存档，因此 Editor 中的最佳分数不会自动带进导出游戏。

场景中的 `Day Sky/Sun shaft` 是一盏向右下方照射的 `Light2D` 聚光灯。日间天空、地面和水管接收 Style0；夜空的星光使用 Style1，水管不接收星光，所以星光只照亮夜空，不会盖过前景水管。昼夜切换和最高分存取都由 Canvas 物体上的 `FlappyBirdController` 管理。

`Main Camera` 的 `orthographicSize` 为 5.12，画面宽高比由实际 Game View / Player 渲染目标决定；本项目的 Player 设置为 1280×720（16:9）。Camera 的 `referenceResolution` 同为 1280×720，但它只用于启用 Pixel Perfect 时的参考分辨率，不是独立的 aspect ratio 开关。场景中的 Canvas 为 910×512 设计尺寸，在 16:9 画面内显示。

The original sprites and sounds were selected from [FLwolfy/Flappy-Bird-Plus](https://github.com/FLwolfy/Flappy-Bird-Plus), licensed under the MIT license in `ASSET_LICENSE.txt`. The UI fonts retain their license in `UI/LICENSE.txt`.
