// Bei der Herstellung dieses Programmiercodes wurde GitHub Copilot eingesetzt.

Shader "UI/StaticNoise"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _LineSpeed ("Line Speed", Range(0.1, 5)) = 1
        _LineDensity ("Line Density", Range(1, 50)) = 10
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Overlay" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _LineSpeed;
            float _LineDensity;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Animierte Linien basierend auf der Zeit
                float noise = frac(sin(i.uv.y * _LineDensity + _Time.y * _LineSpeed) * 43758.5453);
                return fixed4(noise, noise, noise, 1.0); // Alpha ist jetzt immer 1.0 (vollständig deckend)
            }
            ENDCG
        }
    }
}
