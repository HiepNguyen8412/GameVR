using UnityEngine;
using Sector7.Player;

namespace Sector7.Interaction
{
    /// <summary>
    /// Cho phép người chơi nhặt, mang theo và thả các vật thể vật lý (như Lõi Pin Năng Lượng)
    /// bằng lực hút vật lý hoặc định vị mượt mà trước tầm mắt.
    /// </summary>
    public class PhysicsGrabber : MonoBehaviour
    {
        [Header("Điểm neo giữ vật phẩm")]
        [Tooltip("Vị trí phía trước camera nơi vật thể sẽ được giữ")]
        [SerializeField] private Transform holdPoint;

        [Tooltip("Khoảng cách giữ vật thể trước mặt (nếu không gán holdPoint)")]
        [SerializeField] private float holdDistance = 1.5f;

        [Header("Thuộc tính vật lý")]
        [Tooltip("Tốc độ bám theo điểm neo của vật thể")]
        [SerializeField] private float followSpeed = 14f;

        [Tooltip("Lực ném nhẹ khi nhấn chuột trái")]
        [SerializeField] private float throwForce = 3f;

        private Rigidbody heldRigidbody;
        private Transform cameraTransform;
        private FirstPersonController firstPersonController;

        public bool IsHolding => heldRigidbody != null;
        public Rigidbody HeldRigidbody => heldRigidbody;

        private void Awake()
        {
            firstPersonController = GetComponentInParent<FirstPersonController>();

            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null)
            {
                cameraTransform = cam.transform;
            }
            else
            {
                cameraTransform = transform;
            }

            if (holdPoint == null)
            {
                GameObject hp = new GameObject("DefaultHoldPoint");
                hp.transform.SetParent(cameraTransform);
                hp.transform.localPosition = new Vector3(0.25f, -0.2f, holdDistance);
                hp.transform.localRotation = Quaternion.identity;
                holdPoint = hp.transform;
            }
        }

        private void Update()
        {
            if (firstPersonController != null && firstPersonController.IsInputLocked) return;

            if (IsHolding)
            {
                // Nhấn chuột trái để ném nhẹ vật phẩm về phía trước
                if (Input.GetMouseButtonDown(0))
                {
                    ThrowObject();
                }
            }
        }

        private void FixedUpdate()
        {
            if (heldRigidbody != null)
            {
                // Dùng lực vận tốc vật lý để kéo vật phẩm đến holdPoint mượt mà
                Vector3 targetPos = holdPoint.position;
                Vector3 direction = targetPos - heldRigidbody.position;
                heldRigidbody.linearVelocity = direction * followSpeed;
                heldRigidbody.angularVelocity = Vector3.Lerp(heldRigidbody.angularVelocity, Vector3.zero, Time.fixedDeltaTime * 10f);
            }
        }

        /// <summary>
        /// Bắt đầu cầm một vật thể vật lý.
        /// </summary>
        public void GrabObject(Rigidbody targetRb)
        {
            if (targetRb == null) return;

            heldRigidbody = targetRb;
            heldRigidbody.useGravity = false;
            heldRigidbody.linearDamping = 8f;
            heldRigidbody.angularDamping = 8f;
        }

        /// <summary>
        /// Thả vật thể xuống đất nhẹ nhàng.
        /// </summary>
        public void DropObject()
        {
            if (heldRigidbody == null) return;

            heldRigidbody.useGravity = true;
            heldRigidbody.linearDamping = 0.05f;
            heldRigidbody.angularDamping = 0.05f;
            heldRigidbody = null;
        }

        /// <summary>
        /// Ném vật thể về phía trước theo hướng nhìn.
        /// </summary>
        public void ThrowObject()
        {
            if (heldRigidbody == null) return;

            Rigidbody rb = heldRigidbody;
            DropObject();
            rb.AddForce(cameraTransform.forward * throwForce, ForceMode.Impulse);
        }

        /// <summary>
        /// Tước quyền giữ vật thể (dùng khi vật được cắm vào ổ cắm Socket).
        /// </summary>
        public void ForceRelease()
        {
            if (heldRigidbody != null)
            {
                heldRigidbody.useGravity = true;
                heldRigidbody.linearDamping = 0.05f;
                heldRigidbody.angularDamping = 0.05f;
                heldRigidbody = null;
            }
        }
    }
}
