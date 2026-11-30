using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;
using Sector7.UI;

namespace Sector7.Puzzles.Power
{
    /// <summary>
    /// Ổ cắm tiếp nhận pin và tủ điều khiển máy phát điện phụ (Auxiliary Generator Power Station).
    /// Quản lý chuỗi thao tác khẩn cấp xúc giác chuẩn Half-Life: Alyx:
    ///   1. Rút cầu chì cháy nổ -> Lắp cầu chì gốm 1000V mới
    ///   2. Kéo cần gạt xả chốt khí nén để mở nắp khoang pin
    ///   3. Đặt Lõi Pin Năng Lượng (Power Cell) vào khay tiếp nhận
    ///   4. Khóa ngàm kẹp giữ pin chặt vào tiếp điểm đồng
    ///   5. Đóng cầu dao cao thế hạng nặng (Knife Switch) -> Máy phát nổ máy xả khói mù mịt!
    /// </summary>
    public class PowerSocket : MonoBehaviour, IInteractable
    {
        [Header("Điểm gắn snap pin")]
        [SerializeField] private Transform socketSnapPoint;

        [Header("Trạng thái và phản hồi thị giác")]
        [SerializeField] private Renderer socketLedRenderer;
        [SerializeField] private Material offlineMaterial;
        [SerializeField] private Material onlineMaterial;
        [SerializeField] private Light statusLight;

        [Header("Hiệu ứng & Âm thanh")]
        [SerializeField] private ParticleSystem sparkParticles;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip plugInSfx;
        [SerializeField] private AudioClip generatorHumLoopSfx;

        [Header("Các cơ cấu khẩn cấp liên kết")]
        [SerializeField] private FuseItem blownFuse;
        [SerializeField] private Transform fuseSnapPoint;
        [SerializeField] private PneumaticLatchLever latchLever;
        [SerializeField] private BatteryClamp batteryClamp;
        [SerializeField] private KnifeSwitch knifeSwitch;

        private bool isFuseReplaced = false;
        private bool isLatchReleased = false;
        private bool isCellInserted = false;
        private bool isClampLocked = false;
        private bool isPowered = false;

        public bool IsPowered => isPowered;
        public bool IsFuseReplaced => isFuseReplaced;
        public bool IsLatchReleased => isLatchReleased;
        public bool IsCellInserted => isCellInserted;
        public bool IsClampLocked => isClampLocked;
        public bool IsReadyForKnifeSwitch => isFuseReplaced && isLatchReleased && isCellInserted && isClampLocked;

        public bool CanInteract => !isPowered;

        private void Awake()
        {
            if (socketSnapPoint == null) socketSnapPoint = transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

            SetVisualStatus(false);
        }

        private void Start()
        {
            if (latchLever != null)
            {
                latchLever.OnLeverPulled += () => { isLatchReleased = true; };
            }
            if (batteryClamp != null)
            {
                batteryClamp.OnClampLocked += () => { isClampLocked = true; };
            }
        }

        public void SetupReferences(
            Transform snapPoint,
            Renderer ledRenderer = null,
            Material offlineMat = null,
            Material onlineMat = null,
            Light statusLight = null,
            ParticleSystem sparks = null,
            AudioSource source = null)
        {
            if (snapPoint != null) socketSnapPoint = snapPoint;
            if (ledRenderer != null) socketLedRenderer = ledRenderer;
            if (offlineMat != null) offlineMaterial = offlineMat;
            if (onlineMat != null) onlineMaterial = onlineMat;
            if (statusLight != null) this.statusLight = statusLight;
            if (sparks != null) sparkParticles = sparks;
            if (source != null) audioSource = source;
        }

        public void LinkCrisisMechanisms(
            FuseItem blownFuse,
            Transform fuseSnapPoint,
            PneumaticLatchLever lever,
            BatteryClamp clamp,
            KnifeSwitch switchComponent)
        {
            this.blownFuse = blownFuse;
            this.fuseSnapPoint = fuseSnapPoint;
            this.latchLever = lever;
            this.batteryClamp = clamp;
            this.knifeSwitch = switchComponent;

            if (lever != null) lever.OnLeverPulled += () => { isLatchReleased = true; };
            if (clamp != null) clamp.OnClampLocked += () => { isClampLocked = true; };
        }

        public void NotifyBlownFuseRemoved()
        {
            Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Đã tháo cầu chì hỏng. Lắp cầu chì gốm 1000V mới vào khay.", 3.0f);
        }

        public void NotifyFreshFuseInserted()
        {
            isFuseReplaced = true;
            Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Cầu chì gốm 1000V đã kết nối. Tiếp tục kéo cần xả khí nén khoang pin.", 3.5f);
        }

        public string GetMissingPrerequisitesDescription()
        {
            if (!isFuseReplaced) return "Cần tháo cầu chì cháy và lắp cầu chì gốm 1000V mới!";
            if (!isLatchReleased) return "Cần kéo cần gạt xả chốt khí nén khoang pin!";
            if (!isCellInserted) return "Cần đặt Lõi Pin Năng Lượng vào ổ tiếp nhận!";
            if (!isClampLocked) return "Cần gạt ngàm khóa chặt lõi pin!";
            return "";
        }

