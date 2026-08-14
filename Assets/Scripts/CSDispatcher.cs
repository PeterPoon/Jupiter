using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Unity.Burst.Intrinsics.X86.Avx;

namespace Jupiter
{
    public class CSDispatcher : MonoBehaviour
    {
        public ComputeShader ComputeShader;
        public Material OutputMaterial;

        ComputeBuffer _resultBuffer;
        int _kernelIndex;
        CommandBuffer _cmd;

        void Start()
        {
            //int pixelCount = Screen.width * Screen.height;
            //_resultBuffer = new ComputeBuffer(pixelCount, sizeof(float) * 4);
            //_kernelIndex = ComputeShader.FindKernel("CSMain");

            //ComputeShader.SetBuffer(_kernelIndex, "Result", _resultBuffer);
            //ComputeShader.SetInt("_ScreenWidth", Screen.width);
            //ComputeShader.SetInt("_ScreenHeight", Screen.height);

            //_cmd = new CommandBuffer();
            //_cmd.name = "Compute Shader Dispatch";

            //_cmd.DispatchCompute(ComputeShader, _kernelIndex,
            //    Mathf.CeilToInt(Screen.width / 8.0f),
            //    Mathf.CeilToInt(Screen.height / 8.0f), 1);

            //OutputMaterial.SetBuffer("_ResultBuffer", _resultBuffer);

            //_cmd.Blit(null, BuiltinRenderTextureType.CameraTarget, OutputMaterial);

            //Camera.main.AddCommandBuffer(CameraEvent.AfterEverything, _cmd);

            _cmd = new();
            _cmd.name = "Compute Shader Dispatch";
            _cmd.Blit(null, BuiltinRenderTextureType.CameraTarget, OutputMaterial);
            Camera.main.AddCommandBuffer(CameraEvent.AfterEverything, _cmd);
        }

        void OnDestroy()
        {
            _resultBuffer?.Release();
            _cmd?.Release();
        }
    }
}

