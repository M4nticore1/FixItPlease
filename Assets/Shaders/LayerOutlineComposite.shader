Shader "Hidden/LayerOutlineComposite"
{
    Properties
    {
        _Intensity ("Intensity", Float) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off

        Pass
        {
            Name "OutlineComposite"
            Blend One OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            TEXTURE2D_X(_LayerMaskTex);

            float _Intensity;

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;

                half4 blurred = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                half sharpMask = SAMPLE_TEXTURE2D_X(_LayerMaskTex, sampler_LinearClamp, uv).a;

                half4 outline = blurred * (1.0h - sharpMask);
                return saturate(outline * _Intensity);
            }
            ENDHLSL
        }
    }
}