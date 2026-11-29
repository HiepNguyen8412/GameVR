using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sector7.UI;

namespace Sector7.Core
{
    /// <summary>
    /// Hệ thống AI A.R.I.A (Automated Research & Incident Administrator).
    /// Phát các câu thoại lạnh lùng, máy móc của cơ sở nghiên cứu và kích hoạt phụ đề sci-fi.
    /// 
    /// A.R.I.A không hề phản bội hay có ác tâm — AI chỉ tuân thủ nghiêm ngặt giao thức dữ liệu
    /// đã bị ban quản lý chỉnh sửa. Ở giai đoạn cuối, có dấu hiệu tinh tế cho thấy AI
    /// "nghi ngờ" dữ liệu đầu vào nhưng không thể tự ý vi phạm giao thức.
    /// </summary>
    public class AIAssistant : MonoBehaviour
    {
        [System.Serializable]
        public struct DialogueEntry
        {
            public string messageId;
            [TextArea(2, 4)]
            public string subtitleText;
            public AudioClip voiceClip;
            public float displayDuration;
        }

        [Header("Âm thanh AI")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip radioChimeSfx;

        [Header("Danh mục thoại kịch bản — Phòng thí nghiệm chính")]
        [SerializeField] private DialogueEntry wakeUpLine;
        [SerializeField] private DialogueEntry powerRestoredLine;
        [SerializeField] private DialogueEntry coreStabilizedLine;
        [SerializeField] private DialogueEntry twistRevealLine;
        [SerializeField] private DialogueEntry escapeDoorOpenLine;

        [Header("Danh mục thoại — Buồng Khử Áp & Protocol Purge")]
        [SerializeField] private DialogueEntry purgeInitiatedLine;
        [SerializeField] private DialogueEntry playerEscapedLine;

        private Queue<DialogueEntry> messageQueue = new Queue<DialogueEntry>();
        private bool isSpeaking = false;

        private void Awake()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            }

            SetupDefaultLinesIfEmpty();
        }

