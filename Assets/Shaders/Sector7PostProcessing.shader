Shader "Hidden/Sector7PostProcessing"
{
    Properties
    {
        _MainTex ("Source", 2D) = "white" {}
        _BloomTex ("Bloom Texture", 2D) = "black" {}
        _Exposure ("Exposure", Float) = 1.15
        _BloomThreshold ("Bloom Threshold", Float) = 0.70
        _BloomIntensity ("Bloom Intensity", Float) = 0.85
        _BloomRadius ("Bloom Radius", Float) = 2.0
        _ContactAOIntensity ("Contact AO Intensity", Float) = 0.55
        _ContactAORadius ("Contact AO Radius", Float) = 1.8
        _VignetteIntensity ("Vignette Intensity", Float) = 0.35
        _VignetteSmoothness ("Vignette Smoothness", Float) = 0.45
        _EnableACES ("Enable ACES", Float) = 1.0
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        // Pass 0: Bloom Bright Extraction
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragBright
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BloomThreshold;

            v2f vert(appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 fragBright(v2f i) : SV_Target {
                half4 c = tex2D(_MainTex, i.uv);
                half lum = dot(c.rgb, half3(0.2126, 0.7152, 0.0722));
                half factor = max(0.0, lum - _BloomThreshold);
                return fixed4(c.rgb * factor, 1.0);
            }
            ENDCG
        }

        // Pass 1: Horizontal Blur
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragBlurH
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BloomRadius;

            v2f vert(appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 fragBlurH(v2f i) : SV_Target {
                float2 step = float2(_MainTex_TexelSize.x * _BloomRadius, 0.0);
                fixed4 sum = tex2D(_MainTex, i.uv) * 0.2270270270;
                sum += tex2D(_MainTex, i.uv + step * 1.3846153846) * 0.3162162162;
                sum += tex2D(_MainTex, i.uv - step * 1.3846153846) * 0.3162162162;
                sum += tex2D(_MainTex, i.uv + step * 3.2307692308) * 0.0702702703;
                sum += tex2D(_MainTex, i.uv - step * 3.2307692308) * 0.0702702703;
                return sum;
            }
            ENDCG
        }

        // Pass 2: Vertical Blur
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragBlurV
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BloomRadius;

            v2f vert(appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 fragBlurV(v2f i) : SV_Target {
                float2 step = float2(0.0, _MainTex_TexelSize.y * _BloomRadius);
                fixed4 sum = tex2D(_MainTex, i.uv) * 0.2270270270;
                sum += tex2D(_MainTex, i.uv + step * 1.3846153846) * 0.3162162162;
                sum += tex2D(_MainTex, i.uv - step * 1.3846153846) * 0.3162162162;
                sum += tex2D(_MainTex, i.uv + step * 3.2307692308) * 0.0702702703;
                sum += tex2D(_MainTex, i.uv - step * 3.2307692308) * 0.0702702703;
                return sum;
            }
            ENDCG
        }

        // Pass 3: Composite (Bloom + Contact AO + ACES Film Tonemapping + Vignette)
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragComposite
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            sampler2D _BloomTex;
            sampler2D _CameraDepthTexture;
            float4 _MainTex_TexelSize;

            float _Exposure;
            float _BloomIntensity;
            float _ContactAOIntensity;
            float _ContactAORadius;
            float _VignetteIntensity;
            float _VignetteSmoothness;
            float _EnableACES;

            v2f vert(appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            // ACES Film Tonemapping (Narkowicz 2015 fit)
            float3 ACESFilm(float3 x) {
                float a = 2.51f;
                float b = 0.03f;
                float c = 2.43f;
                float d = 0.59f;
                float e = 0.14f;
                return saturate((x * (a * x + b)) / (x * (c * x + d) + e));
            }

            fixed4 fragComposite(v2f i) : SV_Target {
                float4 color = tex2D(_MainTex, i.uv);
                float4 bloom = tex2D(_BloomTex, i.uv);

                // Add additive bloom glow
                float3 hdr = color.rgb + bloom.rgb * _BloomIntensity;

                // Contact ambient occlusion via depth sampling
                if (_ContactAOIntensity > 0.001) {
                    float dCenter = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv));
                    if (dCenter < 0.999) {
                        float2 texel = _MainTex_TexelSize.xy * _ContactAORadius;
                        float d1 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv + float2(texel.x, 0)));
                        float d2 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv - float2(texel.x, 0)));
                        float d3 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv + float2(0, texel.y)));
                        float d4 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv - float2(0, texel.y)));

                        float diff = abs(d1 - dCenter) + abs(d2 - dCenter) + abs(d3 - dCenter) + abs(d4 - dCenter);
                        float edge = saturate(diff * 45.0);
                        float ao = saturate(1.0 - edge * _ContactAOIntensity * (1.0 - dCenter));
                        hdr *= ao;
                    }
                }

                // Exposure
                hdr *= _Exposure;

                // Tonemapping
                float3 finalRgb = (_EnableACES > 0.5) ? ACESFilm(hdr) : saturate(hdr);

                // Vignette
                if (_VignetteIntensity > 0.001) {
                    float2 uvCentered = i.uv - 0.5;
                    float distSqr = dot(uvCentered, uvCentered);
                    float vig = 1.0 - smoothstep(0.1, 0.1 + _VignetteSmoothness, distSqr) * _VignetteIntensity;
                    finalRgb *= saturate(vig);
                }

                return fixed4(finalRgb, color.a);
            }
            ENDCG
        }
    }
    FallBack Off
}
