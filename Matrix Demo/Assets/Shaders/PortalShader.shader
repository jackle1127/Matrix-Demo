Shader "Custom/PortalShader"
{
    Properties
    {
        [MainTexture] _PortalTexture("Portal Texture", 2D) = "white"
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_PortalTexture);
            SAMPLER(sampler_PortalTexture);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 worldPosition : TEXCOORD0;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.worldPosition = float4(TransformObjectToWorld(IN.positionOS.xyz), 1.0);
                
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float4 worldPosition = IN.worldPosition;
                float4 positionInTexture = mul(UNITY_MATRIX_VP, worldPosition);
                positionInTexture.xy /= positionInTexture.w;
                positionInTexture.xy = (positionInTexture.xy + 1.0) * 0.5;
                positionInTexture.y = 1.0 - positionInTexture.y;
                // float2 uv = IN.positionHCS.xy / IN.positionHCS.w;
                // uv = uv * 0.5 + 0.5;
                // uv.y = 1.0 - uv.y;
                half4 color = SAMPLE_TEXTURE2D(_PortalTexture, sampler_PortalTexture, positionInTexture.xy );
                return color;
            }
            ENDHLSL
        }
    }
}
