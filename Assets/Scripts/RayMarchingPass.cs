using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Jupiter
{
    public class RayMarchingPass : ScriptableRenderPass
    {
        ComputeShader _computeShader;
        ScriptableRenderer _renderer;
        float _cellSize;
        float _radius;

        RenderTexture _resultTexture;
        int _kernelIndex;
        CommandBuffer _cmd;
        int _screenWidth;
        int _screenHeight;

        public RayMarchingPass(ComputeShader shader, float cellSize, float radius)
        {
            this._computeShader = shader;
            this._cellSize = cellSize;
            this._radius = radius;

            renderPassEvent = RenderPassEvent.AfterRenderingTransparents;

            _cmd = new();
            _cmd.name = "RayMarchingRender";

            _kernelIndex = this._computeShader.FindKernel("CSMain");
        }

        public void SetTarget(ScriptableRenderer renderer)
        {
            this._renderer = renderer;
        }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            Camera camera = renderingData.cameraData.camera;
            _screenWidth = camera.pixelWidth;
            _screenHeight = camera.pixelHeight;

            if (_resultTexture == null || _resultTexture.width != _screenWidth || _resultTexture.height != _screenHeight)
            {
                if (_resultTexture != null) _resultTexture.Release();

                _resultTexture = new RenderTexture(_screenWidth, _screenHeight, 0);
                _resultTexture.enableRandomWrite = true;
                _resultTexture.Create();
            }

            _computeShader.SetInt("_ScreenWidth", _screenWidth);
            _computeShader.SetInt("_ScreenHeight", _screenHeight);

            _computeShader.SetMatrix("_CameraToWorld", camera.cameraToWorldMatrix);
            _computeShader.SetMatrix("_CameraInverseProjection", camera.projectionMatrix.inverse);
            _computeShader.SetVector("_CameraPosition", camera.transform.position);
            _computeShader.SetFloat("_CellSize", _cellSize);
            _computeShader.SetFloat("_Radius", _radius);
            _computeShader.SetFloat("_Time", Time.time);

            _computeShader.SetTexture(_kernelIndex, "Result", _resultTexture);
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (_computeShader == null)
                return;

            _cmd.Clear();

            int threadGroupsX = Mathf.CeilToInt(_screenWidth / 8.0f);
            int threadGroupsY = Mathf.CeilToInt(_screenHeight / 8.0f);

            _cmd.DispatchCompute(_computeShader, _kernelIndex, threadGroupsX, threadGroupsY, 1);

            _cmd.Blit(_resultTexture, _renderer.cameraColorTargetHandle);

            context.ExecuteCommandBuffer(_cmd);
        }

        public void Dispose()
        {
            if (_resultTexture != null)
            {
                _resultTexture.Release();
                _resultTexture = null;
            }

            _cmd?.Release();
        }
    }
}

