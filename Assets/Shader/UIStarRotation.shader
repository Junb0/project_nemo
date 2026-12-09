Shader "UI/StarRotation"
{
    Properties
    {   
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _StencilComp("Stencil Comparison", Float) = 8
        _Stencil("Stencil ID", Float) = 0
        _StencilOp("Stencil Operation", Float) = 0
        _StencilWriteMask("Stencil Write Mask", Float) = 255
        _StencilReadMask("Stencil Read Mask", Float) = 255
        _ColorMask("Color Mask", Float) = 15
    }
    SubShader
    {

        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest[unity_GUIZTestMode]
        Blend SrcAlpha
        OneMinusSrcAlpha
        ColorMask[_ColorMask]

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
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 pos : SV_POSITION;
                float4 vertColor : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.vertColor = v.color;
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;

            float2 rotateUV(float2 uv, float angle)
            {
                float2 center = float2(0.5f, 0.5f);
                float s = sin(angle);
                float c = cos(angle);
                float2x2 rotationMatrix = float2x2(c, -s, s, c);
                uv -= center;
                uv = mul(rotationMatrix, uv);
                uv += center;
                return uv;
            }
            
            half4 frag(v2f i) : SV_Target
            {
                float scale = 0.75f;
                half4 col1 = tex2D(_MainTex, rotateUV(i.uv, _Time.y * 0.25f));
                half4 col2 = tex2D(_MainTex, rotateUV((i.uv - 0.5f) / scale + 0.5f, _Time.y * -0.5f));
                return i.vertColor * (col1 + col2 * 0.5f);
            }

            ENDCG
        }

    }
}
