Shader "Custom/VertexColor"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "LightMode"="ForwardBase" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase

            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
                float3 worldNormal : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                // Basic diffuse lighting
                float3 normal = normalize(i.worldNormal);
                float ndotl = max(0, dot(normal, _WorldSpaceLightPos0.xyz));

                // Ambient + diffuse
                float3 ambient = UNITY_LIGHTMODEL_AMBIENT.rgb * 0.5;
                float3 diffuse = ndotl * _LightColor0.rgb;

                float3 lighting = ambient + diffuse;

                return float4(i.color.rgb * lighting, i.color.a);
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
