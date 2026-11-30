using System;
using System.Collections;
using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// Đồng hồ đo áp suất cơ học dạng kim quay (Analog Dial Pressure Gauge).
    /// Hiển thị áp suất buồng khí từ 100 PSI (1.0 ATM) giảm dần về 0 PSI khi xả áp.
    /// </summary>
    public class AnalogPressureGauge : MonoBehaviour
    {
        [Header("Kim đồng hồ")]
        [SerializeField] private Transform needlePivot;
        [SerializeField] private float fullPressureAngle = 120f;  // 100 PSI
        [SerializeField] private float zeroPressureAngle = -120f; // 0 PSI

        [Header("Phản hồi thị giác")]
        [SerializeField] private Renderer dialFaceRenderer;
        [SerializeField] private Material normalDialMaterial;
        [SerializeField] private Material warningDialMaterial;
        [SerializeField] private Light dialLight;

        [Header("Âm thanh")]
        [SerializeField] private AudioSource audioSource;

        private float currentPressure = 100f; // 0 - 100
        private bool isDepleted = false;
        private bool isVenting = false;

        public float CurrentPressure => currentPressure;
        public bool IsPressureDepleted => isDepleted;

        public event Action OnPressureDepleted;

        private void Awake()
        {
            if (needlePivot == null) needlePivot = transform.Find("Needle_Pivot") ?? transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

            SetNeedleAngle(fullPressureAngle);
        }

        private void Update()
        {
            // Rung kim tự nhiên nhỏ
            if (!isVenting && needlePivot != null)
            {
                float flutter = Mathf.Sin(Time.time * 25f) * 0.4f;
                float baseAngle = Mathf.Lerp(zeroPressureAngle, fullPressureAngle, currentPressure / 100f);
                needlePivot.localEulerAngles = new Vector3(0f, 0f, baseAngle + flutter);
            }
        }

        public void Setup(
            Transform needle,
            Renderer dialRenderer = null,
            Material normalMat = null,
            Material warnMat = null,
            Light light = null,
            AudioSource source = null)
        {
            if (needle != null) needlePivot = needle;
            if (dialRenderer != null) dialFaceRenderer = dialRenderer;
            if (normalMat != null) normalDialMaterial = normalMat;
            if (warnMat != null) warningDialMaterial = warnMat;
            if (light != null) dialLight = light;
            if (source != null) audioSource = source;

            SetNeedleAngle(fullPressureAngle);
        }

        public void StartPressureDrop(float duration = 3.5f)
        {
            if (isVenting || isDepleted) return;
            StartCoroutine(PressureDropRoutine(duration));
        }

        private IEnumerator PressureDropRoutine(float duration)
        {
            isVenting = true;

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                null,
                Sector7AudioSynthesizer.SoundType.PressureDrop,
                0.9f);

            if (dialLight != null)
            {
                dialLight.color = Color.red;
                dialLight.intensity = 2.0f;
            }

            if (dialFaceRenderer != null && warningDialMaterial != null)
            {
                dialFaceRenderer.sharedMaterial = warningDialMaterial;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                currentPressure = Mathf.Lerp(100f, 0f, t);

                float flutter = (1f - t) * Mathf.Sin(Time.time * 40f) * 2.5f;
                float angle = Mathf.Lerp(fullPressureAngle, zeroPressureAngle, t) + flutter;
                SetNeedleAngle(angle);

                yield return null;
            }

            currentPressure = 0f;
            isDepleted = true;
            isVenting = false;
            SetNeedleAngle(zeroPressureAngle);

            OnPressureDepleted?.Invoke();
        }

        private void SetNeedleAngle(float angle)
        {
            if (needlePivot != null)
            {
                needlePivot.localEulerAngles = new Vector3(0f, 0f, angle);
            }
        }
    }
}
