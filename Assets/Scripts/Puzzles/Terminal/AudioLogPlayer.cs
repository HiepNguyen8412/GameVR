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
        [SerializeField] private string logTitle = "Ghi âm nội bộ #09 - Giám đốc Dự án";
        [TextArea(3, 6)]
        [SerializeField] private string logTranscript = "[Giám đốc]: Ngân sách quý này đã bị cắt. Không có phụ tùng thay thế cho buồng làm mát Sector 7. Cứ để ca trực của kỹ thuật viên trưởng vận hành bình thường... nếu có sự cố thì bảo hiểm sẽ bồi thường toàn bộ.";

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
