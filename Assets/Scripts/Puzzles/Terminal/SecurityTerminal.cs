using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;
using Sector7.Player;
using Sector7.UI;

namespace Sector7.Puzzles.Terminal
{
    /// <summary>
    /// Máy tính Terminal An Ninh Trung Tâm (Security Mainframe Terminal).
    /// Tiếp nhận thẻ từ, bàn phím nhập mã PIN trực tiếp từ bàn phím (0-9) hoặc Numpad,
    /// và hiển thị tài liệu mật hé lộ Plot Twist đổ tội cho người chơi.
    /// Sử dụng TextMesh tích hợp sẵn của Unity (không phụ thuộc bất kỳ package ngoài nào).
    /// </summary>
    public class SecurityTerminal : MonoBehaviour, IInteractable
    {
        [Header("Mã số giải cứu")]
        [SerializeField] private string correctPin = "7429";

        [Header("Liên kết thiết bị ngoại vi xúc giác")]
        [SerializeField] private SecurityKeypadConsole keypadConsole;
        [SerializeField] private MotorizedKeycardSlot motorizedSlot;
        [SerializeField] private ThumbprintScanner thumbprintScanner;
        [SerializeField] private TerminalOSController terminalOS;

        [Header("Hiển thị màn hình 3D (World Space TextMesh)")]
        [SerializeField] private TextMesh screenText;
        [SerializeField] private Renderer terminalScreenRenderer;
        [SerializeField] private Material screenOffMaterial;
        [SerializeField] private Material screenLockedMaterial;
        [SerializeField] private Material screenSuccessMaterial;

        [Header("Âm thanh Terminal")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip keyClickSfx;
        [SerializeField] private AudioClip accessGrantedSfx;
        [SerializeField] private AudioClip accessDeniedSfx;
        [SerializeField] private AudioClip twistDocumentPrintSfx;

        private string currentInput = "";
        private bool isKeycardInserted = false;
        private bool isAccessGranted = false;
        private bool isWaitingForPinInput = false;
        private bool isProcessingSubmit = false;
        private FirstPersonController playerController;
        private Material lastAppliedScreenMaterial;
        private string lastScreenText;

        public bool IsAccessGranted => isAccessGranted;
        public bool CanInteract => !isAccessGranted;

        private void Awake()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            if (screenText == null) screenText = GetComponentInChildren<TextMesh>();
            if (terminalScreenRenderer == null) terminalScreenRenderer = GetComponent<Renderer>();
            if (terminalOS == null) terminalOS = GetComponent<TerminalOSController>();

            UpdateScreenDisplay(true);
        }

        private void OnDisable()
        {
            if (isWaitingForPinInput)
            {
                CloseKeypadUI();
            }
        }

        public void SetupReferences(
            TextMesh screenTextMesh,
            Renderer screenRenderer,
            Material offMaterial = null,
            Material lockedMaterial = null,
            Material successMaterial = null,
            AudioSource source = null,
            TerminalOSController os = null)
        {
            if (screenTextMesh != null) screenText = screenTextMesh;
            if (screenRenderer != null) terminalScreenRenderer = screenRenderer;
            if (offMaterial != null) screenOffMaterial = offMaterial;
            if (lockedMaterial != null) screenLockedMaterial = lockedMaterial;
            if (successMaterial != null) screenSuccessMaterial = successMaterial;
            if (source != null) audioSource = source;
            if (os != null) terminalOS = os;

            UpdateScreenDisplay(true);
        }

        public void LinkTactilePeripherals(
            SecurityKeypadConsole keypad,
            MotorizedKeycardSlot slot,
            ThumbprintScanner scanner)
        {
            this.keypadConsole = keypad;
            this.motorizedSlot = slot;
            this.thumbprintScanner = scanner;

            if (keypad != null)
            {
                keypad.OnCodeAccepted += () => {
                    currentInput = correctPin;
                    UpdateScreenDisplay();
                };
            }
            if (slot != null)
            {
                slot.OnCardInserted += () => {
                    isKeycardInserted = true;
                    UpdateScreenDisplay();
                };
            }
            if (scanner != null)
            {
                scanner.OnThumbprintVerified += () => {
                    if (!isAccessGranted)
                    {
                        StartCoroutine(AccessGrantedRoutine());
                    }
                };
            }
        }

        private void Update()
        {
            if (isAccessGranted)
            {
                ApplyScreenMaterial(screenSuccessMaterial);
                return;
            }

            UpdateScreenDisplay();

            // Nếu đang trong chế độ nhập mã, cho phép người chơi gõ trực tiếp số trên bàn phím/numpad!
            if (isWaitingForPinInput)
            {
                HandleDirectKeyboardInput();
            }
        }

