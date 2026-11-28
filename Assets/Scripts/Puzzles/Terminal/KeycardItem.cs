using UnityEngine;
using Sector7.Interaction;

namespace Sector7.Puzzles.Terminal
{
    /// <summary>
    /// Thẻ từ định danh an ninh của Kỹ thuật viên trưởng (Chief Technician Keycard).
    /// </summary>
    public class KeycardItem : MonoBehaviour, IInteractable
    {
        [Header("Thông tin thẻ từ")]
        [SerializeField] private string keycardId = "KEYCARD_CHIEF_TECH_84";
        [SerializeField] private AudioClip pickupSfx;

        private static bool isPlayerPossessingCard = false;
        private bool isPickedUp = false;

        public static bool PlayerHasKeycard => isPlayerPossessingCard;
        public bool CanInteract => !isPickedUp;

        private void Awake()
        {
            isPlayerPossessingCard = false;
        }

        public string GetPromptText()
        {
            return "[E] Nhặt Thẻ Từ An Ninh (Kỹ Thuật Viên Trưởng)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isPickedUp) return;
            isPickedUp = true;
            isPlayerPossessingCard = true;

            if (pickupSfx != null)
            {
                AudioSource.PlayClipAtPoint(pickupSfx, transform.position);
            }

            // Ẩn thẻ từ trong thế giới game sau khi nhặt
            gameObject.SetActive(false);
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
