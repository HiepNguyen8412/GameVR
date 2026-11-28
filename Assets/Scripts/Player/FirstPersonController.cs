using System.Collections.Generic;
using UnityEngine;

namespace Sector7.Player
{
    /// <summary>
    /// Điều khiển nhân vật góc nhìn thứ nhất (First-Person Controller)
    /// Tích hợp di chuyển mượt mà, xoay chuột, trọng lực, hiệu ứng nhấp nhô camera (Head Bob)
    /// và API rung camera bên ngoài (External Shake) không làm lệch vị trí gốc.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        private struct ShakePulse
        {
            public float intensity;
            public float duration;
            public float elapsed;
        }

        [Header("Di chuyển")]
        [SerializeField] private float walkSpeed = 3.5f;
        [SerializeField] private float gravity = -15f;

        [Header("Góc nhìn chuột")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float mouseSensitivity = 2.0f;
        [SerializeField] private float minPitch = -80f;
        [SerializeField] private float maxPitch = 80f;

        [Header("Hiệu ứng bước chân (Head Bob)")]
        [SerializeField] private bool enableHeadBob = true;
        [SerializeField] private float bobSpeed = 10f;
        [SerializeField] private float bobAmount = 0.04f;

        private CharacterController characterController;
        private float verticalVelocity;
        private float currentPitch = 0f;
        private Vector3 defaultCameraLocalPos;
        private float bobTimer = 0f;
        private float currentBobOffsetY = 0f;
        private bool isInputLocked = false;

        private float externalShakeIntensity = 0f;
        private readonly List<ShakePulse> activePulses = new List<ShakePulse>(8);

        public bool IsInputLocked => isInputLocked;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();

            if (cameraPivot == null)
            {
                Camera cam = GetComponentInChildren<Camera>();
                if (cam != null) cameraPivot = cam.transform;
            }

            if (cameraPivot != null)
            {
                defaultCameraLocalPos = cameraPivot.localPosition;
                currentPitch = NormalizeAngle(cameraPivot.localEulerAngles.x);
            }

            LockCursor(true);
        }

        private void Update()
        {
            if (isInputLocked)
            {
                bobTimer = 0f;
                currentBobOffsetY = Mathf.Lerp(currentBobOffsetY, 0f, Time.deltaTime * 8f);
            }
            else
            {
                HandleLook();
                HandleMovement();
                HandleHeadBob();
            }

            UpdateShakePulses(Time.deltaTime);
        }

        private void LateUpdate()
        {
            ApplyCameraTransformOffset();
        }

        private void HandleLook()
        {
            if (cameraPivot == null) return;

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            // Xoay thân nhân vật theo phương ngang (Yaw)
            transform.Rotate(Vector3.up * mouseX);

            // Xoay camera theo phương dọc (Pitch)
            currentPitch -= mouseY;
            currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);
            cameraPivot.localEulerAngles = new Vector3(currentPitch, 0f, 0f);
        }

        private void HandleMovement()
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");

            Vector3 moveDirection = (transform.right * moveX + transform.forward * moveZ).normalized;

            if (characterController.isGrounded)
            {
                if (verticalVelocity < 0)
                {
                    verticalVelocity = -2f; // Giữ nhân vật bám sàn ổn định
                }
            }
            else
            {
                verticalVelocity += gravity * Time.deltaTime;
            }

            Vector3 velocity = moveDirection * walkSpeed;
            velocity.y = verticalVelocity;

            characterController.Move(velocity * Time.deltaTime);
        }

        private void HandleHeadBob()
        {
            if (!enableHeadBob || cameraPivot == null)
            {
                currentBobOffsetY = 0f;
                return;
            }

            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
            {
                bobTimer += Time.deltaTime * bobSpeed;
                currentBobOffsetY = Mathf.Sin(bobTimer) * bobAmount;
            }
            else
            {
                bobTimer = 0f;
                currentBobOffsetY = Mathf.Lerp(currentBobOffsetY, 0f, Time.deltaTime * 6f);
            }
        }

        private void UpdateShakePulses(float dt)
        {
            for (int i = activePulses.Count - 1; i >= 0; i--)
            {
                ShakePulse pulse = activePulses[i];
                pulse.elapsed += dt;
                if (pulse.elapsed >= pulse.duration)
                {
                    activePulses.RemoveAt(i);
                }
                else
                {
                    activePulses[i] = pulse;
                }
            }
        }

        private float GetCurrentShakeIntensity()
        {
            float maxIntensity = externalShakeIntensity;
            for (int i = 0; i < activePulses.Count; i++)
            {
                ShakePulse pulse = activePulses[i];
                float decay = 1f - Mathf.Clamp01(pulse.elapsed / pulse.duration);
                float current = pulse.intensity * decay;
                if (current > maxIntensity)
                {
                    maxIntensity = current;
                }
            }
            return maxIntensity;
        }

        private void ApplyCameraTransformOffset()
        {
            if (cameraPivot == null) return;

            Vector3 shakeOffset = Vector3.zero;
            float shakeStrength = GetCurrentShakeIntensity();
            if (shakeStrength > 0.0001f)
            {
                Vector2 rand = Random.insideUnitCircle * shakeStrength;
                shakeOffset = new Vector3(rand.x, rand.y, 0f);
            }

            cameraPivot.localPosition = defaultCameraLocalPos + new Vector3(0f, currentBobOffsetY, 0f) + shakeOffset;
        }

        private static float NormalizeAngle(float angle)
        {
            if (angle > 180f) angle -= 360f;
            return angle;
        }

        /// <summary>
        /// Gán cường độ rung camera liên tục (đặt 0 để tắt).
        /// </summary>
        public void SetExternalShake(float intensity)
        {
            externalShakeIntensity = Mathf.Max(0f, intensity);
        }

        /// <summary>
        /// Kích hoạt một xung rung camera suy giảm dần theo thời gian.
        /// </summary>
        public void AddShakePulse(float intensity, float duration)
        {
            if (intensity <= 0f || duration <= 0f) return;
            activePulses.Add(new ShakePulse
            {
                intensity = intensity,
                duration = duration,
                elapsed = 0f
            });
        }

        /// <summary>
        /// Xóa toàn bộ rung camera bên ngoài và đưa camera về vị trí chuẩn.
        /// </summary>
        public void ClearAllShakes()
        {
            externalShakeIntensity = 0f;
            activePulses.Clear();
            ApplyCameraTransformOffset();
        }

        public void SetupCameraPivot(Transform pivot)
        {
            cameraPivot = pivot;
            if (cameraPivot != null)
            {
                defaultCameraLocalPos = cameraPivot.localPosition;
                currentPitch = NormalizeAngle(cameraPivot.localEulerAngles.x);
            }
        }

        public void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        public void SetInputLocked(bool locked)
        {
            isInputLocked = locked;
            LockCursor(!locked);
            if (locked)
            {
                bobTimer = 0f;
                currentBobOffsetY = 0f;
            }
        }
    }
}
