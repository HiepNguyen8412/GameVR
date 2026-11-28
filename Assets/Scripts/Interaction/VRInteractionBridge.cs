using System.Collections;
using UnityEngine;
using Sector7.UI;

namespace Sector7.Interaction
{
    /// <summary>
    /// Cầu nối tương tác VR (Virtual Reality Interaction Bridge).
    /// Hỗ trợ cả kính VR (Meta Quest, HTC Vive, Pico, SteamVR) và PC Keyboard/Mouse trên cùng một codebase.
    /// Tự động phát hiện thiết bị XR. Nếu người chơi dùng tay cầm VR, script này sẽ cho phép:
    /// - Nhấn Trigger ở tay cầm để tương tác (thay cho phím [E]).
    /// - Nhấn nút Grip để nhặt / giữ vật lý (như Lõi Pin Năng Lượng).
    /// </summary>
    public class VRInteractionBridge : MonoBehaviour
    {
        [Header("Điểm phát tia của tay cầm VR (VR Controllers)")]
        [Tooltip("Transform đầu ngón tay hoặc tay cầm phải")]
        [SerializeField] private Transform rightControllerPoint;
        [Tooltip("Transform đầu ngón tay hoặc tay cầm trái")]
        [SerializeField] private Transform leftControllerPoint;

        [Header("Cài đặt tương tác VR")]
        [SerializeField] private float rayDistance = 3.0f;
        [SerializeField] private LayerMask interactableMask = ~0;

        [Header("Tham chiếu")]
        [SerializeField] private PlayerInteractor pcInteractor;
        [SerializeField] private PhysicsGrabber physicsGrabber;

        private bool isVRActive = false;
        private IInteractable currentHoveredInteractable;

        public bool IsVRActive => isVRActive;

        private void Awake()
        {
            if (pcInteractor == null) pcInteractor = GetComponent<PlayerInteractor>();
            if (physicsGrabber == null) physicsGrabber = GetComponent<PhysicsGrabber>();

            CheckXRDeviceState();
        }

        private void CheckXRDeviceState()
        {
            // Kiểm tra xem hệ thống XR có đang chạy không
            #if ENABLE_VR || UNITY_XR
            isVRActive = UnityEngine.XR.XRSettings.isDeviceActive;
            #else
            isVRActive = false;
            #endif

            if (isVRActive)
            {
                Debug.Log("<color=cyan>[Sector 7] Phát hiện thiết bị VR đang hoạt động! Kích hoạt chế độ điều khiển VR.</color>");
            }
        }

        private void Update()
        {
            if (!isVRActive) return;

            Transform activeHand = rightControllerPoint != null ? rightControllerPoint : transform;

            // Bắn tia từ tay cầm VR
            Ray ray = new Ray(activeHand.position, activeHand.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactableMask, QueryTriggerInteraction.Collide))
            {
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null && interactable.CanInteract)
                {
                    if (currentHoveredInteractable != interactable)
                    {
                        currentHoveredInteractable?.OnHoverExit();
                        currentHoveredInteractable = interactable;
                        currentHoveredInteractable.OnHoverEnter();
                    }

                    Sector7HUD.Instance?.SetPromptText($"[Trigger/Bóp Cò]: {interactable.GetPromptText()}");

                    // Nhấn Trigger hoặc nút Fire1 để tương tác
                    if (Input.GetButtonDown("Fire1") || Input.GetKeyDown(KeyCode.JoystickButton0) || Input.GetKeyDown(KeyCode.E))
                    {
                        interactable.OnInteract(pcInteractor);
                    }
                    return;
                }
            }

            if (currentHoveredInteractable != null)
            {
                currentHoveredInteractable.OnHoverExit();
                currentHoveredInteractable = null;
                Sector7HUD.Instance?.ClearPrompt();
            }

            // Xử lý nút Grip (nắm tay) để nhặt/thả vật phẩm
            if (physicsGrabber != null && physicsGrabber.IsHolding)
            {
                if (Input.GetButtonDown("Fire2") || Input.GetKeyDown(KeyCode.JoystickButton1) || Input.GetMouseButtonDown(1))
                {
                    physicsGrabber.DropObject();
                }
            }
        }
    }
}
