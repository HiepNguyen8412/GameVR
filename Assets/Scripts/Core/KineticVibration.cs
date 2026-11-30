using System.Collections;
using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// KineticVibration - Generates low-frequency physical engine vibration and chassis mechanical rumble
    /// (Half-Life: Alyx / Dead Space standard). Applies multi-harmonic procedural shaking to transforms.
    /// </summary>
    public class KineticVibration : MonoBehaviour
    {
        [Header("Vibration Profile")]
        [Tooltip("Fundamental vibration frequency in Hz")]
        [SerializeField] private float frequency = 32f;
        [Tooltip("Maximum positional displacement in meters")]
        [SerializeField] private Vector3 positionAmplitude = new Vector3(0.0025f, 0.0035f, 0.0025f);
        [Tooltip("Maximum angular displacement in degrees")]
        [SerializeField] private Vector3 rotationAmplitude = new Vector3(0.35f, 0.25f, 0.35f);
        [Range(0f, 1f)]
        [SerializeField] private float turbulence = 0.4f;

        [Header("State")]
        [Range(0f, 2f)]
        [SerializeField] private float intensity = 0f;
        [SerializeField] private bool autoStart = false;

        [Header("Audio Reactivity")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Sector7AudioSynthesizer.SoundType rumbleSound = Sector7AudioSynthesizer.SoundType.CompressorThrum;
        [SerializeField] private bool enableAudio = false;
        [SerializeField] private float maxVolume = 0.5f;

        private Vector3 initialLocalPos;
        private Quaternion initialLocalRot;
        private float seed;
        private float targetIntensity = 0f;
        private float rampRate = 2f;
        private bool isInitialized = false;

        public float Intensity => intensity;
        public bool IsVibrating => intensity > 0.001f;

        private void Awake()
        {
            if (!isInitialized)
            {
                initialLocalPos = transform.localPosition;
                initialLocalRot = transform.localRotation;
                isInitialized = true;
            }

            seed = Random.value * 100f;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();

            if (autoStart)
            {
                intensity = 1.0f;
                targetIntensity = 1.0f;
            }
        }

        private void Start()
        {
            if (enableAudio && audioSource != null && intensity > 0.01f)
            {
                Sector7AudioSynthesizer.PlayLoopOrSynth(audioSource, null, rumbleSound, intensity * maxVolume);
            }
        }

        private void Update()
        {
            // Smooth intensity ramping
            if (Mathf.Abs(intensity - targetIntensity) > 0.001f)
            {
                intensity = Mathf.MoveTowards(intensity, targetIntensity, rampRate * Time.deltaTime);
            }
            else
            {
                intensity = targetIntensity;
            }

            if (intensity > 0.0001f)
            {
                float t = Time.time * frequency;
                float seedT = Time.time * (frequency * 0.7f) + seed;

                // Multi-harmonic mechanical oscillation
                float sine1 = Mathf.Sin(t);
                float sine2 = Mathf.Sin(t * 1.618f); // Golden ratio harmonic
                float noiseX = (Mathf.PerlinNoise(seedT, 0f) * 2f - 1f) * turbulence;
                float noiseY = (Mathf.PerlinNoise(0f, seedT) * 2f - 1f) * turbulence;
                float noiseZ = (Mathf.PerlinNoise(seedT, seedT) * 2f - 1f) * turbulence;

                Vector3 posOffset = new Vector3(
                    (sine1 + noiseX) * positionAmplitude.x,
                    (sine2 + noiseY) * positionAmplitude.y,
                    (sine1 * 0.7f + noiseZ) * positionAmplitude.z
                ) * intensity;

                Vector3 rotOffset = new Vector3(
                    (sine2 + noiseX) * rotationAmplitude.x,
                    (sine1 + noiseY) * rotationAmplitude.y,
                    (sine2 * 0.5f + noiseZ) * rotationAmplitude.z
                ) * intensity;

                transform.localPosition = initialLocalPos + posOffset;
                transform.localRotation = initialLocalRot * Quaternion.Euler(rotOffset);
            }
            else
            {
                transform.localPosition = initialLocalPos;
                transform.localRotation = initialLocalRot;
            }

            // Audio volume tracking
            if (enableAudio && audioSource != null)
            {
                float norm = Mathf.Clamp01(intensity);
                audioSource.volume = norm * maxVolume;
                if (norm > 0.01f && !audioSource.isPlaying)
                {
                    audioSource.Play();
                }
                else if (norm <= 0.001f && audioSource.isPlaying)
                {
                    audioSource.Pause();
                }
            }
        }

        public void Setup(
            float frequency = 32f,
            Vector3? posAmp = null,
            Vector3? rotAmp = null,
            bool autoStart = false,
            bool enableAudio = false,
            Sector7AudioSynthesizer.SoundType sound = Sector7AudioSynthesizer.SoundType.CompressorThrum)
        {
            this.frequency = frequency;
            if (posAmp.HasValue) positionAmplitude = posAmp.Value;
            if (rotAmp.HasValue) rotationAmplitude = rotAmp.Value;
            this.autoStart = autoStart;
            this.enableAudio = enableAudio;
            this.rumbleSound = sound;

            if (autoStart)
            {
                intensity = 1.0f;
                targetIntensity = 1.0f;
            }
            else
            {
                intensity = 0f;
                targetIntensity = 0f;
            }
        }

        public void SetIntensity(float newIntensity)
        {
            targetIntensity = Mathf.Clamp(newIntensity, 0f, 2f);
        }

        public void StartRumble(float target = 1.0f, float rampSpeed = 2.0f)
        {
            targetIntensity = Mathf.Clamp(target, 0f, 2f);
            rampRate = rampSpeed;
        }

        public void StopRumble(float decaySpeed = 2.0f)
        {
            targetIntensity = 0f;
            rampRate = decaySpeed;
        }

        public void TriggerImpulse(float impulseStrength, float duration)
        {
            StartCoroutine(ImpulseRoutine(impulseStrength, duration));
        }

        private IEnumerator ImpulseRoutine(float strength, float duration)
        {
            float prevTarget = targetIntensity;
            intensity = Mathf.Max(intensity, strength);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                intensity = Mathf.Lerp(strength, prevTarget, t);
                yield return null;
            }

            intensity = prevTarget;
        }

        private void OnDisable()
        {
            if (isInitialized)
            {
                transform.localPosition = initialLocalPos;
                transform.localRotation = initialLocalRot;
            }
        }
    }
}
