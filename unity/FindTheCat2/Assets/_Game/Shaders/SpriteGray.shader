// Ve den trang cho Daily: bo mau, tang tuong phan 1.5 roi sang 1.42, giong demo
Shader "Game/SpriteGray"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Contrast ("Contrast", Float) = 1.5
        _Brightness ("Brightness", Float) = 1.42
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float _Contrast;
                float _Brightness;
            CBUFFER_END

            struct Attributes { float3 position : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };

            // dua dinh sprite len man hinh
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = TransformObjectToHClip(input.position);
                output.color = input.color * unity_SpriteColor;
                output.uv = input.uv;
                return output;
            }

            // bo mau, tang tuong phan, tang sang
            half4 Frag(Varyings input) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                half gray = dot(color.rgb, half3(0.2126, 0.7152, 0.0722));
                gray = saturate(saturate((gray - 0.5) * _Contrast + 0.5) * _Brightness);
                return half4(gray.xxx * color.a, color.a);
            }
            ENDHLSL
        }
    }
}
