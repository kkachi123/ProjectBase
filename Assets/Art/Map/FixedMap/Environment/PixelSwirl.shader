// 폭풍 구름처럼 소용돌이 모양 Sprite를 가운데를 축으로 돌린다. 납작하게 그린 원판이라 _Squash로 편 상태에서 돌리고, 원본 픽셀에 맞춰 읽는다.
// Sprite 하나가 Texture 전체를 써야 하고, Texture 가장자리는 한 가지 색이어야 한다(Clamp로 늘어난다).
Shader "ProjectRE/Environment/Pixel Swirl"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Squash ("Height / width of the wheel", Range(0.2, 1)) = 0.62
        _DegreesPerSecond ("Degrees per second", Range(-20, 20)) = 1.5
        _StepsPerSecond ("Steps per second", Range(1, 30)) = 10
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            float _Squash, _DegreesPerSecond, _StepsPerSecond;
        CBUFFER_END

        // 화면의 픽셀 칸마다 돌리기 전 위치를 찾아 그 픽셀을 읽는다.
        float2 SwirlUV(Texture2D tex, float2 uv)
        {
            float2 size;
            tex.GetDimensions(size.x, size.y);
            float angle = radians(fmod(floor(_Time.y * _StepsPerSecond) / _StepsPerSecond * _DegreesPerSecond, 360));
            float2 p = floor(uv * size) + 0.5 - size * 0.5;
            p.y /= _Squash;
            float s, c;
            sincos(angle, s, c);
            p = float2(p.x * c + p.y * s, p.y * c - p.x * s);
            p.y *= _Squash;
            return (floor(p + size * 0.5) + 0.5) / size;
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex LitVertex
            #pragma fragment LitFragment
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            #pragma multi_compile_instancing

            struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
            struct Varyings { COMMON_2D_LIT_OUTPUTS half4 color : COLOR; };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Lit2DCommon.hlsl"

            Varyings LitVertex(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings o = CommonLitVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;
                return o;
            }

            half4 LitFragment(Varyings input) : SV_Target
            {
                input.uv = SwirlUV(_MainTex, input.uv);
                return CommonLitFragment(input, input.color);
            }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex UnlitVertex
            #pragma fragment UnlitFragment
            #pragma multi_compile_instancing

            struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
            struct Varyings { COMMON_2D_OUTPUTS half4 color : COLOR; };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            Varyings UnlitVertex(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings o = CommonUnlitVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;
                return o;
            }

            half4 UnlitFragment(Varyings input) : SV_Target
            {
                input.uv = SwirlUV(_MainTex, input.uv);
                return CommonUnlitFragment(input, input.color);
            }
            ENDHLSL
        }
    }
}
