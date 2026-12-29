Shader "Custom/FogOfVision"
{
    Properties
    {
        _FogColor ("Color de la niebla", Color) = (0.7, 0.72, 0.74, 1)
        _Radius ("Radio visible", Float) = 4
        _Softness ("Suavidad del borde", Float) = 3
        _NoiseScale ("Escala del ruido", Float) = 0.5
        _NoiseStrength ("Fuerza del ruido", Float) = 1.5
        _NoiseSpeed ("Velocidad del ruido", Float) = 0.3
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            float4 _FogColor;
            float _Radius, _Softness, _NoiseScale, _NoiseStrength, _NoiseSpeed;

            
            float3 _PlayerPos;
            float _FogStrength;

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x),
                            lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), f.x), f.y);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                // Reconstruye la posición en el mundo de cada píxel
                float depth = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                    depth = lerp(UNITY_NEAR_CLIP_VALUE, 1, depth);
                #endif
                float3 worldPos = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);

                float noise = Noise(worldPos.xz * _NoiseScale + _Time.y * _NoiseSpeed) - 0.5;
                float dist = distance(worldPos, _PlayerPos) + noise * _NoiseStrength;
                float fog = smoothstep(_Radius, _Radius + _Softness, dist) * _FogStrength;

                color.rgb = lerp(color.rgb, _FogColor.rgb, fog * _FogColor.a);
                return color;
            }
            ENDHLSL
        }
    }
}
