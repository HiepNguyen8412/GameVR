using UnityEngine;
using Sector7.Interaction;
using Sector7.UI;

namespace Sector7.Puzzles.Terminal
{
    /// <summary>
    /// Máy phát đoạn ghi âm nhật ký âm thanh (Audio Log Tape/Dictaphone).
    /// Kể câu chuyện môi trường, hé lộ việc ban quản trị đã biết trước lỗi của Lõi Năng Lượng.
    /// </summary>
    public class AudioLogPlayer : MonoBehaviour, IInteractable
    {
        [Header("Thông tin bản ghi")]
        [SerializeField] private string logTitle = "Nhật ký PDA Khẩn Cấp #07 — Kỹ Thuật Viên Trưởng";
        [TextArea(3, 6)]
        [SerializeField] private string logTranscript = "[Kỹ Thuật Viên]: 'Họ đã kích hoạt phong tỏa toàn khu... Nhưng mã ghi đè khẩn cấp là 7429. Bấm 7-4-2-9 trên bàn phím console, đút thẻ từ vào khe tự động, rồi quét vân tay để mở cửa cách ly!'";

        [SerializeField] private AudioClip voiceAudioClip;
        [SerializeField] private AudioSource audioSource;

        private bool isPlaying = false;

        public bool CanInteract => true;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
        }

        public string GetPromptText()
        {
            return isPlaying ? $"[Đang phát] {logTitle}" : $"[E] Nghe {logTitle}";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isPlaying)
            {
                StopAudioLog();
            }
            else
            {
                PlayAudioLog();
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }

        public void PlayAudioLog()
        {
            isPlaying = true;

            if (audioSource != null && voiceAudioClip != null)
            {
                audioSource.clip = voiceAudioClip;
                audioSource.Play();
            }

            float duration = voiceAudioClip != null ? voiceAudioClip.length : 8.0f;
            Sector7HUD.Instance?.ShowSubtitle(logTranscript, duration);
            Invoke(nameof(StopAudioLog), duration);
        }

        public void StopAudioLog()
        {
            isPlaying = false;
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
}
