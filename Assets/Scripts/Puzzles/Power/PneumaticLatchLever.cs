using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;

namespace Sector7.Puzzles.Power
{
    /// <summary>
    /// Cần gạt xả chốt khí nén (Pneumatic Latch Lever).
    /// Kéo cần gạt để xả áp lực khí nén mở nắp khóa khay pin máy phát điện phụ.
    /// </summary>
    public class PneumaticLatchLever : MonoBehaviour, IInteractable
    {
        [Header("Chuyển động cần gạt")]
        [SerializeField] private Transform leverHandle;
        [SerializeField] private Vector3 releasedRotation = new Vector3(50f, 0f, 0f);
        [SerializeField] private float pullDuration = 0.35f;

        [Header("Hiệu ứng & Âm thanh")]
        [SerializeField] private ParticleSystem airVentParticles;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip pullSound;

        [Header("Trạng thái")]
        [SerializeField] private bool isPulled = false;

        public bool IsPulled => isPulled;
        public bool CanInteract => !isPulled;

        public event System.Action OnLeverPulled;

        private void Awake()
        {
            if (leverHandle == null) leverHandle = transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
        }

        public void Setup(Transform handle, ParticleSystem ventVfx = null, AudioSource source = null)
        {
            if (handle != null) leverHandle = handle;
            if (ventVfx != null) airVentParticles = ventVfx;
            if (source != null) audioSource = source;
        }

        public string GetPromptText()
        {
            return isPulled
                ? "Cần xả khí nén: ĐÃ MỞ CHỐT (Pneumatic Latch Released)"
                : "[E] Kéo cần gạt xả chốt khí nén (Pull Pneumatic Latch Lever)";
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

            if (airVentParticles != null)
            {
                airVentParticles.Play();
            }

            Quaternion startRot = leverHandle.localRotation;
            Quaternion targetRot = Quaternion.Euler(releasedRotation);
            float elapsed = 0f;

            while (elapsed < pullDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / pullDuration);
                leverHandle.localRotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
            leverHandle.localRotation = targetRot;

            OnLeverPulled?.Invoke();
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
