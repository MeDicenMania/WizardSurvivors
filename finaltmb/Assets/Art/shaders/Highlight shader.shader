Shader "Custom/SpriteOutline2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (1, 1, 0, 1)
        _OutlineSize ("Outline Size", Range(0, 10)) = 2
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

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _OutlineColor;
            float _OutlineSize;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, IN.texcoord) * IN.color;
                c.rgb *= c.a;

                // Revisar píxeles vecinos para dibujar el borde
                float2 texel = _MainTex_TexelSize.xy * _OutlineSize;
                float alphaUp = tex2D(_MainTex, IN.texcoord + float2(0, texel.y)).a;
                float alphaDown = tex2D(_MainTex, IN.texcoord - float2(0, texel.y)).a;
                float alphaLeft = tex2D(_MainTex, IN.texcoord - float2(texel.x, 0)).a;
                float alphaRight = tex2D(_MainTex, IN.texcoord + float2(texel.x, 0)).a;

                float outline = saturate(alphaUp + alphaDown + alphaLeft + alphaRight) - c.a;
                
                fixed4 outlineCol = _OutlineColor * outline;
                outlineCol.rgb *= outlineCol.a;

                return c + outlineCol;
            }
            ENDCG
        }
    }
}