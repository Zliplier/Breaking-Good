using UnityEngine;

/// <summary>
/// Per-SpriteRenderer outline settings, animatable with Animator/Animation.
/// Writes into a MaterialPropertyBlock, so one shared material can serve many sprites.
/// Property references must match the Shader Graph blackboard:
/// _OutlineColor, _OutlineThickness, _OutlineOffset, _Quality.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
[AddComponentMenu("Rendering/Sprite Outline Renderer")]
public class SpriteOutlineRenderer : MonoBehaviour
{
    public Color outlineColor = Color.black;
    [Min(0f)] public float thickness = 2f;      // texels
    public Vector2 offset = Vector2.zero;       // texels
    [Range(0, 2)] public int quality = 1;       // 0 = 8, 1 = 16, 2 = 32 samples

    static readonly int ColorId     = UnityEngine.Shader.PropertyToID("_OutlineColor");
    static readonly int ThicknessId = UnityEngine.Shader.PropertyToID("_OutlineThickness");
    static readonly int OffsetId    = UnityEngine.Shader.PropertyToID("_OutlineOffset");
    static readonly int QualityId   = UnityEngine.Shader.PropertyToID("_Quality");

    SpriteRenderer sr;
    MaterialPropertyBlock mpb;

    void OnEnable() => Apply();

    void OnDisable()
    {
        if (sr != null) sr.SetPropertyBlock(null);
    }

    void OnValidate() => Apply();

    // Called when the Animator writes animated fields on this component.
    void OnDidApplyAnimationProperties() => Apply();

    public void Apply()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;
        if (mpb == null) mpb = new MaterialPropertyBlock();

        // Get first so SpriteRenderer's own values (sprite texture) are kept.
        sr.GetPropertyBlock(mpb);
        mpb.SetColor(ColorId, outlineColor);
        mpb.SetFloat(ThicknessId, Mathf.Max(0f, thickness));
        mpb.SetVector(OffsetId, offset);
        mpb.SetFloat(QualityId, quality);
        sr.SetPropertyBlock(mpb);
    }
}
