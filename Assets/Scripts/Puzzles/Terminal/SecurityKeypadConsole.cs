using System;
using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;
using Sector7.UI;

namespace Sector7.Puzzles.Terminal
{
    /// <summary>
    /// Bàn phím số an ninh 3D nổi (Tactile 3D Keypad Console).
    /// Hỗ trợ cả phím bấm vật lý 3D trong thế giới (VR/Raycast) lẫn gõ bàn phím số (0-9, Enter, Backspace).
    /// </summary>
    public class SecurityKeypadConsole : MonoBehaviour, IInteractable
    {
        [Header("Mã mở khóa")]
        [SerializeField] private string targetCode = "7429";

        [Header("Hiển thị LED 4 số")]
        [SerializeField] private TextMesh displayReadout;
        [SerializeField] private Renderer statusLedRenderer;
        [SerializeField] private Material standbyMaterial;
        [SerializeField] private Material grantedMaterial;
        [SerializeField] private Material deniedMaterial;

        [Header("Âm thanh")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip keyClickClip;
        [SerializeField] private AudioClip successClip;
        [SerializeField] private AudioClip errorClip;

        private string currentInput = "";
        private bool isCodeAccepted = false;
        private bool isProcessing = false;

        public bool IsCodeAccepted => isCodeAccepted;
        public bool CanInteract => !isCodeAccepted && !isProcessing;

        public event Action OnCodeAccepted;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            if (displayReadout == null) displayReadout = GetComponentInChildren<TextMesh>();
            UpdateDisplay();
        }

        private void Update()
        {
            if (isCodeAccepted || isProcessing) return;

            // Nhập trực tiếp từ bàn phím khi lại gần
            for (int i = 0; i <= 9; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha0 + i) || Input.GetKeyDown(KeyCode.Keypad0 + i))
                {
                    PressKey(i.ToString());
                }
            }

            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                ClearInput();
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                SubmitCode();
            }
        }

        public void Setup(
            TextMesh readout,
            Renderer ledRenderer,
            Material standbyMat = null,
            Material grantedMat = null,
            Material deniedMat = null,
            AudioSource source = null)
        {
            if (readout != null) displayReadout = readout;
            if (ledRenderer != null) statusLedRenderer = ledRenderer;
            if (standbyMat != null) standbyMaterial = standbyMat;
            if (grantedMat != null) grantedMaterial = grantedMat;
            if (deniedMat != null) deniedMaterial = deniedMat;
            if (source != null) audioSource = source;

            UpdateDisplay();
        }

        public void PressKey(string digit)
        {
            if (isCodeAccepted || isProcessing) return;

            if (currentInput.Length < targetCode.Length)
            {
                currentInput += digit;
                Sector7AudioSynthesizer.PlayClipOrSynth(
                    audioSource,
                    keyClickClip,
                    Sector7AudioSynthesizer.SoundType.KeyClick,
                    0.7f);

                UpdateDisplay();

                if (currentInput.Length == targetCode.Length)
                {
                    SubmitCode();
                }
            }
        }

        public void ClearInput()
        {
            if (isCodeAccepted || isProcessing) return;
            currentInput = "";
            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                keyClickClip,
                Sector7AudioSynthesizer.SoundType.KeyClick,
                0.5f);
            UpdateDisplay();
        }

        public void SubmitCode()
        {
            if (isCodeAccepted || isProcessing) return;

            if (currentInput == targetCode)
            {
                StartCoroutine(SuccessRoutine());
            }
            else
            {
                StartCoroutine(DeniedRoutine());
            }
        }

        private IEnumerator SuccessRoutine()
        {
            isProcessing = true;
            isCodeAccepted = true;

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                successClip,
                Sector7AudioSynthesizer.SoundType.AccessGranted,
                1.0f);

            if (statusLedRenderer != null && grantedMaterial != null)
            {
                statusLedRenderer.sharedMaterial = grantedMaterial;
            }

            if (displayReadout != null)
            {
                displayReadout.text = "[ 7429 OK ]";
            }

            yield return new WaitForSeconds(0.6f);
            isProcessing = false;

            Sector7HUD.Instance?.ShowSubtitle("[KEYPAD]: Mã 7429 hợp lệ! Tra Thẻ Từ vào khe nhận tự động.", 3.5f);
            OnCodeAccepted?.Invoke();
        }

        private IEnumerator DeniedRoutine()
        {
            isProcessing = true;

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                errorClip,
                Sector7AudioSynthesizer.SoundType.AccessDenied,
                0.9f);

            if (statusLedRenderer != null && deniedMaterial != null)
            {
                statusLedRenderer.sharedMaterial = deniedMaterial;
            }

            if (displayReadout != null)
            {
                displayReadout.text = "[ ERR! ]";
            }

            yield return new WaitForSeconds(1.0f);

            currentInput = "";
            if (statusLedRenderer != null && standbyMaterial != null)
            {
                statusLedRenderer.sharedMaterial = standbyMaterial;
            }
            UpdateDisplay();
            isProcessing = false;
        }

        private void UpdateDisplay()
        {
            if (displayReadout == null) return;

            string formatted = "";
            for (int i = 0; i < targetCode.Length; i++)
            {
                formatted += (i < currentInput.Length) ? currentInput[i] + " " : "_ ";
            }
            displayReadout.text = $"[ {formatted.Trim()} ]";
        }

        public string GetPromptText()
        {
            if (isCodeAccepted) return "Bàn phím an ninh: MÃ 7429 ĐÃ XÁC NHẬN (Code Accepted)";
            return $"[0-9] Nhập mã PIN an ninh ({currentInput}_) (Tìm mã 7429 trong PDA)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isCodeAccepted) return;

            if (currentInput.Length < targetCode.Length)
            {
                // Tự động bấm số kế tiếp của 7429 nếu tương tác trực tiếp
                int nextIndex = currentInput.Length;
                PressKey(targetCode[nextIndex].ToString());
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
