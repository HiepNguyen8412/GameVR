using System.Collections;
using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// Sliding bulkhead door connecting facility rooms.
    /// Supports automatic/programmatic opening, locking/unlocking, LED status lights, and audio feedback.
    /// </summary>
    public class BulkheadDoor : MonoBehaviour
    {
        [Header("Door Configuration")]
        [SerializeField] private string doorId = "BulkheadDoor";
        [SerializeField] private bool isLocked = true;
        [SerializeField] private bool isOpen = false;
        [SerializeField] private float slideDuration = 2.0f;

        [Header("Sliding Panels")]
        [Tooltip("Primary sliding panel (moves left or up)")]
        [SerializeField] private Transform leftDoorPanel;
        [SerializeField] private Vector3 leftOpenOffset = new Vector3(-1.6f, 0, 0);

        [Tooltip("Optional right sliding panel for two-wing doors")]
        [SerializeField] private Transform rightDoorPanel;
        [SerializeField] private Vector3 rightOpenOffset = new Vector3(1.6f, 0, 0);

        [Header("Visuals & Status")]
        [SerializeField] private Renderer statusLedRenderer;
        [SerializeField] private Light statusPointLight;
        [SerializeField] private Material lockedMaterial;
        [SerializeField] private Material unlockedMaterial;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip openClip;
        [SerializeField] private AudioClip closeClip;
        [SerializeField] private AudioClip unlockClip;

        private Vector3 leftInitialPos;
        private Vector3 rightInitialPos;
        private Coroutine slideCoroutine;

        public string DoorId => doorId;
        public bool IsLocked => isLocked;
        public bool IsOpen => isOpen;

        private void Awake()
        {
            if (leftDoorPanel != null) leftInitialPos = leftDoorPanel.localPosition;
            if (rightDoorPanel != null) rightInitialPos = rightDoorPanel.localPosition;

            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            }

            EnsureMaterials();
            UpdateVisuals();
        }

        private void Start()
        {
            if (isOpen)
            {
                // Apply open position immediately if set to start open
                if (leftDoorPanel != null) leftDoorPanel.localPosition = leftInitialPos + leftOpenOffset;
                if (rightDoorPanel != null) rightDoorPanel.localPosition = rightInitialPos + rightOpenOffset;
                UpdateVisuals();
            }
        }

        public void SetupReferences(
            string id,
            Transform leftPanel,
            Vector3 leftOffset,
            Transform rightPanel,
            Vector3 rightOffset,
            Renderer ledRenderer,
            Light ledLight,
            Material lockedMat,
            Material unlockedMat,
            AudioSource audioSrc,
            AudioClip openSfx,
            AudioClip unlockSfx)
        {
            doorId = id;
            leftDoorPanel = leftPanel;
            leftOpenOffset = leftOffset;
            rightDoorPanel = rightPanel;
            rightOpenOffset = rightOffset;
            statusLedRenderer = ledRenderer;
            statusPointLight = ledLight;
            lockedMaterial = lockedMat;
            unlockedMaterial = unlockedMat;
            audioSource = audioSrc;
            openClip = openSfx;
            unlockClip = unlockSfx;

            if (leftDoorPanel != null) leftInitialPos = leftDoorPanel.localPosition;
            if (rightDoorPanel != null) rightInitialPos = rightDoorPanel.localPosition;

            UpdateVisuals();
        }

        private void EnsureMaterials()
        {
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit") 
                            ?? Shader.Find("Standard") 
                            ?? Shader.Find("Diffuse");

            if (lockedMaterial == null && litShader != null)
            {
                lockedMaterial = new Material(litShader);
                lockedMaterial.color = Color.red;
                lockedMaterial.EnableKeyword("_EMISSION");
                lockedMaterial.SetColor("_EmissionColor", Color.red * 2.0f);
            }

            if (unlockedMaterial == null && litShader != null)
            {
                unlockedMaterial = new Material(litShader);
                unlockedMaterial.color = Color.green;
                unlockedMaterial.EnableKeyword("_EMISSION");
                unlockedMaterial.SetColor("_EmissionColor", Color.green * 2.0f);
            }
        }

        public void Unlock()
        {
            if (!isLocked) return;
            isLocked = false;
            if (audioSource != null && unlockClip != null)
            {
                audioSource.PlayOneShot(unlockClip);
            }
            UpdateVisuals();
            Debug.Log($"[BulkheadDoor] {doorId} Unlocked.");
        }

        public void Lock()
        {
            isLocked = true;
            UpdateVisuals();
            Debug.Log($"[BulkheadDoor] {doorId} Locked.");
        }

        public void UnlockAndOpen()
        {
            Unlock();
            OpenDoor();
        }

        public void OpenDoor()
        {
            if (isOpen) return;
            if (isLocked)
            {
                Debug.LogWarning($"[BulkheadDoor] Cannot open {doorId}: door is locked.");
                return;
            }

            isOpen = true;
            UpdateVisuals();

            if (audioSource != null && openClip != null)
            {
                audioSource.PlayOneShot(openClip);
            }

            if (slideCoroutine != null) StopCoroutine(slideCoroutine);
            slideCoroutine = StartCoroutine(SlideRoutine(true));
            Debug.Log($"[BulkheadDoor] {doorId} Opening...");
        }

        public void CloseDoor()
        {
            if (!isOpen) return;

            isOpen = false;
            UpdateVisuals();

            if (audioSource != null && (closeClip != null || openClip != null))
            {
                audioSource.PlayOneShot(closeClip != null ? closeClip : openClip);
            }

            if (slideCoroutine != null) StopCoroutine(slideCoroutine);
            slideCoroutine = StartCoroutine(SlideRoutine(false));
            Debug.Log($"[BulkheadDoor] {doorId} Closing...");
        }

        private IEnumerator SlideRoutine(bool open)
        {
            float elapsed = 0f;
            Vector3 leftStart = leftDoorPanel != null ? leftDoorPanel.localPosition : Vector3.zero;
            Vector3 leftTarget = open ? (leftInitialPos + leftOpenOffset) : leftInitialPos;

            Vector3 rightStart = rightDoorPanel != null ? rightDoorPanel.localPosition : Vector3.zero;
            Vector3 rightTarget = open ? (rightInitialPos + rightOpenOffset) : rightInitialPos;

            while (elapsed < slideDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / slideDuration);

                if (leftDoorPanel != null)
                    leftDoorPanel.localPosition = Vector3.Lerp(leftStart, leftTarget, t);

                if (rightDoorPanel != null)
                    rightDoorPanel.localPosition = Vector3.Lerp(rightStart, rightTarget, t);

                yield return null;
            }

            if (leftDoorPanel != null) leftDoorPanel.localPosition = leftTarget;
            if (rightDoorPanel != null) rightDoorPanel.localPosition = rightTarget;
            slideCoroutine = null;
        }

        public void SetInitialState(bool startOpen, bool startLocked)
        {
            isOpen = startOpen;
            isLocked = startLocked;
            if (leftDoorPanel != null)
            {
                if (leftInitialPos == Vector3.zero) leftInitialPos = leftDoorPanel.localPosition;
                leftDoorPanel.localPosition = isOpen ? (leftInitialPos + leftOpenOffset) : leftInitialPos;
            }
            if (rightDoorPanel != null)
            {
                if (rightInitialPos == Vector3.zero) rightInitialPos = rightDoorPanel.localPosition;
                rightDoorPanel.localPosition = isOpen ? (rightInitialPos + rightOpenOffset) : rightInitialPos;
            }
            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            Material targetMat = isLocked ? lockedMaterial : unlockedMaterial;
            Color targetLightCol = isLocked ? Color.red : Color.green;

            if (statusLedRenderer != null && targetMat != null)
            {
                statusLedRenderer.sharedMaterial = targetMat;
            }

            if (statusPointLight != null)
            {
                statusPointLight.color = targetLightCol;
            }
        }
    }
}
