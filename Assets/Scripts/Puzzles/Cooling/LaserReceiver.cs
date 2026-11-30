using UnityEngine;
using Sector7.Core;

namespace Sector7.Puzzles.Cooling
{
    /// <summary>
    /// Bộ tiếp nhận quang học của Hệ thống Làm Mát Lõi (Coolant Array Optical Sensor).
    /// Kích hoạt xả khí nitơ lỏng làm mát khi duy trì tia laser chiếu đúng điểm tiếp nhận.
    /// </summary>
    public class LaserReceiver : MonoBehaviour
    {
        [Header("Thông số nạp năng lượng")]
        [Tooltip("Thời gian cần chiếu tia liên tục để kích hoạt (giây)")]
        [SerializeField] private float requiredChargeTime = 1.5f;

        [Header("Phản hồi thị giác")]
        [SerializeField] private Renderer indicatorRenderer;
        [SerializeField] private Material unchargedMaterial;
        [SerializeField] private Material fullyChargedMaterial;
        [SerializeField] private Light sensorGlowLight;

        [Header("Hiệu ứng hơi nước làm mát & Băng giá")]
        [SerializeField] private ParticleSystem coolantSteamVfx;
        [SerializeField] private ParticleSystem freezingFogVfx;
        [SerializeField] private Light cryoFlashLight;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip chargingSfx;
        [SerializeField] private AudioClip coolantFlushSfx;

        private float currentCharge = 0f;
        private bool isFullyActivated = false;
        private bool isReceivingThisFrame = false;
        private bool isChargingAudioPlaying = false;

        public bool IsFullyActivated => isFullyActivated;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            if (indicatorRenderer == null) indicatorRenderer = GetComponent<Renderer>();

            UpdateVisuals();
        }

        public void SetupReferences(
            Renderer indicatorRenderer,
            Material unchargedMaterial = null,
            Material fullyChargedMaterial = null,
            Light sensorGlowLight = null,
            ParticleSystem coolantSteamVfx = null,
            AudioSource source = null,
            ParticleSystem freezingFog = null,
            Light cryoFlash = null)
        {
            if (indicatorRenderer != null) this.indicatorRenderer = indicatorRenderer;
            if (unchargedMaterial != null) this.unchargedMaterial = unchargedMaterial;
            if (fullyChargedMaterial != null) this.fullyChargedMaterial = fullyChargedMaterial;
            if (sensorGlowLight != null) this.sensorGlowLight = sensorGlowLight;
            if (coolantSteamVfx != null) this.coolantSteamVfx = coolantSteamVfx;
            if (source != null) this.audioSource = source;
            if (freezingFog != null) this.freezingFogVfx = freezingFog;
            if (cryoFlash != null) this.cryoFlashLight = cryoFlash;

            UpdateVisuals();
        }

        private void Update()
        {
            if (isFullyActivated) return;

            if (isReceivingThisFrame)
            {
                currentCharge += Time.deltaTime;
                if (currentCharge >= requiredChargeTime)
                {
                    ActivateCoolant();
                }
            }
            else
            {
                if (isChargingAudioPlaying)
                {
                    isChargingAudioPlaying = false;
                    if (audioSource != null && audioSource.isPlaying)
                    {
                        audioSource.Stop();
                    }
                }

                // Nếu tia bị ngắt, giảm năng lượng dần
                currentCharge = Mathf.Max(0f, currentCharge - Time.deltaTime * 2f);
            }

            UpdateVisuals();
            isReceivingThisFrame = false; // Reset cờ mỗi frame
        }

        /// <summary>
        /// Được LaserEmitter gọi mỗi frame khi tia laser chiếu trúng cảm biến.
        /// </summary>
        public void ReceiveLaserBeam()
        {
            if (isFullyActivated) return;
            isReceivingThisFrame = true;

            if (audioSource != null && !isChargingAudioPlaying)
            {
                isChargingAudioPlaying = true;
                Sector7AudioSynthesizer.PlayLoopOrSynth(
                    audioSource,
                    chargingSfx,
                    Sector7AudioSynthesizer.SoundType.LaserHum,
                    0.45f);
            }
        }

        private void ActivateCoolant()
        {
            isFullyActivated = true;
            isChargingAudioPlaying = false;
            currentCharge = requiredChargeTime;

            if (audioSource != null)
            {
                audioSource.Stop();
                audioSource.loop = false;
                Sector7AudioSynthesizer.PlayClipOrSynth(
                    audioSource,
                    coolantFlushSfx,
                    Sector7AudioSynthesizer.SoundType.CoolantFlush,
                    1.0f);
            }

            if (coolantSteamVfx != null)
            {
                coolantSteamVfx.Play();
            }

            if (freezingFogVfx != null)
            {
                freezingFogVfx.Play();
            }

            if (cryoFlashLight != null)
            {
                StartCoroutine(CryoIceFlashRoutine());
            }

            UpdateVisuals();

            // Thông báo Game Manager mở chốt 2
            Sector7GameManager.Instance?.NotifyCoreCooled();
        }

        private System.Collections.IEnumerator CryoIceFlashRoutine()
        {
            cryoFlashLight.enabled = true;
            cryoFlashLight.color = new Color(0.2f, 0.9f, 1.0f);
            cryoFlashLight.intensity = 6.0f;

            float elapsed = 0f;
            float duration = 0.6f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                cryoFlashLight.intensity = Mathf.Lerp(6.0f, 0.5f, elapsed / duration);
                yield return null;
            }
            cryoFlashLight.intensity = 0.5f;
        }

        private void UpdateVisuals()
        {
            float ratio = requiredChargeTime > 0f ? Mathf.Clamp01(currentCharge / requiredChargeTime) : 1f;

            if (sensorGlowLight != null)
            {
                sensorGlowLight.intensity = Mathf.Lerp(0.5f, 3.5f, ratio);
                sensorGlowLight.color = Color.Lerp(Color.red, Color.cyan, ratio);
            }

            if (indicatorRenderer != null)
            {
                Material targetMat = isFullyActivated ? fullyChargedMaterial : unchargedMaterial;
                if (targetMat != null)
                {
                    indicatorRenderer.material = targetMat;
                }
            }
        }
    }
}
