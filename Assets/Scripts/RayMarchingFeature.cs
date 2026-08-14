using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Jupiter
{
    public class RayMarchingFeature : ScriptableRendererFeature
    {
        [System.Serializable]
        public class Settings
        {
            public ComputeShader ComputeShader;
            public RenderPassEvent PassEvent = RenderPassEvent.AfterRenderingTransparents;
            public float CellSize = 1.5f;
            public float Radius = 5.0f;
        }

        public Settings settings = new Settings();
        RayMarchingPass _renderPass;

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (_renderPass == null) return;

            _renderPass.SetTarget(renderer);
            renderer.EnqueuePass(_renderPass);
        }

        public override void Create()
        {
            if (settings.ComputeShader == null)
            {
                Debug.LogWarning("RayMarchingRenderFeature: Missing ComputeShader or Material!");
                return;
            }

            _renderPass = new RayMarchingPass(settings.ComputeShader, settings.CellSize, settings.Radius);
            _renderPass.renderPassEvent = settings.PassEvent;
        }

        protected override void Dispose(bool disposing)
        {
            _renderPass?.Dispose();
            base.Dispose(disposing);
        }
    }
}

