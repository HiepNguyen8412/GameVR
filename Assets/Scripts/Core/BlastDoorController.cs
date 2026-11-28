using System.Collections;
using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// Điều khiển Cửa Thoát Hiểm Khẩn Cấp Chịu Lực (Blast Door).
    /// Quản lý 3 chốt an toàn thủy lực, hệ thống đèn trạng thái LED và cơ chế trượt mở cửa.
    /// Tự động tìm kiếm các bộ phận con và sinh vật liệu LED phát sáng nếu chưa được gán.
    /// </summary>
    public class BlastDoorController : MonoBehaviour
    {
        [System.Serializable]
        public class BoltMechanism
        {
            public string name = "Bolt";
            [Tooltip("Transform của chốt cơ khí")]
            public Transform boltTransform;
            [Tooltip("Khoảng cách thụt lùi khi mở chốt")]
            public Vector3 retractOffset = new Vector3(-0.35f, 0, 0);

            [Tooltip("Renderer chứa vật liệu phát sáng của đèn LED")]
            public Renderer statusLedRenderer;
            [Tooltip("Ánh sáng điểm bổ trợ (Point Light)")]
            public Light statusPointLight;

            [HideInInspector] public Vector3 initialLocalPos;
            [HideInInspector] public bool isUnlocked = false;
        }

        [Header("3 Chốt Thủy Lực")]
        [SerializeField] private BoltMechanism boltPower = new BoltMechanism { name = "Bolt_01_Power" };
        [SerializeField] private BoltMechanism boltCooling = new BoltMechanism { name = "Bolt_02_Cooling" };
        [SerializeField] private BoltMechanism boltAuth = new BoltMechanism { name = "Bolt_03_Auth" };

        [Header("Vật liệu trạng thái LED")]
        [SerializeField] private Material ledLockedMaterial;    // Màu Đỏ
        [SerializeField] private Material ledUnlockedMaterial;  // Màu Xanh Lá

        [Header("Cánh cửa thép trượt")]
        [Tooltip("Cánh cửa bên trái")]
        [SerializeField] private Transform leftDoorPanel;
        [SerializeField] private Vector3 leftDoorOpenOffset = new Vector3(-1.8f, 0, 0);

        [Tooltip("Cánh cửa bên phải")]
        [SerializeField] private Transform rightDoorPanel;
        [SerializeField] private Vector3 rightDoorOpenOffset = new Vector3(1.8f, 0, 0);

        [SerializeField] private float doorOpenDuration = 3.5f;

        [Header("Âm thanh cơ khí")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip boltUnlockSfx;
        [SerializeField] private AudioClip doorAlarmSfx;
        [SerializeField] private AudioClip doorSlideSfx;

        private Vector3 leftDoorInitialPos;
        private Vector3 rightDoorInitialPos;
        private bool isDoorOpening = false;

        public bool IsAllBoltsUnlocked => boltPower.isUnlocked && boltCooling.isUnlocked && boltAuth.isUnlocked;

        private void Awake()
        {
            EnsureMaterials();
            AutoDetectComponentsIfEmpty();

            InitBolt(boltPower);
            InitBolt(boltCooling);
            InitBolt(boltAuth);

            if (leftDoorPanel != null) leftDoorInitialPos = leftDoorPanel.localPosition;
            if (rightDoorPanel != null) rightDoorInitialPos = rightDoorPanel.localPosition;

            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        private void EnsureMaterials()
        {
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit") 
                            ?? Shader.Find("Standard") 
                            ?? Shader.Find("Diffuse");

            if (ledLockedMaterial == null && litShader != null)
            {
                ledLockedMaterial = new Material(litShader);
                ledLockedMaterial.color = Color.red;
                ledLockedMaterial.EnableKeyword("_EMISSION");
                ledLockedMaterial.SetColor("_EmissionColor", Color.red * 2.5f);
            }

            if (ledUnlockedMaterial == null && litShader != null)
            {
                ledUnlockedMaterial = new Material(litShader);
                ledUnlockedMaterial.color = Color.green;
                ledUnlockedMaterial.EnableKeyword("_EMISSION");
                ledUnlockedMaterial.SetColor("_EmissionColor", Color.green * 2.5f);
            }
        }

        private void AutoDetectComponentsIfEmpty()
        {
            // Tự động tìm cánh cửa trái/phải nếu chưa gán
            if (leftDoorPanel == null)
            {
                var t = transform.Find("Left_Door_Panel");
                if (t != null) leftDoorPanel = t;
            }
            if (rightDoorPanel == null)
            {
                var t = transform.Find("Right_Door_Panel");
                if (t != null) rightDoorPanel = t;
            }

            // Tự động tìm 3 chốt nếu chưa gán
            if (boltPower.boltTransform == null)
            {
                var b1 = transform.Find("Hydraulic_Bolt_01");
                if (b1 != null) boltPower.boltTransform = b1;
            }
            if (boltCooling.boltTransform == null)
            {
                var b2 = transform.Find("Hydraulic_Bolt_02");
                if (b2 != null) boltCooling.boltTransform = b2;
            }
            if (boltAuth.boltTransform == null)
            {
                var b3 = transform.Find("Hydraulic_Bolt_03");
                if (b3 != null) boltAuth.boltTransform = b3;
            }

            // Tự động tìm đèn LED
            if (boltPower.statusLedRenderer == null)
            {
                var led1 = transform.Find("Bolt_LED_01");
                if (led1 != null) boltPower.statusLedRenderer = led1.GetComponent<Renderer>();
            }
            if (boltCooling.statusLedRenderer == null)
            {
                var led2 = transform.Find("Bolt_LED_02");
                if (led2 != null) boltCooling.statusLedRenderer = led2.GetComponent<Renderer>();
            }
            if (boltAuth.statusLedRenderer == null)
            {
                var led3 = transform.Find("Bolt_LED_03");
                if (led3 != null) boltAuth.statusLedRenderer = led3.GetComponent<Renderer>();
            }
        }

        public void SetupMechanisms(Transform leftDoor, Transform rightDoor, BoltMechanism b1, BoltMechanism b2, BoltMechanism b3)
        {
            leftDoorPanel = leftDoor;
            rightDoorPanel = rightDoor;
            boltPower = b1;
            boltCooling = b2;
            boltAuth = b3;
        }

        private void InitBolt(BoltMechanism bolt)
        {
            if (bolt.boltTransform != null)
            {
                bolt.initialLocalPos = bolt.boltTransform.localPosition;
            }
            SetLedVisual(bolt, false);
        }

        public void UnlockBolt1_Power()
        {
            if (!boltPower.isUnlocked)
            {
                StartCoroutine(AnimateUnlockBolt(boltPower));
            }
        }

        public void UnlockBolt2_Cooling()
        {
            if (!boltCooling.isUnlocked)
            {
                StartCoroutine(AnimateUnlockBolt(boltCooling));
            }
        }

        public void UnlockBolt3_Personnel()
        {
            if (!boltAuth.isUnlocked)
            {
                StartCoroutine(AnimateUnlockBolt(boltAuth));
            }
        }

        private IEnumerator AnimateUnlockBolt(BoltMechanism bolt)
        {
            bolt.isUnlocked = true;

            // Âm thanh cơ khí thụt chốt
            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, boltUnlockSfx, Sector7AudioSynthesizer.SoundType.BoltUnlock);

            // Hoạt ảnh chốt thụt lùi vào khung
            if (bolt.boltTransform != null)
            {
                Vector3 startPos = bolt.boltTransform.localPosition;
                Vector3 targetPos = bolt.initialLocalPos + bolt.retractOffset;
                float elapsed = 0f;
                float duration = 0.8f;

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0, 1, elapsed / duration);
                    bolt.boltTransform.localPosition = Vector3.Lerp(startPos, targetPos, t);
                    yield return null;
                }
                bolt.boltTransform.localPosition = targetPos;
            }

            // Đổi đèn LED sang màu xanh
            SetLedVisual(bolt, true);

            // Kiểm tra mở cửa chính nếu cả 3 chốt đã mở
            if (IsAllBoltsUnlocked && !isDoorOpening)
            {
                yield return new WaitForSeconds(1.0f);
                StartCoroutine(OpenBlastDoorRoutine());
            }
        }

        private void SetLedVisual(BoltMechanism bolt, bool isUnlocked)
        {
            if (bolt.statusLedRenderer != null)
            {
                bolt.statusLedRenderer.material = isUnlocked ? ledUnlockedMaterial : ledLockedMaterial;
            }

            if (bolt.statusPointLight != null)
            {
                bolt.statusPointLight.color = isUnlocked ? Color.green : Color.red;
            }
        }

        private IEnumerator OpenBlastDoorRoutine()
        {
            isDoorOpening = true;

            Sector7AudioSynthesizer.PlayClipOrSynth(audioSource, doorAlarmSfx, Sector7AudioSynthesizer.SoundType.RadioChime);
            Sector7AudioSynthesizer.PlayLoopOrSynth(audioSource, doorSlideSfx, Sector7AudioSynthesizer.SoundType.DoorSlide, 0.6f);

            float elapsed = 0f;
            while (elapsed < doorOpenDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0, 1, elapsed / doorOpenDuration);

                if (leftDoorPanel != null)
                {
                    leftDoorPanel.localPosition = Vector3.Lerp(leftDoorInitialPos, leftDoorInitialPos + leftDoorOpenOffset, t);
                }

                if (rightDoorPanel != null)
                {
                    rightDoorPanel.localPosition = Vector3.Lerp(rightDoorInitialPos, rightDoorInitialPos + rightDoorOpenOffset, t);
                }

                yield return null;
            }

            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
            }

            // Thông báo Game Manager mở cửa hoàn tất
            Sector7GameManager.Instance?.OnBlastDoorFullyOpened();
        }
    }
}
