// MMD models standing in for MV characters. The lighting is the game's character toon BASE pass (the GLES3 program
// rebuilt in Resources/tutorial/shader/live/hidden-character-toon.shader), so the stand-in takes the MV's lights, shadow
// colour, rim lights, ambient, spot light, fog and depth of field like the character it replaces. MMD material data
// replace what the game keeps in textures: the shadow colour is the texture times the toon ramp's dark end, there is no
// skin path (value R); faces get one shadow bias for the game's per-texel one (value B). Unlike the game's shader it blends by alpha (MMD draws every material
// blended, in file order, writing depth): the C# side gives each material its own render queue in PMX order.
// A material with see-through texels is drawn twice (_Part): its solid texels with the opaque things, the see-through
// ones after the sky and the stage's transparent things, which would otherwise be missing behind them.
// The OUTLINE pass draws MMD's edge (輪郭) the way the game draws its outline, with the model's edge colour and size.
Shader "Hidden/ReSekai/MmdToon"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_Diffuse ("MMD colour (texture multiplier, alpha)", Color) = (1,1,1,1)
		_ToonShadow ("Toon ramp dark end", Color) = (0.8,0.8,0.8,1)
		_ShadowBias ("Added to the light before the shadow threshold (faces)", Float) = 0
		_RimMask ("Rim light amount", Float) = 1
		_Glow ("Bloom amount", Float) = 0
		_RimThreshold ("RimThreshold", Range(0.01,1)) = 0.2
		_PartsAmbientColor ("Parts Ambient Color", Color) = (1,1,1,1)
		_CharacterId ("CharacterId", Float) = 0
		_CharacterReflectionOff ("CharacterReflectionOff", Float) = 0
		_ShadowTexWeight ("ShadowTexWeight", Range(0,1)) = 1
		_FadeMode ("FadeMode", Float) = 0
		_ShadowWidth ("Shadow Width", Range(0,1)) = 0
		_HueCosAngle ("Hue Cos Angle", Float) = 1
		_HueSinAngle ("Hue Sin Angle", Float) = 0
		_Saturation ("Saturation", Range(0,1)) = 0.5
		_Value ("Value", Range(0,1)) = 0.5
		_Contrast ("Contrast", Range(0,1)) = 0.5
		_DitherTex ("Dither", 2D) = "white" {}
		_DitherAlpha ("Dither alpha", Float) = 1
		_EdgeColor ("MMD edge colour", Color) = (0,0,0,1)
		_EdgeSize ("MMD edge size", Float) = 1
		_SrcBlend ("", Float) = 1
		_DstBlend ("", Float) = 0
		_Cull ("", Float) = 2
		_Part ("0: all texels, 1: solid ones, 2: see-through ones", Float) = 0
	}
	SubShader
	{
		Tags { "Queue"="AlphaTest" "RenderType"="Opaque" }

		CGINCLUDE
		#include "UnityCG.cginc"
		#pragma target 3.0

		sampler2D _MainTex;
		float4 _MainTex_ST;
		float4 _Diffuse;
		float4 _ToonShadow;
		float _ShadowBias;
		float _RimMask;
		float _Glow;
		float _RimThreshold;
		float4 _PartsAmbientColor;
		float _CharacterId;
		float _CharacterReflectionOff;
		float _ShadowTexWeight;
		float _FadeMode;
		float _ShadowWidth;
		float _HueCosAngle;
		float _HueSinAngle;
		float _Saturation;
		float _Value;
		float _Contrast;
		sampler2D _DitherTex;
		float _DitherAlpha;
		float4 _EdgeColor;
		float _EdgeSize;
		float _Part;

		// Set by the MV (globals).
		float2 _GlobalMipBias;
		float2 _SekaiFogFactor;
		float4 _SekaiDirectionalLight;
		float4 _SekaiShadowColor;
		float _SekaiShadowThreshold;
		float4 _CoCParams;
		float _SekaiAllLightIntensity;
		float _SekaiCharacterAmbientLightIntensityArray[12];
		float4 _SekaiCharacterAmbientLightColorArray[12];
		float4 _SekaiRimLightArray[12];
		float4 _SekaiRimLightColorArray[12];
		float4 _SekaiShadowRimLightColorArray[12];
		float4 _SekaiRimLightFactor[12];
		float _SekaiRimLightShadowSharpnessArray[12];
		float3 _SekaiGlobalSpotLightPos;
		float4 _SekaiGlobalSpotLightColor;
		float _SekaiGlobalSpotLightRadiusNear;
		float _SekaiGlobalSpotLightRadiusFar;
		float _SekaiGlobalSpotLightEnabled;
		float4 _SekaiFogColor;
		float4 _SekaiOutlineWidth;
		float4 _SekaiOutlineFactor;
		float4 _SekaiCharacterOutlineColorArray[12];
		float _SekaiCharacterOutlineBlendingArray[12];

		struct appdata
		{
			float4 vertex : POSITION;
			float3 normal : NORMAL;
			float2 uv : TEXCOORD0;
		};

		struct v2f
		{
			float4 pos : SV_POSITION;
			float3 normal : TEXCOORD0;
			float2 uv : TEXCOORD1;
			float3 viewDir : TEXCOORD2;
			float3 worldPos : TEXCOORD3;
			float fog : TEXCOORD4;
			float4 clipPos : TEXCOORD5;
			float4 screenPos : TEXCOORD6;
		};

		struct targets
		{
			half4 color : SV_Target0;
			half4 depthOfField : SV_Target1;
			half4 glow : SV_Target2;
		};

		v2f vertCommon(appdata v, bool mirror)
		{
			v2f o;
			float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
			float3 drawn = world;
			if (mirror) drawn.y = -drawn.y;
			float4 clip = mul(UNITY_MATRIX_VP, float4(drawn, 1.0));
			if (mirror) clip *= 1.0 - _CharacterReflectionOff;
			o.pos = clip;
			o.clipPos = clip;
			o.normal = normalize(mul(v.normal, (float3x3)unity_WorldToObject));
			o.uv = TRANSFORM_TEX(v.uv, _MainTex);
			float3 toCamera = _WorldSpaceCameraPos.xyz - world;
			o.viewDir = normalize(unity_OrthoParams.w == 0.0 ? toCamera : UNITY_MATRIX_V[2].xyz);
			o.worldPos = world;
			// The game's fog: GL clip z, as in its GLES3 program.
			float depth = max((clip.z + _ProjectionParams.y) / (_ProjectionParams.y + _ProjectionParams.z) * _ProjectionParams.z, 0.0);
			o.fog = saturate(-_SekaiFogFactor.y * depth + _SekaiFogFactor.x);
			o.screenPos = ComputeScreenPos(clip);
			return o;
		}

		v2f vert(appdata v) { return vertCommon(v, false); }

		v2f vertMirror(appdata v) { return vertCommon(v, true); }

		float smooth01(float x) { return x * x * (3.0 - 2.0 * x); }

		// Hue rotation about grey, then contrast, value and saturation (the game's colour grading of the lit colour).
		float3 grade(float3 c)
		{
			const float k = 0.57735002;
			float3 axis = float3(k, k, k);
			float3 h = c * _HueCosAngle + cross(axis, c) * _HueSinAngle + axis * dot(axis, c) * (1.0 - _HueCosAngle);
			h = (h - 0.5) * (_Contrast * 2.0) + (_Value * 2.0 - 1.0) + 0.5;
			float luma = dot(h, float3(0.219999999, 0.707000017, 0.0710000023));
			return (h - luma) * (_Saturation * 2.0) + luma;
		}

		// The character ambient (overlay), all-light intensity, parts ambient colour and global spot light: the same steps
		// in the game's BASE and OUTLINE programs.
		float3 stageLight(float3 color, float3 worldPos, int id)
		{
			float3 ambient = _SekaiCharacterAmbientLightColorArray[id].rgb;
			float3 over = lerp(color * 2.0 * ambient, 1.0 - (1.0 - color) * 2.0 * (1.0 - ambient), step(0.5, color));
			float3 lightened = over * _SekaiCharacterAmbientLightIntensityArray[id] * _SekaiAllLightIntensity;
			float3 parts = 1.0 - 2.0 * (1.0 - lightened) * (1.0 - _PartsAmbientColor.rgb);
			color = lerp(parts, lightened * _PartsAmbientColor.rgb, _PartsAmbientColor.a);
			if (_SekaiGlobalSpotLightEnabled > 0.5)
			{
				float3 d = _SekaiGlobalSpotLightPos - worldPos;
				float t = saturate((dot(d, d) - _SekaiGlobalSpotLightRadiusNear) / (_SekaiGlobalSpotLightRadiusFar - _SekaiGlobalSpotLightRadiusNear));
				float s = smooth01(t);
				color = (1.0 - s) * color + color * s * _SekaiGlobalSpotLightColor.rgb;
			}
			return color;
		}

		float circleOfConfusion(float4 clipPos)
		{
			float ndcDepth = 1.0 - (clipPos.z / clipPos.w * 0.5 + 0.5);
			float linearDepth = ((_ProjectionParams.z / _ProjectionParams.y - 1.0) * _ProjectionParams.w) * ndcDepth + _ProjectionParams.w;
			float coc = (1.0 - _CoCParams.x * linearDepth) * _CoCParams.y;
			return (saturate(coc) + clamp(coc, -1.0, 0.0) + 1.0) * 0.5;
		}

		// Texels from this alpha on count as solid.
		#define SOLID_ALPHA 0.95

		// Leaves out the texels the material's other part draws.
		void clipPart(float alpha)
		{
			if (_Part > 1.5) clip(SOLID_ALPHA - alpha - 0.00001);
			else if (_Part > 0.5) clip(alpha - SOLID_ALPHA);
		}

		// All texels: the monitors and the floor reflection draw opaque queues only, so the solid part stands for both there.
		targets fragAll(v2f i)
		{
			#if defined(USE_DITHER_ALPHA)
			float2 cell = i.screenPos.xy / i.screenPos.w * _ScreenParams.xy * 0.25;
			if (_DitherAlpha - tex2D(_DitherTex, cell).x < 0.0) discard;
			#endif
			float4 tex = tex2Dbias(_MainTex, float4(i.uv, 0.0, _GlobalMipBias.x));
			float alpha = tex.a * _Diffuse.a;
			clip(alpha - 0.0039);
			float3 baseColor = tex.rgb * _Diffuse.rgb;
			float3 shadowColor = lerp(baseColor, baseColor * _ToonShadow.rgb, _ShadowTexWeight);
			float3 lit = grade(baseColor);

			float halfLambert = dot(_SekaiDirectionalLight.xyz, i.normal) * 0.5 + 0.5 + _ShadowBias;
			float shade;
			if (_FadeMode < 0.5)
			{
				float start = _ShadowWidth * (-_SekaiShadowThreshold) + _SekaiShadowThreshold;
				float x = saturate(saturate(halfLambert) - start) / max(_SekaiShadowThreshold - start, 9.99999975e-05);
				shade = 1.0 - smooth01(saturate(x));
			}
			else
			{
				float width = max((1.0 - _SekaiShadowThreshold) * _ShadowWidth, 9.99999975e-05);
				shade = 1.0 - smooth01(saturate((saturate(halfLambert) - _SekaiShadowThreshold) / width));
			}
			float3 color = lerp(lit, shadowColor * _SekaiShadowColor.rgb, shade);

			// Rim light (per character slot).
			int id = (int)_CharacterId;
			float3 rimColor = _SekaiRimLightColorArray[id].rgb * _SekaiRimLightColorArray[id].a;
			float viewNormal = max(dot(i.normal, i.viewDir), 0.0);
			float viewRim = max(dot(i.viewDir, _SekaiRimLightArray[id].xyz), 0.0);
			float rimNormal = dot(normalize(i.normal), normalize(_SekaiRimLightArray[id].xyz));
			float sharpness = _SekaiRimLightShadowSharpnessArray[id];
			float low = sharpness - 1.0;
			float high = 1.0 - sharpness;
			float rimShade = smooth01(saturate((rimNormal - low) * (1.0 / (high - low))));
			float4 shadowRim = _SekaiShadowRimLightColorArray[id];
			rimColor = lerp(rimColor, shadowRim.rgb * shadowRim.a, rimShade);
			float4 factor = _SekaiRimLightFactor[id];
			float rim = exp2(log2(1.0 - viewNormal) * (10.0 - factor.x));
			rim = factor.w * (rim * viewRim - rim) + rim;
			float side = sign(0.0500000007 - rimNormal);
			rim = factor.w * (rim * side - rim) + rim;
			rim = smooth01(saturate((rim - _RimThreshold) * (1.0 / factor.z)));
			float3 rimLight = rimColor * rim * _RimMask;
			color += rimLight;

			color = stageLight(color, i.worldPos, id);

			targets o;
			float3 glow = color * _Glow + rimLight * factor.y;
			o.color = half4(lerp(color, _SekaiFogColor.rgb, (1.0 - i.fog) * _SekaiFogColor.w), alpha);

			// Depth of field: the game's circle of confusion from linear depth.
			o.depthOfField = half4(circleOfConfusion(i.clipPos), 0.0, 0.0, alpha);
			o.glow = half4(glow, alpha);
			return o;
		}

		targets frag(v2f i)
		{
			clipPart(tex2Dbias(_MainTex, float4(i.uv, 0.0, _GlobalMipBias.x)).a * _Diffuse.a);
			return fragAll(i);
		}

		struct appdataOutline
		{
			float4 vertex : POSITION;
			float3 normal : NORMAL;
			float2 uv : TEXCOORD0;
			float4 color : COLOR;
		};

		struct v2fOutline
		{
			float4 pos : SV_POSITION;
			float2 uv : TEXCOORD0;
			float3 worldPos : TEXCOORD1;
			float fog : TEXCOORD2;
			float4 clipPos : TEXCOORD3;
			float4 screenPos : TEXCOORD4;
		};

		// The game's OUTLINE vertex program: the hull grows along the object-space normal by a width that goes from
		// _SekaiOutlineWidth.x near the camera to .y far away, times vertex colour R (here the PMX edge scale) and the
		// material's MMD edge size.
		v2fOutline vertOutline(appdataOutline v)
		{
			v2fOutline o;
			float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
			float t = min(saturate((distance(world, _WorldSpaceCameraPos.xyz) - _SekaiOutlineFactor.x) * _SekaiOutlineFactor.y) * _SekaiOutlineFactor.z, 1.0);
			float width = lerp(_SekaiOutlineWidth.x, _SekaiOutlineWidth.y, t);
			float3 n = v.normal * rsqrt(max(dot(v.normal, v.normal), 1e-8));
			float3 grown = v.vertex.xyz + n * (width * v.color.r * _EdgeSize);
			float4 clip = mul(UNITY_MATRIX_VP, float4(mul(unity_ObjectToWorld, float4(grown, 1.0)).xyz, 1.0));
			o.pos = clip;
			o.clipPos = clip;
			o.uv = TRANSFORM_TEX(v.uv, _MainTex);
			o.worldPos = world;
			float depth = max((clip.z + _ProjectionParams.y) / (_ProjectionParams.y + _ProjectionParams.z) * _ProjectionParams.z, 0.0);
			o.fog = saturate(-_SekaiFogFactor.y * depth + _SekaiFogFactor.x);
			o.screenPos = ComputeScreenPos(clip);
			return o;
		}

		// The game's OUTLINE fragment with the MMD edge colour in place of its shadow texture: graded, lit by the stage,
		// blended toward the MV's per-character outline colour, fogged. Texture alpha still cuts it, so cut-out parts
		// (hair tips) get no solid hull.
		targets fragOutline(v2fOutline i)
		{
			#if defined(USE_DITHER_ALPHA)
			float2 cell = i.screenPos.xy / i.screenPos.w * _ScreenParams.xy * 0.25;
			if (_DitherAlpha - tex2D(_DitherTex, cell).x < 0.0) discard;
			#endif
			float covered = _Diffuse.a * tex2Dbias(_MainTex, float4(i.uv, 0.0, _GlobalMipBias.x)).a;
			clipPart(covered);
			float alpha = _EdgeColor.a * covered;
			clip(alpha - 0.0039);
			int id = (int)_CharacterId;
			float3 color = stageLight(grade(_EdgeColor.rgb), i.worldPos, id);
			float3 outline = _SekaiCharacterOutlineColorArray[id].rgb * _SekaiCharacterOutlineColorArray[id].a;
			color = _SekaiCharacterOutlineBlendingArray[id] * (color - outline) + outline;
			targets o;
			o.color = half4(lerp(color, _SekaiFogColor.rgb, (1.0 - i.fog) * _SekaiFogColor.w), alpha);
			o.depthOfField = half4(circleOfConfusion(i.clipPos), 0.0, 0.0, alpha);
			o.glow = half4(0.0, 0.0, 0.0, alpha);
			return o;
		}
		ENDCG

		Pass
		{
			Name "BASE"
			Blend [_SrcBlend] [_DstBlend], One OneMinusSrcAlpha
			Cull [_Cull]
			ZWrite On
			ZTest LEqual
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ USE_DITHER_ALPHA
			ENDCG
		}

		Pass
		{
			Name "MONITOR"
			Tags { "LightMode"="SekaiMonitor" }
			Blend [_SrcBlend] [_DstBlend], One OneMinusSrcAlpha
			Cull [_Cull]
			ZWrite On
			ZTest LEqual
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment fragAll
			#pragma multi_compile _ USE_DITHER_ALPHA
			ENDCG
		}

		Pass
		{
			Name "OUTLINE"
			Tags { "LightMode"="SekaiOutline" }
			Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
			Cull Front
			ZWrite On
			ZTest Less
			CGPROGRAM
			#pragma vertex vertOutline
			#pragma fragment fragOutline
			#pragma multi_compile _ USE_DITHER_ALPHA
			ENDCG
		}

		Pass
		{
			Name "OUTLINE_SEETHROUGH"
			Tags { "LightMode"="SekaiTransparentOutline" }
			Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
			Cull Front
			ZWrite On
			ZTest Less
			CGPROGRAM
			#pragma vertex vertOutline
			#pragma fragment fragOutline
			#pragma multi_compile _ USE_DITHER_ALPHA
			ENDCG
		}

		Pass
		{
			Name "REFLECTION"
			Tags { "LightMode"="SekaiReflection" }
			Blend [_SrcBlend] [_DstBlend], One OneMinusSrcAlpha
			Cull Off
			ZWrite On
			ZTest LEqual
			CGPROGRAM
			#pragma vertex vertMirror
			#pragma fragment fragAll
			#pragma multi_compile _ USE_DITHER_ALPHA
			ENDCG
		}
	}
}
