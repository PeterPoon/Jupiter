Shader "Custom/ComputeBufferOutput"
{
    SubShader
    {
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct Attributes { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.pos = TransformObjectToHClip(input.pos.xyz);
                output.uv = input.uv;
                return output;
            }
            
            StructuredBuffer<float4> _ResultBuffer;
            
            float4 frag(Varyings input) : SV_Target
            {
                uint idx = (uint)(input.uv.y * _ScreenParams.y) * _ScreenParams.x + 
                           (uint)(input.uv.x * _ScreenParams.x);
                // return _ResultBuffer[idx];
                return float4(1.0, 0.5, 0.0, 1.0); // For testing, output UV coordinates
            }
            ENDHLSL
        }
    }
}