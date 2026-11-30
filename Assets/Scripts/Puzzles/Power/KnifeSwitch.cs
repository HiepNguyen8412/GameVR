using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;
using Sector7.UI;

namespace Sector7.Puzzles.Power
{
    /// <summary>
    /// Cầu dao điện cao thế hạng nặng (Heavy High-Voltage Knife Switch).
    /// Đóng cầu dao để cấp nguồn chính cho máy phát phụ.
    /// Yêu cầu toàn bộ quy trình khẩn cấp: Thay cầu chì -> Xả chốt khí nén -> Cắm pin -> Khóa ngàm kẹp.
    /// </summary>
    public class KnifeSwitch : MonoBehaviour, IInteractable
    {
        [Header("Bộ phận chuyển động")]
        [SerializeField] private Transform switchBladePivot;
        [SerializeField] private Vector3 closedRotation = new Vector3(65f, 0f, 0f);
        [SerializeField] private float throwDuration = 0.35f;

        [Header("Hiệu ứng hồ quang & Khói máy phát")]
        [SerializeField] private ParticleSystem arcSparks;
        [SerializeField] private Light arcFlashLight;
        [SerializeField] private ParticleSystem generatorExhaustSmoke;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip throwSound;

        [Header("Liên kết điều kiện")]
        [SerializeField] private PowerSocket powerSocket;

        private bool isThrown = false;

        public bool IsThrown => isThrown;
        public bool CanInteract => !isThrown;

        private void Awake()
        {
            if (switchBladePivot == null) switchBladePivot = transform.Find("Blade_Pivot") ?? transform;
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (powerSocket == null) powerSocket = FindAnyObjectByType<PowerSocket>();
            if (arcFlashLight != null) arcFlashLight.enabled = false;
        }

        public void Setup(
            Transform bladePivot,
            PowerSocket socket,
            ParticleSystem sparks = null,
            Light flashLight = null,
            ParticleSystem exhaustSmoke = null,
            AudioSource source = null)
        {
            if (bladePivot != null) switchBladePivot = bladePivot;
            if (socket != null) powerSocket = socket;
            if (sparks != null) arcSparks = sparks;
            if (flashLight != null) arcFlashLight = flashLight;
            if (exhaustSmoke != null) generatorExhaustSmoke = exhaustSmoke;
            if (source != null) audioSource = source;
        }

        public string GetPromptText()
        {
            if (isThrown) return "Cầu dao cao thế: ĐÃ ĐÓNG NGUỒN (Bus Online)";

            if (powerSocket != null && !powerSocket.IsReadyForKnifeSwitch)
            {
                return "Cầu dao cao thế [CẢNH BÁO: MẠCH HỞ - Cần hoàn tất lắp Pin & Cầu chì]";
            }

            return "[E] ĐÓNG CẦU DAO CAO THẾ (Throw Heavy Knife Switch)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            if (isThrown) return;

            if (powerSocket != null && !powerSocket.IsReadyForKnifeSwitch)
            {
                Sector7AudioSynthesizer.PlayClipOrSynth(
                    audioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.AccessDenied,
                    0.7f);

                string reason = powerSocket.GetMissingPrerequisitesDescription();
                Sector7HUD.Instance?.ShowSubtitle($"[HỆ THỐNG]: Mạch phụ tải hở! {reason}", 3.5f);
                return;
            }

            StartCoroutine(ThrowSwitchRoutine());
        }

        private IEnumerator ThrowSwitchRoutine()
        {
            isThrown = true;

            // Xoay cần gạt cầu dao sập vào ngàm đồng
            Quaternion startRot = switchBladePivot.localRotation;
            Quaternion targetRot = Quaternion.Euler(closedRotation);
            float elapsed = 0f;

            while (elapsed < throwDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / throwDuration);
                switchBladePivot.localRotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
            switchBladePivot.localRotation = targetRot;

            // Phóng tia lửa hồ quang điện chói lòa
            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                throwSound,
                Sector7AudioSynthesizer.SoundType.KnifeSwitchSnap,
                1.0f);

            if (arcSparks != null) arcSparks.Play();
            if (arcFlashLight != null)
            {
                arcFlashLight.enabled = true;
                arcFlashLight.intensity = 5.0f;
                arcFlashLight.color = new Color(0.4f, 0.8f, 1.0f);
            }

            yield return new WaitForSeconds(0.15f);
            if (arcFlashLight != null) arcFlashLight.enabled = false;

            // Máy phát nổ máy gầm vang và xả khói mù mịt từ ống xả
            if (generatorExhaustSmoke != null)
            {
                generatorExhaustSmoke.Play();
            }

            var genKinetics = FindAnyObjectByType<AuxiliaryGeneratorKinetics>();
            if (genKinetics != null)
            {
                genKinetics.PowerUpGenerator();
            }

            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                null,
                Sector7AudioSynthesizer.SoundType.GeneratorTurbineStart,
                1.0f);

            yield return new WaitForSeconds(0.6f);

            // Hoàn thành khởi động nguồn
            if (powerSocket != null)
            {
                powerSocket.TriggerGeneratorOnline();
            }
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }
    }
}
