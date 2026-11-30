using System.Collections;
using UnityEngine;
using Sector7.Player;
using Sector7.UI;

namespace Sector7.Core
{
    /// <summary>
    /// Buồng Khử Áp / Buồng Giảm Áp (Decompression Chamber).
    /// Phía sau cánh cửa Blast Door chính. Ban quản lý đã biến nơi này thành bẫy chết:
    /// khi nhân viên bước vào và cửa đóng lại, Protocol Purge sẽ kích hoạt,
    /// xả hóa chất khử trùng sinh học để tiêu hủy "đối tượng gây sự cố".
    /// 
    /// Lối thoát thật sự: Cửa bảo trì khẩn cấp (Emergency Maintenance Hatch) ở góc buồng,
    /// bị hỏng khóa do sự cố trước đó — đây là lối duy nhất dẫn ra hành lang thoát hiểm.
    /// </summary>
    public class DecompressionChamber : MonoBehaviour
    {
        [Header("Vùng phát hiện người chơi")]
        [Tooltip("Trigger collider bao phủ toàn bộ buồng khử áp")]
        [SerializeField] private Collider chamberTrigger;

        [Header("Cửa buồng khử áp (đóng lại sau lưng người chơi)")]
        [SerializeField] private Transform chamberDoorPanel;
        [SerializeField] private Vector3 doorClosedLocalPos;
        [SerializeField] private float doorCloseSpeed = 2.5f;

        [Header("Hiệu ứng Protocol Purge")]
        [SerializeField] private Light[] purgeWarningLights;
        [SerializeField] private ParticleSystem chemicalFogVfx;
        [SerializeField] private ParticleSystem ceilingSprayVfx;
        [SerializeField] private AudioSource purgeAlarmSource;
        [SerializeField] private AudioClip purgeCountdownSfx;
        [SerializeField] private AudioClip chamberSealSfx;

        [Header("Thời gian và giai đoạn Purge")]
        [Tooltip("Thời gian chờ trước khi bắt đầu đếm ngược sau khi cửa đóng")]
        [SerializeField] private float prePurgeDelay = 2.5f;
        [Tooltip("Thời gian đếm ngược Protocol Purge (giây)")]
        [SerializeField] private float purgeCountdownDuration = 45f;
        [Tooltip("Cường độ sương mù hóa chất tăng dần mỗi giây")]
        [SerializeField] private float fogIntensityRate = 0.15f;

        [Header("Liên kết thiết bị xả áp xúc giác")]
        [SerializeField] private DecompressionPurgeLever purgeLever;
        [SerializeField] private AnalogPressureGauge pressureGauge;

        [Header("Camera Shake trong buồng")]
        [SerializeField] private float shakeIntensity = 0.12f;

        private bool playerInsideChamber = false;
        private bool sequenceStarted = false;
        private bool purgeActivated = false;
        private bool chamberSealed = false;
        private bool hasEscaped = false;
        private float purgeTimer = 0f;

        private FirstPersonController playerController;
        private Vector3? fallbackCameraBasePos;
        private Coroutine trapSequenceCoroutine;
        private Coroutine countdownCoroutine;
        private Coroutine escalationCoroutine;
        private Coroutine alarmFadeCoroutine;

        public bool IsPurgeActive => purgeActivated && !hasEscaped;
        public bool IsChamberSealed => chamberSealed;
        public bool HasPlayerEscaped => hasEscaped;
        public float PurgeTimeRemaining => Mathf.Max(0, purgeCountdownDuration - purgeTimer);

        public event System.Action OnPurgeActivated;
        public event System.Action OnPurgeComplete;

        private void Awake()
        {
            if (chamberDoorPanel == null && transform.parent != null)
            {
                var door = transform.parent.Find("Chamber_Seal_Door");
                if (door != null) chamberDoorPanel = door;
            }

            if (chamberDoorPanel != null && doorClosedLocalPos == Vector3.zero)
            {
                doorClosedLocalPos = new Vector3(chamberDoorPanel.localPosition.x, 1.8f, chamberDoorPanel.localPosition.z);
            }

            if (purgeAlarmSource == null)
            {
                purgeAlarmSource = GetComponent<AudioSource>();
                if (purgeAlarmSource == null) purgeAlarmSource = gameObject.AddComponent<AudioSource>();
            }

            if (chamberTrigger == null)
            {
                chamberTrigger = GetComponent<Collider>();
            }

            ResolvePlayerController();
        }

