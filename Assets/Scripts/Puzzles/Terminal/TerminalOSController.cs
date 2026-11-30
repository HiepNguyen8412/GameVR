using System;
using System.Collections;
using System.Text;
using UnityEngine;
using Sector7.Core;
using Sector7.Player;
using Sector7.UI;

namespace Sector7.Puzzles.Terminal
{
    /// <summary>
    /// Sector 7 Terminal Operating System v4.2.1 Controller.
    /// Re-engineers the computer terminal to AAA retro-futuristic standard (Alien: Isolation / Half-Life: Alyx).
    /// Features:
    /// 1. Real-time ASCII facility telemetry across all 5 zones (Cryo Lab, Power Station, Coolant Array, Security Post, Evac Chamber).
    /// 2. 4-Option Interactive Menu:
    ///    [1] Facility Telemetry
    ///    [2] Reactor Thermal Containment
    ///    [3] Quarantine Lockdown Override (requires 7429 code + keycard + thumbprint)
    ///    [4] Incident Logs
    /// 3. Dynamic typewriter animation with mechanical key clatter SFX and continuous 15kHz CRT flyback hum.
    /// 4. Blinking phosphor cursor and real-time live sensor jitter.
    /// </summary>
    public class TerminalOSController : MonoBehaviour
    {
        public enum OSMenuState
        {
            Booting,
            MainMenu,
            Telemetry,
            ReactorContainment,
            LockdownOverride,
            IncidentLogs,
            PlotTwistRevealed
        }

        [Header("Liên kết Hiển thị")]
        [SerializeField] private TextMesh screenTextMesh;
        [SerializeField] private Renderer screenRenderer;
        [SerializeField] private Material crtScreenMaterial;

        [Header("Âm thanh CRT & Bàn phím")]
        [SerializeField] private AudioSource sfxAudioSource;
        [SerializeField] private AudioSource crtHumAudioSource;
        [SerializeField] private AudioClip keyClickClip;
        [SerializeField] private AudioClip crtHumClip;
        [SerializeField] private AudioClip accessGrantedClip;
        [SerializeField] private AudioClip accessDeniedClip;

        [Header("Cấu hình Gõ chữ & Con trỏ")]
        [SerializeField] private float charsPerSecond = 140f;
        [SerializeField] private float cursorBlinkInterval = 0.38f;

        [Header("Trạng thái Hệ thống")]
        [SerializeField] private OSMenuState currentState = OSMenuState.MainMenu;

        private SecurityTerminal securityTerminal;
        private string activeFullText = "";
        private string displayedText = "";
        private Coroutine typingCoroutine;
        private bool isTyping = false;
        private bool cursorVisible = true;
        private float cursorTimer = 0f;
        private float telemetryJitterTimer = 0f;
        private float randomJitterValue = 0f;

        // Trạng thái nhập mã ghi đè tại menu 3
        private string overridePinBuffer = "";
        private const string CORRECT_PIN = "7429";

        public OSMenuState CurrentState => currentState;
        public bool IsTyping => isTyping;

        private void Awake()
        {
            securityTerminal = GetComponent<SecurityTerminal>();
            if (screenTextMesh == null) screenTextMesh = GetComponentInChildren<TextMesh>();
            if (screenRenderer == null) screenRenderer = GetComponent<Renderer>();

            SetupAudioSources();
        }

        private void Start()
        {
            StartCoroutine(BootSequenceRoutine());
        }

        public void Setup(TextMesh textMesh, Renderer renderer, Material crtMat = null)
        {
            if (textMesh != null) screenTextMesh = textMesh;
            if (renderer != null) screenRenderer = renderer;
            if (crtMat != null) crtScreenMaterial = crtMat;

            if (screenRenderer != null && crtScreenMaterial != null)
            {
                screenRenderer.sharedMaterial = crtScreenMaterial;
            }
        }

        private void SetupAudioSources()
        {
            if (sfxAudioSource == null)
            {
                sfxAudioSource = gameObject.AddComponent<AudioSource>();
                sfxAudioSource.spatialBlend = 1.0f;
                sfxAudioSource.minDistance = 0.5f;
                sfxAudioSource.maxDistance = 6.0f;
                sfxAudioSource.playOnAwake = false;
            }

            if (crtHumAudioSource == null)
            {
                var humChild = new GameObject("Terminal_CRT_Hum_Audio");
                humChild.transform.SetParent(transform, false);
                crtHumAudioSource = humChild.AddComponent<AudioSource>();
                crtHumAudioSource.spatialBlend = 1.0f;
                crtHumAudioSource.minDistance = 0.3f;
                crtHumAudioSource.maxDistance = 4.5f;
                crtHumAudioSource.loop = true;
                crtHumAudioSource.volume = 0.22f;
                crtHumAudioSource.playOnAwake = false;
            }

            StartCrtHum();
        }

