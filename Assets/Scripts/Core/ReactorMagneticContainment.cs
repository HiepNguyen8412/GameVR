using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// ReactorMagneticContainment - Quantum Reactor Hub magnetic containment system
    /// (Half-Life: Alyx / Dead Space standard):
    /// 1. Toroidal magnetic containment rings with counter-rotating kinematics.
    /// 2. Electromagnetic energy pulse oscillation and dynamic emission flare.
    /// 3. Resonant sub-bass toroidal hum audio (35Hz-45Hz).
    /// </summary>
    public class ReactorMagneticContainment : MonoBehaviour
    {
        [Header("Counter-Rotating Rings")]
        [SerializeField] private KineticRotator upperRingRotator;
        [SerializeField] private KineticRotator lowerRingRotator;
        [SerializeField] private float upperRpm = 24f;
        [SerializeField] private float lowerRpm = -24f;

        [Header("Electromagnetic Pulse VFX")]
        [SerializeField] private Renderer coreSphereRenderer;
        [SerializeField] private Renderer[] ringNodeRenderers;
        [SerializeField] private Light containmentPulsingLight;
        [SerializeField] private Color activeEnergyColor = new Color(0.2f, 0.85f, 1.0f);
        [SerializeField] private float baseLightIntensity = 2.8f;
        [SerializeField] private float pulseAmplitude = 1.4f;
        [SerializeField] private float pulseFrequency = 1.8f;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private float maxVolume = 0.55f;

        private Material coreMatInstance;
        private Material[] ringNodeMats;
        private bool isStabilized = false;

        public bool IsStabilized => isStabilized;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();

            if (coreSphereRenderer != null && Application.isPlaying)
            {
                coreMatInstance = coreSphereRenderer.material;
                coreMatInstance.EnableKeyword("_EMISSION");
            }

            if (ringNodeRenderers != null && ringNodeRenderers.Length > 0)
            {
                ringNodeMats = new Material[ringNodeRenderers.Length];
                for (int i = 0; i < ringNodeRenderers.Length; i++)
                {
                    if (ringNodeRenderers[i] != null)
                    {
                        ringNodeMats[i] = ringNodeRenderers[i].material;
                        ringNodeMats[i].EnableKeyword("_EMISSION");
                    }
                }
            }
        }

        private void Start()
        {
            // Configure counter-rotating kinematics
            if (upperRingRotator != null)
            {
                upperRingRotator.Setup(KineticRotator.RotationAxis.Y, upperRpm, 60f, 60f, true);
            }
            if (lowerRingRotator != null)
            {
                lowerRingRotator.Setup(KineticRotator.RotationAxis.Y, lowerRpm, 60f, 60f, true);
            }

            // Loop toroidal sub-bass hum
            if (audioSource != null)
            {
                Sector7AudioSynthesizer.PlayLoopOrSynth(
                    audioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.ReactorSubBass,
                    maxVolume);
            }
        }

        private void Update()
        {
            // Electromagnetic pulse calculation
            float t = Time.time * pulseFrequency;
            float pulse = Mathf.Sin(t);
            float secondaryHarmonic = Mathf.Sin(t * 2.5f) * 0.35f;
            float totalPulse = Mathf.Clamp01(0.5f + 0.5f * (pulse + secondaryHarmonic));

            // Pulse light
            if (containmentPulsingLight != null)
            {
                containmentPulsingLight.intensity = baseLightIntensity + totalPulse * pulseAmplitude;
                containmentPulsingLight.color = activeEnergyColor;
            }

            // Pulse core sphere emission
            if (coreMatInstance != null)
            {
                Color emColor = activeEnergyColor * (2.0f + totalPulse * 2.5f);
                coreMatInstance.SetColor("_EmissionColor", emColor);
            }

            // Pulse ring emitter nodes
            if (ringNodeMats != null)
            {
                Color nodeColor = activeEnergyColor * (1.2f + (1f - totalPulse) * 2.0f);
                for (int i = 0; i < ringNodeMats.Length; i++)
                {
                    if (ringNodeMats[i] != null)
                    {
                        ringNodeMats[i].SetColor("_EmissionColor", nodeColor);
                    }
                }
            }
        }

        public void Setup(
            KineticRotator upper,
            KineticRotator lower,
            Renderer coreRenderer,
            Light pulseLight,
            Renderer[] nodeRenderers = null,
            AudioSource source = null)
        {
            this.upperRingRotator = upper;
            this.lowerRingRotator = lower;
            this.coreSphereRenderer = coreRenderer;
            this.containmentPulsingLight = pulseLight;
            this.ringNodeRenderers = nodeRenderers;
            if (source != null) this.audioSource = source;

            if (coreSphereRenderer != null && Application.isPlaying)
            {
                coreMatInstance = coreSphereRenderer.material;
                coreMatInstance.EnableKeyword("_EMISSION");
            }
        }

        public void SetStabilized(bool stabilized)
        {
            isStabilized = stabilized;
            pulseFrequency = stabilized ? 1.0f : 2.5f;
            activeEnergyColor = stabilized ? new Color(0.15f, 0.95f, 0.65f) : new Color(0.2f, 0.85f, 1.0f);
        }

        private void OnDestroy()
        {
            if (coreMatInstance != null) Destroy(coreMatInstance);
            if (ringNodeMats != null)
            {
                foreach (var m in ringNodeMats)
                {
                    if (m != null) Destroy(m);
                }
            }
        }
    }
}
