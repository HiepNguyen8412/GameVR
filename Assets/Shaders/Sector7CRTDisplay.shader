Shader "Sector7/CRTDisplay"
{
    Properties
    {
        _MainTex ("Screen Content", 2D) = "black" {}
        _PhosphorColor ("Phosphor Tint", Color) = (0.2, 1.0, 0.45, 1.0)
        _ScanlineIntensity ("Scanline Intensity", Range(0, 1)) = 0.38
        _ScanlineCount ("Scanline Count", Float) = 380.0
        _Curvature ("Screen Curvature", Range(0, 0.25)) = 0.05
        _VignettePower ("Glass Edge Falloff", Range(0.1, 4.0)) = 1.2
        _GlassReflection ("Glass Glare Sheen", Range(0, 1)) = 0.28
        _Flicker ("CRT Refresh Flicker", Range(0, 0.1)) = 0.02
        _EmissionGain ("Emission Gain", Float) = 2.4
        _PhosphorBleed ("Phosphor Bloom Bleed", Range(0, 1)) = 0.22
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode" = "ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _PhosphorColor;
            float _ScanlineIntensity;
            float _ScanlineCount;
            float _Curvature;
            float _VignettePower;
            float _GlassReflection;
            float _Flicker;
            float _EmissionGain;
            float _PhosphorBleed;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 1. Barrel distortion (CRT screen face curvature)
                float2 uv = i.uv;
                float2 centered = uv - 0.5;
                float r2 = dot(centered, centered);
                float2 distortedUv = 0.5 + centered * (1.0 + _Curvature * r2 * 2.2);

                // Discard pixels outside phosphor glass
                if (distortedUv.x < 0.0 || distortedUv.x > 1.0 || distortedUv.y < 0.0 || distortedUv.y > 1.0)
                {
                    return fixed4(0.01, 0.01, 0.012, 1.0);
                }

                // 2. Bezel Corner Mask (rounded CRT tube corner cutouts)
                float2 cornerDist = abs(distortedUv - 0.5) * 2.0;
                float corner = pow(cornerDist.x, 8.0) + pow(cornerDist.y, 8.0);
                float cornerMask = smoothstep(1.0, 0.90, corner);

                // 3. Edge Vignette & Glass Shadow Falloff
                float vig = distortedUv.x * (1.0 - distortedUv.x) * distortedUv.y * (1.0 - distortedUv.y) * 16.0;
                vig = clamp(pow(max(0.0, vig), _VignettePower * 0.35), 0.0, 1.0);

                // 4. Horizontal Raster Scanlines with subtle rolling beam
                float scan = sin((distortedUv.y * _ScanlineCount + _Time.x * 2.5) * 3.14159265);
                float scanline = 1.0 - (scan * 0.5 + 0.5) * _ScanlineIntensity;

                // 5. Vertical Phosphor Aperture Grille
                float grille = sin(distortedUv.x * _ScanlineCount * 1.333 * 3.14159265);
                float apertureGrille = 1.0 - (grille * 0.5 + 0.5) * 0.12;

                // 6. CRT 60Hz Power Supply Flicker
                float flicker = 1.0 + sin(_Time.y * 60.0) * _Flicker + (frac(sin(dot(_Time.yy, float2(12.9898, 78.233))) * 43758.5453) - 0.5) * (_Flicker * 0.6);

                // 7. Chromatic Aberration / Phosphor Convergence Misregistration
                float ab = 0.0016;
                fixed4 colR = tex2D(_MainTex, distortedUv + float2(ab, 0.0));
                fixed4 colG = tex2D(_MainTex, distortedUv);
                fixed4 colB = tex2D(_MainTex, distortedUv - float2(ab, 0.0));
                fixed3 sampledColor = fixed3(colR.r, colG.g, colB.b);

                // 8. Glowing Phosphor Tint & Bloom Emission
                fixed3 phosphor = sampledColor * _PhosphorColor.rgb * _EmissionGain;
                float luma = dot(sampledColor, float3(0.299, 0.587, 0.114));
                phosphor += luma * _PhosphorColor.rgb * _PhosphorBleed * _EmissionGain;
                phosphor *= scanline * apertureGrille * flicker * vig * cornerMask;

                // Background phosphor tube baseline glow (deep radioactive green ambient)
                fixed3 tubeGlow = _PhosphorColor.rgb * 0.028 * vig * cornerMask;

                // 9. Curved Glass Sheen / Glare Specular Highlight
                float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 lightDir = normalize(float3(0.4, 0.7, -0.6));
                float3 halfVec = normalize(lightDir + viewDir);
                float spec = pow(max(0.0, dot(i.worldNormal, halfVec)), 28.0) * _GlassReflection;
                float fresnel = pow(1.0 - max(0.0, dot(i.worldNormal, viewDir)), 3.0) * 0.25 * _GlassReflection;
                fixed3 glassSheen = fixed3(0.9, 0.95, 1.0) * (spec + fresnel) * cornerMask;

                fixed3 finalColor = phosphor + tubeGlow + glassSheen;
                return fixed4(finalColor, 1.0);
            }
            ENDCG
        }
    }
    FallBack "Unlit/Texture"
}