        private void HandleDirectKeyboardInput()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseKeypadUI();
                return;
            }

            if (isAccessGranted || isProcessingSubmit) return;

            for (int i = 0; i <= 9; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha0 + i) || Input.GetKeyDown(KeyCode.Keypad0 + i))
                {
                    AppendDigit(i.ToString());
                    if (isAccessGranted || isProcessingSubmit) return;
                }
            }

            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                ClearInput();
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                SubmitPin();
            }
        }

        private string GetActivePinPromptText()
        {
            return "[0-9] Nhập PIN 3 số (tự gửi hoặc ENTER) | [BACKSPACE] Xóa | [ESC] Thoát";
        }

        public string GetPromptText()
        {
            bool hasPower = Sector7GameManager.Instance != null && Sector7GameManager.Instance.IsPowerRestored;
            if (!hasPower) return "Terminal an ninh (Mất điện - Cần khôi phục nguồn)";

            bool coreCooled = Sector7GameManager.Instance != null && Sector7GameManager.Instance.IsCoreCooled;
            if (!coreCooled) return "Terminal an ninh (Cảnh báo: Lõi chưa ổn định nhiệt)";

            if (!isKeycardInserted)
            {
                return KeycardItem.PlayerHasKeycard
                    ? "[E] Quẹt Thẻ Từ Kỹ Thuật Viên Trưởng"
                    : "Terminal an ninh (Yêu cầu Thẻ Từ Kỹ Thuật Viên)";
            }

            return isWaitingForPinInput
                ? GetActivePinPromptText()
                : "[E] Nhập Mã Ghi Đè An Ninh";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isAccessGranted) return;

            bool hasPower = Sector7GameManager.Instance != null && Sector7GameManager.Instance.IsPowerRestored;
            if (!hasPower)
            {
                Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Nguồn điện chưa kết nối. Khởi động máy phát phụ trước.", 3.0f);
                Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, accessDeniedSfx, Sector7AudioSynthesizer.SoundType.AccessDenied);
                return;
            }

            bool coreCooled = Sector7GameManager.Instance != null && Sector7GameManager.Instance.IsCoreCooled;
            if (!coreCooled)
            {
                Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Lõi năng lượng đang quá nhiệt. Phải kích hoạt làm mát quang học trước khi xác thực.", 3.5f);
                Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, accessDeniedSfx, Sector7AudioSynthesizer.SoundType.AccessDenied);
                return;
            }

            if (!isKeycardInserted)
            {
                if (KeycardItem.PlayerHasKeycard)
                {
                    isKeycardInserted = true;
                    Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, accessGrantedSfx, Sector7AudioSynthesizer.SoundType.AccessGranted);
                    Sector7HUD.Instance?.ShowSubtitle("[TERMINAL]: Đã nhận thẻ từ. Hãy gõ mã PIN 3 số trên bàn phím (tự xác nhận hoặc nhấn Enter).", 4.5f);
                    OpenKeypadUI(interactor);
                }
                else
                {
                    Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, accessDeniedSfx, Sector7AudioSynthesizer.SoundType.AccessDenied);
                    Sector7HUD.Instance?.ShowSubtitle("[TERMINAL]: Yêu cầu thẻ từ cá nhân của Kỹ thuật viên trưởng ca trực (tìm trên bàn/gần đó).", 3.5f);
                }
                return;
            }

            OpenKeypadUI(interactor);
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }

        private void OpenKeypadUI(PlayerInteractor interactor)
        {
            if (isAccessGranted) return;

            isWaitingForPinInput = true;

            if (interactor != null)
            {
                playerController = interactor.GetComponentInParent<FirstPersonController>();
            }
            if (playerController == null)
            {
                playerController = FindAnyObjectByType<FirstPersonController>();
            }

            if (playerController != null)
            {
                playerController.SetInputLocked(true);
            }

            Sector7HUD.Instance?.SetPromptText(GetActivePinPromptText());
        }

        public void CloseKeypadUI()
        {
            isWaitingForPinInput = false;

            if (playerController != null)
            {
                playerController.SetInputLocked(false);
            }

            Sector7HUD.Instance?.ClearPrompt();
        }

        public void AppendDigit(string digit)
        {
            if (isAccessGranted || isProcessingSubmit) return;
            if (string.IsNullOrEmpty(digit) || currentInput.Length >= 6) return;

            currentInput += digit;
            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, keyClickSfx, Sector7AudioSynthesizer.SoundType.KeyClick, 0.6f);
            UpdateScreenDisplay();

            if (!string.IsNullOrEmpty(correctPin) && currentInput.Length == correctPin.Length)
            {
                SubmitPin();
            }
        }

        public void ClearInput()
        {
            if (isAccessGranted || isProcessingSubmit) return;

            currentInput = "";
            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, keyClickSfx, Sector7AudioSynthesizer.SoundType.KeyClick, 0.4f);
            UpdateScreenDisplay();
        }

        public void SubmitPin()
        {
            if (isAccessGranted || isProcessingSubmit) return;
            if (string.IsNullOrEmpty(currentInput)) return;

            if (currentInput == correctPin)
            {
                StartCoroutine(AccessGrantedRoutine());
            }
            else
            {
                StartCoroutine(AccessDeniedRoutine());
            }
        }

        private IEnumerator AccessGrantedRoutine()
        {
            isAccessGranted = true;
            isProcessingSubmit = true;
            isWaitingForPinInput = false;
            CloseKeypadUI();

            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, accessGrantedSfx, Sector7AudioSynthesizer.SoundType.AccessGranted);

            ApplyScreenMaterial(screenSuccessMaterial, true);

            // Hiển thị tài liệu Plot Twist trên màn hình
            if (screenText != null)
            {
                string twistText =
                    "=== BÁO CÁO ĐIỀU TRA MẬT: SECTOR 7 ===\n" +
                    "THỜI GIAN LẬP: 02:00 TRƯỚC SỰ CỐ\n" +
                    "ĐỐI TƯỢNG QUY TRÁCH NHIỆM: KỸ THUẬT VIÊN TRƯỞNG (84-K)\n" +
                    "KẾT LUẬN: ĐÃ ĐIỀN SẴN HỒ SƠ PHÁ HOẠI CỐ Ý.\n" +
                    "GHI CHÚ BAN QUẢN LÝ: GIỮ ĐỐI TƯỢNG TRONG PHÒNG CÁCH LY\nĐỂ ĐỔ LỖI PHÁP LÝ TOÀN PHẦN.";
                screenText.text = twistText;
                lastScreenText = twistText;
                terminalOS?.NotifyAccessGranted(twistText);
            }

            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, twistDocumentPrintSfx, Sector7AudioSynthesizer.SoundType.RadioChime);

            yield return new WaitForSeconds(1.0f);

            // Báo Game Manager mở chốt cuối
            Sector7GameManager.Instance?.NotifyPersonnelAuthenticated();
        }

        private IEnumerator AccessDeniedRoutine()
        {
            isProcessingSubmit = true;
            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, accessDeniedSfx, Sector7AudioSynthesizer.SoundType.AccessDenied);

            currentInput = "MÃ SAI!";
            UpdateScreenDisplay();

            yield return new WaitForSeconds(1.0f);
            currentInput = "";
            isProcessingSubmit = false;
            UpdateScreenDisplay();
        }

        private void ApplyScreenMaterial(Material targetMat, bool force = false)
        {
            if (terminalScreenRenderer == null || targetMat == null) return;
            if (force || lastAppliedScreenMaterial != targetMat)
            {
                terminalScreenRenderer.material = targetMat;
                lastAppliedScreenMaterial = targetMat;
            }
        }

        private void UpdateScreenDisplay(bool forceMaterialUpdate = false)
        {
            bool hasPower = Sector7GameManager.Instance != null && Sector7GameManager.Instance.IsPowerRestored;
            bool coreCooled = Sector7GameManager.Instance != null && Sector7GameManager.Instance.IsCoreCooled;

            Material desiredMat = !hasPower
                ? screenOffMaterial
                : (isAccessGranted ? screenSuccessMaterial : screenLockedMaterial);
            ApplyScreenMaterial(desiredMat, forceMaterialUpdate);

            if (screenText == null || isAccessGranted || terminalOS != null) return;

            string nextText;
            if (!hasPower)
            {
                nextText = "[ MẤT NGUỒN ĐIỆN PHỤ ]\nHãy cắm Pin vào máy phát điện.";
            }
            else if (!coreCooled)
            {
                nextText = "[ LÕI QUÁ NHIỆT - 420K ]\nHãy xoay gương làm mát quang học.";
            }
            else if (!isKeycardInserted)
            {
                nextText = "[ CHỜ THẺ TỪ ĐỊNH DANH ]\nQuẹt thẻ từ Kỹ thuật viên trưởng.";
            }
            else
            {
                nextText = $"[ NHẬP PIN GHI ĐÈ ]\nGợi ý: DELTA-???\nPIN: {currentInput}_";
            }

            if (lastScreenText != nextText)
            {
                screenText.text = nextText;
                lastScreenText = nextText;
            }
        }
    }
}