        public string GetPromptText()
        {
            if (isPowered) return "Máy phát phụ: TRỰC TUYẾN (Main Bus Active)";

            if (!isFuseReplaced)
            {
                if (FuseItem.PlayerHasFreshFuse)
                {
                    return "[E] Lắp Cầu Chì Gốm Mới 1000V vào khay tiếp điện";
                }
                return blownFuse != null && blownFuse.IsInstalledInSocket
                    ? "Tủ điều khiển nguồn [CẢNH BÁO: Cầu chì cháy - Rút cầu chì trước]"
                    : "[E] Lắp Cầu Chì Gốm Mới (Cần tìm cầu chì trên giá bảo trì)";
            }

            if (!isLatchReleased)
            {
                return "Khay tiếp nhận pin [ĐANG KHÓA KHÍ NÉN - Hãy kéo cần gạt bên cạnh]";
            }

            if (!isCellInserted)
            {
                return "Ổ cắm pin phụ (Cần Lõi Pin Năng Lượng)";
            }

            if (!isClampLocked)
            {
                return "[E] Gạt ngàm khóa giữ Lõi Pin";
            }

            return "Toàn bộ mạch đã sẵn sàng. Hãy ĐÓNG CẦU DAO CAO THẾ!";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isPowered) return;

            // Xử lý lắp cầu chì mới nếu người chơi đang cầm
            if (!isFuseReplaced)
            {
                if (FuseItem.PlayerHasFreshFuse)
                {
                    FuseItem fresh = FuseItem.PlayerHeldFuse;
                    if (fresh != null)
                    {
                        Transform targetSnap = fuseSnapPoint != null ? fuseSnapPoint : transform;
                        fresh.InstallIntoSocket(targetSnap);
                        NotifyFreshFuseInserted();
                    }
                    return;
                }

                Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Cần tháo cầu chì cháy và lấy cầu chì gốm mới trên kệ đồ.", 3.0f);
                return;
            }

            if (!isLatchReleased)
            {
                Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Chốt khí nén đang khóa nắp khay pin. Kéo cần gạt xả khí.", 3.0f);
                return;
            }

            // Xử lý cắm pin nếu người chơi đang cầm pin
            if (!isCellInserted)
            {
                if (interactor != null && interactor.Grabber != null && interactor.Grabber.IsHolding)
                {
                    PowerCell cell = interactor.Grabber.HeldRigidbody.GetComponent<PowerCell>();
                    if (cell != null)
                    {
                        interactor.Grabber.ForceRelease();
                        InsertCell(cell);
                    }
                }
                else
                {
                    Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Đặt Lõi Pin Năng Lượng vào khay tiếp nhận.", 3.0f);
                }
                return;
            }

            if (!isClampLocked && batteryClamp != null)
            {
                batteryClamp.OnInteract(interactor);
                return;
            }

            if (knifeSwitch != null && !knifeSwitch.IsThrown)
            {
                Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Mạch đã kín. Gạt cầu dao cao thế để khởi động máy phát!", 3.0f);
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }

        private void OnTriggerEnter(Collider other)
        {
            if (isPowered || isCellInserted) return;

            PowerCell cell = other.GetComponent<PowerCell>();
            if (cell != null && !cell.IsInserted)
            {
                PhysicsGrabber grabber = FindAnyObjectByType<PhysicsGrabber>();
                if (grabber != null && grabber.HeldRigidbody == cell.CellRigidbody)
                {
                    grabber.ForceRelease();
                }

                InsertCell(cell);
            }
        }

        private void InsertCell(PowerCell cell)
        {
            if (isCellInserted) return;
            isCellInserted = true;

            cell.LockIntoSocket(socketSnapPoint);

            if (sparkParticles != null) sparkParticles.Play();
            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, plugInSfx, Sector7AudioSynthesizer.SoundType.PowerPlugIn, 0.9f);

            // Cho phép khóa ngàm kẹp
            if (batteryClamp != null)
            {
                batteryClamp.SetReadyToLock(true);
            }

            Sector7HUD.Instance?.ShowSubtitle("[HỆ THỐNG]: Đã đặt Lõi Pin. Gạt ngàm khóa trước khi đóng cầu dao.", 3.5f);
        }

        /// <summary>
        /// Được KnifeSwitch gọi sau khi người chơi đóng cầu dao cao thế hoàn tất.
        /// </summary>
        public void TriggerGeneratorOnline()
        {
            if (isPowered) return;
            isPowered = true;

            StartCoroutine(GeneratorOnlineSequence());
        }

        private IEnumerator GeneratorOnlineSequence()
        {
            SetVisualStatus(true);

            Sector7AudioSynthesizer.PlayLoopOrSynth(
                audioSource,
                generatorHumLoopSfx,
                Sector7AudioSynthesizer.SoundType.LaserHum,
                0.25f);

            yield return new WaitForSeconds(0.8f);

            Sector7HUD.Instance?.ShowSubtitle("[A.R.I.A]: Máy phát phụ đã đồng bộ lưới điện. Chốt an toàn 01 giải phóng.", 4.0f);

            // Báo cho Game Manager mở chốt 1
            Sector7GameManager.Instance?.NotifyPowerRestored();
        }

        private void SetVisualStatus(bool active)
        {
            if (socketLedRenderer != null)
            {
                Material targetMat = active ? onlineMaterial : offlineMaterial;
                if (targetMat != null)
                {
                    socketLedRenderer.material = targetMat;
                }
            }

            if (statusLight != null)
            {
                statusLight.color = active ? Color.cyan : Color.red;
                statusLight.intensity = active ? 2.5f : 0.8f;
            }
        }
    }
}
