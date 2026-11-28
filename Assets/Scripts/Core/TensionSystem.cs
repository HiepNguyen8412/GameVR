using System.Collections;
using UnityEngine;
using Sector7.Player;

namespace Sector7.Core
{
    /// <summary>
    /// Hệ thống điều khiển bầu không khí căng thẳng tăng tiến (Tension System).
    /// Thay thế đồng hồ đếm ngược game over bằng việc thay đổi ánh sáng, còi báo động, khói, và rung chuyển.
    /// </summary>
    public class TensionSystem : MonoBehaviour
    {
        public enum RoomStage
        {
            Stage0_EmergencyStart,      // Mất điện, còi báo động, đèn đỏ quay
            Stage1_AuxPowerOnline,      // Đèn huỳnh quang chập chờn, lõi quá nhiệt rít cao tần
            Stage2_CoreStabilized,      // Hơi nước làm mát mù mịt sàn, âm thanh dịu bớt
            Stage3_LockdownPurge,       // Đèn đỏ thẫm toàn phòng, còi thanh trừng khẩn cấp
            Stage4_ChamberPurge         // Trong buồng khử áp: đèn trắng lạnh lẽo, khí hóa chất, rung liên tục
        }

        [Header("Ánh sáng phòng thí nghiệm")]
        [SerializeField] private Light[] emergencyRedLights;
        [SerializeField] private Light[] mainLabLights;
        [SerializeField] private Transform[] rotatingAlarmBeacons;
        [SerializeField] private float beaconSpinSpeed = 180f;

        [Header("Hiệu ứng Hạt (VFX Particles)")]
        [SerializeField] private ParticleSystem smokeLeakParticles;
        [SerializeField] private ParticleSystem sparkParticles;
        [SerializeField] private ParticleSystem coolantSteamParticles;

        [Header("Âm thanh môi trường")]
        [SerializeField] private AudioSource alarmSirenSource;
        [SerializeField] private AudioSource coreHumSource;
        [SerializeField] private AudioClip lockdownPurgeSiren;

        [Header("Buồng Khử Áp — Hiệu ứng bổ sung")]
        [SerializeField] private Light[] chamberStripLights;
        [SerializeField] private AudioClip chamberPurgeAlarmSfx;

