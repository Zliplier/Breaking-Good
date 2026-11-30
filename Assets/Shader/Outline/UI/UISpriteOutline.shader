Shader "UI/Sprite Outline (Animatable)"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        // Outline color / thickness / offset come from the SpriteOutline component (vertex data).
        [KeywordEnum(Low, Medium, High)] _Quality ("Quality (8 / 16 / 32 samples)", Float) = 1

        [Header(UI Stencil)]
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #pragma multi_compile_local _QUALITY_MEDIUM _QUALITY_LOW _QUALITY_HIGH

            struct appdata_t
            {
                float4 vertex   : POSITION;
                half4  color    : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 rect     : TEXCOORD1; // sprite UV rect
                float4 oColor   : TEXCOORD2; // outline color
                float4 oParams  : TEXCOORD3; // x = thickness (texels), yz = offset (texels)
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                half4  color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                nointerpolation float4 rect    : TEXCOORD2;
                nointerpolation half4  oColor  : TEXCOORD3;
                nointerpolation float3 oParams : TEXCOORD4;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            half4 _Color;
            float4 _ClipRect;

            static const float2 DIR_A[8] =
            {
                float2( 1.0000,  0.0000), float2( 0.7071,  0.7071),
                float2( 0.0000,  1.0000), float2(-0.7071,  0.7071),
                float2(-1.0000,  0.0000), float2(-0.7071, -0.7071),
                float2( 0.0000, -1.0000), float2( 0.7071, -0.7071)
            };
            static const float2 DIR_B[8] =
            {
                float2( 0.9239,  0.3827), float2( 0.3827,  0.9239),
                float2(-0.3827,  0.9239), float2(-0.9239,  0.3827),
                float2(-0.9239, -0.3827), float2(-0.3827, -0.9239),
                float2( 0.3827, -0.9239), float2( 0.9239, -0.3827)
            };

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = v.texcoord;
                OUT.color = v.color * _Color;
                OUT.rect = v.rect;
                OUT.oColor = (half4)v.oColor;
                OUT.oParams = v.oParams.xyz;
                return OUT;
            }

            half SampleA(float2 uv, float4 rect)
            {
                float2 m = step(rect.xy, uv) * step(uv, rect.zw);
                return tex2Dlod(_MainTex, float4(uv, 0, 0)).a * (half)(m.x * m.y);
            }

            half OutlineAlpha(float2 centre, float2 radius, float4 rect)
            {
                half a = 0;
            #if defined(_QUALITY_LOW)
                [unroll] for (int i = 0; i < 8; i++)
                    a = max(a, SampleA(centre + DIR_A[i] * radius, rect));
            #elif defined(_QUALITY_HIGH)
                [unroll] for (int i = 0; i < 8; i++)
                {
                    a = max(a, SampleA(centre + DIR_A[i] * radius, rect));
                    a = max(a, SampleA(centre + DIR_B[i] * radius, rect));
                    a = max(a, SampleA(centre + DIR_A[i] * radius * 0.5, rect));
                    a = max(a, SampleA(centre + DIR_B[i] * radius * 0.5, rect));
                }
            #else
                [unroll] for (int i = 0; i < 8; i++)
                {
                    a = max(a, SampleA(centre + DIR_A[i] * radius, rect));
                    a = max(a, SampleA(centre + DIR_B[i] * radius * 0.5, rect));
                }
            #endif
                return a;
            }

            half4 frag(v2f IN) : SV_Target
            {
                float4 rect = IN.rect;
                if (rect.z <= rect.x || rect.w <= rect.y)
                    rect = float4(0, 0, 1, 1);

                float2 uv = IN.texcoord;
                float thickness = IN.oParams.x;
                float2 offset = IN.oParams.yz;

                float2 m = step(rect.xy, uv) * step(uv, rect.zw);
                half4 sprite = tex2D(_MainTex, uv) * (half)(m.x * m.y);
                half rawA = sprite.a;
                sprite *= IN.color;

                half outlineA = 0;
                if (thickness > 0.001 && rawA < 0.99h)
                {
                    float2 texel = _MainTex_TexelSize.xy;
                    float2 centre = uv - offset * texel;
                    float2 radius = texel * thickness;
                    outlineA = OutlineAlpha(centre, radius, rect) * IN.oColor.a * IN.color.a;
                }

                half a = sprite.a + outlineA * (1.0h - sprite.a);
                half3 rgb = (sprite.rgb * sprite.a + IN.oColor.rgb * outlineA * (1.0h - sprite.a)) / max(a, 1e-4h);
                half4 col = half4(rgb, a);

                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(col.a - 0.001h);
                #endif

                return col;
            }
            ENDCG
        }
    }
}
