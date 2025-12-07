Shader "Custom/Flipbook"
{
    Properties
    {
        _MainTex     ("Atlas", 2D) = "white" {}
        _Color       ("Tint", Color) = (1,1,1,1)
        _Columns     ("Columns", Float) = 10
        _Rows        ("Rows", Float) = 6
        _FPS         ("Frames Per Second", Float) = 12
        _TotalFrames ("Total Frames Used", Float) = 58
        _Radius      ("Circle Radius", Range(0,1)) = 0.5

        // Glow
        _GlowStrength ("Glow Strength", Range(0,5)) = 1
        _GlowWidth    ("Glow Width", Range(0,0.5)) = 0.05
        _GlowColor    ("Glow Color", Color) = (1,1,1,1)

        // Per instancia (GPU instancing)
        [PerRendererData] _RandomOffset ("Random Offset", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Columns;
            float _Rows;
            float _FPS;
            float _TotalFrames;
            float _Radius;

            float _GlowStrength;
            float _GlowWidth;
            fixed4 _GlowColor;

            // buffer de propiedades instanciadas
            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float, _RandomOffset)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv  = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float randomOffset = UNITY_ACCESS_INSTANCED_PROP(Props, _RandomOffset);

                float2 localUV = i.uv;

                // máscara circular (recorta fuera de _Radius)
                float2 center = float2(0.5, 0.5);
                float dist = distance(localUV, center);
                if (dist > _Radius)
                    discard;

                float cols = max(_Columns, 1.0);
                float rows = max(_Rows, 1.0);
                float maxSlots = cols * rows;

                float totalFrames = clamp(_TotalFrames, 1.0, maxSlots);
                float fps = max(_FPS, 0.001);

                // contador global de frames + offset aleatorio por instancia
                float frameCount = floor(_Time.y * fps + randomOffset * totalFrames);

                float idx = 0.0;
                if (totalFrames > 1.0)
                {
                    // ping-pong
                    float pingPeriod = 2.0 * totalFrames - 2.0;
                    float m = fmod(frameCount, pingPeriod);

                    if (m >= totalFrames)
                        idx = pingPeriod - m;
                    else
                        idx = m;
                }

                float col = fmod(idx, cols);
                float row = floor(idx / cols);

                float2 tileSize = float2(1.0 / cols, 1.0 / rows);

                float2 uv;
                uv.x = localUV.x * tileSize.x + col * tileSize.x;
                uv.y = localUV.y * tileSize.y + row * tileSize.y;

                fixed4 c = tex2D(_MainTex, uv) * _Color;

                // glow de borde: máximo cerca del radio, cero hacia el centro
                float w = max(_GlowWidth, 1e-5);
                float glowMask = saturate((_Radius - dist) / w); // 1 en borde, 0 hacia dentro
                fixed3 glowCol = _GlowColor.rgb;

                c.rgb += glowMask * _GlowStrength * glowCol;

                return c;
            }
            ENDCG
        }
    }
}
