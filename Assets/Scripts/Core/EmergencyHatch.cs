using System.Collections;
using UnityEngine;
using Sector7.Interaction;
using Sector7.UI;

namespace Sector7.Core
{
    /// <summary>
    /// Cửa Bảo Trì Khẩn Cấp (Emergency Maintenance Hatch).
    /// Nằm ở góc tây-nam buồng khử áp. Khóa điện tử đã bị hỏng do sự cố lõi năng lượng trước đó,
    /// nên người chơi có thể cạy mở bằng tay (tương tác vật lý).
    /// </summary>
    public class EmergencyHatch : MonoBehaviour, IInteractable
    {
        [Header("Cánh cửa bảo trì")]
        [SerializeField] private Transform hatchPanel;
        [SerializeField] private Vector3 openRotation = new Vector3(0, 0, -110f);
        [SerializeField] private float openDuration = 1.0f;

        [Header("Dấu hiệu thị giác")]
        [Tooltip("Đèn nhỏ nhấp nháy vàng cam cho thấy khóa bị lỗi")]
        [SerializeField] private Light faultyLockLight;
        [SerializeField] private Renderer warningStripeRenderer;

        [Header("Âm thanh")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip metalCreakSfx;
        [SerializeField] private AudioClip hatchOpenSfx;
        [SerializeField] private AudioClip windRushSfx;

        [Header("Hiệu ứng thoát hiểm")]
        [Tooltip("Ánh sáng từ hành lang bảo trì phía sau")]
        [SerializeField] private Light escapeCorridorLight;
        [SerializeField] private ParticleSystem dustBurstVfx;

        [Header("Yêu cầu")]
        [Tooltip("Số lần bấm [E] liên tiếp để cạy mở cửa")]
        [SerializeField] private int requiredInteractions = 3;
        [SerializeField] private float interactionCooldown = 0.5f;

        [Header("Tham chiếu")]
        [SerializeField] private DecompressionChamber decompressionChamber;

        private int currentInteractionCount = 0;
        private bool isOpened = false;
        private bool isOnCooldown = false;
        private Quaternion initialPanelRotation = Quaternion.identity;
        private Coroutine shakeCoroutine;

        public bool CanInteract => !isOpened && !isOnCooldown;
        public bool IsOpened => isOpened;

        private void Awake()
        {
            if (hatchPanel == null) hatchPanel = transform;
            initialPanelRotation = hatchPanel.localRotation;

            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

            if (decompressionChamber == null) decompressionChamber = FindAnyObjectByType<DecompressionChamber>();

            if (escapeCorridorLight != null) escapeCorridorLight.enabled = false;
            
            // Đèn khóa lỗi nhấp nháy
            if (faultyLockLight != null)
            {
                faultyLockLight.color = new Color(1f, 0.6f, 0f);
                StartCoroutine(FaultyLightFlicker());
            }
        }

        public void SetupReferences(
            Transform panelOrHinge,
            Vector3 openEulerRotation,
            Light faultyLight = null,
            Renderer stripeRenderer = null,
            Light corridorLight = null,
            ParticleSystem dustBurst = null,
            DecompressionChamber chamber = null,
            AudioSource source = null)
        {
            if (panelOrHinge != null)
            {
                hatchPanel = panelOrHinge;
                initialPanelRotation = hatchPanel.localRotation;
            }
            openRotation = openEulerRotation;
            if (faultyLight != null) faultyLockLight = faultyLight;
            if (stripeRenderer != null) warningStripeRenderer = stripeRenderer;
            if (corridorLight != null) escapeCorridorLight = corridorLight;
            if (dustBurst != null) dustBurstVfx = dustBurst;
            if (chamber != null) decompressionChamber = chamber;
            if (source != null) audioSource = source;
        }

        public string GetPromptText()
        {
            if (isOpened) return "";

            bool purgeActive = decompressionChamber != null && decompressionChamber.IsPurgeActive;
            if (!purgeActive)
            {
                return "Cửa bảo trì kỹ thuật (Khóa điện tử — LỖI)";
            }

            int remaining = requiredInteractions - currentInteractionCount;
            if (remaining > 1)
            {
                return $"[E] Dùng sức cạy Cửa Bảo Trì ({remaining} lần nữa)";
            }
            return "[E] RÁN SỨC BẬT CỬA RA!";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isOpened || isOnCooldown) return;

            bool purgeActive = decompressionChamber != null && decompressionChamber.IsPurgeActive;
            if (!purgeActive)
            {
                Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Cửa bảo trì bị khóa điện tử. Không thể mở theo quy trình thông thường.", 2.5f);
                return;
            }

            currentInteractionCount++;

            // Phát âm thanh kim loại kêu rít
            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, metalCreakSfx, Sector7AudioSynthesizer.SoundType.MetalCreak, 0.8f);