        private void StartCrtHum()
        {
            if (crtHumAudioSource == null) return;
            if (crtHumClip != null)
            {
                crtHumAudioSource.clip = crtHumClip;
                crtHumAudioSource.Play();
            }
            else
            {
                AudioClip synthHum = Sector7AudioSynthesizer.GetOrCreateSynthClip(Sector7AudioSynthesizer.SoundType.CrtFlybackHum);
                if (synthHum != null)
                {
                    crtHumAudioSource.clip = synthHum;
                    crtHumAudioSource.Play();
                }
            }
        }

        private void Update()
        {
            UpdateCursor();
            UpdateTelemetryJitter();
            HandleDirectInput();
        }

        private void UpdateCursor()
        {
            cursorTimer += Time.deltaTime;
            if (cursorTimer >= cursorBlinkInterval)
            {
                cursorTimer = 0f;
                cursorVisible = !cursorVisible;
                RefreshTextMesh();
            }
        }

        private void UpdateTelemetryJitter()
        {
            telemetryJitterTimer += Time.deltaTime;
            if (telemetryJitterTimer >= 0.75f)
            {
                telemetryJitterTimer = 0f;
                randomJitterValue = (UnityEngine.Random.value * 2f - 1f) * 0.4f;

                // Cập nhật real-time telemetry khi đang ở các menu theo dõi
                if (!isTyping && (currentState == OSMenuState.MainMenu || currentState == OSMenuState.Telemetry || currentState == OSMenuState.ReactorContainment))
                {
                    activeFullText = BuildScreenContent(currentState);
                    displayedText = activeFullText;
                    RefreshTextMesh();
                }
            }
        }

