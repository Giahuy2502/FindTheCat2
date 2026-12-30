// Ve den trang cho Daily: bo mau, tang tuong phan 1.5 roi sang 1.42, giong demo
Shader "Game/SpriteGray"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1, 1, 1, 1)
        [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
        _Contrast ("Contrast", Float) = 1.5
        _Brightness ("Brightness", Float) = 1.42
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off ZWrite Off Lighting Off Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment Frag
            #pragma target 2.0
            #pragma multi_compile_instancing
            #include "UnitySprites.cginc"

            float _Contrast;
            float _Brightness;

            // bo mau, tang tuong phan, tang sang
            fixed4 Frag(v2f input) : SV_Target
            {
                half4 color = SampleSpriteTexture(input.texcoord) * input.color;
                half gray = dot(color.rgb, half3(0.2126, 0.7152, 0.0722));
                gray = saturate(saturate((gray - 0.5) * _Contrast + 0.5) * _Brightness);
                return fixed4(gray.xxx * color.a, color.a);
            }
            ENDCG
        }
    }
}
