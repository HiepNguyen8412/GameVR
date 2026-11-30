using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;

namespace Sector7.Puzzles.Power
{
    /// <summary>
    /// Cầu chì cao áp công nghiệp 1000V (High-Voltage Ceramic Cartridge Fuse).
    /// Có 2 trạng thái: Cầu chì bị cháy nổ (Blown Fuse) và Cầu chì gốm mới (Fresh Ceramic Fuse).
    /// </summary>
    public class FuseItem : MonoBehaviour, IInteractable
    {
        [Header("Trạng thái cầu chì")]
        [SerializeField] private bool isBlown = false;
        [SerializeField] private bool isInstalledInSocket = false;
        [SerializeField] private MeshRenderer fuseRenderer;
        [SerializeField] private Material freshMaterial;
        [SerializeField] private Material blownMaterial;

        [Header("Âm thanh")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip snapInClip;
        [SerializeField] private AudioClip pullOutClip;

        private Rigidbody rb;
        private static FuseItem playerHeldFuse = null;

        public bool IsBlown => isBlown;
        public bool IsInstalledInSocket => isInstalledInSocket;
        public static FuseItem PlayerHeldFuse => playerHeldFuse;
        public static bool PlayerHasFreshFuse => playerHeldFuse != null && !playerHeldFuse.IsBlown;

        public bool CanInteract => true;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (fuseRenderer == null) fuseRenderer = GetComponentInChildren<MeshRenderer>();
            UpdateVisuals();
        }

        public void Setup(bool blown, bool installed, Material freshMat = null, Material blownMat = null)
        {
            isBlown = blown;
            isInstalledInSocket = installed;
            if (freshMat != null) freshMaterial = freshMat;
            if (blownMat != null) blownMaterial = blownMat;
            UpdateVisuals();
        }

        public void UpdateVisuals()
        {
            if (fuseRenderer != null)
            {
                Material target = isBlown ? blownMaterial : freshMaterial;
                if (target != null) fuseRenderer.sharedMaterial = target;
            }
        }

        public string GetPromptText()
        {
            if (isInstalledInSocket)
            {
                return isBlown
                    ? "[E] Rút cầu chì cao thế bị cháy nổ (Pull Blown Fuse)"
                    : "Cầu chì gốm 1000V (Đang hoạt động)";
            }

            return isBlown
                ? "[E] Nhặt vỏ cầu chì đã hỏng (Blown Fuse)"
                : "[E] Nhặt Cầu Chì Gốm Mới 1000V (Fresh Fuse)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isInstalledInSocket)
            {
                if (isBlown)
                {
                    // Rút cầu chì hỏng ra khỏi ổ
                    Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, pullOutClip, Sector7AudioSynthesizer.SoundType.KeyClick, 0.9f);
                    isInstalledInSocket = false;
                    transform.Translate(Vector3.up * 0.12f, Space.Self);
                    if (rb != null)
                    {
                        rb.isKinematic = false;
                        rb.useGravity = true;
                        rb.AddForce(transform.up * 1.5f + Random.insideUnitSphere * 0.5f, ForceMode.Impulse);
                    }
                    var socket = GetComponentInParent<PowerSocket>();
                    if (socket != null) socket.NotifyBlownFuseRemoved();
                }
                return;
            }

            // Nhặt vào tay / túi đồ
            playerHeldFuse = this;
            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, pullOutClip, Sector7AudioSynthesizer.SoundType.KeyClick, 0.7f);
            gameObject.SetActive(false);
        }

        public void InstallIntoSocket(Transform snapTransform)
        {
            isInstalledInSocket = true;
            if (playerHeldFuse == this) playerHeldFuse = null;

            gameObject.SetActive(true);
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }
            transform.SetParent(snapTransform);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, snapInClip, Sector7AudioSynthesizer.SoundType.BoltUnlock, 0.9f);
            UpdateVisuals();
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
