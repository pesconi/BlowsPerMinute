// The hero's wrapped hands (BlowsPerMinute, L.2): the studio cast's first-person hands (com.jungledegree.studiocast, C.1)
// painted with this game's recipe for the muay thai wraps, from the cast's UV0 (u once around the arm, v along it:
// metres from the wrist = lerp(_UvAlongArm.x, _UvAlongArm.y, v)). The art sheet's recipe (decision D2): the whole hand and
// the forearm up to _ClothEnd metres from the wrist wear cloth in the paint the player swaps (_WrapColor), wound at a slant
// (_Turns per metre, _Slant turns per time round) with a darker seam (_SeamColor); a cream stripe (_EdgeColor) closes the
// wrap; past it, the arm's own paint (_ArmColor). Only the vertices that take the owner's colours (the cast's tint mask in
// the vertex alpha, or its accent in UV3.x) are painted; the steel cuff and rivets keep their vertex colour.
// Light: the kit's vinyl look, read from the same globals as StudioKit/ToonVinyl (ToonVinylLookApplier): the main light
// through the look's ramp with its tinted shadow, the two-tone ambient, a highlight toward the look's peak and the rim, so
// the hands sit in the same light as everything else. Opaque, not instanced (two hands). The ink outline is the kit's
// StudioKit/ToonOutline drawn as a second material.
Shader "BlowsPerMinute/WrappedHands"
{
    Properties
    {
        _WrapColor ("Wrap (the paint)", Color) = (0.153, 0.702, 0.620, 1)
        _SeamColor ("Seam", Color) = (0.090, 0.471, 0.416, 1)
        _EdgeColor ("Edge stripe", Color) = (0.957, 0.929, 0.882, 1)
        _ArmColor ("Arm past the wrap", Color) = (0.118, 0.620, 0.549, 1)
        _UvAlongArm ("UV v = 0 and v = 1, metres from the wrist", Vector) = (-0.25, 0.13, 0, 0)
        _ClothEnd ("Cloth ends (metres from the wrist, toward the elbow)", Float) = -0.085
        _StripeWidth ("Edge stripe width (m)", Float) = 0.02
        _Turns ("Turns per metre", Float) = 34
        _Slant ("Slant (turns per time round)", Float) = 1.6
        _SeamWidth ("Seam (share of a turn)", Range(0, 0.5)) = 0.16
        _VinylGloss ("Highlight strength", Range(0, 1)) = 0.25
        _VinylSpecSize ("Highlight size (0 small, 1 broad)", Range(0, 1)) = 0.5
        _VinylRim ("Rim strength (x the look's)", Range(0, 4)) = 0.6
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "WrappedHands"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RealtimeLights.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _WrapColor;
                half4 _SeamColor;
                half4 _EdgeColor;
                half4 _ArmColor;
                float4 _UvAlongArm;
                float _ClothEnd;
                float _StripeWidth;
                float _Turns;
                float _Slant;
                half _SeamWidth;
                half _VinylGloss;
                half _VinylSpecSize;
                half _VinylRim;
            CBUFFER_END

            // The kit's vinyl look (ToonVinylLookApplier), the same globals as StudioKit/ToonVinyl.
            half4 _StudioKitVinylRamp;     // x softness, y half-Lambert share, z direct, w ambient
            half4 _StudioKitVinylShadow;   // rgb: colour the albedo takes in full shadow
            half4 _StudioKitVinylSky;
            half4 _StudioKitVinylGround;
            half4 _StudioKitVinylRimLight; // rgb rim colour, a strength
            half4 _StudioKitVinylTone;     // x rim width, y shoulder knee, z highlight peak

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 accent : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half4 own : TEXCOORD3; // rgb the vertex colour (linear), a = 1 where the recipe paints
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                half3 vertexColor = input.color.rgb;
            #if !defined(UNITY_COLORSPACE_GAMMA)
                vertexColor = SRGBToLinear(vertexColor);
            #endif
                output.own = half4(vertexColor, saturate(input.color.a + input.accent.x));
                return output;
            }

            // 1 inside [from, to] with edges one pixel wide (no shimmer on a moving hand).
            float Band(float x, float from, float to)
            {
                float w = max(fwidth(x), 1e-5);
                return saturate((x - from) / w + 0.5) * saturate((to - x) / w + 0.5);
            }

            half3 Wrap(float2 uv)
            {
                float metres = lerp(_UvAlongArm.x, _UvAlongArm.y, uv.y);
                float turns = metres * _Turns + uv.x * _Slant;
                float phase = frac(turns);
                float w = max(fwidth(turns), 1e-5);
                // The seam: the first _SeamWidth of each turn, antialiased at both ends (frac wraps at 1).
                half seam = saturate((_SeamWidth - phase) / w + 0.5) * saturate(phase / w + 0.5)
                    + saturate((phase - (1.0 - w)) / w);
                half3 cloth = lerp(_WrapColor.rgb, _SeamColor.rgb, saturate(seam));
                half stripe = Band(metres, _ClothEnd - _StripeWidth, _ClothEnd);
                half wrapped = Band(metres, _ClothEnd, 1.0e3);
                half3 arm = lerp(_ArmColor.rgb, _EdgeColor.rgb, stripe);
                return lerp(arm, cloth, wrapped);
            }

            half3 Shoulder(half3 color, half knee)
            {
                half peak = max(max(color.r, color.g), max(color.b, 1e-4h));
                half room = max(1.0h - knee, 1e-3h);
                half mapped = knee + room * (1.0h - exp(-max(peak - knee, 0.0h) / room));
                return color * (peak > knee ? mapped / peak : 1.0h);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 albedo = lerp(input.own.rgb, Wrap(input.uv), input.own.a);
                half3 n = normalize(input.normalWS);
                half3 v = normalize(GetWorldSpaceViewDir(input.positionWS));
                Light light = GetMainLight();
                half ndl = dot(n, light.direction);
                half softness = max(_StudioKitVinylRamp.x, 0.01h);
                half band = smoothstep(-softness, softness, ndl);
                half lit = lerp(band, saturate(ndl * 0.5h + 0.5h), _StudioKitVinylRamp.y);
                half3 direct = lerp(_StudioKitVinylShadow.rgb, half3(1.0h, 1.0h, 1.0h), lit) * light.color * _StudioKitVinylRamp.z;
                half3 ambient = lerp(_StudioKitVinylGround.rgb, _StudioKitVinylSky.rgb, n.y * 0.5h + 0.5h) * _StudioKitVinylRamp.w;
                half3 color = Shoulder(albedo * (direct + ambient), _StudioKitVinylTone.y);
                half3 h = SafeNormalize(light.direction + v);
                half power = lerp(96.0h, 12.0h, _VinylSpecSize);
                half highlight = smoothstep(0.35h, 0.65h, pow(saturate(dot(n, h)), power)) * band;
                color = lerp(color, light.color * _StudioKitVinylTone.z, highlight * _VinylGloss);
                half fresnel = pow(max(1.0h - saturate(dot(n, v)), 1e-4h), max(_StudioKitVinylTone.x, 0.5h));
                half rim = fresnel * _StudioKitVinylRimLight.a * _VinylRim * lerp(0.45h, 1.0h, band);
                color = lerp(color, _StudioKitVinylRimLight.rgb, saturate(rim));
                return half4(color, 1.0h);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
