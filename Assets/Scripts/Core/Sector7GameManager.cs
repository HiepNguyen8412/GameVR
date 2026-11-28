using System.Collections;
using UnityEngine;
using Sector7.Player;
using Sector7.UI;

namespace Sector7.Core
{
    /// <summary>
    /// Bộ điều phối trung tâm của Sector 7.
    /// Quản lý 5 giai đoạn gameplay:
    ///   1. Khôi phục điện → Mở chốt 1
    ///   2. Làm mát lõi → Mở chốt 2
    ///   3. Xác thực nhân sự (+ phát hiện twist) → Mở chốt 3
    ///   4. Bước vào buồng khử áp → Protocol Purge kích hoạt (BẪY)
    ///   5. Thoát qua cửa bảo trì → Ending
    /// </summary>
    public class Sector7GameManager : MonoBehaviour
    {
        public static Sector7GameManager Instance { get; private set; }

        public enum GamePhase
        {
            Phase0_WakeUp,
            Phase1_RestorePower,
            Phase2_CoolCore,
            Phase3_Authenticate,
            Phase4_ProtocolPurge,
            Phase5_Escaped,
            GameOver_PurgeFailed
        }

        [Header("Thành phần cốt lõi")]
        [SerializeField] private BlastDoorController blastDoor;
        [SerializeField] private TensionSystem tensionSystem;
        [SerializeField] private AIAssistant aiAssistant;
        [SerializeField] private DecompressionChamber decompressionChamber;
        [SerializeField] private FirstPersonController playerController;

        [Header("Trạng thái tiến trình")]
        [SerializeField] private bool isPowerRestored = false;
        [SerializeField] private bool isCoreCooled = false;
        [SerializeField] private bool isPersonnelAuthenticated = false;

        [Header("Trạng thái game")]
        [SerializeField] private GamePhase currentPhase = GamePhase.Phase0_WakeUp;

        public bool IsPowerRestored => isPowerRestored;
        public bool IsCoreCooled => isCoreCooled;
        public bool IsPersonnelAuthenticated => isPersonnelAuthenticated;
        public GamePhase CurrentPhase => currentPhase;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (blastDoor == null) blastDoor = FindAnyObjectByType<BlastDoorController>();
            if (tensionSystem == null) tensionSystem = FindAnyObjectByType<TensionSystem>();
            if (aiAssistant == null) aiAssistant = FindAnyObjectByType<AIAssistant>();
            if (decompressionChamber == null) decompressionChamber = FindAnyObjectByType<DecompressionChamber>();
            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
        }

        public void SetupReferences(
            BlastDoorController blastDoor,
            TensionSystem tensionSystem,
            AIAssistant aiAssistant,
            DecompressionChamber decompressionChamber,
            FirstPersonController playerController = null)
        {
            if (blastDoor != null) this.blastDoor = blastDoor;
            if (tensionSystem != null) this.tensionSystem = tensionSystem;
            if (aiAssistant != null) this.aiAssistant = aiAssistant;
            if (decompressionChamber != null) this.decompressionChamber = decompressionChamber;
            if (playerController != null) this.playerController = playerController;
        }

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(1.5f);

            currentPhase = GamePhase.Phase1_RestorePower;

            // Bắt đầu game: AI phát thông báo tình trạng cách ly khẩn cấp
            if (aiAssistant != null)
            {
                aiAssistant.PlayWakeUp();
            }

