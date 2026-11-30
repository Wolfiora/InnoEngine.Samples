using System;
using Inno.Plugin.Rendering2D;
using InnoEngine.Mathematics;
using InnoEngine.Reflection;
using InnoEngine.Scene;
using InnoEngine.Serialization;

namespace FlappyBird;

/// <summary>Controls one prefab instance containing an upper and lower pipe.</summary>
[StableTypeID("d3140c98-f0e1-4820-b750-51fb6f1c2c3e")]
public sealed class FlappyBirdPipe : GameBehavior
{
    private const float C_HALF_GAP = 1.32f;
    private const float C_HALF_PIPE_HEIGHT = 3.2f;
    private const float C_MIN_GAP_Y = -0.6f;
    private const float C_MAX_GAP_Y = 2f;

    private bool m_scored;
    private float m_gapY;
    private float m_gapVelocity;

    /// <summary>Gets or sets the upper pipe child authored in the prefab.</summary>
    [SerializableProperty]
    public GameObject? upper { get; set; }

    /// <summary>Gets or sets the lower pipe child authored in the prefab.</summary>
    [SerializableProperty]
    public GameObject? lower { get; set; }

    /// <summary>Gets or sets the slowest vertical gap speed sampled for each placement; zero keeps the pair still.</summary>
    [SerializableProperty]
    public float minVerticalSpeed { get; set; }

    /// <summary>Gets or sets the fastest vertical gap speed sampled for each placement.</summary>
    [SerializableProperty]
    public float maxVerticalSpeed { get; set; }

    /// <summary>Gets the pair's horizontal position relative to its scene group.</summary>
    public float x => gameObject.transform.localPosition.x;

    /// <summary>Samples a gap height whose pipe ends stay outside the camera view.</summary>
    /// <param name="random">The game's random source.</param>
    /// <returns>A vertical gap center inside the visible-safe range.</returns>
    public static float NextGapY(Random random) => C_MIN_GAP_Y + random.NextSingle() * (C_MAX_GAP_Y - C_MIN_GAP_Y);

    /// <summary>Places the pair, opens its gap and samples its vertical motion.</summary>
    /// <param name="horizontalPosition">The horizontal coordinate inside the pipe group.</param>
    /// <param name="gapHeight">The vertical center of the traversable gap.</param>
    /// <param name="random">The game's random source for the vertical speed and direction.</param>
    public void Place(float horizontalPosition, float gapHeight, Random random)
    {
        if (minVerticalSpeed < 0f || maxVerticalSpeed < minVerticalSpeed)
            throw new InvalidOperationException("The pipe vertical speed range must be nonnegative and ordered.");
        GameObject top = upper ?? throw new InvalidOperationException("The pipe prefab has no upper child reference.");
        GameObject bottom = lower ?? throw new InvalidOperationException("The pipe prefab has no lower child reference.");
        top.GetComponent<SpriteRenderer2D>().lightBlendStyles = 0x01;
        bottom.GetComponent<SpriteRenderer2D>().lightBlendStyles = 0x01;
        gameObject.transform.localPosition = new Vector3(horizontalPosition, 0f, 0f);
        float speed = minVerticalSpeed + random.NextSingle() * (maxVerticalSpeed - minVerticalSpeed);
        m_gapVelocity = random.Next(2) == 0 ? -speed : speed;
        m_scored = false;
        SetGap(Math.Clamp(gapHeight, C_MIN_GAP_Y, C_MAX_GAP_Y));
    }

    /// <summary>Moves this prefab instance toward the bird and slides its gap between the safe bounds.</summary>
    /// <param name="distance">The nonnegative distance to move left.</param>
    /// <param name="step">The elapsed gameplay time in seconds.</param>
    public void Advance(float distance, float step)
    {
        gameObject.transform.localPosition = new Vector3(x - distance, 0f, 0f);
        if (m_gapVelocity == 0f)
            return;
        float gapY = m_gapY + m_gapVelocity * step;
        if (gapY < C_MIN_GAP_Y || gapY > C_MAX_GAP_Y)
        {
            m_gapVelocity = -m_gapVelocity;
            gapY = Math.Clamp(gapY, C_MIN_GAP_Y, C_MAX_GAP_Y);
        }
        SetGap(gapY);
    }

    /// <summary>Reports one score after the bird has fully passed this pair.</summary>
    /// <param name="birdX">The bird's horizontal coordinate.</param>
    /// <returns>True exactly once when the pair is passed.</returns>
    public bool TryScore(float birdX)
    {
        if (m_scored || x + 0.52f >= birdX)
            return false;
        m_scored = true;
        return true;
    }

    /// <summary>Checks whether the bird overlaps either pipe in this pair.</summary>
    /// <param name="birdX">The bird's horizontal coordinate.</param>
    /// <param name="birdY">The bird's vertical coordinate.</param>
    /// <returns>True when the bird intersects a pipe.</returns>
    public bool Hits(float birdX, float birdY)
        => MathF.Abs(x - birdX) < 0.74f
           && (birdY + 0.19f > m_gapY + C_HALF_GAP
               || birdY - 0.19f < m_gapY - C_HALF_GAP);

    /// <summary>Checks whether both rendered pipes have passed the camera's left edge.</summary>
    /// <param name="cameraLeft">The leftmost visible world coordinate.</param>
    /// <returns>True once no part of either pipe remains in the camera view.</returns>
    public bool IsFullyLeftOf(float cameraLeft)
    {
        GameObject top = upper ?? throw new InvalidOperationException("The pipe prefab has no upper child reference.");
        GameObject bottom = lower ?? throw new InvalidOperationException("The pipe prefab has no lower child reference.");
        return RightEdge(top) < cameraLeft && RightEdge(bottom) < cameraLeft;
    }

    private void SetGap(float gapY)
    {
        upper!.transform.localPosition = new Vector3(0f, gapY + C_HALF_GAP + C_HALF_PIPE_HEIGHT, 0f);
        lower!.transform.localPosition = new Vector3(0f, gapY - C_HALF_GAP - C_HALF_PIPE_HEIGHT, 0f);
        m_gapY = gapY;
    }

    private static float RightEdge(GameObject pipe)
    {
        SpriteRenderer2D sprite = pipe.GetComponent<SpriteRenderer2D>();
        return pipe.transform.worldPosition.x
            + MathF.Abs(pipe.transform.worldScale.x) * sprite.size.x * 0.5f;
    }
}
