using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// KineticRotator - Controls dynamic mechanical rotation for flywheels, turbine fans, 
    /// ventilation blades, and containment rings (Half-Life: Alyx / Dead Space mechanical realism).
    /// Supports dynamic spool-up, inertia deceleration, and acoustic pitch-scaling.
    /// </summary>
    public class KineticRotator : MonoBehaviour
    {
        public enum RotationAxis
        {
            X,
            Y,
            Z,
            Custom
        }

        [Header("Rotation Configuration")]
        [SerializeField] private RotationAxis axis = RotationAxis.Y;
        [SerializeField] private Vector3 customAxis = Vector3.up;
        [SerializeField] private bool useLocalSpace = true;

        [Header("Speed & Dynamics")]
        [Tooltip("Target speed in Revolutions Per Minute (RPM)")]
        [SerializeField] private float targetRpm = 120f;
        [Tooltip("Acceleration in RPM per second")]
        [SerializeField] private float acceleration = 250f;
        [Tooltip("Deceleration in RPM per second when spinning down")]
        [SerializeField] private float deceleration = 180f;
        [SerializeField] private bool autoStart = true;

        [Header("Audio Reactivity")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Sector7AudioSynthesizer.SoundType soundType = Sector7AudioSynthesizer.SoundType.FanWhoosh;
        [SerializeField] private bool enableAudio = false;
        [SerializeField] private float minPitch = 0.5f;
        [SerializeField] private float maxPitch = 1.35f;
        [SerializeField] private float maxVolume = 0.6f;

        private float currentRpm = 0f;
        private bool isSpinning = false;
        private Transform targetTransform;

        public float CurrentRpm => currentRpm;
        public float TargetRpm => targetRpm;
        public bool IsSpinning => isSpinning;

        private void Awake()
        {
            targetTransform = transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();

            if (autoStart)
            {
                isSpinning = true;
                currentRpm = targetRpm; // Immediate start for continuous ceiling fans
            }
        }

        private void Start()
        {
            if (enableAudio && audioSource != null)
            {
                Sector7AudioSynthesizer.PlayLoopOrSynth(audioSource, null, soundType, 0f);
            }
        }

        private void Update()
        {
            // Dynamic spool up / spool down physics
            float desiredRpm = isSpinning ? targetRpm : 0f;
            float rate = (desiredRpm > currentRpm) ? acceleration : deceleration;

            if (Mathf.Abs(currentRpm - desiredRpm) > 0.01f)
            {
                currentRpm = Mathf.MoveTowards(currentRpm, desiredRpm, rate * Time.deltaTime);
            }
            else
            {
                currentRpm = desiredRpm;
            }

            if (Mathf.Abs(currentRpm) > 0.001f)
            {
                // RPM to degrees per second: 1 RPM = 360 deg / 60 sec = 6 deg/sec
                float degreesPerSec = currentRpm * 6.0f;
                Vector3 rotAxis = GetAxisVector();

                if (useLocalSpace)
                {
                    targetTransform.Rotate(rotAxis, degreesPerSec * Time.deltaTime, Space.Self);
                }
                else
                {
                    targetTransform.Rotate(rotAxis, degreesPerSec * Time.deltaTime, Space.World);
                }
            }

            // Update acoustic pitch and volume based on current RPM
            if (enableAudio && audioSource != null)
            {
                float normalizedSpeed = Mathf.Clamp01(Mathf.Abs(currentRpm) / Mathf.Max(1f, Mathf.Abs(targetRpm)));
                audioSource.volume = normalizedSpeed * maxVolume;
                audioSource.pitch = Mathf.Lerp(minPitch, maxPitch, normalizedSpeed);

                if (normalizedSpeed > 0.01f && !audioSource.isPlaying)
                {
                    audioSource.Play();
                }
                else if (normalizedSpeed <= 0.001f && audioSource.isPlaying)
                {
                    audioSource.Pause();
                }
            }
        }

        public Vector3 GetAxisVector()
        {
            switch (axis)
            {
                case RotationAxis.X: return Vector3.right;
                case RotationAxis.Y: return Vector3.up;
                case RotationAxis.Z: return Vector3.forward;
                case RotationAxis.Custom: return customAxis.normalized;
                default: return Vector3.up;
            }
        }

        public void Setup(
            RotationAxis axis,
            float targetRpm,
            float acceleration,
            float deceleration,
            bool autoStart = false,
            bool enableAudio = false,
            Sector7AudioSynthesizer.SoundType soundType = Sector7AudioSynthesizer.SoundType.FanWhoosh)
        {
            this.axis = axis;
            this.targetRpm = targetRpm;
            this.acceleration = acceleration;
            this.deceleration = deceleration;
            this.autoStart = autoStart;
            this.enableAudio = enableAudio;
            this.soundType = soundType;

            if (autoStart)
            {
                isSpinning = true;
                currentRpm = targetRpm;
            }
            else
            {
                isSpinning = false;
                currentRpm = 0f;
            }
        }

        public void SetTargetRpm(float rpm)
        {
            targetRpm = rpm;
            isSpinning = (rpm != 0f);
        }

        public void StartSpoolUp(float newTargetRpm = -1f, float newAcceleration = -1f)
        {
            if (newTargetRpm > 0f) targetRpm = newTargetRpm;
            if (newAcceleration > 0f) acceleration = newAcceleration;
            isSpinning = true;
        }

        public void SpoolDown(float newDeceleration = -1f)
        {
            if (newDeceleration > 0f) deceleration = newDeceleration;
            isSpinning = false;
        }

        public void SetSpinning(bool spin)
        {
            isSpinning = spin;
        }
    }
}
