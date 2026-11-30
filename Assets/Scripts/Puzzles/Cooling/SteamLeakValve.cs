using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;
using Sector7.UI;

namespace Sector7.Puzzles.Cooling
{
    /// <summary>
    /// Van tay vặn ngắt luồng hơi nước áp suất cao bị bục rách (Ruptured Steam Pipe Emergency Shutoff Valve).
    /// Yêu cầu người chơi xoay vô lăng 3 vòng để siết chặt ngắt hoàn toàn luồng hơi nước sôi sục.
    /// </summary>
    public class SteamLeakValve : MonoBehaviour, IInteractable
    {
        [Header("Bộ phận cơ khí")]
        [SerializeField] private Transform valveWheel;
        [SerializeField] private float rotationDuration = 0.45f;
        [SerializeField] private int requiredRotations = 3;

        [Header("Hiệu ứng Hơi nước & Bỏng rát")]
        [SerializeField] private ParticleSystem steamJetParticles;
        [SerializeField] private Collider steamHazardCollider;
        [SerializeField] private Light steamHazardGlowLight;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip turnSound;

        private int currentRotations = 0;
        private bool isTurning = false;
        private bool isFullyClosed = false;

        public bool IsFullyClosed => isFullyClosed;
        public bool CanInteract => !isFullyClosed && !isTurning;

        public event System.Action OnSteamShutoff;

        private void Awake()
        {
            if (valveWheel == null) valveWheel = transform.Find("Wheel_Pivot") ?? transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

            if (steamHazardGlowLight != null)
            {
                steamHazardGlowLight.color = new Color(1f, 0.4f, 0.1f);
                steamHazardGlowLight.intensity = 2.0f;
            }

            // Bắt đầu phát âm thanh xì hơi
            StartSteamHiss();
        }

        public void Setup(
            Transform wheel,
            ParticleSystem steamVfx = null,
            Collider hazardTrigger = null,
            Light glowLight = null,
            AudioSource source = null)
        {
            if (wheel != null) valveWheel = wheel;
            if (steamVfx != null) steamJetParticles = steamVfx;
            if (hazardTrigger != null) steamHazardCollider = hazardTrigger;
            if (glowLight != null) steamHazardGlowLight = glowLight;
            if (source != null) audioSource = source;

            StartSteamHiss();
        }

        private void StartSteamHiss()
        {
            if (audioSource != null && !audioSource.isPlaying)
            {
                Sector7AudioSynthesizer.PlayLoopOrSynth(
                    audioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.SteamHiss,
                    0.5f);
            }
        }

        public string GetPromptText()
        {
            if (isFullyClosed) return "Van hơi áp suất cao: ĐÃ KHÓA HOÀN TOÀN (Steam Isolated)";
            return $"[E] Vặn van ngắt hơi nước khẩn cấp ({currentRotations}/{requiredRotations} vòng)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isFullyClosed || isTurning) return;
            StartCoroutine(TurnWheelRoutine());
        }

        private IEnumerator TurnWheelRoutine()
        {
            isTurning = true;
            currentRotations++;

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                turnSound,
                Sector7AudioSynthesizer.SoundType.ValveRatcheting,
                0.9f);

            // Xoay vô lăng 360 độ quanh trục Z/X
            Quaternion startRot = valveWheel.localRotation;
            Quaternion targetRot = startRot * Quaternion.Euler(0f, 0f, 360f);
            float elapsed = 0f;

            while (elapsed < rotationDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / rotationDuration);
                valveWheel.localRotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
            valveWheel.localRotation = targetRot;

            float remainingFraction = 1f - ((float)currentRotations / requiredRotations);

            if (steamJetParticles != null)
            {
                var emission = steamJetParticles.emission;
                emission.rateOverTime = 60f * remainingFraction;
            }

            if (audioSource != null)
            {
                audioSource.volume = Mathf.Lerp(0.1f, 0.5f, remainingFraction);
            }

            if (currentRotations >= requiredRotations)
            {
                isFullyClosed = true;

                if (steamJetParticles != null)
                {
                    steamJetParticles.Stop();
                }

                if (steamHazardCollider != null)
                {
                    steamHazardCollider.enabled = false;
                }

                if (steamHazardGlowLight != null)
                {
                    steamHazardGlowLight.color = Color.green;
                    steamHazardGlowLight.intensity = 1.0f;
                }

                if (audioSource != null)
                {
                    audioSource.Stop();
                }

                Sector7AudioSynthesizer.PlayClipOrSynth(
                    audioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.BoltUnlock,
                    0.85f);

                Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Đã cô lập thành công luồng hơi rò rỉ! Đường truyền laser đã an toàn.", 3.5f);
                OnSteamShutoff?.Invoke();
            }
            else
            {
                Sector7HUD.Instance?.ShowSubtitle($"Áp suất hơi nước đang giảm ({currentRotations}/{requiredRotations} vòng)... Siết chặt thêm!", 1.5f);
            }

            isTurning = false;
        }

        private void OnTriggerStay(Collider other)
        {
            if (isFullyClosed) return;

            // Cảnh báo người chơi nếu đứng quá gần luồng hơi nước bỏng rát
            if (other.CompareTag("Player") || other.GetComponentInParent<PlayerInteractor>() != null)
            {
                Sector7HUD.Instance?.ShowSubtitle("[NGUY HIỂM]: Luồng hơi nước 400°C! Hãy khóa van khẩn cấp trước khi bước qua.", 1.0f);
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