        [Header("Rung chấn lõi (Camera Shake)")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private FirstPersonController playerController;

        private RoomStage currentStage = RoomStage.Stage0_EmergencyStart;
        private bool isBeaconsActive = true;
        private float defaultBeaconSpinSpeed = 180f;
        private AudioClip initialAlarmClip;
        private AudioClip initialCoreHumClip;

        private Coroutine flickerCoroutine;
        private Coroutine shakeCoroutine;
        private Coroutine alarmFadeCoroutine;
        private Vector3? fallbackCameraBasePos;

        public RoomStage CurrentStage => currentStage;

        private void Awake()
        {
            defaultBeaconSpinSpeed = beaconSpinSpeed;

            if (alarmSirenSource == null)
            {
                alarmSirenSource = GetComponent<AudioSource>();
                if (alarmSirenSource == null)
                {
                    alarmSirenSource = gameObject.AddComponent<AudioSource>();
                }
            }

            if (alarmSirenSource != null) initialAlarmClip = alarmSirenSource.clip;
            if (coreHumSource != null) initialCoreHumClip = coreHumSource.clip;

            ResolvePlayerController();
        }

        private void Start()
        {
            ApplyStageEffects(RoomStage.Stage0_EmergencyStart);
        }

        private void Update()
        {
            if (isBeaconsActive && rotatingAlarmBeacons != null)
            {
                foreach (var beacon in rotatingAlarmBeacons)
                {
                    if (beacon != null) beacon.Rotate(Vector3.up * (beaconSpinSpeed * Time.deltaTime));
                }
            }
        }

        public void SetupReferences(
            Light[] emergencyRedLights,
            Light[] mainLabLights,
            Transform[] rotatingAlarmBeacons,
            ParticleSystem smokeLeakParticles = null,
            ParticleSystem sparkParticles = null,
            ParticleSystem coolantSteamParticles = null,
            AudioSource alarmSirenSource = null,
            AudioSource coreHumSource = null,
            Light[] chamberStripLights = null,
            Transform cameraTransform = null,
            AudioClip lockdownPurgeSiren = null,
            AudioClip chamberPurgeAlarmSfx = null)
        {
            this.emergencyRedLights = emergencyRedLights;
            this.mainLabLights = mainLabLights;
            this.rotatingAlarmBeacons = rotatingAlarmBeacons;
            if (smokeLeakParticles != null) this.smokeLeakParticles = smokeLeakParticles;
            if (sparkParticles != null) this.sparkParticles = sparkParticles;
            if (coolantSteamParticles != null) this.coolantSteamParticles = coolantSteamParticles;
            if (alarmSirenSource != null)
            {
                this.alarmSirenSource = alarmSirenSource;
                this.initialAlarmClip = alarmSirenSource.clip;
            }
            if (coreHumSource != null)
            {
                this.coreHumSource = coreHumSource;
                this.initialCoreHumClip = coreHumSource.clip;
            }
            if (chamberStripLights != null) this.chamberStripLights = chamberStripLights;
            if (cameraTransform != null) this.cameraTransform = cameraTransform;
            if (lockdownPurgeSiren != null) this.lockdownPurgeSiren = lockdownPurgeSiren;
            if (chamberPurgeAlarmSfx != null) this.chamberPurgeAlarmSfx = chamberPurgeAlarmSfx;
        }

        /// <summary>
        /// Chuyển đổi trạng thái môi trường theo giai đoạn giải đố.
        /// </summary>
        public void SetStage(RoomStage newStage)
        {
            StopActiveCoroutinesAndShakes();
            currentStage = newStage;
            ApplyStageEffects(newStage);
        }

        /// <summary>
        /// Dừng mọi hiệu ứng rung camera và giảm âm còi báo động khi người chơi thoát hiểm hoặc kết thúc màn.
        /// </summary>
        public void StopPurgeEffects()
        {
            StopActiveCoroutinesAndShakes();
            isBeaconsActive = false;

            FirstPersonController fpc = ResolvePlayerController();
            if (fpc != null)
            {
                fpc.ClearAllShakes();
            }

            if (alarmSirenSource != null && alarmSirenSource.isPlaying)
            {
                alarmFadeCoroutine = StartCoroutine(FadeAlarmOutRoutine(1.2f));
            }
        }

        private FirstPersonController ResolvePlayerController()
        {
            if (playerController == null)
            {
                playerController = FindAnyObjectByType<FirstPersonController>();
            }
            return playerController;
        }

        private void StopActiveCoroutinesAndShakes()
        {
            if (flickerCoroutine != null)
            {
                StopCoroutine(flickerCoroutine);
                flickerCoroutine = null;
            }

            if (shakeCoroutine != null)
            {
                StopCoroutine(shakeCoroutine);
                shakeCoroutine = null;
            }

            if (alarmFadeCoroutine != null)
            {
                StopCoroutine(alarmFadeCoroutine);
                alarmFadeCoroutine = null;
            }

            FirstPersonController fpc = ResolvePlayerController();
            if (fpc != null)
            {
                fpc.SetExternalShake(0f);
            }

            if (fallbackCameraBasePos.HasValue && cameraTransform != null)
            {
                cameraTransform.localPosition = fallbackCameraBasePos.Value;
                fallbackCameraBasePos = null;
            }
        }

        private void ApplyStageEffects(RoomStage stage)
        {
            switch (stage)
            {
                case RoomStage.Stage0_EmergencyStart:
                    // Đèn đỏ cấp cứu, còi báo động vừa phải
                    beaconSpinSpeed = defaultBeaconSpinSpeed;
                    SetLightsActive(emergencyRedLights, true);
                    SetLightsActive(mainLabLights, false);
                    isBeaconsActive = true;

                    if (alarmSirenSource != null)
                    {
                        alarmSirenSource.pitch = 1f;
                        Sector7AudioSynthesizer.PlayLoopOrSynth(
                            alarmSirenSource,
                            initialAlarmClip,
                            Sector7AudioSynthesizer.SoundType.AlarmSiren,
                            0.4f);
                    }
                    if (coreHumSource != null)
                    {
                        coreHumSource.pitch = 0.85f;
                        Sector7AudioSynthesizer.PlayLoopOrSynth(
                            coreHumSource,
                            initialCoreHumClip,
                            Sector7AudioSynthesizer.SoundType.LaserHum,
                            0.2f);
                    }
                    if (smokeLeakParticles != null) smokeLeakParticles.Play();
                    break;

                case RoomStage.Stage1_AuxPowerOnline:
                    // Bật một phần đèn chính (chập chờn), lõi gầm rú mạnh hơn
                    flickerCoroutine = StartCoroutine(FlickerLightsRoutine(mainLabLights));
                    if (coreHumSource != null)
                    {
                        coreHumSource.pitch = 1.25f; // Lõi quá nhiệt rít cao hơn
                        Sector7AudioSynthesizer.PlayLoopOrSynth(
                            coreHumSource,
                            initialCoreHumClip,
                            Sector7AudioSynthesizer.SoundType.LaserHum,
                            0.28f);
                    }
                    if (sparkParticles != null) sparkParticles.Play();
                    shakeCoroutine = StartCoroutine(TriggerCorePulseShake(3, 0.15f));
                    break;

                case RoomStage.Stage2_CoreStabilized:
                    // Lõi đã hạ nhiệt: Tắt còi báo động, xả khói lạnh làm mát
                    isBeaconsActive = false;
                    SetLightsActive(emergencyRedLights, false);
                    SetLightsActive(mainLabLights, true);

                    if (alarmSirenSource != null)
                    {
                        alarmSirenSource.pitch = 1f;
                        alarmSirenSource.volume = 0.1f;
                    }
                    if (coreHumSource != null) coreHumSource.pitch = 0.95f; // Ổn định
                    if (coolantSteamParticles != null) coolantSteamParticles.Play();
                    break;

                case RoomStage.Stage3_LockdownPurge:
                    // Kích hoạt còi thanh trừng, đèn đỏ thẫm bao trùm
                    isBeaconsActive = true;
                    beaconSpinSpeed = 360f; // Quay gấp đôi tốc độ
                    SetLightsActive(emergencyRedLights, true);

                    if (emergencyRedLights != null)
                    {
                        foreach (var light in emergencyRedLights)
                        {
                            if (light != null) light.color = new Color(1f, 0.05f, 0.05f);
                        }
                    }

                    if (alarmSirenSource != null)
                    {
                        alarmSirenSource.pitch = 1f;
                        Sector7AudioSynthesizer.PlayLoopOrSynth(
                            alarmSirenSource,
                            lockdownPurgeSiren,
                            Sector7AudioSynthesizer.SoundType.PurgeKlaxon,
                            0.8f);
                    }

                    shakeCoroutine = StartCoroutine(TriggerCorePulseShake(5, 0.25f));
                    break;

                case RoomStage.Stage4_ChamberPurge:
                    // Buồng khử áp: Đèn trắng lạnh lẽo nhấp nháy, còi thanh trừng tăng cường
                    isBeaconsActive = true;
                    beaconSpinSpeed = 540f; // Quay cực nhanh

                    // Tắt đèn phòng chính, bật đèn trắng lạnh trong buồng
                    SetLightsActive(mainLabLights, false);
                    SetLightsActive(emergencyRedLights, true);

                    if (emergencyRedLights != null)
                    {
                        foreach (var light in emergencyRedLights)
                        {
                            if (light != null)
                            {
                                light.color = new Color(0.9f, 0.95f, 1f); // Trắng lạnh kiểu phòng mổ
                                light.intensity = 5f;
                            }
                        }
                    }

                    // Đèn dải (strip lights) trong buồng khử áp
                    if (chamberStripLights != null)
                    {
                        foreach (var light in chamberStripLights)
                        {
                            if (light != null)
                            {
                                light.enabled = true;
                                light.color = new Color(1f, 0.3f, 0.3f);
                                light.intensity = 4f;
                            }
                        }
                    }

                    // Còi thanh trừng trong buồng
                    if (alarmSirenSource != null)
                    {
                        alarmSirenSource.pitch = 1.15f;
                        Sector7AudioSynthesizer.PlayLoopOrSynth(
                            alarmSirenSource,
                            chamberPurgeAlarmSfx,
                            Sector7AudioSynthesizer.SoundType.PurgeKlaxon,
                            1.0f);
                    }

                    // Rung camera liên tục
                    shakeCoroutine = StartCoroutine(ContinuousShake(0.08f));
                    break;
            }
        }

        private void SetLightsActive(Light[] lights, bool active)
        {
            if (lights == null) return;
            foreach (var l in lights)
            {
                if (l != null) l.enabled = active;
            }
        }

        private IEnumerator FlickerLightsRoutine(Light[] lights)
        {
            if (lights == null) yield break;

            for (int i = 0; i < 6; i++)
            {
                SetLightsActive(lights, i % 2 == 0);
                yield return new WaitForSeconds(Random.Range(0.06f, 0.15f));
            }
            SetLightsActive(lights, true);
            flickerCoroutine = null;
        }

        private IEnumerator TriggerCorePulseShake(int pulses, float intensity)
        {
            FirstPersonController fpc = ResolvePlayerController();
            if (fpc != null)
            {
                for (int i = 0; i < pulses; i++)
                {
                    fpc.AddShakePulse(intensity, 0.3f);
                    yield return new WaitForSeconds(0.3f + Random.Range(0.8f, 1.5f));
                }
                shakeCoroutine = null;
                yield break;
            }

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
            if (cameraTransform == null) yield break;

            fallbackCameraBasePos = cameraTransform.localPosition;
            Vector3 originalPos = fallbackCameraBasePos.Value;

            for (int i = 0; i < pulses; i++)
            {
                float elapsed = 0f;
                float duration = 0.3f;

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    Vector3 offset = Random.insideUnitSphere * intensity * (1f - elapsed / duration);
                    cameraTransform.localPosition = originalPos + offset;
                    yield return null;
                }

                cameraTransform.localPosition = originalPos;
                yield return new WaitForSeconds(Random.Range(0.8f, 1.5f));
            }

            cameraTransform.localPosition = originalPos;
            fallbackCameraBasePos = null;
            shakeCoroutine = null;
        }

