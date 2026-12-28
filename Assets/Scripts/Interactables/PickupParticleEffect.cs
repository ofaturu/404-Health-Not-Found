using UnityEngine;

public class PickupParticleEffect : MonoBehaviour
{
    [Header("Particle Appearance")]
    [SerializeField] private Color glowColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private Color sparkleColor = new Color(1f, 1f, 1f, 0.95f);
    [SerializeField] private float emissionRate = 14f;
    [SerializeField] private float particleSize = 0.16f;
    [SerializeField] private float emitRadius = 0.45f;
    [SerializeField] private float riseSpeed = 0.55f;

    [Header("Shine Halo")]
    [SerializeField] private bool enableShineHalo = true;
    [SerializeField] private float shineScale = 1.4f;
    [SerializeField] private float shinePulseSpeed = 2.6f;
    [SerializeField] private float shineAlpha = 0.42f;

    [Header("Sorting")]
    [SerializeField] private int sortingOrderOffset = 1;

    private static Sprite cachedGlowSprite;
    private static Material cachedParticleMaterial;

    private SpriteRenderer targetSprite;
    private SpriteRenderer shineRenderer;
    private ParticleSystem sparkleSystem;

    private void Start()
    {
        targetSprite = GetComponentInChildren<SpriteRenderer>();
        EnsureAssets();

        if (enableShineHalo)
            CreateShineHalo();

        CreateSparkleParticles();
    }

    private void Update()
    {
        if (shineRenderer == null)
            return;

        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * shinePulseSpeed);
        float scale = Mathf.Lerp(shineScale * 0.82f, shineScale * 1.15f, pulse);
        shineRenderer.transform.localScale = Vector3.one * scale;

        Color c = glowColor;
        c.a = Mathf.Lerp(shineAlpha * 0.45f, shineAlpha, pulse);
        shineRenderer.color = c;
    }

    private void CreateShineHalo()
    {
        GameObject haloObj = new GameObject("PickupShineHalo");
        haloObj.transform.SetParent(transform, false);
        haloObj.transform.localPosition = Vector3.zero;
        haloObj.transform.localScale = Vector3.one * shineScale;

        shineRenderer = haloObj.AddComponent<SpriteRenderer>();
        shineRenderer.sprite = cachedGlowSprite;
        Color c = glowColor;
        c.a = shineAlpha;
        shineRenderer.color = c;

        if (targetSprite != null)
        {
            shineRenderer.sortingLayerID = targetSprite.sortingLayerID;
            shineRenderer.sortingOrder = targetSprite.sortingOrder - 1;
        }
    }

    private void CreateSparkleParticles()
    {
        GameObject psObj = new GameObject("PickupSparkleFX");
        psObj.transform.SetParent(transform, false);
        psObj.transform.localPosition = Vector3.zero;

        sparkleSystem = psObj.AddComponent<ParticleSystem>();

        ParticleSystem.MainModule main = sparkleSystem.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.7f, 1.3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(riseSpeed * 0.5f, riseSpeed * 1.3f);
        main.startSize = new ParticleSystem.MinMaxCurve(particleSize * 0.55f, particleSize * 1.25f);
        main.startColor = new ParticleSystem.MinMaxGradient(glowColor, sparkleColor);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 40;

        ParticleSystem.EmissionModule emission = sparkleSystem.emission;
        emission.rateOverTime = emissionRate;

        ParticleSystem.ShapeModule shape = sparkleSystem.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = emitRadius;

        ParticleSystem.VelocityOverLifetimeModule vel = sparkleSystem.velocityOverLifetime;
        vel.enabled = true;
        vel.y = new ParticleSystem.MinMaxCurve(riseSpeed * 0.4f, riseSpeed);

        ParticleSystem.ColorOverLifetimeModule col = sparkleSystem.colorOverLifetime;
        col.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new[]
            {
                new GradientColorKey(sparkleColor, 0f),
                new GradientColorKey(glowColor, 0.5f),
                new GradientColorKey(glowColor, 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.25f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        col.color = grad;

        ParticleSystem.SizeOverLifetimeModule sizeOverLife = sparkleSystem.sizeOverLifetime;
        sizeOverLife.enabled = true;
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0f, 0.4f);
        curve.AddKey(0.4f, 1f);
        curve.AddKey(1f, 0f);
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, curve);

        ParticleSystemRenderer renderer = psObj.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.material = cachedParticleMaterial;
            if (targetSprite != null)
            {
                renderer.sortingLayerID = targetSprite.sortingLayerID;
                renderer.sortingOrder = targetSprite.sortingOrder + sortingOrderOffset;
            }
        }
    }

    private static void EnsureAssets()
    {
        if (cachedGlowSprite == null)
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;

            float center = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - center) / center;
                    float dy = (y - center) / center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(1f - dist);
                    alpha = alpha * alpha;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply();
            cachedGlowSprite = Sprite.Create(
                tex,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                32f
            );
        }

        if (cachedParticleMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            cachedParticleMaterial = new Material(shader);
            cachedParticleMaterial.mainTexture = cachedGlowSprite.texture;
        }
    }
}
