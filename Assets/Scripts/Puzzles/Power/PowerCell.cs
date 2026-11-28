using UnityEngine;
using Sector7.Interaction;

namespace Sector7.Puzzles.Power
{
    /// <summary>
    /// Lõi Pin Năng Lượng Khẩn Cấp (Emergency Power Cell).
    /// Có thể được người chơi nhặt và mang bằng PhysicsGrabber để cắm vào máy phát.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PowerCell : MonoBehaviour, IInteractable
    {
        [Header("Thông tin vật phẩm")]
        [SerializeField] private string cellId = "CELL_SECTOR7_AUX";
        [SerializeField] private MeshRenderer cellCoreRenderer;
        [SerializeField] private Material chargedMaterial;

        private Rigidbody rb;
        private bool isInserted = false;

        public bool IsInserted => isInserted;
        public Rigidbody CellRigidbody => rb;
        public string CellId => cellId;

        public bool CanInteract => !isInserted;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            if (cellCoreRenderer == null) cellCoreRenderer = GetComponentInChildren<MeshRenderer>();
        }

        public void SetupVisuals(MeshRenderer coreRenderer, Material chargedMat)
        {
            if (coreRenderer != null) cellCoreRenderer = coreRenderer;
            if (chargedMat != null) chargedMaterial = chargedMat;
        }

        public string GetPromptText()
        {
            return "[E] Nhặt Lõi Pin Năng Lượng Khẩn Cấp";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isInserted) return;

            if (interactor != null && interactor.Grabber != null)
            {
                interactor.Grabber.GrabObject(rb);
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }

        /// <summary>
        /// Khóa pin vào ổ cắm máy phát điện.
        /// </summary>
        public void LockIntoSocket(Transform snapTransform)
        {
            isInserted = true;

            if (rb != null)
            {
                if (!rb.isKinematic)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            // Vô hiệu hóa collider để tránh cản trở vật lý hoặc bị nhặt lại
            foreach (var col in GetComponentsInChildren<Collider>(true))
            {
                col.enabled = false;
            }

            transform.SetParent(snapTransform);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            if (cellCoreRenderer != null && chargedMaterial != null)
            {
                cellCoreRenderer.material = chargedMaterial;
            }
        }
    }
}
