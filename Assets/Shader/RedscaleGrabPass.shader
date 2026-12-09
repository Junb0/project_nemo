Shader "Internal/RedscaleGrabPass"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }

    SubShader
    {   
        // Draw after all opaque geometry
        Tags { "Queue" = "Transparent" }

        // Grab the screen behind the object into _BackgroundTexture
        GrabPass { "_GrabTexture" }

        // No culling or depth
        Cull Off ZWrite Off ZTest Always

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

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = ComputeGrabScreenPos(o.vertex);
                return o;
            }
            
            sampler2D _MainTex;
            sampler2D _GrabTexture;

            fixed4 frag (v2f i) : SV_Target
            {
                // grab texture from the background
                fixed4 col = tex2D(_GrabTexture, i.uv);
    
                // make a matrix for sepia tone
                fixed4x4 mat = fixed4x4(
                    0.9, 0.1, 0.1, 0.0,  // 빨강 강하게
                    0.2, 0.3, 0.2, 0.0,  // 초록은 좀 더 눌러주고
                    0.2, 0.1, 0.3, 0.0,  // 파랑은 더 죽여서 붉은 느낌
                    0.0, 0.0, 0.0, 1.0
                );
                return mul(col, mat);
            }
            ENDCG
        }
    }
}
