using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Sector7.Core;

namespace Sector7.UI
{
    /// <summary>
    /// Giao diện người dùng toàn diện của Sector 7 (HUD, Subtitles, Game Over & Victory Screens).
    /// Sử dụng hệ thống GUI tích hợp sẵn của Unity (không phụ thuộc bất kỳ package hay UI canvas ngoài nào).
    /// Hoạt động 100% ngay khi bấm Play!
    /// 
    /// Các phím tắt tiện ích:
    /// - [H]: Bật / tắt bảng gợi ý nhiệm vụ (Technician Guide).
    /// - [R]: Khởi động lại màn chơi bất kỳ lúc nào.
    /// </summary>
    public class Sector7HUD : MonoBehaviour
    {
        public static Sector7HUD Instance { get; private set; }

        private string currentPrompt = "";
        private string currentObjective = "Khôi phục nguồn điện phụ để cấp nguồn cho hệ thống.";
        private string currentSubtitle = "";
        private float subtitleTimer = 0f;

        private bool isEndScreenVisible = false;
        private string endScreenTitle = "";
        private string endScreenBody = "";
        private Color endScreenColor = Color.white;

        private bool isHintGuideVisible = false;

        private GUIStyle promptStyle;
        private GUIStyle objectiveStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle boxStyle;
        private GUIStyle endTitleStyle;
        private GUIStyle endBodyStyle;
        private GUIStyle endRestartPromptStyle;
        private GUIStyle hintHeaderStyle;
        private GUIStyle hintContentStyle;
        private GUIStyle purgeBannerTitleStyle;
        private GUIStyle purgeBannerTimerStyle;

        private Texture2D darkBgTexture;
        private Texture2D crosshairTexture;
        private DecompressionChamber decompressionChamber;
        private float chamberLookupTimer = 0f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            CreateTextures();
            decompressionChamber = FindAnyObjectByType<DecompressionChamber>();
        }

        public void SetupReferences(DecompressionChamber chamber)
        {
            if (chamber != null) decompressionChamber = chamber;
        }

        private void CreateTextures()
        {
            darkBgTexture = new Texture2D(1, 1);
            darkBgTexture.SetPixel(0, 0, new Color(0.04f, 0.06f, 0.1f, 0.85f));
            darkBgTexture.Apply();

            crosshairTexture = new Texture2D(1, 1);
            crosshairTexture.SetPixel(0, 0, new Color(0f, 1f, 1f, 0.75f));
            crosshairTexture.Apply();
        }

        private void Update()
        {
            if (decompressionChamber == null)
            {
                chamberLookupTimer -= Time.unscaledDeltaTime;
                if (chamberLookupTimer <= 0f)
                {
                    chamberLookupTimer = 0.5f;
                    decompressionChamber = FindAnyObjectByType<DecompressionChamber>();
                }
            }

            // Đếm ngược thời gian hiển thị phụ đề
            if (subtitleTimer > 0f)
            {
                subtitleTimer -= Time.deltaTime;
                if (subtitleTimer <= 0f)
                {
                    currentSubtitle = "";
                }
            }

            // Phím R: Chơi lại (reset TimeScale và con trỏ sạch sẽ)
            if (Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }

            // Phím H: Mở sổ tay gợi ý
            if (Input.GetKeyDown(KeyCode.H) && !isEndScreenVisible)
            {
                ToggleHintGuide();
            }
        }

        public void SetPromptText(string text)
        {
            currentPrompt = text;
        }

        public void ClearPrompt()
        {
            currentPrompt = "";
        }

        public void UpdateObjective(string objective)
        {
            currentObjective = objective;
        }

        public void ShowSubtitle(string text, float duration)
        {
            currentSubtitle = text;
            subtitleTimer = duration;
        }

        public void ShowGameOverScreen(string message)
        {
            isEndScreenVisible = true;
            isHintGuideVisible = false;
            endScreenTitle = "GIAO THỨC THANH TRỪNG HOÀN TẤT";
            endScreenBody = message;
            endScreenColor = new Color(1f, 0.2f, 0.2f);
        }

        public void ShowVictoryScreen(string narrative)
        {
            isEndScreenVisible = true;
            isHintGuideVisible = false;
            endScreenTitle = "THOÁT HIỂM THÀNH CÔNG";
            endScreenBody = narrative;
            endScreenColor = new Color(0.1f, 1f, 0.6f);
        }

        public void ToggleHintGuide()
        {
            isHintGuideVisible = !isHintGuideVisible;
        }