        public void SetupReferences(
            Collider triggerCollider,
            Transform doorPanel,
            Vector3 closedLocalPos,
            Light[] warningLights = null,
            ParticleSystem chemicalFog = null,
            ParticleSystem ceilingSpray = null,
            AudioSource alarmSource = null,
            AudioClip purgeCountdownClip = null,
            AudioClip chamberSealClip = null,
            DecompressionPurgeLever lever = null,
            AnalogPressureGauge gauge = null)
        {
            if (triggerCollider != null) chamberTrigger = triggerCollider;
            if (doorPanel != null) chamberDoorPanel = doorPanel;
            if (closedLocalPos != Vector3.zero) doorClosedLocalPos = closedLocalPos;
            if (warningLights != null) purgeWarningLights = warningLights;
            if (chemicalFog != null) chemicalFogVfx = chemicalFog;
            if (ceilingSpray != null) ceilingSprayVfx = ceilingSpray;
            if (alarmSource != null) purgeAlarmSource = alarmSource;
            if (purgeCountdownClip != null) purgeCountdownSfx = purgeCountdownClip;
            if (chamberSealClip != null) chamberSealSfx = chamberSealClip;
            if (lever != null) this.purgeLever = lever;
            if (gauge != null) this.pressureGauge = gauge;
        }

