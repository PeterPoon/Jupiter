using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jupiter
{
    public class ShipController : MonoBehaviour
    {
        public float RotateSensitiveX = 1.0f;
        public float RotateSensitiveY = 1.0f;
        public float RotateSensitiveZ = 1.0f;
        public float MaxTraction = 1.0f;
        public float MaxPower = 1.0f;
        [Range(0.0f, 1.0f)]
        public float InitialPower = 1.0f;
        public float Volume = 1.0f;
        public float EnergyConsumeSpeed = 1.0f;
        public float EnergyRecoverSpeed = 1.0f;
        public float SetSetPowerSensitive = 1.0f;

        public Rigidbody Rigidbody;
        public enum View { GOD, FIRST }
        public View view = ShipController.View.GOD;

        [Header("Debug")]
        public bool IsLogSetPower = false;
        public bool IsLogEnergy = false;
        public bool IsLogApplyTraction = false;

        private float _setPower = 1.0f;
        public float SetPower
        {
            get => _setPower;
            set => _setPower = Mathf.Clamp(value, 0, MaxPower);
        }

        private float _energy = 1.0f;
        public float Energy
        {
            get => _energy;
            set => _energy = Mathf.Clamp01(value);
        }

        void Start()
        {
            SetPower = InitialPower * MaxPower;
        }

        void Update()
        {
            SetSetPower();
            switch (view)
            {
                case View.GOD:
                    GodViewRotate();
                    break;
                case View.FIRST:
                    Rotate();
                    break;
            }

            if (IsLogSetPower)
                Debug.Log(SetPower);
            if (IsLogEnergy)
                Debug.Log(Energy);
        }

        void FixedUpdate()
        {
            AutoRecoverEnergy();
            switch (view)
            {
                case View.GOD:
                    GodViewMove();
                    break;
                case View.FIRST:
                    Move();
                    break;
            }
        }

        void Rotate()
        {
            float rotationX = Input.GetAxis("Mouse X") * RotateSensitiveX * Time.deltaTime;
            float rotationY = Input.GetAxis("Mouse Y") * RotateSensitiveY * Time.deltaTime;
            float rotationZ = Input.GetAxis("Roll") * RotateSensitiveZ * Time.deltaTime;

            transform.Rotate(Vector3.up, rotationX, Space.Self);
            transform.Rotate(Vector3.right, -rotationY, Space.Self);
            transform.Rotate(Vector3.forward, -rotationZ, Space.Self);
        }

        void ApplyTraction(Vector3 moveDirection)
        {
            float traction = MaxTraction * moveDirection.magnitude;
            float power = traction * Rigidbody.velocity.magnitude;
            if (power > _setPower)
            {
                power = _setPower;
                traction = _setPower / Rigidbody.velocity.magnitude;
            }

            Energy -= Mathf.Lerp(0, 1, power / MaxPower) * EnergyConsumeSpeed * Time.fixedDeltaTime;
            if (Energy <= 0) return;

            if (IsLogApplyTraction)
                Debug.Log($"ApplyTraction(), Energy: {Energy}");
            Rigidbody.AddForce(moveDirection * traction);
        }

        void AutoRecoverEnergy()
        {
            Energy += EnergyRecoverSpeed * Time.fixedDeltaTime;
        }

        void Move()
        {
            Vector3 moveDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            moveDirection = transform.localToWorldMatrix.MultiplyVector(moveDirection);
            ApplyTraction(moveDirection);
        }

        void GodViewMove()
        {
            Vector3 moveDirection = transform.forward * Input.GetAxis("Vertical") + transform.right * Input.GetAxis("Horizontal");
            if (moveDirection.sqrMagnitude > 1)
                moveDirection = moveDirection.normalized;

            ApplyTraction(moveDirection);
        }

        void GodViewRotate()
        {
            // 避免零向量
            if (transform.position == Vector3.zero)
                transform.position = new Vector3(0.01f, 0, 0);
            if (transform.position.normalized == transform.forward)
                transform.position += new Vector3(0.01f, 0, 0);

            Vector3 right = Vector3.Cross(transform.forward, transform.position).normalized;
            Vector3 forward = Vector3.Cross(transform.position, right).normalized;

            float rotationX = Input.GetAxis("Mouse X") * RotateSensitiveX * Time.deltaTime;
            forward = Quaternion.AngleAxis(rotationX, transform.position) * forward;

            if (forward != Vector3.zero && transform.position != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(forward, transform.position);
        }

        void SetSetPower()
        {
            SetPower += Input.GetAxis("Mouse ScrollWheel") * SetSetPowerSensitive * Time.deltaTime;
        }
    }
}