        private void InitStyles()
        {
            if (boxStyle != null) return;

            boxStyle = new GUIStyle(GUI.skin.box);
            if (darkBgTexture != null)
            {
                boxStyle.normal.background = darkBgTexture;
            }

            promptStyle = new GUIStyle(GUI.skin.label);
            promptStyle.fontSize = 20;
            promptStyle.alignment = TextAnchor.MiddleCenter;
            promptStyle.normal.textColor = Color.cyan;
            promptStyle.fontStyle = FontStyle.Bold;
            promptStyle.wordWrap = true;

            objectiveStyle = new GUIStyle(GUI.skin.label);
            objectiveStyle.fontSize = 17;
            objectiveStyle.normal.textColor = new Color(0.9f, 0.95f, 1f);
            objectiveStyle.wordWrap = true;
            objectiveStyle.richText = true;

            subtitleStyle = new GUIStyle(GUI.skin.label);
            subtitleStyle.fontSize = 18;
            subtitleStyle.alignment = TextAnchor.MiddleCenter;
            subtitleStyle.normal.textColor = Color.yellow;
            subtitleStyle.wordWrap = true;

            endTitleStyle = new GUIStyle(GUI.skin.label);
            endTitleStyle.fontSize = 32;
            endTitleStyle.alignment = TextAnchor.MiddleCenter;
            endTitleStyle.fontStyle = FontStyle.Bold;

            endBodyStyle = new GUIStyle(GUI.skin.label);
            endBodyStyle.fontSize = 18;
            endBodyStyle.alignment = TextAnchor.MiddleCenter;
            endBodyStyle.normal.textColor = Color.white;
            endBodyStyle.wordWrap = true;

            endRestartPromptStyle = new GUIStyle(promptStyle);
            endRestartPromptStyle.normal.textColor = Color.yellow;

            hintHeaderStyle = new GUIStyle(GUI.skin.label);
            hintHeaderStyle.fontSize = 22;
            hintHeaderStyle.alignment = TextAnchor.MiddleCenter;
            hintHeaderStyle.normal.textColor = Color.cyan;
            hintHeaderStyle.fontStyle = FontStyle.Bold;

            hintContentStyle = new GUIStyle(GUI.skin.label);
            hintContentStyle.fontSize = 16;
            hintContentStyle.normal.textColor = new Color(0.9f, 0.9f, 0.9f);
            hintContentStyle.wordWrap = true;

            purgeBannerTitleStyle = new GUIStyle(GUI.skin.label);
            purgeBannerTitleStyle.fontSize = 16;
            purgeBannerTitleStyle.alignment = TextAnchor.MiddleCenter;
            purgeBannerTitleStyle.fontStyle = FontStyle.Bold;
            purgeBannerTitleStyle.normal.textColor = Color.white;

            purgeBannerTimerStyle = new GUIStyle(GUI.skin.label);
            purgeBannerTimerStyle.fontSize = 28;
            purgeBannerTimerStyle.alignment = TextAnchor.MiddleCenter;
            purgeBannerTimerStyle.fontStyle = FontStyle.Bold;
            purgeBannerTimerStyle.normal.textColor = Color.white;
        }

        private void OnGUI()
        {
            InitStyles();

            float screenW = Screen.width;
            float screenH = Screen.height;

            // Nếu đang hiển thị màn hình kết thúc (End Screen)
            if (isEndScreenVisible)
            {
                GUI.color = new Color(0, 0, 0, 0.95f);
                GUI.DrawTexture(new Rect(0, 0, screenW, screenH), Texture2D.whiteTexture);
                GUI.color = Color.white;

                endTitleStyle.normal.textColor = endScreenColor;
                GUI.Label(new Rect(0, screenH * 0.2f, screenW, 60), endScreenTitle, endTitleStyle);
                GUI.Label(new Rect(screenW * 0.15f, screenH * 0.35f, screenW * 0.7f, 220), endScreenBody, endBodyStyle);

                GUI.Label(new Rect(0, screenH * 0.8f, screenW, 40), "[ Nhấn phím R để chơi lại ca trực ]", endRestartPromptStyle);
                return;
            }

            // 1. Vẽ Tâm Ngắm (Crosshair)
            if (crosshairTexture != null)
            {
                float chSize = 6f;
                GUI.DrawTexture(new Rect(screenW * 0.5f - chSize * 0.5f, screenH * 0.5f - chSize * 0.5f, chSize, chSize), crosshairTexture);
            }

            // 2. Bảng Mục Tiêu Nhiệm Vụ (Góc trên bên trái — đủ cao cho 2 dòng mục tiêu + dòng phím tắt)
            if (!string.IsNullOrEmpty(currentObjective))
            {
                float objW = Mathf.Min(540f, screenW - 40f);
                float objH = 96f;
                GUI.Box(new Rect(20, 20, objW, objH), "", boxStyle);
                GUI.Label(new Rect(32, 28, objW - 24, 52), $"MỤC TIÊU: <color=#00FFFF>{currentObjective}</color>", objectiveStyle);
                GUI.Label(new Rect(32, 84, objW - 24, 24), "<color=#99AABB>[H]: Sổ tay kỹ thuật viên  |  [R]: Chơi lại</color>", objectiveStyle);
            }

            // 2b. Banner Đếm Ngược Protocol Purge 45 giây (nhấp nháy khẩn cấp)
            Sector7GameManager gm = Sector7GameManager.Instance;
            if (decompressionChamber != null &&
                decompressionChamber.IsPurgeActive &&
                !decompressionChamber.HasPlayerEscaped &&
                gm != null &&
                gm.CurrentPhase == Sector7GameManager.GamePhase.Phase4_ProtocolPurge)
            {
                float remaining = decompressionChamber.PurgeTimeRemaining;
                float bannerW = Mathf.Min(430f, screenW * 0.45f);
                float bannerH = 78f;
                float bannerX = screenW * 0.5f - bannerW * 0.5f;
                float bannerY = screenW >= 1500f ? 20f : 128f;

                float pulseSpeed = remaining <= 15f ? 8f : 4f;
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * pulseSpeed);
                Color prevColor = GUI.color;

                GUI.color = Color.Lerp(new Color(0.85f, 0.08f, 0.08f, 0.85f), new Color(1f, 0.25f, 0.2f, 1f), pulse);
                GUI.DrawTexture(new Rect(bannerX - 3f, bannerY - 3f, bannerW + 6f, bannerH + 6f), Texture2D.whiteTexture);

                GUI.color = Color.Lerp(new Color(0.22f, 0.02f, 0.02f, 0.94f), new Color(0.42f, 0.05f, 0.05f, 0.96f), pulse);
                GUI.DrawTexture(new Rect(bannerX, bannerY, bannerW, bannerH), Texture2D.whiteTexture);

                GUI.color = Color.white;
                purgeBannerTitleStyle.normal.textColor = Color.Lerp(new Color(1f, 0.72f, 0.72f), Color.white, pulse);
                purgeBannerTimerStyle.normal.textColor = remaining <= 10f
                    ? Color.Lerp(new Color(1f, 0.35f, 0.35f), Color.yellow, pulse)
                    : Color.white;

                GUI.Label(new Rect(bannerX, bannerY + 8f, bannerW, 24f), "CẢNH BÁO: PROTOCOL PURGE ĐANG KÍCH HOẠT", purgeBannerTitleStyle);
                GUI.Label(new Rect(bannerX, bannerY + 32f, bannerW, 38f), $"{remaining:00.0}s", purgeBannerTimerStyle);

                GUI.color = prevColor;
            }

