using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Cozy PSX-style snowfall. Drop this on an empty GameObject and position it
// so the box covers the area you want snow in (e.g. the yard you see from
// the window). Walls hide the flakes inside the house automatically, since
// particles are depth-tested like any other transparent geometry.
//
// The fields below are only applied when the ParticleSystem gets built.
// After that, tweak the ParticleSystem modules and the PSXSnow material
// directly in the Inspector — the built system is a normal, editable system.
// Right-click the component header -> "Rebuild Snow" to re-apply the fields.
[ExecuteAlways]
[DisallowMultipleComponent]
public class PSXSnow : MonoBehaviour
{
    [Header("Volume")]
    [Tooltip("Size of the snow box (m). Flake count scales with it if Follow Camera is on.")]
    [SerializeField] private Vector3 areaSize = new Vector3(18f, 12f, 18f);
    [Tooltip("Keeps the box around the camera for outdoor use (wraps flakes). Leave off for the fixed house view.")]
    [SerializeField] private bool followCamera = false;

    [Header("Falling")]
    [SerializeField] private float fallSpeed = 1.1f;
    [Tooltip("Gentle sideways drift from the noise module.")]
    [SerializeField, Range(0f, 1f)] private float sway = 0.35f;

    [Header("Look")]
    [SerializeField] private float flakesPerSecond = 40f;
    [SerializeField] private Vector2 flakeSize = new Vector2(0.08f, 0.16f);
    [SerializeField] private Material snowMaterial;

    private ParticleSystem particles;
    private ParticleSystem.Particle[] particleBuffer;
    private Transform cam;

    private void OnEnable()
    {
        particles = GetComponent<ParticleSystem>();
        if (particles == null) Build();
    }

    private void Update()
    {
        if (followCamera && Application.isPlaying) WrapAroundCamera();
    }

    [ContextMenu("Rebuild Snow")]
    private void Rebuild()
    {
        if (particles != null) DestroyImmediate(particles);
        Build();
    }

    private void Build()
    {
        particles = GetComponent<ParticleSystem>();
        if (particles != null) return; // already built, don't stack systems

        if (snowMaterial == null) snowMaterial = LoadSnowMaterial();
        if (snowMaterial == null)
        {
            Debug.LogError("PSXSnow: material not found. Assign one in the Inspector.", this);
            return;
        }

        particles = gameObject.AddComponent<ParticleSystem>();

        var main = particles.main;
        main.loop = true;
        main.duration = 5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 9f);
        main.startSpeed = 0f; // falling is done by Velocity over Lifetime
        main.startSize = new ParticleSystem.MinMaxCurve(flakeSize.x, flakeSize.y);
        // random brightness per flake — the PSX sparkle
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.72f, 0.78f, 0.90f, 1f),
            new Color(1f, 1f, 1f, 1f));
        main.gravityModifier = 0f;
        main.maxParticles = Mathf.Max(64, Mathf.CeilToInt(flakesPerSecond * 9f) + 64);
        // Local space so the camera-follow wrap stays cheap and stable
        main.simulationSpace = ParticleSystemSimulationSpace.Local;

        var emission = particles.emission;
        emission.rateOverTime = flakesPerSecond;

        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = areaSize;

        var velocity = particles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.y = new ParticleSystem.MinMaxCurve(-fallSpeed);

        var noise = particles.noise;
        noise.enabled = true;
        noise.strength = sway;
        noise.frequency = 0.12f;
        noise.scrollSpeed = new ParticleSystem.MinMaxCurve(0.05f);
        noise.quality = ParticleSystemNoiseQuality.Low;

        var sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.35f, 1f, 1f));

        var colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(FadeGradient());

        // slow tumble per flake
        var rotation = particles.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-0.35f, 0.35f); // radians/sec

        var renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sharedMaterial = snowMaterial;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.maxParticleSize = 10f; // don't clamp flakes close to the window
        renderer.SetActiveVertexStreams(new List<ParticleSystemVertexStream>
        {
            ParticleSystemVertexStream.Position,
            ParticleSystemVertexStream.Color,
            ParticleSystemVertexStream.UV,
            ParticleSystemVertexStream.Center,
        });

        particles.Play();
    }

    // Softly appear / disappear over lifetime so flakes never pop in or out.
    private static Gradient FadeGradient()
    {
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.12f),
                new GradientAlphaKey(1f, 0.85f),
                new GradientAlphaKey(0f, 1f),
            });
        return gradient;
    }

    private Material LoadSnowMaterial()
    {
#if UNITY_EDITOR
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Game/Materials/PSXSnow.mat");
        if (mat != null) return mat;
#endif
        var shader = Shader.Find("ALittleMemory/PSX/Snowflake");
        return shader != null ? new Material(shader) : null;
    }

    // Moves the emitter to the camera in whole box-sized steps and shifts
    // particles the opposite way, so the snowfall itself never slides.
    // Flakes that fall out of the box wrap around to the other side.
    private void WrapAroundCamera()
    {
        if (cam == null || !cam.gameObject.activeInHierarchy)
            cam = Camera.main ? Camera.main.transform : null;
        if (cam == null) return;

        Vector3 size = Vector3.Max(areaSize, Vector3.one);
        Vector3 snapped = new Vector3(
            Mathf.Round(cam.position.x / size.x) * size.x,
            transform.position.y,
            Mathf.Round(cam.position.z / size.z) * size.z);

        if (snapped == transform.position) return;

        Vector3 shift = transform.position - snapped; // old - new emitter position
        transform.position = snapped;

        int max = particles.main.maxParticles;
        if (particleBuffer == null || particleBuffer.Length < max)
            particleBuffer = new ParticleSystem.Particle[max];

        int count = particles.GetParticles(particleBuffer);
        Vector3 half = areaSize * 0.5f;
        for (int i = 0; i < count; i++)
        {
            Vector3 p = particleBuffer[i].position + shift;
            p.x = Wrap(p.x, half.x);
            p.y = Wrap(p.y, half.y);
            p.z = Wrap(p.z, half.z);
            particleBuffer[i].position = p;
        }
        particles.SetParticles(particleBuffer, count);
    }

    private static float Wrap(float value, float half)
    {
        float length = half * 2f;
        return Mathf.Repeat(value + half, length) - half;
    }
}
