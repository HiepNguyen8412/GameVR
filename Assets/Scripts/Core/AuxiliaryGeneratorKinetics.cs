using System.Collections;
using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// AuxiliaryGeneratorKinetics - Manages all living kinetic systems of the Auxiliary Generator
    /// (Half-Life: Alyx / Dead Space standard):
    /// 1. Kinetic rotating flywheel & cooling fan blades that spool up dynamically.
    /// 2. Heavy engine chassis vibration with mechanical rumble.
    /// 3. Billowing diesel exhaust smoke particles and glowing incandescent exhaust manifold.
    /// 4. Analog voltmeter and oil pressure gauges with shuddering needles sweeping into green zones.
    /// </summary>
    public class AuxiliaryGeneratorKinetics : MonoBehaviour
    {
        [Header("Kinetic Rotation")]
        [SerializeField] private KineticRotator flywheelRotator;
        [SerializeField] private KineticRotator coolingFanRotator;
        [SerializeField] private float targetFlywheelRpm = 1100f;
        [SerializeField] private float targetFanRpm = 850f;

        [Header("Chassis Vibration")]
        [SerializeField] private KineticVibration chassisVibration;
        [SerializeField] private float steadyRumbleIntensity = 0.85f;
        [SerializeField] private float startupShudderIntensity = 1.6f;

        [Header("Thermal & Exhaust")]
        [SerializeField] private ParticleSystem exhaustSmoke;
        [SerializeField] private Renderer exhaustManifoldRenderer;
        [SerializeField] private Light manifoldGlowLight;
        [SerializeField] private Color hotManifoldColor = new Color(1.0f, 0.28f, 0.04f);
        [SerializeField] private float manifoldEmissionIntensity = 3.0f;

        [Header("Analog Gauges")]
        [SerializeField] private AnalogVoltmeterGauge voltmeterGauge;
        [SerializeField] private AnalogVoltmeterGauge oilPressureGauge;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private bool autoRunOnStart = false;

        private Material manifoldMatInstance;
        private bool isRunning = false;
        private Coroutine startupCoroutine;

        public bool IsRunning => isRunning;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();

            if (exhaustManifoldRenderer != null && Application.isPlaying)
            {
                manifoldMatInstance = exhaustManifoldRenderer.material;
                manifoldMatInstance.EnableKeyword("_EMISSION");
                manifoldMatInstance.SetColor("_EmissionColor", Color.black);
            }

            if (manifoldGlowLight != null)
            {
                manifoldGlowLight.intensity = 0f;
                manifoldGlowLight.color = hotManifoldColor;
            }

            if (exhaustSmoke != null && !autoRunOnStart)
            {
                exhaustSmoke.Stop();
            }
        }

        private void Start()
        {
            if (autoRunOnStart)
            {
                PowerUpGenerator();
            }
        }

        public void Setup(
            KineticRotator flywheel,
            KineticRotator coolingFan,
            KineticVibration vibration,
            ParticleSystem smoke,
            Renderer manifoldRenderer,
            Light glowLight,
            AnalogVoltmeterGauge voltmeter,
            AnalogVoltmeterGauge oilGauge,
            AudioSource source = null)
        {
            this.flywheelRotator = flywheel;
            this.coolingFanRotator = coolingFan;
            this.chassisVibration = vibration;
            this.exhaustSmoke = smoke;
            this.exhaustManifoldRenderer = manifoldRenderer;
            this.manifoldGlowLight = glowLight;
            this.voltmeterGauge = voltmeter;
            this.oilPressureGauge = oilGauge;
            if (source != null) this.audioSource = source;

            if (exhaustManifoldRenderer != null && Application.isPlaying)
            {
                manifoldMatInstance = exhaustManifoldRenderer.material;
                manifoldMatInstance.EnableKeyword("_EMISSION");
                manifoldMatInstance.SetColor("_EmissionColor", Color.black);
            }
        }

        /// <summary>
        /// Initiates the dynamic spool-up and kinetic activation sequence.
        /// </summary>
        public void PowerUpGenerator()
        {
            if (isRunning) return;
            isRunning = true;

            if (startupCoroutine != null) StopCoroutine(startupCoroutine);
            startupCoroutine = StartCoroutine(GeneratorStartupRoutine());
        }

        private IEnumerator GeneratorStartupRoutine()
        {
            // 1. Play startup sound & violent mechanical shudder
            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                null,
                Sector7AudioSynthesizer.SoundType.GeneratorTurbineStart,
                1.0f);

            if (chassisVibration != null)
            {
                chassisVibration.TriggerImpulse(startupShudderIntensity, 1.2f);
                chassisVibration.StartRumble(steadyRumbleIntensity, 1.5f);
            }

            // 2. Billow diesel exhaust smoke
            if (exhaustSmoke != null)
            {
                exhaustSmoke.Play();
            }

            // 3. Spool up flywheel and cooling fan blades
            if (flywheelRotator != null)
            {
                flywheelRotator.StartSpoolUp(targetFlywheelRpm, 380f);
            }
            if (coolingFanRotator != null)
            {
                coolingFanRotator.StartSpoolUp(targetFanRpm, 260f);
            }

            // 4. Sweep analog voltmeter and oil pressure needles into green operational zones
            if (voltmeterGauge != null)
            {
                voltmeterGauge.SweepToOperational(2.2f);
            }
            if (oilPressureGauge != null)
            {
                oilPressureGauge.SweepToOperational(2.6f);
            }

            // 5. Thermal manifold heating transition (cherry red incandescence under heavy load)
            float heatDuration = 3.5f;
            float elapsed = 0f;

            while (elapsed < heatDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / heatDuration);
                float glow = Mathf.SmoothStep(0f, 1f, t);

                if (manifoldMatInstance != null)
                {
                    Color targetEmission = hotManifoldColor * (glow * manifoldEmissionIntensity);
                    manifoldMatInstance.SetColor("_EmissionColor", targetEmission);
                }

                if (manifoldGlowLight != null)
                {
                    manifoldGlowLight.intensity = glow * 2.2f;
                }

                yield return null;
            }

            // Loop steady engine mechanical thrum
            if (audioSource != null)
            {
                Sector7AudioSynthesizer.PlayLoopOrSynth(
                    audioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.CompressorThrum,
                    0.45f);
            }
        }

        private void OnDestroy()
        {
            if (manifoldMatInstance != null)
            {
                Destroy(manifoldMatInstance);
            }
        }
    }
}
