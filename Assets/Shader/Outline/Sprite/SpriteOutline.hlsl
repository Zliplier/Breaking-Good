#ifndef SPRITE_OUTLINE_INCLUDED
#define SPRITE_OUTLINE_INCLUDED

// Precomputed directions (no sin/cos at runtime)
static const float2 SO_DIR_A[8] =
{
    float2( 1.0000,  0.0000), float2( 0.7071,  0.7071),
    float2( 0.0000,  1.0000), float2(-0.7071,  0.7071),
    float2(-1.0000,  0.0000), float2(-0.7071, -0.7071),
    float2( 0.0000, -1.0000), float2( 0.7071, -0.7071)
};
// Same ring rotated by 22.5 degrees
static const float2 SO_DIR_B[8] =
{
    float2( 0.9239,  0.3827), float2( 0.3827,  0.9239),
    float2(-0.3827,  0.9239), float2(-0.9239,  0.3827),
    float2(-0.9239, -0.3827), float2(-0.3827, -0.9239),
    float2( 0.3827, -0.9239), float2( 0.9239, -0.3827)
};

float SO_SampleA(UnityTexture2D tex, float2 uv)
{
    return SAMPLE_TEXTURE2D_LOD(tex.tex, tex.samplerstate, uv, 0).a;
}

// Quality: 0 = 8 samples, 1 = 16 samples, 2 = 32 samples
void SpriteOutline_float(
    UnityTexture2D Tex, float2 UV,
    float Thickness, float2 Offset,
    float4 OutlineColor, float4 Tint, float Quality,
    out float3 RGB, out float Alpha)
{
    float4 s = SAMPLE_TEXTURE2D(Tex.tex, Tex.samplerstate, UV);
    float rawA = s.a;
    float4 sprite = s * Tint;

    float outlineA = 0;

    // Skip all extra samples inside opaque areas
    if (Thickness > 0.001 && rawA < 0.99)
    {
        float2 texel  = Tex.texelSize.xy;
        float2 centre = UV - Offset * texel;
        float2 radius = texel * Thickness;

        if (Quality < 0.5)
        {
            [unroll] for (int i = 0; i < 8; i++)
                outlineA = max(outlineA, SO_SampleA(Tex, centre + SO_DIR_A[i] * radius));
        }
        else if (Quality < 1.5)
        {
            [unroll] for (int j = 0; j < 8; j++)
            {
                outlineA = max(outlineA, SO_SampleA(Tex, centre + SO_DIR_A[j] * radius));
                outlineA = max(outlineA, SO_SampleA(Tex, centre + SO_DIR_B[j] * radius * 0.5));
            }
        }
        else
        {
            [unroll] for (int k = 0; k < 8; k++)
            {
                outlineA = max(outlineA, SO_SampleA(Tex, centre + SO_DIR_A[k] * radius));
                outlineA = max(outlineA, SO_SampleA(Tex, centre + SO_DIR_B[k] * radius));
                outlineA = max(outlineA, SO_SampleA(Tex, centre + SO_DIR_A[k] * radius * 0.5));
                outlineA = max(outlineA, SO_SampleA(Tex, centre + SO_DIR_B[k] * radius * 0.5));
            }
        }

        outlineA *= OutlineColor.a * Tint.a;
    }

    // Sprite over outline
    float a = sprite.a + outlineA * (1.0 - sprite.a);
    RGB = (sprite.rgb * sprite.a + OutlineColor.rgb * outlineA * (1.0 - sprite.a)) / max(a, 1e-4);
    Alpha = a;
}

// Half-precision wrapper (used when the graph/node precision is Half)
void SpriteOutline_half(
    UnityTexture2D Tex, half2 UV,
    half Thickness, half2 Offset,
    half4 OutlineColor, half4 Tint, half Quality,
    out half3 RGB, out half Alpha)
{
    float3 rgbF; float aF;
    SpriteOutline_float(Tex, UV, Thickness, Offset, OutlineColor, Tint, Quality, rgbF, aF);
    RGB = (half3)rgbF;
    Alpha = (half)aF;
}

#endif
