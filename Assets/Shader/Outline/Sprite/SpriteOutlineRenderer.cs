using UnityEngine;

/// <summary>
/// Per-SpriteRenderer outline settings, animatable with Animator/Animation.
/// Writes into a MaterialPropertyBlock, so one shared material can serve many sprites.
/// Property references must match the Shader Graph blackboard:
/// _OutlineColor, _OutlineThickness, _OutlineOffset, _Quality.
///
/// Toggle the outline by any of:
///  - the "Outline Enabled" checkbox (animatable, scriptable)
///  - enabling/disabling this component
///  - calling SetOutlineEnabled(bool) / ToggleOutline()
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
[AddComponentMenu("Rendering/Sprite Outline Renderer")]
public class SpriteOutlineRenderer : MonoBehaviour
{
    public bool outlineEnabled = true;
    public Color outlineColor = Color.black;
    [Min(0f)] public float thickness = 1f;      // texels
    public Vector2 offset = Vector2.zero;       // texels
    [Range(0, 3)] public int quality = 0;       // 0 = 4 (pixel art), 1 = 8 (pixel art), 2 = 16, 3 = 32 samples

    static readonly int ColorId     = UnityEngine.Shader.PropertyToID("_OutlineColor");
    static readonly int ThicknessId = UnityEngine.Shader.PropertyToID("_OutlineThickness");
    static readonly int OffsetId    = UnityEngine.Shader.PropertyToID("_OutlineOffset");
    static readonly int QualityId   = UnityEngine.Shader.PropertyToID("_Quality");

    SpriteRenderer sr;
    MaterialPropertyBlock mpb;

    public bool IsOutlineVisible => outlineEnabled && isActiveAndEnabled;

    void OnEnable() => Apply();

    // Disabling the component turns the outline off (thickness 0 -> shader skips it).
    void OnDisable() => Apply();

    void OnValidate() => Apply();

    // Called when the Animator writes animated fields on this component.
    void OnDidApplyAnimationProperties() => Apply();

    public void SetOutlineEnabled(bool value)
    {
        outlineEnabled = value;
        Apply();
    }

    public void ToggleOutline() => SetOutlineEnabled(!outlineEnabled);

    public void Apply()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;
        if (mpb == null) mpb = new MaterialPropertyBlock();

        // Get first so SpriteRenderer's own values (sprite texture) are kept.
        sr.GetPropertyBlock(mpb);
        mpb.SetColor(ColorId, outlineColor);
        mpb.SetFloat(ThicknessId, IsOutlineVisible ? Mathf.Max(0f, thickness) : 0f);
        mpb.SetVector(OffsetId, offset);
        mpb.SetFloat(QualityId, quality);
        sr.SetPropertyBlock(mpb);
    }
}