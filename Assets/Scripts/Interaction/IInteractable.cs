using UnityEngine;

namespace Sector7.Interaction
{
    /// <summary>
    /// Giao diện chuẩn cho tất cả các đối tượng có thể tương tác trong Sector 7.
    /// Hỗ trợ cả góc nhìn thứ nhất (PC) và mở rộng cho VR (Ray/Direct Interactor).
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// Chuỗi văn bản hiển thị khi người chơi nhìn vào vật thể (ví dụ: "[E] Xoay gương phản xạ").
        /// </summary>
        string GetPromptText();

        /// <summary>
        /// Kiểm tra vật thể hiện tại có cho phép tương tác không.
        /// </summary>
        bool CanInteract { get; }

        /// <summary>
        /// Kích hoạt khi người chơi nhấn phím tương tác.
        /// </summary>
        /// <param name="interactor">Tham chiếu đến thành phần tương tác của người chơi</param>
        void OnInteract(PlayerInteractor interactor);

        /// <summary>
        /// Gọi khi tâm ngắm vừa bắt đầu chỉ vào vật thể.
        /// </summary>
        void OnHoverEnter();

        /// <summary>
        /// Gọi khi tâm ngắm rời khỏi vật thể.
        /// </summary>
        void OnHoverExit();
    }
}