        private void SetupDefaultLinesIfEmpty()
        {
            if (string.IsNullOrEmpty(wakeUpLine.subtitleText) || wakeUpLine.subtitleText.Contains("hoàn tất quy trình khẩn cấp 3 bước"))
            {
                wakeUpLine = new DialogueEntry
                {
                    messageId = "WAKEUP",
                    subtitleText = "[A.R.I.A]: Cảnh báo cấp 4. Vi phạm ngăn chặn Sector 7. Lõi lượng tử quá nhiệt. Quy trình cách ly kích hoạt. Kỹ thuật viên vui lòng rời Security Hub, di chuyển đến Power Substation để khôi phục nguồn điện khẩn cấp.",
                    displayDuration = 8.5f
                };
            }

            if (string.IsNullOrEmpty(powerRestoredLine.subtitleText) || powerRestoredLine.subtitleText.Contains("420 Kelvin"))
            {
                powerRestoredLine = new DialogueEntry
                {
                    messageId = "POWER_RESTORED",
                    subtitleText = "[A.R.I.A]: Máy phát phụ trực tuyến. Chốt an toàn 01 đã giải phóng. Cửa thông sang Cryo-Cooling Lab đã mở khóa. Kỹ thuật viên vui lòng tiến vào Cryo-Cooling Lab để cân chỉnh hệ thống làm mát quang học laser.",
                    displayDuration = 8.0f
                };
            }

            if (string.IsNullOrEmpty(coreStabilizedLine.subtitleText) || coreStabilizedLine.subtitleText.Contains("chuyển hướng thành công"))
            {
                coreStabilizedLine = new DialogueEntry
                {
                    messageId = "CORE_STABILIZED",
                    subtitleText = "[A.R.I.A]: Dòng làm mát đã kích hoạt thành công. Lõi năng lượng đã ổn định an toàn. Chốt an toàn 02 đã giải phóng. Cửa dẫn vào Central Reactor Hub đã mở khóa. Tiến vào sảnh lò phản ứng để thực hiện xác thực nhân sự tại Terminal an ninh.",
                    displayDuration = 8.5f
                };
            }

            if (string.IsNullOrEmpty(twistRevealLine.subtitleText))
            {
                twistRevealLine = new DialogueEntry
                {
                    messageId = "TWIST_REVEAL",
                    subtitleText = "[A.R.I.A]: Xác thực hoàn tất. Định danh khớp: Kỹ thuật viên Trưởng, mã số 84-K. Dữ liệu hệ thống ghi nhận: Đối tượng chịu trách nhiệm phá hoại cố ý lõi năng lượng Sector 7 theo Biên bản #S7-0042. Áp dụng giao thức thanh trừng cách ly.",
                    displayDuration = 9.0f
                };
            }

            if (string.IsNullOrEmpty(escapeDoorOpenLine.subtitleText))
            {
                escapeDoorOpenLine = new DialogueEntry
                {
                    messageId = "DOOR_OPEN",
                    subtitleText = "[A.R.I.A]: Ba chốt an toàn đã giải phóng. Cửa buồng giảm áp mở khóa. Vui lòng tiến vào buồng khử áp để hoàn tất quy trình sơ tán. Chúc một ngày làm việc hiệu quả... Kỹ thuật viên.",
                    displayDuration = 6.5f
                };
            }

            if (string.IsNullOrEmpty(purgeInitiatedLine.subtitleText))
            {
                purgeInitiatedLine = new DialogueEntry
                {
                    messageId = "PURGE_INITIATED",
                    subtitleText = "[A.R.I.A]: Protocol Purge đã khởi động. Buồng khử áp Sector 7 chuyển sang chế độ khử trùng sinh học. Xả tác nhân trung hòa trong 45 giây. Không có lệnh hủy bỏ được ủy quyền.",
                    displayDuration = 7.0f
                };
            }

            if (string.IsNullOrEmpty(playerEscapedLine.subtitleText))
            {
                playerEscapedLine = new DialogueEntry
                {
                    messageId = "PLAYER_ESCAPED",
                    subtitleText = "[A.R.I.A]: Cảnh báo: Đối tượng đã rời khỏi vùng ngăn chặn qua điểm truy cập bảo trì BT-07. Giao thức thanh trừng... không hoàn tất. Ghi nhận sự kiện bất thường vào nhật ký hệ thống.",
                    displayDuration = 7.0f
                };
            }
        }

        // === Phương thức phát thoại cho từng sự kiện ===
        public void PlayWakeUp() => EnqueueDialogue(wakeUpLine);
        public void PlayPowerRestored() => EnqueueDialogue(powerRestoredLine);
        public void PlayCoreStabilized() => EnqueueDialogue(coreStabilizedLine);
        public void PlayTwistReveal() => EnqueueDialogue(twistRevealLine);
        public void PlayDoorOpen() => EnqueueDialogue(escapeDoorOpenLine);
        public void PlayPurgeInitiated() => EnqueueDialogue(purgeInitiatedLine);
        public void PlayPlayerEscaped() => EnqueueDialogue(playerEscapedLine);

        public void EnqueueDialogue(DialogueEntry entry)
        {
            messageQueue.Enqueue(entry);
            if (!isSpeaking)
            {
                StartCoroutine(ProcessDialogueQueue());
            }
        }

        private IEnumerator ProcessDialogueQueue()
        {
            isSpeaking = true;

            while (messageQueue.Count > 0)
            {
                DialogueEntry current = messageQueue.Dequeue();

                // Chuông thông báo đài truyền thanh
                if (radioChimeSfx != null && audioSource != null)
                {
                    audioSource.PlayOneShot(radioChimeSfx, 0.6f);
                    yield return new WaitForSeconds(0.4f);
                }

                // Phát audio giọng nói
                if (current.voiceClip != null && audioSource != null)
                {
                    audioSource.clip = current.voiceClip;
                    audioSource.Play();
                }

                // Hiển thị phụ đề trên HUD
                float duration = current.voiceClip != null ? current.voiceClip.length : current.displayDuration;
                Sector7HUD.Instance?.ShowSubtitle(current.subtitleText, duration);

                yield return new WaitForSeconds(duration + 0.5f);
            }

            isSpeaking = false;
        }
    }
}
