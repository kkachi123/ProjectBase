// 풀·갈대·덩굴 Sprite의 한쪽 끝을 바람에 맞춰 픽셀 단위로 민다. 오브젝트와 충돌체는 움직이지 않는다.
// 천(현수막)은 _Lag로 물결을 끝쪽으로 흘려보내고, _Fold로 주름 명암을 움직이며, _Snap을 꺼서 부드럽게 민다.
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
        _Lag ("Delay towards the free end (rad)", Range(0, 8)) = 0
        _Fold ("Moving fold shade", Range(0, 0.4)) = 0
        [Toggle] _Snap ("Snap to pixels", Float) = 1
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
            float _Amplitude, _Speed, _Wave, _StepsPerSecond, _HangsFromTop, _Lag, _Fold, _Snap;
        CBUFFER_END

        // 오브젝트마다 다른 때에 흔들리도록 위치로 위상을 만든다.
        float WindPhase(float3 positionOS)
        {
            return TransformObjectToWorld(float3(0, 0, 0)).x * 1.9 + TransformObjectToWorld(positionOS).x * _Wave;
        }

        // 흔들린 uv를 돌려주고, 주름 명암은 color에 곱한다. 한 픽셀 줄 안에서는 같은 만큼 민다.
        float2 SwayUV(Texture2D tex, float2 uv, float phase, inout half4 color)
        {
            float width, rows;
            tex.GetDimensions(width, rows);
            float time = lerp(_Time.y, floor(_Time.y * _StepsPerSecond) / _StepsPerSecond, _Snap) * _Speed;
            float row = (floor(uv.y * rows) + 0.5) / rows;
            float height = lerp(row, 1 - row, _HangsFromTop);
            phase -= height * _Lag;
            float wind = 0.65 * sin(time + phase) + 0.35 * sin(time * 0.43 + phase * 1.7);
            float offset = wind * _Amplitude * height * sqrt(height);
            offset = lerp(offset, round(offset), _Snap);
            float column = floor(uv.x * width - offset);
            color.rgb *= 1 + _Fold * sqrt(height) * round(1.5 * sin(time + phase + column * 0.28)) / 1.5;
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
                input.uv = SwayUV(_MainTex, input.uv, input.phase, input.color);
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
                input.uv = SwayUV(_MainTex, input.uv, input.phase, input.color);
                return CommonUnlitFragment(input, input.color);
            }
            ENDHLSL
        }
    }
}
