// 풀·갈대·덩굴 Sprite의 한쪽 끝을 바람에 맞춰 픽셀 단위로 민다. 오브젝트와 충돌체는 움직이지 않는다.
// Sprite 좌우에 _Amplitude만큼 빈 픽셀이 있어야 잎 끝이 잘리지 않는다. 반복 무늬(잔디)는 Texture Wrap을 Repeat로 둔다.
Shader "ProjectRE/Environment/Pixel Sway"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Amplitude ("Amplitude (px)", Range(0, 4)) = 1.5
        _Speed ("Speed", Range(0, 5)) = 1.6
        _Wave ("Wave along X (rad per unit)", Range(0, 3)) = 0
        _StepsPerSecond ("Steps per second", Range(1, 30)) = 10
        [Toggle] _HangsFromTop ("Hangs from top", Float) = 0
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
            float _Amplitude, _Speed, _Wave, _StepsPerSecond, _HangsFromTop;
        CBUFFER_END

        // 오브젝트마다 다른 때에 흔들리도록 위치로 위상을 만든다.
        float WindPhase(float3 positionOS)
        {
            return TransformObjectToWorld(float3(0, 0, 0)).x * 1.9 + TransformObjectToWorld(positionOS).x * _Wave;
        }

        float2 SwayUV(Texture2D tex, float2 uv, float phase)
        {
            float time = floor(_Time.y * _StepsPerSecond) / _StepsPerSecond * _Speed;
            float wind = 0.65 * sin(time + phase) + 0.35 * sin(time * 0.43 + phase * 1.7);
            float height = lerp(uv.y, 1 - uv.y, _HangsFromTop);
            float width, rows;
            tex.GetDimensions(width, rows);
            float offset = round(wind * _Amplitude * height * sqrt(height));
            return float2(uv.x - offset / width, uv.y);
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
            struct Varyings { COMMON_2D_LIT_OUTPUTS half4 color : COLOR; float phase : TEXCOORD4; };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Lit2DCommon.hlsl"

            Varyings LitVertex(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings o = CommonLitVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;
                o.phase = WindPhase(input.positionOS);
                return o;
            }

            half4 LitFragment(Varyings input) : SV_Target
            {
                input.uv = SwayUV(_MainTex, input.uv, input.phase);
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
            struct Varyings { COMMON_2D_OUTPUTS half4 color : COLOR; float phase : TEXCOORD4; };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            Varyings UnlitVertex(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings o = CommonUnlitVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;
                o.phase = WindPhase(input.positionOS);
                return o;
            }

            half4 UnlitFragment(Varyings input) : SV_Target
            {
                input.uv = SwayUV(_MainTex, input.uv, input.phase);
                return CommonUnlitFragment(input, input.color);
            }
            ENDHLSL
        }
    }
}
