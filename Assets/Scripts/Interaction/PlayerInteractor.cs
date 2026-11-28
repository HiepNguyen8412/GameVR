using UnityEngine;
using Sector7.Player;
using Sector7.UI;

namespace Sector7.Interaction
{
    /// <summary>
    /// Bộ phát tia Raycast tương tác từ góc nhìn người chơi.
    /// Tìm kiếm thành phần triển khai IInteractable trong tầm nhìn.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Cài đặt tương tác")]
        [Tooltip("Camera chính của người chơi (nếu để trống sẽ tự lấy Camera.main)")]
        [SerializeField] private Camera playerCamera;

        [Tooltip("Khoảng cách tối đa có thể với tới vật thể")]
        [SerializeField] private float interactRange = 2.8f;

        [Tooltip("Lớp vật lý được quét")]
        [SerializeField] private LayerMask interactableLayers = ~0;

        [Tooltip("Phím tương tác chính")]
        [SerializeField] private KeyCode interactKey = KeyCode.E;

        [Header("Tham chiếu")]
        [Tooltip("Thành phần quản lý nhặt và giữ vật lý (nếu có)")]
        [SerializeField] private PhysicsGrabber physicsGrabber;

        private IInteractable currentInteractable;
        private FirstPersonController firstPersonController;

        public Camera PlayerCamera => playerCamera;
        public PhysicsGrabber Grabber => physicsGrabber;

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = Camera.main;
                if (playerCamera == null)
                {
                    playerCamera = GetComponentInChildren<Camera>();
                }
            }

            if (physicsGrabber == null)
            {
                physicsGrabber = GetComponent<PhysicsGrabber>();
            }

            firstPersonController = GetComponentInParent<FirstPersonController>();
        }

        private void Update()
        {
            if (firstPersonController != null && firstPersonController.IsInputLocked)
            {
                ClearCurrentInteractable();
                return;
            }

            CheckForInteractable();
            HandleInteractionInput();
        }

        private void CheckForInteractable()
        {
            if (playerCamera == null) return;

            // Nếu đang cầm vật phẩm vật lý, ưu tiên trạng thái cầm
            if (physicsGrabber != null && physicsGrabber.IsHolding)
            {
                ClearCurrentInteractable();
                Sector7HUD.Instance?.SetPromptText("[Chuột trái / E] Thả vật phẩm");
                return;
            }

            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactableLayers, QueryTriggerInteraction.Collide))
            {
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

                if (interactable != null && interactable.CanInteract)
                {
                    if (currentInteractable != interactable)
                    {
                        ClearCurrentInteractable();
                        currentInteractable = interactable;
                        currentInteractable.OnHoverEnter();
                    }

                    Sector7HUD.Instance?.SetPromptText(currentInteractable.GetPromptText());
                    return;
                }
            }

            ClearCurrentInteractable();
            Sector7HUD.Instance?.ClearPrompt();
        }

        private void HandleInteractionInput()
        {
            if (Input.GetKeyDown(interactKey))
            {
                if (physicsGrabber != null && physicsGrabber.IsHolding)
                {
                    physicsGrabber.DropObject();
                    return;
                }

                if (currentInteractable != null && currentInteractable.CanInteract)
                {
                    currentInteractable.OnInteract(this);
                }
            }
        }

        private void ClearCurrentInteractable()
        {
            if (currentInteractable != null)
            {
                currentInteractable.OnHoverExit();
                currentInteractable = null;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Transform camTransform = playerCamera != null ? playerCamera.transform : transform;
            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(camTransform.position, camTransform.forward * interactRange);
        }
    }
}