            if (shakeCoroutine != null)
            {
                StopCoroutine(shakeCoroutine);
                shakeCoroutine = null;
                if (hatchPanel != null) hatchPanel.localRotation = initialPanelRotation;
            }

            if (currentInteractionCount >= requiredInteractions)
            {
                StartCoroutine(OpenHatchRoutine());
            }
            else
            {
                if (hatchPanel != null)
                {
                    shakeCoroutine = StartCoroutine(ShakeHatchPanel());
                }
                StartCoroutine(InteractionCooldownRoutine());
                Sector7HUD.Instance?.ShowSubtitle(
                    $"Bản lề đang lung lay! Cần thêm lực ({requiredInteractions - currentInteractionCount} lần nữa)!", 1.5f);
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }

        private IEnumerator InteractionCooldownRoutine()
        {
            isOnCooldown = true;
            yield return new WaitForSeconds(interactionCooldown);
            isOnCooldown = false;
        }

        private IEnumerator ShakeHatchPanel()
        {
            float elapsed = 0f;
            float shakeDuration = 0.25f;

            while (elapsed < shakeDuration)
            {
                elapsed += Time.deltaTime;
                float shakeAngle = Mathf.Sin(elapsed * 45f) * 4f * (1f - elapsed / shakeDuration);
                hatchPanel.localRotation = initialPanelRotation * Quaternion.Euler(0, 0, shakeAngle);
                yield return null;
            }
            hatchPanel.localRotation = initialPanelRotation;
            shakeCoroutine = null;
        }

        private void DisableHatchColliders()
        {
            if (hatchPanel != null)
            {
                foreach (var col in hatchPanel.GetComponentsInChildren<Collider>(true))
                {
                    if (!col.isTrigger) col.enabled = false;
                }
            }

            foreach (var col in GetComponents<Collider>())
            {
                if (!col.isTrigger) col.enabled = false;
            }
        }

        private IEnumerator OpenHatchRoutine()
        {
            isOpened = true;
            DisableHatchColliders();

            if (faultyLockLight != null)
            {
                faultyLockLight.enabled = false;
            }

            // Âm thanh nắp cửa bung ra
            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, hatchOpenSfx, Sector7AudioSynthesizer.SoundType.HatchBurst, 1.0f);

            if (dustBurstVfx != null) dustBurstVfx.Play();

            // Hoạt ảnh cửa mở quanh bản lề (hatchPanel hoặc hinge pivot)
            if (hatchPanel != null)
            {
                Quaternion startRot = hatchPanel.localRotation;
                Quaternion targetRot = initialPanelRotation * Quaternion.Euler(openRotation);
                float elapsed = 0f;

                while (elapsed < openDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0, 1, elapsed / openDuration);
                    hatchPanel.localRotation = Quaternion.Slerp(startRot, targetRot, t);
                    yield return null;
                }
                hatchPanel.localRotation = targetRot;
            }

            DisableHatchColliders();

            // Bật ánh sáng tự do từ hành lang
            if (escapeCorridorLight != null)
            {
                escapeCorridorLight.enabled = true;
                escapeCorridorLight.color = new Color(0.6f, 0.85f, 1f);
                escapeCorridorLight.intensity = 3f;
            }

            // Gió lùa
            Sector7AudioSynthesizer.PlayLoopOrSynth(audioSource, windRushSfx, Sector7AudioSynthesizer.SoundType.DoorSlide, 0.35f);

            // A.R.I.A nhận diện bất thường
            Sector7HUD.Instance?.ShowSubtitle(
                "[A.R.I.A]: Phát hiện vi phạm khí áp tại điểm truy cập bảo trì BT-07. Sự kiện này... không nằm trong dự liệu của giao thức.", 6.0f);

            Sector7HUD.Instance?.UpdateObjective("THOÁT QUA HÀNH LANG BẢO TRÌ — CHẠY RA BỀ MẶT!");
        }

        private IEnumerator FaultyLightFlicker()
        {
            while (!isOpened && faultyLockLight != null)
            {
                faultyLockLight.enabled = true;
                yield return new WaitForSeconds(Random.Range(0.1f, 0.35f));
                faultyLockLight.enabled = false;
                yield return new WaitForSeconds(Random.Range(0.4f, 1.5f));
            }
        }
    }
}

