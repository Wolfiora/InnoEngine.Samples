using System;
using InnoEngine.Animation;
using InnoEngine.Mathematics;
using InnoEngine.Reflection;
using InnoEngine.Scene;
using InnoEngine.Serialization;
using Inno.Plugin.Rendering2D;

namespace FlappyBird;

/// <summary>
/// Animates the serialized bird sprites and follows its scene light.
/// </summary>
[StableTypeID("ebd5a563-5fd2-421c-99b9-517fa1ee3781")]
public sealed class FlappyBirdBird : GameBehavior
{
    private static readonly Guid FLYING = new("830bbd1a-9678-4fc6-a8d4-bc6f734dd704");
    private AnimationPlaybackHandle m_playback;
    private bool m_flying;

    /// <summary>
    /// Gets or sets the Animation document with the idle and flap Sprite Renderer tracks.
    /// </summary>
    [SerializableProperty]
    public AnimationAsset? flight { get; set; }

    /// <summary>
    /// Gets or sets the scene light that follows the bird.
    /// </summary>
    [SerializableProperty]
    public GameObject? glow { get; set; }

    /// <summary>
    /// Gets the bird's horizontal world position.
    /// </summary>
    public float x => gameObject.transform.worldPosition.x;

    /// <summary>
    /// Gets the bird's vertical world position.
    /// </summary>
    public float y => gameObject.transform.worldPosition.y;

    /// <summary>
    /// Places the bird and its light while showing the current flight direction.
    /// </summary>
    /// <param name="horizontalPosition">
    /// The horizontal world coordinate.
    /// </param>
    /// <param name="height">
    /// The vertical world coordinate.
    /// </param>
    /// <param name="velocity">
    /// The current vertical velocity used to tilt the bird.
    /// </param>
    public void SetFlight(
        float horizontalPosition,
        float height,
        float velocity
    ) {
        gameObject.transform.localPosition = new Vector3(horizontalPosition, height, 0.2f);
        (glow ?? throw new InvalidOperationException("The bird glow scene reference is missing."))
            .transform.localPosition = new Vector3(horizontalPosition, height, 0.5f);
        float tilt = Math.Clamp(velocity * 5f, -75f, 25f);
        gameObject.transform.localRotation = Quaternion.FromEulerAnglesXYZDegrees(new Vector3(0f, 0f, tilt));
    }

    /// <summary>
    /// Adjusts the authored bird light for the active time of day.
    /// </summary>
    /// <param name="night">
    /// Whether the night lighting is active.
    /// </param>
    public void SetNightMode(bool night)
    {
        Light2D light = (glow ?? throw new InvalidOperationException("The bird glow scene reference is missing."))
            .GetComponent<Light2D>();
        light.intensity = night ? 3.5f : 1.8f;
        light.range = night ? 2.7f : 2.3f;
    }

    /// <summary>
    /// Shows the bird light while the bird is inside the camera view.
    /// </summary>
    /// <param name="visible">
    /// Whether the bird light should illuminate the scene.
    /// </param>
    public void SetGlowVisible(bool visible)
        => (glow ?? throw new InvalidOperationException("The bird glow scene reference is missing."))
            .SetActive(visible);

    /// <inheritdoc/>
    protected override void OnEnable()
    {
        if (flight is not { isMissing: false } controller)
        {
            throw new InvalidOperationException("The BirdFlight animation is missing.");
        }
        m_playback = Animation.Play(controller, new AnimationTarget(gameObject.identity));
        SetFlying(m_flying);
    }

    /// <inheritdoc/>
    protected override void OnDisable()
    {
        if (m_playback.isValid)
        {
            Animation.Stop(m_playback);
            m_playback = default;
        }
    }

    internal void SetFlying(bool flying)
    {
        m_flying = flying;
        if (m_playback.isValid && !Animation.SetBool(m_playback, FLYING, flying))
        {
            throw new InvalidOperationException("BirdFlight needs the Flying parameter.");
        }
    }
}
