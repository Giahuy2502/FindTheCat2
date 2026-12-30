// Lop mau phu kin man hinh, khoet mot lo theo hinh. Anh vao la khoang cach toi vien nen phong to bao nhieu vien van net
Shader "Game/UIWipe"
{
    Properties
    {
        [PerRendererData] _MainTex ("Shape Distance", 2D) = "black" {}
        _LineColor ("Line Color", Color) = (0.184, 0.129, 0.106, 1)
        _LineWidth ("Line Width / Screen Height", Float) = 0.006
        _Spread ("Spread In UV", Float) = 0.078125
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _LineColor;
            float _LineWidth;
            float _Spread;

            struct Attributes { float4 position : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };

            // dua dinh len man hinh
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.position);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            // trong hinh thi trong suot, sat vien la net muc, con lai la mau phu
            float4 Frag(Varyings input) : SV_Target
            {
                float value = tex2D(_MainTex, input.uv).r;
                if (value < 0.01) return input.color;
                float uvPerPixel = max(fwidth(input.uv.x), 1e-6);
                float distance = (0.5 - value) * 2.0 * _Spread / uvPerPixel;
                float lineWidth = min(_LineWidth * _ScreenParams.y, 0.5 * _Spread / uvPerPixel);
                float4 color = lerp(_LineColor, input.color, saturate(distance - lineWidth + 0.5));
                color.a = input.color.a * saturate(distance + 0.5);
                return color;
            }
            ENDCG
        }
    }
}
