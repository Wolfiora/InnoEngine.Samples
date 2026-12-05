using InnoEditor.PlayMode;
using InnoEngine.Input;
using InnoEngine.Scene;

namespace FlappyBird.Tests;

/// <summary>Plays FlappyBird in paused, seeded preview copies of the open scene.</summary>
public sealed class FlappyBirdPlayTests
{
    /// <summary>Checks that the game waits on the title screen until Space starts a run.</summary>
    /// <param name="context">The seeded preview of the open FlappyBird scene.</param>
    [PlayTest(randomSeed = 7)]
    public void SpaceStartsARun(PlayTestContext context)
    {
        FlappyBirdController game = FindGame(context.scene);
        context.Step(30);
        TestAssert.True(!game.isPlaying, "The run started without input.");

        Flap(context);
        TestAssert.True(game.isPlaying, "Space did not start the run.");
        TestAssert.Equal(0, game.score);
    }

    /// <summary>Checks that a bird that never flaps falls, ends the run and scores nothing.</summary>
    /// <param name="context">The seeded preview of the open FlappyBird scene.</param>
    [PlayTest(randomSeed = 7)]
    public void BirdWithoutFlapsDiesWithoutScoring(PlayTestContext context)
    {
        FlappyBirdController game = FindGame(context.scene);
        Flap(context);
        context.Step(600);
        TestAssert.True(game.isDead, "The bird was still alive after ten seconds without flapping.");
        TestAssert.Equal(0, game.score);
    }

    private static void Flap(PlayTestContext context)
    {
        context.Input(new EditorRuntimeInput
        {
            kind = EditorRuntimeInputKind.FocusAcquire,
            outputGeneration = context.outputGeneration
        });
        context.KeyDown(KeyCode.Space);
        context.Step(1);
        context.KeyUp(KeyCode.Space);
        context.Step(1);
    }

    private static FlappyBirdController FindGame(GameScene scene)
    {
        foreach (GameObject gameObject in scene.GetObjects())
        {
            if (gameObject.TryGetComponent(out FlappyBirdController? game) && game is not null)
                return game;
        }
        TestAssert.Fail("The scene has no FlappyBirdController.");
        return null!;
    }
}
