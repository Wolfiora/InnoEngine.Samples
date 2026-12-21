# InnoEngine Samples

Install the .NET 10 SDK pinned by `global.json` and place InnoEngine beside this repository.

```sh
dotnet run --project ../InnoEngine/entry/InnoEngine.Editor -- ./FlappyBird
```

Open `Assets/FlappyBird/FlappyBird.iscene` and enter Play. See the [game guide and credits](FlappyBird/Assets/FlappyBird/README.md).

The single `FlappyBird/Plugins/rendering-2d.iplugin` archive includes Canvas. The Editor mounts the package read-only and generates the IDE solution and Library cache locally.
