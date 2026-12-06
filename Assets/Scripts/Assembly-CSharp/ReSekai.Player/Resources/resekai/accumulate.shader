// Recording in several renders per frame (ReSekaiOfflineRecorder.RenderJittered): shrinks one render to the output
// size with the capture shader's box filter and adds it, weighted, to the sum of the renders.
Shader "Hidden/ReSekai/Accumulate"
{
    Properties { _MainTex ("Source", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Blend One One

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _VLOutputSize; // w, h, 1/w, 1/h of the output
            float4 _VLParams; // x: samples per axis
            float _VLWeight;

            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata_img v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                int n = max((int)_VLParams.x, 1);
                float3 sum = 0;
                float step = 1.0 / n;
                [loop] for (int y = 0; y < n; y++)
                {
                    [loop] for (int x = 0; x < n; x++)
                    {
                        float2 o = (float2(x, y) + 0.5) * step - 0.5;
                        sum += tex2Dlod(_MainTex, float4(i.uv + o * _VLOutputSize.zw, 0, 0)).rgb;
                    }
                }
                return float4(sum / (n * n) * _VLWeight, _VLWeight);
            }
            ENDCG
        }
    }
}
