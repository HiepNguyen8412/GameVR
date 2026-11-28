using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;

namespace Sector7.Puzzles.Power
{
    /// <summary>
    /// Ổ cắm tiếp nhận pin của Máy phát điện phụ (Auxiliary Generator Socket).
    /// Tự động hút snap pin khi người chơi mang pin đến gần hoặc tương tác trực tiếp.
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

        private bool isPowered = false;

        public bool IsPowered => isPowered;
        public bool CanInteract => !isPowered;

        private void Awake()
        {
            if (socketSnapPoint == null) socketSnapPoint = transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

            SetVisualStatus(false);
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

        public string GetPromptText()
        {
            return isPowered ? "Máy phát: TRỰC TUYẾN" : "Ổ cắm pin phụ (Cần Lõi Pin)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isPowered) return;

            // Nếu người chơi đang cầm pin bằng grabber, tự động cắm vào ổ
            if (interactor != null && interactor.Grabber != null && interactor.Grabber.IsHolding)
            {
                PowerCell cell = interactor.Grabber.HeldRigidbody.GetComponent<PowerCell>();
                if (cell != null)
                {
                    interactor.Grabber.ForceRelease();
                    InsertCell(cell);
                }
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }

        private void OnTriggerEnter(Collider other)
        {
            if (isPowered) return;

            PowerCell cell = other.GetComponent<PowerCell>();
            if (cell != null && !cell.IsInserted)
            {
                // Nếu người chơi thả pin rơi vào trigger của socket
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
            if (isPowered) return;
            isPowered = true;

            cell.LockIntoSocket(socketSnapPoint);

            StartCoroutine(PowerUpSequence());
        }

        private IEnumerator PowerUpSequence()
        {
            if (sparkParticles != null) sparkParticles.Play();

            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, plugInSfx, Sector7AudioSynthesizer.SoundType.PowerPlugIn, 0.9f);

            yield return new WaitForSeconds(0.4f);

            SetVisualStatus(true);

            Sector7AudioSynthesizer.PlayLoopOrSynth(audioSource, generatorHumLoopSfx, Sector7AudioSynthesizer.SoundType.LaserHum, 0.2f);

            yield return new WaitForSeconds(0.6f);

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