            Sector7HUD.Instance?.UpdateObjective("Khôi phục nguồn điện phụ để cấp nguồn cho hệ thống.");
        }

        /// <summary>
        /// Hoàn thành Giai đoạn 1: Pin đã được cắm vào Máy phát phụ.
        /// </summary>
        public void NotifyPowerRestored()
        {
            if (isPowerRestored) return;
            isPowerRestored = true;
            currentPhase = GamePhase.Phase2_CoolCore;

            Debug.Log("[Sector7] Giai đoạn 1 hoàn thành: Nguồn điện khẩn cấp đã hoạt động!");

            // 1. Mở chốt số 1 trên cửa
            blastDoor?.UnlockBolt1_Power();

            // 2. Chuyển môi trường sang Giai đoạn 1
            tensionSystem?.SetStage(TensionSystem.RoomStage.Stage1_AuxPowerOnline);

            // 3. AI phát thông báo
            aiAssistant?.PlayPowerRestored();

            // 4. Cập nhật nhiệm vụ kế tiếp trên HUD
            Sector7HUD.Instance?.UpdateObjective("Điều chỉnh thấu kính quang học để làm mát lõi năng lượng.");
        }

        /// <summary>
        /// Hoàn thành Giai đoạn 2: Tia laser đã được dẫn chính xác vào bộ làm mát.
        /// </summary>
        public void NotifyCoreCooled()
        {
            if (!isPowerRestored || isCoreCooled) return;
            isCoreCooled = true;
            currentPhase = GamePhase.Phase3_Authenticate;

            Debug.Log("[Sector7] Giai đoạn 2 hoàn thành: Lõi năng lượng đã được làm mát!");

            // 1. Mở chốt số 2 trên cửa
            blastDoor?.UnlockBolt2_Cooling();

            // 2. Chuyển môi trường sang Giai đoạn 2
            tensionSystem?.SetStage(TensionSystem.RoomStage.Stage2_CoreStabilized);

            // 3. AI thông báo quy trình tiếp theo
            aiAssistant?.PlayCoreStabilized();

            // 4. Cập nhật nhiệm vụ kế tiếp
            Sector7HUD.Instance?.UpdateObjective("Tìm thẻ từ và truy cập Terminal an ninh để xác thực danh tính.");
        }

        /// <summary>
        /// Hoàn thành Giai đoạn 3: Xác thực nhân sự tại Terminal và Lật mở âm mưu.
        /// </summary>
        public void NotifyPersonnelAuthenticated()
        {
            if (!isCoreCooled || isPersonnelAuthenticated) return;
            isPersonnelAuthenticated = true;

            Debug.Log("[Sector7] Giai đoạn 3 hoàn thành: Xác thực danh tính & Phát hiện plot twist!");

            // 1. Chuyển môi trường sang báo động thanh trừng
            tensionSystem?.SetStage(TensionSystem.RoomStage.Stage3_LockdownPurge);

            // 2. AI phát thông báo twist: Người chơi bị gài bẫy
            aiAssistant?.PlayTwistReveal();

            // 3. Mở chốt số 3
            StartCoroutine(DelayedUnlockBolt3());

            // 4. Cập nhật mục tiêu — người chơi NGHĨ rằng cửa Blast Door là lối thoát
            Sector7HUD.Instance?.UpdateObjective("CỬA THOÁT HIỂM ĐÃ MỞ — TIẾN VÀO BUỒNG KHỬ ÁP!");
        }

        private IEnumerator DelayedUnlockBolt3()
        {
            yield return new WaitForSeconds(3.0f);
            blastDoor?.UnlockBolt3_Personnel();
        }

        /// <summary>
        /// Gọi khi cánh cửa thép chính đã mở hoàn toàn.
        /// Cửa mở dẫn vào buồng khử áp — nhìn có vẻ như lối thoát.
        /// </summary>
        public void OnBlastDoorFullyOpened()
        {
            Debug.Log("[Sector7] Cửa Blast Door đã mở — dẫn vào buồng khử áp (BẪY).");
            aiAssistant?.PlayDoorOpen();
        }

        /// <summary>
        /// Gọi khi Protocol Purge kích hoạt trong buồng khử áp.
        /// Người chơi nhận ra mình bị lừa vào bẫy.
        /// </summary>
        public void OnProtocolPurgeActivated()
        {
            currentPhase = GamePhase.Phase4_ProtocolPurge;
            Debug.Log("[Sector7] PROTOCOL PURGE ACTIVATED — Buồng khử áp là bẫy chết!");

            // Chuyển TensionSystem sang trạng thái Purge trong buồng
            tensionSystem?.SetStage(TensionSystem.RoomStage.Stage4_ChamberPurge);

            // AI phát chuỗi cảnh báo Purge
            aiAssistant?.PlayPurgeInitiated();
        }

        /// <summary>
        /// Gọi khi người chơi thoát thành công qua cửa bảo trì khẩn cấp.
        /// </summary>
        public void OnPlayerEscapedPurge()
        {
            if (currentPhase == GamePhase.GameOver_PurgeFailed || currentPhase == GamePhase.Phase5_Escaped) return;
            currentPhase = GamePhase.Phase5_Escaped;
            Debug.Log("[Sector7] Người chơi đã thoát khỏi Protocol Purge qua cửa bảo trì!");

            tensionSystem?.StopPurgeEffects();

            // AI phản ứng
            aiAssistant?.PlayPlayerEscaped();
        }

        /// <summary>
        /// Gọi khi Protocol Purge hoàn tất và người chơi vẫn còn trong buồng — Game Over.
        /// </summary>
        public void OnPurgeFailed()
        {
            if (currentPhase == GamePhase.Phase5_Escaped || currentPhase == GamePhase.GameOver_PurgeFailed) return;
            currentPhase = GamePhase.GameOver_PurgeFailed;
            Debug.Log("[Sector7] GAME OVER — Protocol Purge hoàn tất. Người chơi không thoát kịp.");

            tensionSystem?.StopPurgeEffects();

            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.ClearAllShakes();
                playerController.SetInputLocked(true);
            }

            // Hiển thị màn hình Game Over
            Sector7HUD.Instance?.UpdateObjective("");
            Sector7HUD.Instance?.ShowSubtitle(
                "[A.R.I.A]: Protocol Purge hoàn tất. Đối tượng 84-K — trạng thái: đã xử lý. " +
                "Sector 7 đã được khử trùng. Ghi nhận kết thúc phiên.", 8.0f);

            Sector7HUD.Instance?.ShowGameOverScreen(
                "Kỹ thuật viên Trưởng đã bị tiêu hủy trong buồng khử áp.\n" +
                "Biên bản sự cố #S7-0042 đã được khép lại vĩnh viễn không một nhân chứng nào sống sót."
            );
        }

        /// <summary>
        /// Gọi khi chuỗi ending hoàn tất — người chơi đã thoát và xem xong credits.
        /// </summary>
        public void OnGameEnded()
        {
            Debug.Log("[Sector7] === GAME COMPLETE === Sector 7: Quarantine — Ending reached.");
        }
    }
}

