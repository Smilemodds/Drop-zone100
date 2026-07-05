Shader "DROP ZONE/ProgressRing"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _Color ("Ring Color", Color) = (0.87, 0.31, 0.06, 1.0)
        _EmissionColor ("Emission", Color) = (1.0, 0.84, 0.42, 0.5)
        _Fill ("Fill Amount", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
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
            fixed4 _Color;
            fixed4 _EmissionColor;
            float _Fill;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Convert UV to polar coordinates
                float2 center = float2(0.5, 0.5);
                float2 delta = i.uv - center;
                float angle = atan2(delta.y, delta.x) / (2.0 * 3.14159);
                if (angle < 0) angle += 1.0;

                fixed4 col = tex2D(_MainTex, i.uv);
                col *= _Color;

                // Apply fill mask based on angle
                if (angle < _Fill)
                {
                    col.rgb += _EmissionColor.rgb * _EmissionColor.a;
                }

                return col;
            }
            ENDCG
        }
    }
}
