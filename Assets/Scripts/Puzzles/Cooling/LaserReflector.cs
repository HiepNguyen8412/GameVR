using System.Collections;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;

namespace Sector7.Puzzles.Cooling
{
    /// <summary>
    /// Bệ gương/thấu kính phản xạ quang học xoay được (Rotatable Optical Reflector).
    /// Người chơi bấm [E] để xoay góc 45 độ hoặc 90 độ nhằm chuyển hướng tia laser vào bộ làm mát.
    /// </summary>
    public class LaserReflector : MonoBehaviour, IInteractable
    {
        [Header("Cài đặt xoay")]
        [Tooltip("Transform của phần gương xoay")]
        [SerializeField] private Transform rotatingHead;

        [Tooltip("Góc xoay mỗi lần bấm (thường là 45 hoặc 90 độ)")]
        [SerializeField] private float rotationStep = 45f;

        [Tooltip("Tốc độ chuyển động xoay")]
        [SerializeField] private float rotationDuration = 0.25f;

        [Header("Âm thanh cơ khí")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip rotateClickSfx;

        private bool isRotating = false;
        private float currentYaw = 0f;
        private float targetYaw = 0f;
        private float basePitch = 0f;
        private float baseRoll = 0f;
        private Coroutine rotateCoroutine;

        public bool CanInteract => true;

        private void Awake()
        {
            if (rotatingHead == null)
            {
                Transform mirrorChild = transform.Find("Mirror_Surface");
                rotatingHead = mirrorChild != null ? mirrorChild : transform;
            }
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

            SyncYawFromHead();
        }

        public void SetupHead(Transform head, float step = 45f)
        {
            rotatingHead = head != null ? head : transform;
            rotationStep = step;
            SyncYawFromHead();
        }

        private void SyncYawFromHead()
        {
            if (rotatingHead == null) return;
            Vector3 euler = rotatingHead.localEulerAngles;
            basePitch = euler.x;
            baseRoll = euler.z;
            currentYaw = euler.y;
            targetYaw = euler.y;
        }

        public string GetPromptText()
        {
            return $"[E] Xoay Gương Phản Xạ ({rotationStep}°)";
        }

        public void OnInteract(PlayerInteractor interactor)
        {
            Sector7AudioSynthesizer.PlayClipOrSynth(
                audioSource,
                rotateClickSfx,
                Sector7AudioSynthesizer.SoundType.KeyClick,
                0.7f);

            targetYaw += rotationStep;

            if (rotateCoroutine != null)
            {
                StopCoroutine(rotateCoroutine);
            }
            rotateCoroutine = StartCoroutine(RotateToTargetRoutine());
        }

        public void OnHoverEnter() { }
        public void OnHoverExit() { }

        private IEnumerator RotateToTargetRoutine()
        {
            isRotating = true;

            float startYaw = currentYaw;
            float endYaw = targetYaw;
            float elapsed = 0f;

            while (elapsed < rotationDuration)
            {
                elapsed += Time.deltaTime;
                float t = rotationDuration > 0f ? Mathf.SmoothStep(0f, 1f, elapsed / rotationDuration) : 1f;
                currentYaw = Mathf.Lerp(startYaw, endYaw, t);
                if (rotatingHead != null)
                {
                    rotatingHead.localEulerAngles = new Vector3(basePitch, currentYaw, baseRoll);
                }
                yield return null;
            }

            targetYaw = Mathf.Repeat(endYaw, 360f);
            currentYaw = targetYaw;
            if (rotatingHead != null)
            {
                rotatingHead.localEulerAngles = new Vector3(basePitch, currentYaw, baseRoll);
            }

            isRotating = false;
            rotateCoroutine = null;
        }
    }
}
