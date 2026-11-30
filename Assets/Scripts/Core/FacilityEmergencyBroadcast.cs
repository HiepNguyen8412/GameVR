using System.Collections;
using UnityEngine;
using Sector7.UI;

namespace Sector7.Core
{
    /// <summary>
    /// Hệ thống phát thanh khẩn cấp tự động và còi nhịp điệu (Facility Automated Emergency Voice Broadcast & Rhythmic Sirens).
    /// Liên tục phát các cảnh báo âm thanh máy móc và còi cảnh báo tăng cường bầu không khí căng thẳng khẩn cấp Half-Life / Dead Space.
    /// </summary>
    public class FacilityEmergencyBroadcast : MonoBehaviour
    {
        [Header("Âm thanh cảnh báo")]
        [SerializeField] private AudioSource sirenAudioSource;
        [SerializeField] private AudioSource voiceAudioSource;
        [SerializeField] private float broadcastInterval = 28f;

        [Header("Đèn cảnh báo nhấp nháy")]
        [SerializeField] private Light[] rhythmicWarningLights;

        private Coroutine broadcastRoutine;
        private Coroutine sirenPulseRoutine;
        private bool isRunning = true;

        private void Awake()
        {
            if (sirenAudioSource == null) sirenAudioSource = GetComponent<AudioSource>();
            if (sirenAudioSource == null) sirenAudioSource = gameObject.AddComponent<AudioSource>();

            if (voiceAudioSource == null)
            {
                var voiceGo = new GameObject("Facility_Voice_Source");
                voiceGo.transform.SetParent(transform, false);
                voiceAudioSource = voiceGo.AddComponent<AudioSource>();
            }
        }

        private void Start()
        {
            broadcastRoutine = StartCoroutine(AutomatedBroadcastLoop());
            sirenPulseRoutine = StartCoroutine(RhythmicSirenPulseLoop());
        }

        private void OnDestroy()
        {
            isRunning = false;
        }

        public void Setup(Light[] warningLights, AudioSource sirenSrc = null, AudioSource voiceSrc = null)
        {
            if (warningLights != null) rhythmicWarningLights = warningLights;
            if (sirenSrc != null) sirenAudioSource = sirenSrc;
            if (voiceSrc != null) voiceAudioSource = voiceSrc;
        }

        private IEnumerator RhythmicSirenPulseLoop()
        {
            while (isRunning)
            {
                yield return new WaitForSeconds(6.0f);

                // Nhịp còi đứt quãng cách điệu
                Sector7AudioSynthesizer.PlayClipOrSynth(
                    sirenAudioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.FacilitySirenPulse,
                    0.4f);

                if (rhythmicWarningLights != null)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        foreach (var lt in rhythmicWarningLights)
                        {
                            if (lt != null) lt.intensity = 2.5f;
                        }
                        yield return new WaitForSeconds(0.18f);
                        foreach (var lt in rhythmicWarningLights)
                        {
                            if (lt != null) lt.intensity = 0.4f;
                        }
                        yield return new WaitForSeconds(0.18f);
                    }
                }
            }
        }

        private IEnumerator AutomatedBroadcastLoop()
        {
            yield return new WaitForSeconds(4.0f);

            int broadcastIndex = 0;
            string[] announcements = new string[]
            {
                "[A.R.I.A PHÁT THANH]: CẢNH BÁO MÃ ĐỎ. PHÁT HIỆN SỰ CỐ NHIỆT VÙNG LÕI SECTOR 7. CÁC VÁCH NGĂN CHUYỂN CHẾ ĐỘ PHONG TỎA KHẨN CẤP.",
                "[A.R.I.A PHÁT THANH]: KHU VỰC TRẠM ĐIỆN ZONE B: MẤT ĐIỆN TUẦN HOÀN. CẦN THAY THẾ CẦU CHÌ CAO THẾ VÀ ĐÓNG CẦU DAO CHÍNH.",
                "[A.R.I.A PHÁT THANH]: ĐƯỜNG DẪN HƠI NƯỚC ZONE C ÁP SUẤT 400 KPA ĐANG BỤC RÁCH. YÊU CẦU CÔ LẬP VAN KHẨN CẤP TRƯỚC KHI TRUY CẬP.",
                "[A.R.I.A PHÁT THANH]: HỆ THỐNG AN NINH MAIN TERMINAL: YÊU CẦU MÃ GHI ĐÈ 7429 VÀ XÁC THỰC SINH TRẮC HỌC TẠI TRẠM CHỈ HUY."
            };

            while (isRunning)
            {
                Sector7AudioSynthesizer.PlayClipOrSynth(
                    voiceAudioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.RadioChime,
                    0.8f);

                yield return new WaitForSeconds(0.7f);

                string message = announcements[broadcastIndex % announcements.Length];
                Sector7HUD.Instance?.ShowSubtitle(message, 5.5f);
                broadcastIndex++;

                yield return new WaitForSeconds(broadcastInterval);
            }
        }
    }
}
