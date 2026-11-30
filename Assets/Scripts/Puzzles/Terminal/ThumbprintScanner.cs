using System;
using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;
using Sector7.UI;

namespace Sector7.Puzzles.Terminal
{
    /// <summary>
    /// Máy quét dấu vân tay sinh trắc học quang học (Optical Biometric Thumbprint Scanner).
    /// Quét laser xác nhận danh tính kỹ thuật viên trưởng để mở khóa vách ngăn cách ly (Quarantine Bulkhead).
    /// </summary>
    public class ThumbprintScanner : MonoBehaviour, IInteractable
    {
        [Header("Bộ phận quét quang học")]
        [SerializeField] private Transform scanLaserLine;
        [SerializeField] private Renderer glassPadRenderer;
        [SerializeField] private Light scannerGlowLight;
        [SerializeField] private Material idleMaterial;
        [SerializeField] private Material scanningMaterial;
        [SerializeField] private Material verifiedMaterial;

        [Header("Âm thanh")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip scanSound;
        [SerializeField] private AudioClip verifiedSound;

        [Header("Yêu cầu tiền đề")]
        [SerializeField] private SecurityKeypadConsole keypadConsole;
        [SerializeField] private MotorizedKeycardSlot keycardSlot;

        private bool isScanning = false;
        private bool isVerified = false;

        public bool IsVerified => isVerified;
        public bool CanInteract => !isVerified && !isScanning;

        public event Action OnThumbprintVerified;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            if (scanLaserLine != null) scanLaserLine.gameObject.SetActive(false);

            UpdateVisuals();
        }

        public void Setup(
            Transform laserLine,
            Renderer padRenderer,
            Light glowLight = null,
            Material idleMat = null,
            Material scanMat = null,
            Material verifyMat = null,
            AudioSource source = null,
            SecurityKeypadConsole keypad = null,
            MotorizedKeycardSlot slot = null)
        {
            if (laserLine != null) scanLaserLine = laserLine;
            if (padRenderer != null) glassPadRenderer = padRenderer;
            if (glowLight != null) scannerGlowLight = glowLight;
            if (idleMat != null) idleMaterial = idleMat;
            if (scanMat != null) scanningMaterial = scanMat;
            if (verifyMat != null) verifiedMaterial = verifyMat;
            if (source != null) audioSource = source;
            if (keypad != null) keypadConsole = keypad;
            if (slot != null) keycardSlot = slot;

            UpdateVisuals();
        }

        public string GetPromptText()
        {
            if (isVerified) return "Máy quét sinh trắc học: DANH TÍNH ĐÃ XÁC NHẬN (Identity Verified)";

            if (keypadConsole != null && !keypadConsole.IsCodeAccepted)
            {
                return "Máy quét sinh trắc học [Yêu cầu nhập mã 7429 trên Keypad trước]";
            }

            if (keycardSlot != null && !keycardSlot.IsCardInserted)
            {
                return "Máy quét sinh trắc học [Yêu cầu tra Thẻ Từ vào khe trước]";
            }

            return "[E] Đặt ngón tay quét dấu vân tay (Scan Thumbprint)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isVerified || isScanning) return;

            if (keypadConsole != null && !keypadConsole.IsCodeAccepted)
            {
                Sector7AudioSynthesizer.PlayClipOrSynth(
                    audioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.AccessDenied,
                    0.7f);
                Sector7HUD.Instance?.ShowSubtitle("[TERMINAL]: Yêu cầu nhập mã 7429 trên bàn phím trước.", 3.0f);
                return;
            }

            if (keycardSlot != null && !keycardSlot.IsCardInserted)
            {
                Sector7AudioSynthesizer.PlayClipOrSynth(
                    audioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.AccessDenied,
                    0.7f);
                Sector7HUD.Instance?.ShowSubtitle("[TERMINAL]: Yêu cầu tra Thẻ Từ vào khe nhận trước khi quét sinh trắc học.", 3.0f);
                return;
            }

            StartCoroutine(ScanThumbprintRoutine());
        }

        private IEnumerator ScanThumbprintRoutine()
        {
            isScanning = true;

            if (glassPadRenderer != null && scanningMaterial != null)
            {
                glassPadRenderer.sharedMaterial = scanningMaterial;
            }

            if (scannerGlowLight != null)
            {
                scannerGlowLight.color = Color.green;
                scannerGlowLight.intensity = 2.5f;
            }

            if (scanLaserLine != null)
            {
                scanLaserLine.gameObject.SetActive(true);
            }

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                scanSound,
                Sector7AudioSynthesizer.SoundType.BiometricScan,
                0.9f);

            // Quét tia laser qua lại 2 lần
            float duration = 1.0f;
            float elapsed = 0f;
            Vector3 topPos = new Vector3(0f, 0.02f, 0.05f);
            Vector3 botPos = new Vector3(0f, 0.02f, -0.05f);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float pingPong = Mathf.PingPong(elapsed * 2.5f, 1f);
                if (scanLaserLine != null)
                {
                    scanLaserLine.localPosition = Vector3.Lerp(botPos, topPos, pingPong);
                }
                yield return null;
            }

            if (scanLaserLine != null)
            {
                scanLaserLine.gameObject.SetActive(false);
            }

            isScanning = false;
            isVerified = true;
            UpdateVisuals();

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                verifiedSound,
                Sector7AudioSynthesizer.SoundType.AccessGranted,
                1.0f);

            Sector7HUD.Instance?.ShowSubtitle("[TERMINAL]: XÁC NHẬN DANH TÍNH: KỸ THUẬT VIÊN TRƯỞNG 84-K. MỞ KHÓA VÁCH NGĂN!", 4.0f);

            OnThumbprintVerified?.Invoke();
        }

        private void UpdateVisuals()
        {
            if (glassPadRenderer != null)
            {
                Material m = isVerified ? verifiedMaterial : idleMaterial;
                if (m != null) glassPadRenderer.sharedMaterial = m;
            }

            if (scannerGlowLight != null)
            {
                scannerGlowLight.color = isVerified ? Color.green : new Color(0.2f, 0.6f, 1f);
                scannerGlowLight.intensity = isVerified ? 2.0f : 0.8f;
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