        private void HandleDirectInput()
        {
            if (currentState == OSMenuState.Booting || currentState == OSMenuState.PlotTwistRevealed) return;

            // Phím số chuyển Menu [1], [2], [3], [4]
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
            {
                if (currentState == OSMenuState.LockdownOverride && overridePinBuffer.Length < 4)
                {
                    AppendOverrideDigit("1");
                }
                else
                {
                    SwitchMenu(OSMenuState.Telemetry);
                }
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
            {
                if (currentState == OSMenuState.LockdownOverride && overridePinBuffer.Length < 4)
                {
                    AppendOverrideDigit("2");
                }
                else
                {
                    SwitchMenu(OSMenuState.ReactorContainment);
                }
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
            {
                if (currentState == OSMenuState.LockdownOverride && overridePinBuffer.Length < 4)
                {
                    AppendOverrideDigit("3");
                }
                else
                {
                    SwitchMenu(OSMenuState.LockdownOverride);
                }
            }
            else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4))
            {
                if (currentState == OSMenuState.LockdownOverride && overridePinBuffer.Length < 4)
                {
                    AppendOverrideDigit("4");
                }
                else
                {
                    SwitchMenu(OSMenuState.IncidentLogs);
                }
            }
            else if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0))
            {
                if (currentState != OSMenuState.MainMenu)
                {
                    SwitchMenu(OSMenuState.MainMenu);
                }
            }
            else if (currentState == OSMenuState.LockdownOverride)
            {
                // Nhận các phím số còn lại cho Override PIN
                for (int i = 5; i <= 9; i++)
                {
                    if (Input.GetKeyDown(KeyCode.Alpha0 + i) || Input.GetKeyDown(KeyCode.Keypad0 + i))
                    {
                        AppendOverrideDigit(i.ToString());
                    }
                }

                if (Input.GetKeyDown(KeyCode.Backspace))
                {
                    if (overridePinBuffer.Length > 0)
                    {
                        overridePinBuffer = overridePinBuffer.Substring(0, overridePinBuffer.Length - 1);
                        PlayKeyClatter();
                        RefreshMenuContent();
                    }
                }

                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    SubmitOverrideCode();
                }
            }
        }

        public void SwitchMenu(OSMenuState targetState)
        {
            currentState = targetState;
            PlayKeyClatter();

            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            activeFullText = BuildScreenContent(currentState);
            typingCoroutine = StartCoroutine(TypewriterAnimationRoutine(activeFullText));
        }

        private void RefreshMenuContent()
        {
            activeFullText = BuildScreenContent(currentState);
            displayedText = activeFullText;
            RefreshTextMesh();
        }

        private IEnumerator BootSequenceRoutine()
        {
            currentState = OSMenuState.Booting;
            displayedText = "";

            string[] bootLines = new string[]
            {
                ">> SECTOR 7 BIOS v4.2.1-REL <<",
                "MEM TEST: 640 KB BASE OK // 16 MB EXTENDED OK",
                "LOADING CRYO BUS CONTROLLER ........ [OK]",
                "AUXILIARY GENERATOR COM LINK ....... [SYNCHRONIZED]",
                "AUTHENTICATING TERMINAL NODE #SEC-84-ALPHA ...",
                "SECTOR 7 OS LOADED. READY FOR OPERATOR."
            };

            for (int i = 0; i < bootLines.Length; i++)
            {
                displayedText += (i > 0 ? "\n" : "") + bootLines[i];
                RefreshTextMesh();
                PlayKeyClatter();
                yield return new WaitForSeconds(0.18f);
            }

            yield return new WaitForSeconds(0.4f);
            SwitchMenu(OSMenuState.MainMenu);
        }

        private IEnumerator TypewriterAnimationRoutine(string fullText)
        {
            isTyping = true;
            displayedText = "";
            int totalChars = fullText.Length;
            float delay = 1.0f / Mathf.Max(30f, charsPerSecond);

            for (int i = 0; i < totalChars; i++)
            {
                displayedText += fullText[i];
                if (i % 3 == 0 && fullText[i] != ' ' && fullText[i] != '\n')
                {
                    PlayKeyClatter(0.35f);
                }
                RefreshTextMesh();
                yield return new WaitForSeconds(delay);
            }

            isTyping = false;
            displayedText = fullText;
            RefreshTextMesh();
        }

        private void RefreshTextMesh()
        {
            if (screenTextMesh == null) return;
            string cursorStr = cursorVisible ? "_" : " ";
            screenTextMesh.text = displayedText + (isTyping ? "█" : cursorStr);
        }

        public void PlayKeyClatter(float volume = 0.5f)
        {
            if (sfxAudioSource == null) return;
            Sector7AudioSynthesizer.PlayClipOrSynth(sfxAudioSource, keyClickClip, Sector7AudioSynthesizer.SoundType.KeyClick, volume);
        }

        // ==========================================
        // ASCII UI TEMPLATES & TELEMETRY GENERATOR
        // ==========================================
        private string BuildScreenContent(OSMenuState state)
        {
            bool hasPower = Sector7GameManager.Instance != null && Sector7GameManager.Instance.IsPowerRestored;
            bool coreCooled = Sector7GameManager.Instance != null && Sector7GameManager.Instance.IsCoreCooled;
            bool isAuth = securityTerminal != null && securityTerminal.IsAccessGranted;

            StringBuilder sb = new StringBuilder();

            // Header chuẩn quân sự/khoa học retro
            sb.AppendLine("╔═════════════════════════════════════════════════════════════╗");
            sb.AppendLine("║ SECTOR 7 MAINFRAME OS v4.2.1 // NODE: SEC-84-ALPHA (ROOM 1)║");
            sb.AppendLine("╚═════════════════════════════════════════════════════════════╝");

            float volts = hasPower ? (480.0f + randomJitterValue) : 0.0f;
            float tempK = coreCooled ? (94.2f + randomJitterValue * 0.5f) : (420.5f + randomJitterValue * 2.0f);
            string powerStr = hasPower ? $"AUX GEN ({volts:F1}V NOMINAL)" : "OFFLINE (BATTERY BACKUP)";
            string coreStr = coreCooled ? $"CONTAINED ({tempK:F1}K)" : $"CRITICAL RUNAWAY ({tempK:F1}K)";

            sb.AppendLine($"PWR: {powerStr} | CORE: {coreStr}");
            sb.AppendLine("───────────────────────────────────────────────────────────────");

            switch (state)
            {
                case OSMenuState.MainMenu:
                    sb.AppendLine("                      >> MAIN DIRECTORY <<");
                    sb.AppendLine("  [1] FACILITY TELEMETRY          - 5 Zone Real-Time Sensors");
                    sb.AppendLine("  [2] REACTOR CONTAINMENT         - Thermal Core Confinement");
                    sb.AppendLine("  [3] QUARANTINE OVERRIDE         - Bulkhead Door Clearance");
                    sb.AppendLine("  [4] INCIDENT LOG ARCHIVE        - Substation Crisis Blackbox");
                    sb.AppendLine("───────────────────────────────────────────────────────────────");
                    sb.AppendLine("QUICK STATUS OVERVIEW:");
                    sb.AppendLine($"  • ZONE B POWER  : {(hasPower ? "[RESTORED]" : "[OFFLINE - REQUIRES FUSE & CELL]")}");
                    sb.AppendLine($"  • ZONE C COOLING: {(coreCooled ? "[STABILIZED]" : "[OVERHEAT - REQUIRES LASER ALIGN]")}");
                    sb.AppendLine($"  • ZONE D ACCESS : {(isAuth ? "[AUTHORIZED]" : "[LOCKED - REQUIRES OVERRIDE CODE 7429]")}");
                    sb.AppendLine("COMMAND: PRESS [1], [2], [3], OR [4] ON KEYBOARD");
                    break;

                case OSMenuState.Telemetry:
                    sb.AppendLine("                 >> REAL-TIME FACILITY TELEMETRY <<");
                    sb.AppendLine($"[Z-A] CRYO RESEARCH LAB ....... [ {(coreCooled ? "94.2K" : "385K")} ] FLOW: {(coreCooled ? "98.4 L/m" : "0.0 L/m")}");
                    sb.AppendLine($"[Z-B] POWER SUBSTATION ........ [ {volts:F1}V ] FUSE: {(hasPower ? "1000V OK" : "BLOWN")}");
                    sb.AppendLine($"[Z-C] COOLANT HEAT EXCHANGER .. [ {(coreCooled ? "85 PSI" : "420 PSI")} ] STEAM: {(coreCooled ? "ISOLATED" : "RUPTURED")}");
                    sb.AppendLine($"[Z-D] SECURITY COMMAND POST ... [ {(isAuth ? "UNLOCKED" : "LOCKED")} ] OVERRIDE: {(isAuth ? "CLEARED" : "PENDING")}");
                    sb.AppendLine($"[Z-E] EVACUATION DECOMP CHAMBER [ 0 PSI  ] ESCAPE HATCH: READY");
                    sb.AppendLine("───────────────────────────────────────────────────────────────");
                    sb.AppendLine("  PLASMA CONFINEMENT: [██████████████░░░░] 74.2% STABILITY");
                    sb.AppendLine("  RADIATION FIELD   : 0.04 mSv/h (BACKGROUND LEVEL)");
                    sb.AppendLine("COMMAND: PRESS [ESC] OR [0] FOR MAIN MENU");
                    break;

                case OSMenuState.ReactorContainment:
                    sb.AppendLine("             >> REACTOR CORE THERMAL CONTAINMENT <<");
                    sb.AppendLine("         ┌───────────────────────────────┐");
                    sb.AppendLine("         │     [ TOROIDAL COIL ARRAY ]   │");
                    sb.AppendLine($"         │ CORE TEMPERATURE : {tempK:F1} K   │");
                    sb.AppendLine("         │ MAGNETIC FLUX    : 4.85 TESLA │");
                    sb.AppendLine($"         │ COOLANT INLET    : {(coreCooled ? "NOMINAL  " : "STARVED  ")} │");
                    sb.AppendLine("         └───────────────────────────────┘");
                    sb.AppendLine(coreCooled
                        ? "STATUS: CRYOGENIC EQUILIBRIUM ACHIEVED. OVERHEAT VECTOR MITIGATED."
                        : "WARNING: THERMAL GRADIENT EXCEEDS CRITICAL OPERATIONAL TOLERANCE!");
                    sb.AppendLine("───────────────────────────────────────────────────────────────");
                    sb.AppendLine("COMMAND: PRESS [ESC] OR [0] FOR MAIN MENU");
                    break;

                case OSMenuState.LockdownOverride:
                    sb.AppendLine("         >> ZONE D QUARANTINE BULKHEAD OVERRIDE <<");
                    bool cardIn = KeycardItem.PlayerHasKeycard || (securityTerminal != null && isAuth);
                    sb.AppendLine($"[1] EMERGENCY PASSCODE : [ {(overridePinBuffer.PadRight(4, '_'))} ] {(overridePinBuffer == CORRECT_PIN ? "[VERIFIED]" : "[AWAITING]")}");
                    sb.AppendLine($"[2] LEAD TECH KEYCARD  : [ {(cardIn ? "INSERTED" : "REQUIRED")} ]");
                    sb.AppendLine($"[3] BIOMETRIC SCANNER  : [ {(isAuth ? "VERIFIED" : "READY")} ]");
                    sb.AppendLine("───────────────────────────────────────────────────────────────");
                    if (isAuth)
                    {
                        sb.AppendLine("STATUS: ACCESS GRANTED. QUARANTINE BULKHEAD LOCKS WITHDRAWN.");
                    }
                    else
                    {
                        sb.AppendLine("HINT: CODE PINNED TO CRT VISOR BEZEL // USE [0-9] OR 3D KEYPAD");
                        sb.AppendLine("INPUT: [0-9] GÕ MÃ | [BACKSPACE] XÓA | [ENTER] XÁC NHẬN | [ESC] MENU");
                    }
                    break;

                case OSMenuState.IncidentLogs:
                    sb.AppendLine("                 >> CLASSIFIED INCIDENT LOGS <<");
                    sb.AppendLine("• LOG #084-A [02:14:09]: Coolant line C-4 ruptured. Primary telemetry cut.");
                    sb.AppendLine("• LOG #084-B [02:18:33]: Automated quarantine ordered by Central Oversight.");
                    sb.AppendLine("• LOG #084-C [02:22:15]: DIRECTIVE 84-K: Lead technician scapegoat protocol");
                    sb.AppendLine("                         staged. Emergency override code 7429 pinned.");
                    sb.AppendLine("• LOG #084-D [02:26:50]: Generator tripped offline. Battery backup engaged.");
                    sb.AppendLine("───────────────────────────────────────────────────────────────");
                    sb.AppendLine("COMMAND: PRESS [ESC] OR [0] FOR MAIN MENU");
                    break;

                case OSMenuState.PlotTwistRevealed:
                    sb.AppendLine("         === BÁO CÁO ĐIỀU TRA MẬT: SECTOR 7 ===");
                    sb.AppendLine("THỜI GIAN LẬP: 02:00 TRƯỚC SỰ CỐ");
                    sb.AppendLine("ĐỐI TƯỢNG QUY TRÁCH NHIỆM: KỸ THUẬT VIÊN TRƯỞNG (84-K)");
                    sb.AppendLine("KẾT LUẬN: ĐÃ ĐIỀN SẴN HỒ SƠ PHÁ HOẠI CỐ Ý.");
                    sb.AppendLine("GHI CHÚ BAN QUẢN LÝ: GIỮ ĐỐI TƯỢNG TRONG PHÒNG CÁCH LY");
                    sb.AppendLine("ĐỂ ĐỔ LỖI PHÁP LÝ TOÀN PHẦN VỀ MỌI THIỆT HẠI.");
                    break;
            }

            return sb.ToString();
        }

        public void AppendOverrideDigit(string digit)
        {
            if (overridePinBuffer.Length >= 4) return;
            overridePinBuffer += digit;
            PlayKeyClatter();
            RefreshMenuContent();

            if (securityTerminal != null)
            {
                securityTerminal.AppendDigit(digit);
            }

            if (overridePinBuffer.Length == 4)
            {
                SubmitOverrideCode();
            }
        }

        public void SubmitOverrideCode()
        {
            if (overridePinBuffer == CORRECT_PIN)
            {
                Sector7AudioSynthesizer.PlayClipOrSynth(sfxAudioSource, accessGrantedClip, Sector7AudioSynthesizer.SoundType.AccessGranted);
                if (securityTerminal != null)
                {
                    securityTerminal.SubmitPin();
                }
            }
            else
            {
                Sector7AudioSynthesizer.PlayClipOrSynth(sfxAudioSource, accessDeniedClip, Sector7AudioSynthesizer.SoundType.AccessDenied);
                StartCoroutine(FlashDeniedRoutine());
            }
        }

        private IEnumerator FlashDeniedRoutine()
        {
            string old = overridePinBuffer;
            overridePinBuffer = "ERR!";
            RefreshMenuContent();
            yield return new WaitForSeconds(0.8f);
            overridePinBuffer = "";
            RefreshMenuContent();
        }

        public void NotifyAccessGranted(string twistText)
        {
            currentState = OSMenuState.PlotTwistRevealed;
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            typingCoroutine = StartCoroutine(TypewriterAnimationRoutine(BuildScreenContent(OSMenuState.PlotTwistRevealed)));
        }
    }
}
