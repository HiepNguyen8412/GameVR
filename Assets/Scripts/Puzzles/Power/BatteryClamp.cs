using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;

namespace Sector7.Puzzles.Power
{
    /// <summary>
    /// Ngàm kẹp khóa giữ Lõi Pin Năng Lượng (Battery Cell Locking Clamp).
    /// Người chơi gạt ngàm khóa chặt pin vào ổ cắm để tiếp xúc điện hoàn chỉnh.
    /// </summary>
    public class BatteryClamp : MonoBehaviour, IInteractable
    {
        [Header("Transform ngàm khóa")]
        [SerializeField] private Transform clampArm;
        [SerializeField] private Vector3 lockedRotation = new Vector3(-80f, 0f, 0f);
        [SerializeField] private float clampDuration = 0.3f;

        [Header("Âm thanh & Phản hồi")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip clampSound;

        [Header("Trạng thái")]
        [SerializeField] private bool isLocked = false;
        [SerializeField] private bool canLock = false; // Chỉ cho phép khóa khi pin đã cắm

        public bool IsLocked => isLocked;
        public bool CanInteract => canLock && !isLocked;

        public event System.Action OnClampLocked;

        private void Awake()
        {
            if (clampArm == null) clampArm = transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
        }

        public void Setup(Transform arm, AudioSource source = null)
        {
            if (arm != null) clampArm = arm;
            if (source != null) audioSource = source;
        }

        public void SetReadyToLock(bool ready)
        {
            canLock = ready;
        }

        public string GetPromptText()
        {
            if (isLocked) return "Ngàm khóa pin: ĐÃ KHÓA CHẶT (Clamp Locked)";
            if (!canLock) return "Ngàm giữ pin (Cần lắp Lõi Pin trước)";
            return "[E] Khóa ngàm giữ Lõi Pin (Lock Battery Clamp)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (!canLock || isLocked) return;
            StartCoroutine(LockClampRoutine());
        }

        private IEnumerator LockClampRoutine()
        {
            isLocked = true;

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                clampSound,
                Sector7AudioSynthesizer.SoundType.BoltUnlock,
                0.9f);

            Quaternion startRot = clampArm.localRotation;
            Quaternion targetRot = Quaternion.Euler(lockedRotation);
            float elapsed = 0f;

            while (elapsed < clampDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / clampDuration);
                clampArm.localRotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
            clampArm.localRotation = targetRot;

            OnClampLocked?.Invoke();
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
