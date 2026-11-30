using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Shader.Outline.UI
{
    /// <summary>
    /// Per-Image outline settings, animatable with Animator/Animation.
    /// Use with the "UI/Sprite Outline (Animatable)" shader on a shared material.
    /// Replaces SpriteOutlineExpander (remove that one if present).
    /// Best with Image Type = Simple.
    /// </summary>
    [AddComponentMenu("UI/Effects/Sprite Outline")]
    [RequireComponent(typeof(Graphic))]
    public class SpriteOutline : BaseMeshEffect
    {
        // Public fields so the Animation window can see and key them.
        public Color outlineColor = Color.black;
        [Min(0f)] public float thickness = 2f;          // texels
        public Vector2 offset = Vector2.zero;           // texels

        [Tooltip("Extra padding in texels so the outline isn't cut off.")]
        public float extraPaddingTexels = 1f;

        protected override void OnEnable()
        {
            base.OnEnable();
            EnableChannels();
            graphic.SetVerticesDirty();
        }

        protected override void OnDisable()
        {
            if (graphic != null) graphic.SetVerticesDirty();
            base.OnDisable();
        }

        protected override void OnTransformParentChanged()
        {
            base.OnTransformParentChanged();
            EnableChannels();
        }

        // Called by the Animator when it writes animated fields on this component.
        protected override void OnDidApplyAnimationProperties()
        {
            base.OnDidApplyAnimationProperties();
            Refresh();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            EnableChannels();
            Refresh();
        }
#endif

        public void Refresh()
        {
            if (graphic != null) graphic.SetVerticesDirty();
        }

        void EnableChannels()
        {
            if (graphic == null) return;
            var canvas = graphic.canvas;
            if (canvas != null)
                canvas.additionalShaderChannels |=
                    AdditionalCanvasShaderChannels.TexCoord1 |
                    AdditionalCanvasShaderChannels.TexCoord2 |
                    AdditionalCanvasShaderChannels.TexCoord3;
        }

        static readonly List<UIVertex> s_Verts = new List<UIVertex>(64);

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0) return;

            Texture tex = graphic.mainTexture;
            Vector2 texSize = tex != null ? new Vector2(tex.width, tex.height) : Vector2.one * 256f;

            var verts = s_Verts;
            verts.Clear();
            vh.GetUIVertexStream(verts);
            if (verts.Count == 0) return;

            Vector2 pMin = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 pMax = new Vector2(float.MinValue, float.MinValue);
            Vector2 uvAtMin = Vector2.zero, uvAtMax = Vector2.zero;

            for (int i = 0; i < verts.Count; i++)
            {
                Vector3 p = verts[i].position;
                Vector4 uv = verts[i].uv0;
                if (p.x < pMin.x) { pMin.x = p.x; uvAtMin.x = uv.x; }
                if (p.x > pMax.x) { pMax.x = p.x; uvAtMax.x = uv.x; }
                if (p.y < pMin.y) { pMin.y = p.y; uvAtMin.y = uv.y; }
                if (p.y > pMax.y) { pMax.y = p.y; uvAtMax.y = uv.y; }
            }

            Vector2 size = pMax - pMin;
            Vector2 slope = new Vector2(
                size.x > 1e-5f ? (uvAtMax.x - uvAtMin.x) / size.x : 0f,
                size.y > 1e-5f ? (uvAtMax.y - uvAtMin.y) / size.y : 0f);

            Vector4 uvRect = new Vector4(
                Mathf.Min(uvAtMin.x, uvAtMax.x), Mathf.Min(uvAtMin.y, uvAtMax.y),
                Mathf.Max(uvAtMin.x, uvAtMax.x), Mathf.Max(uvAtMin.y, uvAtMax.y));

            float t = Mathf.Max(0f, thickness);
            Vector2 padTexels = new Vector2(
                t + Mathf.Abs(offset.x) + extraPaddingTexels,
                t + Mathf.Abs(offset.y) + extraPaddingTexels);
            Vector2 padUV = new Vector2(padTexels.x / texSize.x, padTexels.y / texSize.y);
            Vector2 padPos = new Vector2(
                Mathf.Abs(slope.x) > 1e-8f ? padUV.x / Mathf.Abs(slope.x) : 0f,
                Mathf.Abs(slope.y) > 1e-8f ? padUV.y / Mathf.Abs(slope.y) : 0f);

            Vector4 colorData = new Vector4(outlineColor.r, outlineColor.g, outlineColor.b, outlineColor.a);
            Vector4 paramData = new Vector4(t, offset.x, offset.y, 0f);

            const float eps = 1e-3f;
            for (int i = 0; i < verts.Count; i++)
            {
                UIVertex v = verts[i];
                Vector3 p = v.position;
                Vector3 delta = Vector3.zero;

                if (p.x <= pMin.x + eps) delta.x = -padPos.x;
                else if (p.x >= pMax.x - eps) delta.x = padPos.x;

                if (p.y <= pMin.y + eps) delta.y = -padPos.y;
                else if (p.y >= pMax.y - eps) delta.y = padPos.y;

                v.position = p + delta;
                Vector4 uv = v.uv0;
                uv.x += delta.x * slope.x;
                uv.y += delta.y * slope.y;
                v.uv0 = uv;
                v.uv1 = uvRect;       // sprite UV rect
                v.uv2 = colorData;    // outline color
                v.uv3 = paramData;    // thickness, offset.xy
                verts[i] = v;
            }

            vh.Clear();
            vh.AddUIVertexTriangleStream(verts);
        }
    }
}
