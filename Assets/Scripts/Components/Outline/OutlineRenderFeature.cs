using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class OutlineRenderFeature : ScriptableRendererFeature
{
    [System.Serializable]
    public class Settings
    {
        public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
        public LayerMask layerMask = 0;
        public Color color = Color.magenta;

        [Header("Shaders")]
        public Shader replaceShader;
        public Shader blurShader;
        public Shader outlineShader;

        [Header("Outline")]
        [Range(0f, 64f)] public float blurRadius = 8f;
        [Range(0.1f, 8f)] public float intensity = 2f;
        [Range(1, 16)] public int blurIterations = 4;
        [Range(1, 4)] public int downsample = 2;

        [Header("Visibility")]
        public bool seeThrough = true;
    }

    public Settings settings = new Settings();

    class OutlinePass : ScriptableRenderPass
    {
        class DrawData
        {
            public RendererListHandle rendererList;
        }

        class BlurData
        {
            public TextureHandle source;
            public Material material;
        }

        class OutlineData
        {
            public TextureHandle blurred;
            public TextureHandle mask;
            public Material material;
        }

        static readonly ShaderTagId[] k_ShaderTags =
        {
            new ShaderTagId("UniversalForward"),
            new ShaderTagId("UniversalForwardOnly"),
            new ShaderTagId("SRPDefaultUnlit"),
        };

        static readonly int k_BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int k_BlurTexelSize = Shader.PropertyToID("_BlurTexelSize");
        static readonly int k_Intensity = Shader.PropertyToID("_Intensity");
        static readonly int k_LayerMaskTex = Shader.PropertyToID("_LayerMaskTex");

        Material _replaceMat;
        Material _blurMat;
        Material _outlineMat;
        Settings _s;

        public void Setup(Material replaceMat, Material blurMat, Material outlineMat, Settings s)
        {
            _replaceMat = replaceMat;
            _blurMat = blurMat;
            _outlineMat = outlineMat;
            _s = s;
        }

        static TextureHandle CreateTex(RenderGraph rg, int w, int h, string name)
        {
            var desc = new TextureDesc(w, h)
            {
                name = name,
                colorFormat = GraphicsFormat.R16G16B16A16_SFloat,
                clearBuffer = true,
                clearColor = Color.clear,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            return rg.CreateTexture(desc);
        }

        void AddBlurPass(RenderGraph rg, string name, TextureHandle src, TextureHandle dst)
        {
            using (var builder = rg.AddRasterRenderPass<BlurData>(name, out var data)) {
                data.source = src;
                data.material = _blurMat;

                builder.UseTexture(src, AccessFlags.Read);
                builder.SetRenderAttachment(dst, 0, AccessFlags.Write);
                builder.AllowPassCulling(false);

                builder.SetRenderFunc(static (BlurData d, RasterGraphContext ctx) =>
                {
                    Blitter.BlitTexture(ctx.cmd, d.source, new Vector4(1, 1, 0, 0), d.material, 0);
                });
            }
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            if (_replaceMat == null) {
                Debug.LogError("ReplaceMaterial is not valid!");
                return;
            }
            if (_blurMat == null) {
                Debug.LogError("BlurMaterial is not valid!");
                return;
            }
            if (_outlineMat == null) {
                Debug.LogError("OutlineMaterial is not valid!");
                return;
            }

            if (_s.blurRadius <= 0.01f || _s.blurIterations <= 0) return;

            var resourceData = frameData.Get<UniversalResourceData>();
            var renderingData = frameData.Get<UniversalRenderingData>();
            var cameraData = frameData.Get<UniversalCameraData>();
            var lightData = frameData.Get<UniversalLightData>();

            if (resourceData.isActiveTargetBackBuffer) return;

            int w = cameraData.cameraTargetDescriptor.width;
            int h = cameraData.cameraTargetDescriptor.height;

            var layerColor = _s.color;
            layerColor.a = 1f;
            _replaceMat.SetColor(k_BaseColor, layerColor);

            // 1. Рисуем слой плоским цветом в отдельную прозрачную текстуру (резкая маска)
            TextureHandle layerTex = CreateTex(renderGraph, w, h, "_LayerColorTex");

            using (var builder = renderGraph.AddRasterRenderPass<DrawData>("Layer Color Draw", out var data)) {
                var drawSettings = RenderingUtils.CreateDrawingSettings(
                    new List<ShaderTagId>(k_ShaderTags),
                    renderingData, cameraData, lightData, SortingCriteria.CommonOpaque);
                drawSettings.overrideMaterial = _replaceMat;
                drawSettings.overrideMaterialPassIndex = 0;

                var filtering = new FilteringSettings(RenderQueueRange.opaque, _s.layerMask);
                var listParams = new RendererListParams(renderingData.cullResults, drawSettings, filtering);

                data.rendererList = renderGraph.CreateRendererList(listParams);

                builder.UseRendererList(data.rendererList);
                builder.SetRenderAttachment(layerTex, 0, AccessFlags.Write);

                if (!_s.seeThrough) {
                    builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.Read);
                }
                
                builder.AllowPassCulling(false);

                builder.SetRenderFunc(static (DrawData d, RasterGraphContext ctx) =>
                {
                    ctx.cmd.DrawRendererList(d.rendererList);
                });
            }

            // 2. Блюр
            int bw = Mathf.Max(1, w / _s.downsample);
            int bh = Mathf.Max(1, h / _s.downsample);

            TextureHandle texB = CreateTex(renderGraph, bw, bh, "_LayerBlurB");
            TextureHandle texC = CreateTex(renderGraph, bw, bh, "_LayerBlurC");

            float perPass = _s.blurRadius / Mathf.Sqrt(_s.blurIterations);
            _blurMat.SetVector(k_BlurTexelSize, new Vector4(perPass / w, perPass / h, 0, 0));

            TextureHandle blurred = layerTex;
            for (int i = 0; i < _s.blurIterations; i++) {
                TextureHandle dst = (i % 2 == 0) ? texB : texC;
                AddBlurPass(renderGraph, "Layer Blur " + i, blurred, dst);
                blurred = dst;
            }

            // 3. Вырезаем резкий слой из размытого и накладываем на экран
            _outlineMat.SetFloat(k_Intensity, _s.intensity);

            using (var builder = renderGraph.AddRasterRenderPass<OutlineData>("Layer Outline Composite", out var data)) {
                data.blurred = blurred;
                data.mask = layerTex;
                data.material = _outlineMat;

                builder.UseTexture(blurred, AccessFlags.Read);
                builder.UseTexture(layerTex, AccessFlags.Read);
                builder.SetRenderAttachment(resourceData.activeColorTexture, 0, AccessFlags.Write);
                builder.AllowPassCulling(false);

                builder.SetRenderFunc(static (OutlineData d, RasterGraphContext ctx) =>
                {
                    d.material.SetTexture(k_LayerMaskTex, d.mask);
                    Blitter.BlitTexture(ctx.cmd, d.blurred, new Vector4(1, 1, 0, 0), d.material, 0);
                });
            }
        }
    }

    OutlinePass _pass;
    Material _replaceMat;
    Material _blurMat;
    Material _outlineMat;

    public override void Create()
    {
        _pass = new OutlinePass { renderPassEvent = settings.renderPassEvent };

        CoreUtils.Destroy(_replaceMat);
        CoreUtils.Destroy(_blurMat);
        CoreUtils.Destroy(_outlineMat);
        _replaceMat = settings.replaceShader != null ? CoreUtils.CreateEngineMaterial(settings.replaceShader) : null;
        _blurMat = settings.blurShader != null ? CoreUtils.CreateEngineMaterial(settings.blurShader) : null;
        _outlineMat = settings.outlineShader != null ? CoreUtils.CreateEngineMaterial(settings.outlineShader) : null;
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (_replaceMat == null || _blurMat == null || _outlineMat == null || settings.layerMask == 0) return;
        if (renderingData.cameraData.cameraType == CameraType.Preview) return;

        _pass.renderPassEvent = settings.renderPassEvent;
        _pass.Setup(_replaceMat, _blurMat, _outlineMat, settings);
        renderer.EnqueuePass(_pass);
    }

    protected override void Dispose(bool disposing)
    {
        CoreUtils.Destroy(_replaceMat);
        CoreUtils.Destroy(_blurMat);
        CoreUtils.Destroy(_outlineMat);
    }
}