            // 3. Gợi Ý Tương Tác (Giữa màn hình, dưới tâm ngắm)
            if (!string.IsNullOrEmpty(currentPrompt))
            {
                float promptW = Mathf.Min(700f, screenW * 0.85f);
                float promptH = 48f;
                GUI.Box(new Rect(screenW * 0.5f - promptW * 0.5f, screenH * 0.5f + 40f, promptW, promptH), "", boxStyle);
                GUI.Label(new Rect(screenW * 0.5f - promptW * 0.5f + 10f, screenH * 0.5f + 42f, promptW - 20f, promptH), currentPrompt, promptStyle);
            }

            // 4. Phụ Đề Truyền Thanh AI A.R.I.A (Phía dưới màn hình)
            if (!string.IsNullOrEmpty(currentSubtitle))
            {
                float subW = Mathf.Min(950f, screenW * 0.85f);
                float subH = 75f;
                GUI.Box(new Rect(screenW * 0.5f - subW * 0.5f, screenH - subH - 30f, subW, subH), "", boxStyle);
                GUI.Label(new Rect(screenW * 0.5f - subW * 0.5f + 15f, screenH - subH - 22f, subW - 30f, subH), currentSubtitle, subtitleStyle);
            }

            // 5. Bảng Sổ Tay Kỹ Thuật Viên (Khi bấm H)
            if (isHintGuideVisible)
            {
                float hintW = Mathf.Min(750f, screenW * 0.85f);
                float hintH = 420f;
                Rect hintRect = new Rect(screenW * 0.5f - hintW * 0.5f, screenH * 0.5f - hintH * 0.5f, hintW, hintH);

                GUI.Box(hintRect, "", boxStyle);
                GUI.Label(new Rect(hintRect.x, hintRect.y + 15, hintW, 40), "=== SỔ TAY KỸ THUẬT VIÊN SECTOR 7 ===", hintHeaderStyle);

                string guide = 
                    "1. CẤP ĐIỆN PHỤ: Tìm cục Pin Năng Lượng trên bàn Zone B, bấm [E] nhặt rồi cắm vào ổ máy phát phụ.\n\n" +
                    "2. LÀM MÁT LÕI: Tiến đến bệ gương Zone C, bấm [E] xoay gương 45° sao cho tia laser phản xạ trúng bộ tiếp nhận làm mát.\n\n" +
                    "3. XÁC THỰC NHÂN SỰ: Nhặt Thẻ Từ ở bàn Zone D, quẹt vào Terminal và gõ mã PIN 942 trên bàn phím rồi bấm Enter.\n\n" +
                    "4. BUỒNG KHỬ ÁP (BẪY): Cửa mở, tiến vào buồng. Khi cửa sập và Protocol Purge đếm ngược, nhìn sang góc Tây-Nam.\n\n" +
                    "5. THOÁT HIỂM: Bấm [E] 3 lần liên tiếp vào Cửa Bảo Trì Khẩn Cấp để cạy mở và chạy ra hành lang!\n\n" +
                    "[ Nhấn phím H một lần nữa để đóng sổ tay ]";

                GUI.Label(new Rect(hintRect.x + 30, hintRect.y + 60, hintW - 60, hintH - 70), guide, hintContentStyle);
            }
        }
    }
}
