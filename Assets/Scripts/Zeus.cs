using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Jupiter
{
    public class Zeus : MonoBehaviour
    {
        public ShipController Ship;
        public RayMarchingFeature RayMarchingFeature;
        public ComputeShader WindForceCS => RayMarchingFeature.settings.ComputeShader;

        public float G = 1.0f; // 6.67430e-11f m^3 kg^-1 s^-2
        public float Mass = 18982;
        public float MaxDensity;
        public float MaxDrag;
        public float Radius => RayMarchingFeature.settings.Radius;

        [Header("Debug")]
        public bool IsLogWindForce = false;
        public bool IsDisableWind = false;
        public bool IsEnableAsyncRequest = true;
        public bool IsEnableSyncRead = false;

        int _kernel;
        Vector3 _windForce;
        ComputeBuffer _windForceBuffer;

        void Start()
        {
            _kernel = WindForceCS.FindKernel("GetWindForce");
            _windForceBuffer = new ComputeBuffer(1, sizeof(float) * 4);
            WindForceCS.SetBuffer(_kernel, "_WindForce", _windForceBuffer);
            StartCoroutine(SetWindForce(Ship));
        }

        void FixedUpdate()
        {
            SetDrag(Ship);
            ApplyGravity(Ship);
            ApplyBuoyancy(Ship);
            ApplyWindForce(Ship);
        }

        void OnDestroy()
        {
            _windForceBuffer.Release();
            _windForceBuffer = null;
        }

        void ApplyGravity(ShipController ship)
        {
            if (ship == null) return;

            Vector3 direction = transform.position - ship.transform.position;
            Vector3 gravity;
            if (direction.magnitude > Radius)
            {
                gravity = G * Mass * ship.Rigidbody.mass / direction.sqrMagnitude * direction.normalized;
            }
            else
            {
                // TODO: This is a simple linear approximation for gravity inside the sphere. You may want to use a more accurate model if needed.
                float surfaceGravity = G * Mass * ship.Rigidbody.mass / (Radius * Radius);
                float linearFactor = direction.magnitude / Radius;
                gravity = surfaceGravity * linearFactor * direction.normalized;
            }

            ship.Rigidbody.AddForce(gravity);
        }





        Vector3 GetToShipVector(ShipController ship)
        {
            if (ship == null) return Vector3.zero;

            return ship.transform.position - transform.position;
        }

        float GetDepth(ShipController ship)
        {
            if (ship == null) return 0;

            Vector3 direction = GetToShipVector(ship);
            float depth = Radius - direction.magnitude;
            return depth;
        }

        float GetAtmosphereDensity(float depth)
        {
            return Mathf.Lerp(0, MaxDensity, depth / (0.5f * Radius));
        }

        void ApplyBuoyancy(ShipController ship)
        {
            if (ship == null) return;

            Vector3 direction = GetToShipVector(ship);
            float depth = GetDepth(ship);
            if (depth > 0)
            {
                float buoyantForceMagnitude = GetAtmosphereDensity(depth) * ship.Volume;
                Vector3 buoyancy = buoyantForceMagnitude * direction.normalized;

                ship.Rigidbody.AddForce(buoyancy);
            }
        }




        IEnumerator SetWindForce(ShipController ship)
        {
            if (ship == null || IsDisableWind) yield break;

            while (true)
            {
                Vector3 shipPos = ship.transform.position;
                // 如果 ship 在原点，给一个小偏移，避免 p == 0 导致 shader 内向量全为 0
                if (shipPos.sqrMagnitude < 1e-8f)
                    shipPos += new Vector3(0.0f, 0.0f, 0.1f);
                WindForceCS.SetVector("_ShipPosition", shipPos);
                WindForceCS.SetFloat("_Radius", Radius);
                WindForceCS.SetFloat("_CellSize", RayMarchingFeature.settings.CellSize);
                WindForceCS.Dispatch(_kernel, 1, 1, 1);

                if (IsEnableAsyncRequest)
                {
                    AsyncGPUReadbackRequest request = AsyncGPUReadback.Request(_windForceBuffer);
                    yield return new WaitUntil(() => request.done);
                    if (request.hasError)
                    {
                        Debug.LogError("Error reading wind force from GPU.");
                    }
                    else
                    {

                        Vector4 v = request.GetData<Vector4>()[0];
                        _windForce = new Vector3(v.x, v.y, v.z);
                    }
                }

                if (IsEnableSyncRead)
                {
                    Vector4[] readback = new Vector4[1];
                    _windForceBuffer.GetData(readback);
                    _windForce = new Vector3(readback[0].x, readback[0].y, readback[0].z);
                }

                yield return null;
            }
        }

        void ApplyWindForce(ShipController ship)
        {
            if (IsLogWindForce)
                Debug.Log("Wind force: " + _windForce);

            if (ship == null || IsDisableWind) return;

            ship.Rigidbody.AddForce(_windForce);
        }




        void SetDrag(ShipController ship)
        {
            if (ship == null) return;

            float depth = GetDepth(ship);
            if (depth <= 0)
            {
                ship.Rigidbody.drag = 0;
                return;
            }

            float drag0 = 0.3f * MaxDrag;
            if (depth <= 0.3f * Radius)
                ship.Rigidbody.drag = Mathf.Lerp(0, drag0, depth / (0.3f * Radius));
            else if (depth <= Radius)
                ship.Rigidbody.drag = Mathf.Lerp(drag0, MaxDrag, (depth - 0.3f * Radius) / (0.7f * Radius));
        }
    }
}