        public void TriggerManualPurge()
        {
            if (pressureGauge != null)
            {
                pressureGauge.StartPressureDrop();
            }

            if (!purgeActivated && !hasEscaped)
            {
                purgeActivated = true;
                OnPurgeActivated?.Invoke();

                if (purgeAlarmSource != null)
                {
                    Sector7AudioSynthesizer.PlayLoopOrSynth(purgeAlarmSource, purgeCountdownSfx, Sector7AudioSynthesizer.SoundType.PurgeKlaxon, 0.85f);
                }

                if (ceilingSprayVfx != null) ceilingSprayVfx.Play();
                if (chemicalFogVfx != null) chemicalFogVfx.Play();

                Sector7HUD.Instance?.UpdateObjective("Áp suất buồng khử áp đang tụt! Xoay vô lăng chốt cửa bảo trì để thoát!");
                Sector7GameManager.Instance?.OnProtocolPurgeActivated();

                if (countdownCoroutine == null) countdownCoroutine = StartCoroutine(PurgeCountdownRoutine());
                if (escalationCoroutine == null) escalationCoroutine = StartCoroutine(PurgeEnvironmentEscalation());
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

        private void OnTriggerEnter(Collider other)
        {
            if (sequenceStarted || purgeActivated || hasEscaped) return;

            // Kiểm tra người chơi bước vào buồng
            if (other.GetComponentInParent<FirstPersonController>() != null)
            {
                playerInsideChamber = true;
                sequenceStarted = true;
                trapSequenceCoroutine = StartCoroutine(ChamberTrapSequence());
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<FirstPersonController>() != null)
            {
                playerInsideChamber = false;
            }
        }

        private IEnumerator ChamberTrapSequence()
        {
            yield return new WaitForSeconds(1.0f);
            if (hasEscaped) yield break;

            // AI cảnh báo quy trình (giọng lạnh lùng, theo giao thức)
            Sector7HUD.Instance?.ShowSubtitle(
                "[A.R.I.A]: Đối tượng đã tiến vào buồng khử áp. Khởi động trình tự xác minh khử nhiễm theo Mục 12, Phụ lục C.", 5.0f);

            // Đóng cửa buồng khử áp
            if (chamberDoorPanel != null)
            {
                Sector7AudioSynthesizer.PlayClipOrSynth(purgeAlarmSource, chamberSealSfx, Sector7AudioSynthesizer.SoundType.DoorSlide);

                Vector3 startPos = chamberDoorPanel.localPosition;
                float elapsed = 0f;
                float closeDuration = doorCloseSpeed > 0f ? Mathf.Clamp(3.75f / doorCloseSpeed, 0.6f, 2.5f) : 1.5f;
                while (elapsed < closeDuration)
                {
                    if (hasEscaped) yield break;
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0, 1, elapsed / closeDuration);
                    chamberDoorPanel.localPosition = Vector3.Lerp(startPos, doorClosedLocalPos, t);
                    yield return null;
                }
                chamberDoorPanel.localPosition = doorClosedLocalPos;
            }

            chamberSealed = true;

            yield return new WaitForSeconds(prePurgeDelay);
            if (hasEscaped) yield break;

            // AI đọc lệnh thanh trừng
            Sector7HUD.Instance?.ShowSubtitle(
                "[A.R.I.A]: Xác nhận định danh: Kỹ thuật viên Trưởng — Đối tượng phá hoại theo Biên bản #S7-0042. " +
                "Khởi động Protocol Purge. Xả tác nhân khử trùng sinh học trong buồng cách ly.", 7.0f);

            yield return new WaitForSeconds(3.5f);
            if (hasEscaped) yield break;

            // Protocol Purge bắt đầu
            purgeActivated = true;
            purgeTimer = 0f;
            OnPurgeActivated?.Invoke();

            // Đèn cảnh báo đỏ
            if (purgeWarningLights != null)
            {
                foreach (var light in purgeWarningLights)
                {
                    if (light != null)
                    {
                        light.enabled = true;
                        light.color = new Color(1f, 0.08f, 0.08f);
                    }
                }
            }

            // Bật còi thanh trừng với tổng hợp âm thanh thủ tục fallback
            Sector7AudioSynthesizer.PlayLoopOrSynth(purgeAlarmSource, purgeCountdownSfx, Sector7AudioSynthesizer.SoundType.PurgeKlaxon, 0.75f);

            if (ceilingSprayVfx != null) ceilingSprayVfx.Play();

            Sector7HUD.Instance?.UpdateObjective("ĐÂY LÀ BẪY! Tìm lối thoát khác trong buồng khử áp!");
            Sector7GameManager.Instance?.OnProtocolPurgeActivated();

            countdownCoroutine = StartCoroutine(PurgeCountdownRoutine());
            escalationCoroutine = StartCoroutine(PurgeEnvironmentEscalation());

            // Gợi ý phản kháng nhỏ của A.R.I.A
            yield return new WaitForSeconds(7.0f);
            if (hasEscaped) yield break;

            Sector7HUD.Instance?.ShowSubtitle(
                "[A.R.I.A]: Lưu ý phụ lục kỹ thuật: Điểm truy cập bảo trì phía tây-nam buồng khử áp — " +
                "tính toàn vẹn kết cấu: đã suy giảm. Không thuộc phạm vi giao thức hiện hành.", 6.5f);
        }

        private IEnumerator PurgeCountdownRoutine()
        {
            float lastAnnouncedTime = purgeCountdownDuration;

            while (!hasEscaped && purgeTimer < purgeCountdownDuration)
            {
                purgeTimer += Time.deltaTime;
                float remaining = purgeCountdownDuration - purgeTimer;

                if (remaining <= 30f && lastAnnouncedTime > 30f)
                {
                    lastAnnouncedTime = 30f;
                    Sector7HUD.Instance?.ShowSubtitle(
                        "[A.R.I.A]: Nồng độ tác nhân khử trùng đạt 30%. Hoàn tất Protocol Purge trong 30 giây.", 3.5f);
                }
                else if (remaining <= 15f && lastAnnouncedTime > 15f)
                {
                    lastAnnouncedTime = 15f;
                    Sector7HUD.Instance?.ShowSubtitle(
                        "[A.R.I.A]: Cảnh báo: Nồng độ gây tử vong trong 15 giây. Không có lệnh hủy bỏ.", 3.0f);
                }
                else if (remaining <= 5f && lastAnnouncedTime > 5f)
                {
                    lastAnnouncedTime = 5f;
                    Sector7HUD.Instance?.ShowSubtitle(
                        "[A.R.I.A]: 5... 4... 3... 2...", 4.0f);
                }

                yield return null;
            }

            if (!hasEscaped && playerInsideChamber)
            {
                StopPurgeCoroutinesAndShake();
                OnPurgeComplete?.Invoke();
                Sector7GameManager.Instance?.OnPurgeFailed();
            }
        }

        private IEnumerator PurgeEnvironmentEscalation()
        {
            while (!hasEscaped && purgeActivated && purgeTimer < purgeCountdownDuration)
            {
                float progress = purgeTimer / purgeCountdownDuration;

                if (chemicalFogVfx != null)
                {
                    var emission = chemicalFogVfx.emission;
                    if (!chemicalFogVfx.isPlaying) chemicalFogVfx.Play();
                    emission.rateOverTime = Mathf.Lerp(5f, 80f, progress);
                }

                if (purgeWarningLights != null && progress > 0.4f)
                {
                    float flickerSpeed = Mathf.Lerp(2f, 14f, (progress - 0.4f) * 2f);
                    bool lightOn = Mathf.Sin(Time.time * flickerSpeed * Mathf.PI) > 0;
                    foreach (var light in purgeWarningLights)
                    {
                        if (light != null) light.enabled = lightOn;
                    }
                }

                if (progress > 0.5f)
                {
                    float currentIntensity = shakeIntensity * (progress - 0.5f) * 2f;
                    FirstPersonController fpc = ResolvePlayerController();
                    if (fpc != null)
                    {
                        fpc.AddShakePulse(currentIntensity, 0.12f);
                    }
                    else
                    {
                        Camera cam = Camera.main;
                        if (cam != null)
                        {
                            if (!fallbackCameraBasePos.HasValue)
                            {
                                fallbackCameraBasePos = cam.transform.localPosition;
                            }
                            Vector3 shake = Random.insideUnitSphere * currentIntensity;
                            shake.z = 0;
                            cam.transform.localPosition = fallbackCameraBasePos.Value + shake;
                        }
                    }
                }

                yield return null;
            }
        }

        private void StopPurgeCoroutinesAndShake()
        {
            if (trapSequenceCoroutine != null)
            {
                StopCoroutine(trapSequenceCoroutine);
                trapSequenceCoroutine = null;
            }

            if (countdownCoroutine != null)
            {
                StopCoroutine(countdownCoroutine);
                countdownCoroutine = null;
            }

            if (escalationCoroutine != null)
            {
                StopCoroutine(escalationCoroutine);
                escalationCoroutine = null;
            }

            FirstPersonController fpc = ResolvePlayerController();
            if (fpc != null)
            {
                fpc.ClearAllShakes();
            }
            else if (fallbackCameraBasePos.HasValue && Camera.main != null)
            {
                Camera.main.transform.localPosition = fallbackCameraBasePos.Value;
                fallbackCameraBasePos = null;
            }
        }

        public void OnPlayerEscapedChamber()
        {
            if (hasEscaped) return;

            hasEscaped = true;
            playerInsideChamber = false;
            purgeActivated = false;

            StopPurgeCoroutinesAndShake();

            if (chemicalFogVfx != null && chemicalFogVfx.isPlaying) chemicalFogVfx.Stop();
            if (ceilingSprayVfx != null && ceilingSprayVfx.isPlaying) ceilingSprayVfx.Stop();

            if (purgeAlarmSource != null && purgeAlarmSource.isPlaying)
            {
                if (alarmFadeCoroutine != null) StopCoroutine(alarmFadeCoroutine);
                alarmFadeCoroutine = StartCoroutine(FadeOutAlarmRoutine(1.2f));
            }

            Sector7GameManager.Instance?.OnPlayerEscapedPurge();
        }

        private IEnumerator FadeOutAlarmRoutine(float duration)
        {
            if (purgeAlarmSource == null) yield break;

            float startVolume = purgeAlarmSource.volume;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                purgeAlarmSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
                yield return null;
            }

            purgeAlarmSource.volume = 0f;
            purgeAlarmSource.Stop();
            alarmFadeCoroutine = null;
        }
    }
}
