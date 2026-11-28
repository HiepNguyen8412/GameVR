using System.Collections;
using UnityEngine;
using Sector7.UI;

namespace Sector7.Core
{
    /// <summary>
    /// Vùng kích hoạt Thoát Hiểm Cuối Cùng (Final Escape Trigger).
    /// Đặt ở cuối hành lang bảo trì, sau cửa Emergency Hatch.
    /// Khi người chơi chạm vào vùng này, chuỗi kết thúc game được kích hoạt:
    /// AI A.R.I.A phát thông báo cuối cùng, màn hình fade to black, và credits/ending hiện ra.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class EscapeTrigger : MonoBehaviour
    {
        [Header("Kết thúc game")]
        [SerializeField] private float fadeOutDuration = 3.0f;
        [SerializeField] private CanvasGroup fadeOverlay;

        [Header("Âm thanh kết thúc")]
        [SerializeField] private AudioSource endingAudioSource;
        [SerializeField] private AudioClip finalAlarmDistantSfx;
        [SerializeField] private AudioClip endingAmbienceSfx;

        [Header("Tham chiếu")]
        [SerializeField] private DecompressionChamber decompressionChamber;

        private bool hasTriggered = false;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            col.isTrigger = true;

            if (decompressionChamber == null)
            {
                decompressionChamber = FindAnyObjectByType<DecompressionChamber>();
            }

            if (endingAudioSource == null)
            {
                endingAudioSource = GetComponent<AudioSource>();
                if (endingAudioSource == null) endingAudioSource = gameObject.AddComponent<AudioSource>();
            }

            if (fadeOverlay != null)
            {
                fadeOverlay.alpha = 0f;
                fadeOverlay.gameObject.SetActive(false);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasTriggered) return;

            if (other.GetComponentInParent<Player.FirstPersonController>() != null)
            {
                hasTriggered = true;
                
                if (decompressionChamber != null)
                {
                    decompressionChamber.OnPlayerEscapedChamber();
                }

                StartCoroutine(FinalEscapeSequence());
            }
        }

        private IEnumerator FinalEscapeSequence()
        {
            var playerController = FindAnyObjectByType<Player.FirstPersonController>();
            if (playerController != null)
            {
                playerController.SetInputLocked(true);
            }

            // Âm thanh còi xa dần
            Sector7AudioSynthesizer.PlayLoopOrSynth(endingAudioSource, finalAlarmDistantSfx, Sector7AudioSynthesizer.SoundType.AlarmSiren, 0.25f);

            yield return new WaitForSeconds(1.0f);
            Sector7HUD.Instance?.ShowSubtitle(
                "[A.R.I.A]: Đối tượng đã rời khỏi vùng ngăn chặn Sector 7. Giao thức thanh trừng... không thể hoàn tất.", 6.5f);

            yield return new WaitForSeconds(4.0f);

            // Câu thoại tự vấn của AI
            Sector7HUD.Instance?.ShowSubtitle(
                "[A.R.I.A]: ...Dữ liệu đầu vào mâu thuẫn với quan sát thực tế. Đề xuất xem xét lại toàn bộ hồ sơ Sector 7. Kết thúc phiên ghi nhận.", 7.0f);

            yield return new WaitForSeconds(3.5f);

            // Fade to black nếu có overlay
            if (fadeOverlay != null)
            {
                fadeOverlay.gameObject.SetActive(true);
                float elapsed = 0f;
                while (elapsed < fadeOutDuration)
                {
                    elapsed += Time.deltaTime;
                    fadeOverlay.alpha = Mathf.Lerp(0, 1, elapsed / fadeOutDuration);
                    yield return null;
                }
                fadeOverlay.alpha = 1f;
            }

            yield return new WaitForSeconds(1.0f);

            // Hiển thị màn hình kết thúc chiến thắng trên HUD
            Sector7HUD.Instance?.ShowVictoryScreen(
                "BẠN ĐÃ THOÁT KHỎI SECTOR 7!\n\n" +
                "Ban quản lý tập đoàn Meridian Corp không bao giờ tìm thấy Kỹ thuật viên Trưởng.\n" +
                "Biên bản điều tra được công bố ba tháng sau đó — với một cái tên duy nhất gánh chịu trách nhiệm.\n\n" +
                "Nhưng dữ liệu không biết nói dối.\n" +
                "Và A.R.I.A vẫn đang ghi nhận.\n\n" +
                "[Nhấn phím R để chơi lại ca trực]"
            );

            Sector7GameManager.Instance?.OnGameEnded();
        }
    }
}

