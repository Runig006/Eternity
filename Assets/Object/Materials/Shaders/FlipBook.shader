Shader "Custom/Flipbook"
{
    Properties
    {
        _MainTex ("Atlas", 2D) = "white" {}
        _Color   ("Tint", Color) = (1,1,1,1)
        _Columns ("Columns", Float) = 10
        _Rows    ("Rows", Float) = 6
        _FPS     ("Frames Per Second", Float) = 12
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
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Columns;
            float _Rows;
            float _FPS;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float cols = max(_Columns, 1.0);
                float rows = max(_Rows, 1.0);
                float fps  = max(_FPS, 0.001);

                // número total de frames en el atlas
                float totalFrames = cols * rows;

                // índice automático: tiempo * FPS, en bucle
                float rawIndex = floor(_Time.y * fps);
                float idx = fmod(rawIndex, totalFrames);

                float col = fmod(idx, cols);
                float row = floor(idx / cols);

                float2 tileSize = float2(1.0 / cols, 1.0 / rows);

                float2 localUV = i.uv;

                float2 uv;
                uv.x = localUV.x * tileSize.x + col * tileSize.x;
                uv.y = localUV.y * tileSize.y + row * tileSize.y;

                fixed4 c = tex2D(_MainTex, uv) * _Color;

                return c;
            }
            ENDCG
        }
    }
}
