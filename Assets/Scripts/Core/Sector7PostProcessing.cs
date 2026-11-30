using System;
using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// Cinematic VR Post-Processing for Sector 7:
    /// - ACES Filmic Tonemapping (rich contrast, deep blacks, high dynamic range)
    /// - Multi-tap Threshold Bloom (makes lasers, core glow, and warning LEDs bleed light)
    /// - Screen-space Contact AO (firm grounding of objects onto floor/walls)
    /// - Subtle Cinematic Camera Vignette
    /// </summary>
    [ExecuteInEditMode]
    [RequireComponent(typeof(Camera))]
    [AddComponentMenu("Sector 7/Cinematic Post Processing")]
    public class Sector7PostProcessing : MonoBehaviour
    {
        [Header("Cinematic Tonemapping (ACES)")]
        [Tooltip("Master exposure multiplier for dramatic industrial contrast")]
        [Range(0.5f, 3.0f)]
        public float exposure = 1.15f;

        [Tooltip("Enable ACES filmic s-curve tonemapping (Alyx/Dead Space standard)")]
        public bool enableACES = true;

        [Header("Threshold Bloom")]
        public bool enableBloom = true;

        [Tooltip("Luminance threshold above which pixels glow")]
        [Range(0.1f, 2.0f)]
        public float bloomThreshold = 0.65f;

        [Tooltip("Bloom glow intensity")]
        [Range(0.0f, 3.0f)]
        public float bloomIntensity = 0.90f;

        [Tooltip("Blur spread radius for bloom dispersion")]
        [Range(0.5f, 5.0f)]
        public float bloomRadius = 2.2f;

        [Header("Screen-Space Contact AO")]
        public bool enableContactAO = true;

        [Tooltip("Contact ambient occlusion darkening intensity")]
        [Range(0.0f, 2.0f)]
        public float contactAOIntensity = 0.55f;

        [Tooltip("Sampling radius for depth contact detection")]
        [Range(0.5f, 4.0f)]
        public float contactAORadius = 1.8f;

        [Header("Cinematic Vignette")]
        public bool enableVignette = true;

        [Tooltip("Edge darkening intensity")]
        [Range(0.0f, 1.0f)]
        public float vignetteIntensity = 0.32f;

        [Tooltip("Vignette softness / falloff curve")]
        [Range(0.1f, 1.0f)]
        public float vignetteSmoothness = 0.45f;

        [Header("Shader Reference")]
        [SerializeField] private Shader postProcessShader;

        private Material postProcessMat;
        private Camera targetCamera;

        private void Awake()
        {
            SetupCameraDepth();
        }

        private void OnEnable()
        {
            SetupCameraDepth();
            InitMaterial();
        }

        private void OnDisable()
        {
            CleanupMaterial();
        }

        private void OnDestroy()
        {
            CleanupMaterial();
        }

        private void SetupCameraDepth()
        {
            if (targetCamera == null)
            {
                targetCamera = GetComponent<Camera>();
            }
            if (targetCamera != null)
            {
                targetCamera.depthTextureMode |= DepthTextureMode.Depth;
            }
        }

        private void InitMaterial()
        {
            if (postProcessShader == null)
            {
                postProcessShader = Shader.Find("Hidden/Sector7PostProcessing");
            }

            if (postProcessShader != null)
            {
                if (postProcessMat == null || postProcessMat.shader != postProcessShader)
                {
                    postProcessMat = new Material(postProcessShader)
                    {
                        hideFlags = HideFlags.DontSave
                    };
                }
            }
        }

        private void CleanupMaterial()
        {
            if (postProcessMat != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(postProcessMat);
                }
                else
                {
                    DestroyImmediate(postProcessMat);
                }
                postProcessMat = null;
            }
        }

        /// <summary>
        /// Explicit processing method that can be called from editor verify scripts or camera pipelines.
        /// </summary>
        public void Process(RenderTexture src, RenderTexture dest)
        {
            InitMaterial();
            if (postProcessMat == null || src == null || dest == null)
            {
                if (src != null && dest != null)
                {
                    Graphics.Blit(src, dest);
                }
                return;
            }

            // Half-resolution buffers for bloom extraction and separable blur
            int bw = Mathf.Max(2, src.width / 2);
            int bh = Mathf.Max(2, src.height / 2);
            RenderTextureFormat rtFormat = src.format;

            RenderTexture brightRT = RenderTexture.GetTemporary(bw, bh, 0, rtFormat);
            RenderTexture blurRT1 = RenderTexture.GetTemporary(bw / 2, bh / 2, 0, rtFormat);
            RenderTexture blurRT2 = RenderTexture.GetTemporary(bw / 2, bh / 2, 0, rtFormat);

            try
            {
                postProcessMat.SetFloat("_Exposure", exposure);
                postProcessMat.SetFloat("_BloomThreshold", enableBloom ? bloomThreshold : 999.0f);
                postProcessMat.SetFloat("_BloomIntensity", enableBloom ? bloomIntensity : 0.0f);
                postProcessMat.SetFloat("_BloomRadius", bloomRadius);
                postProcessMat.SetFloat("_ContactAOIntensity", enableContactAO ? contactAOIntensity : 0.0f);
                postProcessMat.SetFloat("_ContactAORadius", contactAORadius);
                postProcessMat.SetFloat("_VignetteIntensity", enableVignette ? vignetteIntensity : 0.0f);
                postProcessMat.SetFloat("_VignetteSmoothness", vignetteSmoothness);
                postProcessMat.SetFloat("_EnableACES", enableACES ? 1.0f : 0.0f);

                // Pass 0: Bright extraction
                Graphics.Blit(src, brightRT, postProcessMat, 0);

                // Pass 1: Horizontal Gaussian blur
                Graphics.Blit(brightRT, blurRT1, postProcessMat, 1);

                // Pass 2: Vertical Gaussian blur
                Graphics.Blit(blurRT1, blurRT2, postProcessMat, 2);

                // Pass 3: Composite bloom + contact AO + ACES tonemapping + vignette
                postProcessMat.SetTexture("_BloomTex", blurRT2);
                Graphics.Blit(src, dest, postProcessMat, 3);
            }
            finally
            {
                RenderTexture.ReleaseTemporary(brightRT);
                RenderTexture.ReleaseTemporary(blurRT1);
                RenderTexture.ReleaseTemporary(blurRT2);
            }
        }

        private void OnRenderImage(RenderTexture src, RenderTexture dest)
        {
            Process(src, dest);
        }
    }
}
