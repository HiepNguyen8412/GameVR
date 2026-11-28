using System.Collections.Generic;
using UnityEngine;
using Sector7.Core;

namespace Sector7.Puzzles.Cooling
{
    /// <summary>
    /// Nguồn phát tia Laser quang học công suất cao (Laser Emitter).
    /// Tự động kích hoạt khi có điện (Giai đoạn 1 hoàn thành).
    /// Tính toán phản xạ tia qua các tấm gương LaserReflector và kích hoạt LaserReceiver.
    /// Tự động khởi tạo vật liệu phát sáng nếu chưa được gán trong Inspector.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class LaserEmitter : MonoBehaviour
    {
        [Header("Cài đặt tia laser")]
        [Tooltip("Số lần phản xạ tối đa qua các gương")]
        [SerializeField] private int maxReflections = 8;

        [Tooltip("Tầm bắn tối đa của mỗi đoạn tia")]
        [SerializeField] private float maxDistance = 35f;

        [Tooltip("Lớp vật thể có thể chắn tia hoặc phản xạ")]
        [SerializeField] private LayerMask collisionLayers = ~0;

        [Header("Hiệu ứng va đập (Hit Impact VFX)")]
        [SerializeField] private ParticleSystem hitSparksVfx;
        [SerializeField] private Light emitterNozzleLight;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip laserHumSfx;

        private LineRenderer lineRenderer;
        private List<Vector3> laserPoints = new List<Vector3>();

        private void Awake()
        {
            lineRenderer = GetComponent<LineRenderer>();
            lineRenderer.useWorldSpace = true;
            lineRenderer.startWidth = 0.05f;
            lineRenderer.endWidth = 0.05f;

            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

            EnsureLaserMaterial();

            if (hitSparksVfx != null && hitSparksVfx.isPlaying)
            {
                hitSparksVfx.Stop();
            }
        }

        public void SetupReferences(
            Material laserBeamMaterial,
            ParticleSystem hitSparks = null,
            Light nozzleLight = null,
            AudioSource source = null)
        {
            if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>();
            if (laserBeamMaterial != null && lineRenderer != null)
            {
                lineRenderer.sharedMaterial = laserBeamMaterial;
            }
            if (hitSparks != null) hitSparksVfx = hitSparks;
            if (nozzleLight != null) emitterNozzleLight = nozzleLight;
            if (source != null) audioSource = source;
        }

        private void EnsureLaserMaterial()
        {
            // Giữ nguyên vật liệu đã gán (ví dụ Mat_Laser_Beam) nếu hợp lệ và không phải vật liệu mặc định
            if (lineRenderer.sharedMaterial != null && !lineRenderer.sharedMaterial.name.Contains("Default"))
            {
                return;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit")
                         ?? Shader.Find("Unlit/Color")
                         ?? Shader.Find("Sprites/Default");

            if (shader != null)
            {
                Material laserMat = new Material(shader);
                laserMat.color = new Color(0.1f, 0.9f, 1.0f, 1f); // Xanh ngọc Cyan
                lineRenderer.material = laserMat;
            }
        }

        private void Update()
        {
            // Tia laser chỉ hoạt động khi máy phát điện phụ đã được bật
            bool hasPower = Sector7GameManager.Instance != null && Sector7GameManager.Instance.IsPowerRestored;

            if (!hasPower)
            {
                lineRenderer.enabled = false;
                if (emitterNozzleLight != null) emitterNozzleLight.enabled = false;
                if (hitSparksVfx != null && hitSparksVfx.isPlaying) hitSparksVfx.Stop();
                if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
                return;
            }

            lineRenderer.enabled = true;
            if (emitterNozzleLight != null) emitterNozzleLight.enabled = true;

            // Âm thanh tia laser
            if (audioSource != null && !audioSource.isPlaying)
            {
                Sector7AudioSynthesizer.PlayLoopOrSynth(audioSource, laserHumSfx, Sector7AudioSynthesizer.SoundType.LaserHum, 0.35f);
            }

            CastLaserBeam();
        }

        private void CastLaserBeam()
        {
            laserPoints.Clear();
            laserPoints.Add(transform.position);

            Vector3 currentOrigin = transform.position;
            Vector3 currentDirection = transform.forward;
            bool showHitSparks = false;
            Vector3 sparkPos = Vector3.zero;
            Quaternion sparkRot = Quaternion.identity;

            for (int i = 0; i < maxReflections; i++)
            {
                Ray ray = new Ray(currentOrigin, currentDirection);
                if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, collisionLayers, QueryTriggerInteraction.Ignore))
                {
                    laserPoints.Add(hit.point);

                    // Kiểm tra trúng gương phản xạ
                    LaserReflector reflector = hit.collider.GetComponentInParent<LaserReflector>();
                    if (reflector != null)
                    {
                        // Phản xạ tia theo pháp tuyến bề mặt gương
                        currentDirection = Vector3.Reflect(currentDirection, hit.normal);
                        currentOrigin = hit.point + currentDirection * 0.005f;
                        continue;
                    }

                    // Kiểm tra trúng bộ làm mát
                    LaserReceiver receiver = hit.collider.GetComponentInParent<LaserReceiver>();
                    if (receiver != null)
                    {
                        receiver.ReceiveLaserBeam();
                    }

                    // Đặt hiệu ứng tia lửa tại điểm va chạm cuối
                    showHitSparks = true;
                    sparkPos = hit.point;
                    sparkRot = Quaternion.LookRotation(hit.normal);
                    break;
                }
                else
                {
                    laserPoints.Add(currentOrigin + currentDirection * maxDistance);
                    break;
                }
            }

            if (hitSparksVfx != null)
            {
                if (showHitSparks)
                {
                    hitSparksVfx.transform.position = sparkPos;
                    hitSparksVfx.transform.rotation = sparkRot;
                    if (!hitSparksVfx.isPlaying) hitSparksVfx.Play();
                }
                else if (hitSparksVfx.isPlaying)
                {
                    hitSparksVfx.Stop();
                }
            }

            lineRenderer.positionCount = laserPoints.Count;
            lineRenderer.SetPositions(laserPoints.ToArray());
        }
    }
}
