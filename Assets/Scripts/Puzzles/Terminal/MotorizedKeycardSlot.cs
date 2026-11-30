using System;
using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;
using Sector7.UI;

namespace Sector7.Puzzles.Terminal
{
    /// <summary>
    /// Khe cắm thẻ từ tự động kéo vào (Motorized Keycard Insertion Slot).
    /// Khi tra thẻ, động cơ servo sẽ tự động hút thẻ từ vào bên trong và kích hoạt đầu đọc từ tính.
    /// </summary>
    public class MotorizedKeycardSlot : MonoBehaviour, IInteractable
    {
        [Header("Bộ phận kéo thẻ")]
        [SerializeField] private Transform insertedKeycardMesh;
        [SerializeField] private Vector3 cardEjectedPos = new Vector3(0f, 0f, 0.08f);
        [SerializeField] private Vector3 cardSlottedPos = Vector3.zero;
        [SerializeField] private float slotDuration = 0.45f;

        [Header("Chỉ báo trạng thái")]
        [SerializeField] private Renderer slotLedRenderer;
        [SerializeField] private Material waitingMaterial;
        [SerializeField] private Material acceptedMaterial;
        [SerializeField] private Light slotLight;

        [Header("Âm thanh")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip insertClip;

        private bool isCardInserted = false;
        private bool isAnimating = false;

        public bool IsCardInserted => isCardInserted;
        public bool CanInteract => !isCardInserted && !isAnimating;

        public event Action OnCardInserted;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

            if (insertedKeycardMesh != null)
            {
                insertedKeycardMesh.gameObject.SetActive(false);
            }

            UpdateVisuals();
        }

        public void Setup(
            Transform cardMesh,
            Renderer ledRenderer = null,
            Material waitingMat = null,
            Material acceptedMat = null,
            Light light = null,
            AudioSource source = null)
        {
            if (cardMesh != null) insertedKeycardMesh = cardMesh;
            if (ledRenderer != null) slotLedRenderer = ledRenderer;
            if (waitingMat != null) waitingMaterial = waitingMat;
            if (acceptedMat != null) acceptedMaterial = acceptedMat;
            if (light != null) slotLight = light;
            if (source != null) audioSource = source;

            UpdateVisuals();
        }

        public string GetPromptText()
        {
            if (isCardInserted) return "Khe thẻ từ: ĐÃ TIẾP NHẬN THẺ (Card Accepted)";

            return KeycardItem.PlayerHasKeycard
                ? "[E] Tra Thẻ Từ Kỹ Thuật Viên vào khe tự động (Insert Keycard)"
                : "Khe đọc thẻ từ [Yêu cầu Thẻ Từ Kỹ Thuật Viên Trưởng]";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isCardInserted || isAnimating) return;

            if (!KeycardItem.PlayerHasKeycard)
            {
                Sector7AudioSynthesizer.PlayClipOrSynth(
                    audioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.AccessDenied,
                    0.7f);

                Sector7HUD.Instance?.ShowSubtitle("[TERMINAL]: Yêu cầu Thẻ Từ Kỹ Thuật Viên Trưởng (tìm trên bàn làm việc).", 3.0f);
                return;
            }

            StartCoroutine(FeedCardRoutine());
        }

        private IEnumerator FeedCardRoutine()
        {
            isAnimating = true;

            if (insertedKeycardMesh != null)
            {
                insertedKeycardMesh.gameObject.SetActive(true);
                insertedKeycardMesh.localPosition = cardEjectedPos;
            }

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                insertClip,
                Sector7AudioSynthesizer.SoundType.PneumaticHiss,
                0.8f);

            float elapsed = 0f;
            while (elapsed < slotDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / slotDuration);
                if (insertedKeycardMesh != null)
                {
                    insertedKeycardMesh.localPosition = Vector3.Lerp(cardEjectedPos, cardSlottedPos, t);
                }
                yield return null;
            }

            if (insertedKeycardMesh != null)
            {
                insertedKeycardMesh.localPosition = cardSlottedPos;
            }

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                null,
                Sector7AudioSynthesizer.SoundType.BoltUnlock,
                0.9f);

            isCardInserted = true;
            isAnimating = false;
            UpdateVisuals();

            Sector7HUD.Instance?.ShowSubtitle("[TERMINAL]: Đã nhận diện thẻ từ! Bước tiếp theo: Quét vân tay sinh trắc học.", 3.5f);
            OnCardInserted?.Invoke();
        }

        private void UpdateVisuals()
        {
            if (slotLedRenderer != null)
            {
                Material m = isCardInserted ? acceptedMaterial : waitingMaterial;
                if (m != null) slotLedRenderer.sharedMaterial = m;
            }

            if (slotLight != null)
            {
                slotLight.color = isCardInserted ? Color.cyan : new Color(1f, 0.6f, 0.1f);
                slotLight.intensity = isCardInserted ? 1.8f : 0.6f;
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
