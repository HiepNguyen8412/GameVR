using System.Collections;
using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// AnalogVoltmeterGauge - Analog mechanical meter gauge with spring-damped needle dynamics,
    /// high-frequency electrical/mechanical shudder, and dynamic operational zone sweep.
    /// (Dead Space / Half-Life: Alyx standard tactile instrumentation).
    /// </summary>
    public class AnalogVoltmeterGauge : MonoBehaviour
    {
        [Header("Needle Geometry")]
        [SerializeField] private Transform needlePivot;
        [Tooltip("Needle angle when reading is 0 (volts/PSI)")]
        [SerializeField] private float zeroAngle = -120f;
        [Tooltip("Needle angle at maximum scale")]
        [SerializeField] private float maxAngle = 120f;
        [Tooltip("Operational target angle in the green calibrated zone")]
        [SerializeField] private float operationalAngle = 35f;

        [Header("Dynamics & Jitter")]
        [SerializeField] private float sweepDuration = 2.0f;
        [SerializeField] private float settlingOvershoot = 8.0f;
        [SerializeField] private float flutterSpeed = 35f;
        [SerializeField] private float flutterIntensity = 1.2f;

        [Header("Visual Feedback")]
        [SerializeField] private Renderer dialRenderer;
        [SerializeField] private Material offlineMaterial;
        [SerializeField] private Material operationalMaterial;
        [SerializeField] private Light dialBacklight;
        [SerializeField] private Color activeLightColor = new Color(0.2f, 1.0f, 0.4f);

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private bool autoSweepOnStart = false;

        private float currentAngle;
        private float targetAngle;
        private bool isSweeping = false;
        private bool isOperational = false;

        public bool IsOperational => isOperational;
        public float CurrentAngle => currentAngle;

        private void Awake()
        {
            if (needlePivot == null) needlePivot = transform.Find("Needle_Pivot") ?? transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();

            currentAngle = zeroAngle;
            targetAngle = zeroAngle;
            SetNeedleLocalAngle(zeroAngle);
        }

        private void Start()
        {
            if (autoSweepOnStart)
            {
                SweepToOperational();
            }
        }

        private void Update()
        {
            if (needlePivot == null) return;

            // Live mechanical / electrical quiver
            float quiver = 0f;
            if (isOperational || isSweeping)
            {
                quiver = Mathf.Sin(Time.time * flutterSpeed) * flutterIntensity
                       + (Mathf.PerlinNoise(Time.time * 20f, 0f) * 2f - 1f) * (flutterIntensity * 0.7f);
            }

            SetNeedleLocalAngle(currentAngle + quiver);
        }

        public void Setup(
            Transform needle,
            float zeroAngle = -120f,
            float maxAngle = 120f,
            float targetAngle = 35f,
            Renderer dialRenderer = null,
            Material operationalMat = null,
            Light backlight = null)
        {
            if (needle != null) needlePivot = needle;
            this.zeroAngle = zeroAngle;
            this.maxAngle = maxAngle;
            this.operationalAngle = targetAngle;
            if (dialRenderer != null) this.dialRenderer = dialRenderer;
            if (operationalMat != null) this.operationalMaterial = operationalMat;
            if (backlight != null) this.dialBacklight = backlight;

            this.currentAngle = zeroAngle;
            this.targetAngle = zeroAngle;
            SetNeedleLocalAngle(zeroAngle);
        }

        public void SweepToOperational(float duration = -1f)
        {
            if (duration > 0f) sweepDuration = duration;
            StopAllCoroutines();
            StartCoroutine(SweepRoutine(operationalAngle, true));
        }

        public void SweepToZero(float duration = -1f)
        {
            if (duration > 0f) sweepDuration = duration;
            StopAllCoroutines();
            StartCoroutine(SweepRoutine(zeroAngle, false));
        }

        private IEnumerator SweepRoutine(float target, bool makeOperational)
        {
            isSweeping = true;
            float startAngle = currentAngle;
            float elapsed = 0f;

            if (makeOperational && dialBacklight != null)
            {
                dialBacklight.enabled = true;
                dialBacklight.color = activeLightColor;
                dialBacklight.intensity = 1.2f;
            }

            if (makeOperational && dialRenderer != null && operationalMaterial != null)
            {
                dialRenderer.sharedMaterial = operationalMaterial;
            }

            // Click / relay tick at start of sweep
            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                null,
                Sector7AudioSynthesizer.SoundType.RelayClick,
                0.6f);

            while (elapsed < sweepDuration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / sweepDuration);

                // Spring-damped overshoot curve: progress + sin(progress * PI) * overshoot
                float overshoot = Mathf.Sin(progress * Mathf.PI) * (settlingOvershoot / (1f + progress * 4f));
                float smoothed = Mathf.SmoothStep(0f, 1f, progress);

                currentAngle = Mathf.Lerp(startAngle, target, smoothed) + (target > startAngle ? overshoot : -overshoot);
                yield return null;
            }

            currentAngle = target;
            isSweeping = false;
            isOperational = makeOperational;

            if (!makeOperational && dialBacklight != null)
            {
                dialBacklight.intensity = 0.2f;
            }
        }

        private void SetNeedleLocalAngle(float angle)
        {
            if (needlePivot != null)
            {
                needlePivot.localEulerAngles = new Vector3(0f, 0f, angle);
            }
        }
    }
}
