using System;
using System.Collections;
using UnityEngine;
using Sector7.Interaction;
using Sector7.UI;

namespace Sector7.Core
{
    /// <summary>
    /// Cần gạt xả áp buồng khử trùng sinh học khẩn cấp (Emergency Decompression Purge Lever).
    /// Người chơi kéo cần gạt để khởi chạy quy trình giảm áp suất buồng xuống 0 kPa.
    /// </summary>
    public class DecompressionPurgeLever : MonoBehaviour, IInteractable
    {
        [Header("Bộ phận chuyển động")]
        [SerializeField] private Transform leverArm;
        [SerializeField] private Vector3 pulledRotation = new Vector3(55f, 0f, 0f);
        [SerializeField] private float pullDuration = 0.35f;

        [Header("Hiệu ứng & Âm thanh")]
        [SerializeField] private ParticleSystem airVentBurst;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip pullSound;

        [Header("Liên kết buồng")]
        [SerializeField] private DecompressionChamber decompressionChamber;

        private bool isPulled = false;

        public bool IsPulled => isPulled;
        public bool CanInteract => !isPulled;

        public event Action OnPurgeInitiated;

        private void Awake()
        {
            if (leverArm == null) leverArm = transform.Find("Lever_Arm") ?? transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (decompressionChamber == null) decompressionChamber = FindAnyObjectByType<DecompressionChamber>();
        }

        public void Setup(
            Transform arm,
            DecompressionChamber chamber,
            ParticleSystem ventVfx = null,
            AudioSource source = null)
        {
            if (arm != null) leverArm = arm;
            if (chamber != null) decompressionChamber = chamber;
            if (ventVfx != null) airVentBurst = ventVfx;
            if (source != null) audioSource = source;
        }

        public string GetPromptText()
        {
            return isPulled
                ? "Cần xả áp: ĐÃ KÍCH HOẠT (Purge Active)"
                : "[E] Kéo cần gạt xả áp khẩn cấp (Decompression Purge Lever)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isPulled) return;
            StartCoroutine(PullLeverRoutine());
        }

        private IEnumerator PullLeverRoutine()
        {
            isPulled = true;

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                pullSound,
                Sector7AudioSynthesizer.SoundType.PneumaticHiss,
                1.0f);

            if (airVentBurst != null) airVentBurst.Play();

            Quaternion startRot = leverArm.localRotation;
            Quaternion targetRot = Quaternion.Euler(pulledRotation);
            float elapsed = 0f;

            while (elapsed < pullDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / pullDuration);
                leverArm.localRotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
            leverArm.localRotation = targetRot;

            Sector7HUD.Instance?.ShowSubtitle("[CẢNH BÁO]: Đã xả áp buồng khử áp! Đồng hồ áp suất đang giảm về 0.", 3.5f);

            OnPurgeInitiated?.Invoke();

            if (decompressionChamber != null)
            {
                decompressionChamber.TriggerManualPurge();
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