        /// <summary>
        /// Rung camera liên tục nhẹ nhàng — dùng cho Stage4_ChamberPurge.
        /// </summary>
        private IEnumerator ContinuousShake(float intensity)
        {
            FirstPersonController fpc = ResolvePlayerController();
            if (fpc != null)
            {
                fpc.SetExternalShake(intensity);
                while (currentStage == RoomStage.Stage4_ChamberPurge)
                {
                    yield return null;
                }
                fpc.SetExternalShake(0f);
                shakeCoroutine = null;
                yield break;
            }

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
            if (cameraTransform == null) yield break;

            fallbackCameraBasePos = cameraTransform.localPosition;
            Vector3 originalPos = fallbackCameraBasePos.Value;

            while (currentStage == RoomStage.Stage4_ChamberPurge)
            {
                Vector3 offset = Random.insideUnitSphere * intensity;
                offset.z = 0;
                cameraTransform.localPosition = originalPos + offset;
                yield return null;
            }

            cameraTransform.localPosition = originalPos;
            fallbackCameraBasePos = null;
            shakeCoroutine = null;
        }

        private IEnumerator FadeAlarmOutRoutine(float duration)
        {
            if (alarmSirenSource == null) yield break;

            float startVol = alarmSirenSource.volume;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                alarmSirenSource.volume = Mathf.Lerp(startVol, 0f, elapsed / duration);
                yield return null;
            }

            alarmSirenSource.volume = 0f;
            alarmSirenSource.Stop();
            alarmFadeCoroutine = null;
        }
    }
}
