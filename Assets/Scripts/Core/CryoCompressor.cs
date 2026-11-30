using System.Collections;
using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// CryoCompressor - Heavy industrial cryogenic cooling compressor unit
    /// (Half-Life: Alyx / Dead Space standard):
    /// 1. Rhythmic reciprocal piston thumping motion with heavy mechanical cadence.
    /// 2. Automated pressure relief steam blow-off vents (loud CHHH-CLANK blow-off valves).
    /// 3. Dynamic crystalline frost buildup VFX on copper manifolds and piping.
    /// </summary>
    public class CryoCompressor : MonoBehaviour
    {
        [Header("Piston Reciprocation")]
        [SerializeField] private Transform pistonLeft;
        [SerializeField] private Transform pistonRight;
        [SerializeField] private float strokeDistance = 0.085f;
        [SerializeField] private float strokeSpeed = 2.0f; // Hz

        [Header("Pressure Relief Cycle")]
        [SerializeField] private ParticleSystem reliefSteamVfx;
        [SerializeField] private Transform reliefValveLever;
        [SerializeField] private float reliefInterval = 6.5f;
        [SerializeField] private Light blowOffFlashLight;

        [Header("Dynamic Frost Buildup")]
        [SerializeField] private Renderer[] copperManifoldRenderers;
        [SerializeField] private ParticleSystem frostVaporVfx;
        [SerializeField] private Color frostColor = new Color(0.78f, 0.92f, 1.0f);
        [SerializeField] private float frostBuildupTime = 12.0f;

        [Header("Audio")]
        [SerializeField] private AudioSource thrumAudioSource;
        [SerializeField] private AudioSource blowOffAudioSource;
        [SerializeField] private float thrumVolume = 0.5f;

        private Vector3 leftInitialPos;
        private Vector3 rightInitialPos;
        private Quaternion leverInitialRot;
        private Material[] manifoldMatInstances;
        private float reliefTimer = 0f;
        private float frostProgress = 0f;
        private bool isRunning = true;

        public float FrostProgress => frostProgress;

        private void Awake()
        {
            if (pistonLeft != null) leftInitialPos = pistonLeft.localPosition;
            if (pistonRight != null) rightInitialPos = pistonRight.localPosition;
            if (reliefValveLever != null) leverInitialRot = reliefValveLever.localRotation;

            if (thrumAudioSource == null) thrumAudioSource = GetComponent<AudioSource>();
            if (blowOffAudioSource == null && thrumAudioSource != null)
            {
                // Create a secondary audio source for blow off SFX
                blowOffAudioSource = gameObject.AddComponent<AudioSource>();
                blowOffAudioSource.spatialBlend = 1.0f;
                blowOffAudioSource.minDistance = 2f;
                blowOffAudioSource.maxDistance = 15f;
            }

            if (copperManifoldRenderers != null && copperManifoldRenderers.Length > 0)
            {
                manifoldMatInstances = new Material[copperManifoldRenderers.Length];
                for (int i = 0; i < copperManifoldRenderers.Length; i++)
                {
                    if (copperManifoldRenderers[i] != null)
                    {
                        manifoldMatInstances[i] = copperManifoldRenderers[i].material;
                        manifoldMatInstances[i].EnableKeyword("_EMISSION");
                    }
                }
            }

            if (blowOffFlashLight != null) blowOffFlashLight.enabled = false;
        }

        private void Start()
        {
            if (thrumAudioSource != null)
            {
                Sector7AudioSynthesizer.PlayLoopOrSynth(
                    thrumAudioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.CompressorThrum,
                    thrumVolume);
            }
        }

        private void Update()
        {
            if (!isRunning) return;

            // 1. Rhythmic antiphase piston thumping motion
            float phase = Time.time * strokeSpeed * Mathf.PI * 2f;
            float leftDisp = Mathf.Sin(phase) * strokeDistance;
            float rightDisp = -Mathf.Sin(phase) * strokeDistance;

            if (pistonLeft != null)
            {
                pistonLeft.localPosition = leftInitialPos + new Vector3(0f, leftDisp, 0f);
            }
            if (pistonRight != null)
            {
                pistonRight.localPosition = rightInitialPos + new Vector3(0f, rightDisp, 0f);
            }

            // 2. Automated pressure relief timer
            reliefTimer += Time.deltaTime;
            if (reliefTimer >= reliefInterval)
            {
                reliefTimer = 0f;
                TriggerPressureBlowOff();
            }

            // 3. Dynamic frost accumulation on copper manifolds
            if (frostProgress < 1.0f)
            {
                frostProgress = Mathf.Clamp01(frostProgress + Time.deltaTime / frostBuildupTime);
                UpdateFrostVisuals();
            }
        }

        private void UpdateFrostVisuals()
        {
            if (manifoldMatInstances == null) return;

            Color emission = frostColor * (frostProgress * 0.45f);
            for (int i = 0; i < manifoldMatInstances.Length; i++)
            {
                if (manifoldMatInstances[i] != null)
                {
                    manifoldMatInstances[i].SetColor("_EmissionColor", emission);
                }
            }

            if (frostVaporVfx != null && frostProgress > 0.3f && !frostVaporVfx.isPlaying)
            {
                frostVaporVfx.Play();
            }
        }

        public void TriggerPressureBlowOff()
        {
            StartCoroutine(BlowOffRoutine());
        }

        private IEnumerator BlowOffRoutine()
        {
            // Loud CHHH-CLANK blow-off valve sound
            Sector7AudioSynthesizer.PlayClipOrSynth(
                blowOffAudioSource,
                null,
                Sector7AudioSynthesizer.SoundType.CompressorBlowOff,
                1.0f);

            // Explosive steam jet
            if (reliefSteamVfx != null)
            {
                reliefSteamVfx.Play();
            }

            if (blowOffFlashLight != null)
            {
                blowOffFlashLight.enabled = true;
                blowOffFlashLight.intensity = 3.5f;
            }

            // Pop valve lever up
            if (reliefValveLever != null)
            {
                reliefValveLever.localRotation = leverInitialRot * Quaternion.Euler(35f, 0f, 0f);
            }

            yield return new WaitForSeconds(0.18f);
            if (blowOffFlashLight != null) blowOffFlashLight.enabled = false;

            // Clank valve lever back down
            yield return new WaitForSeconds(0.45f);
            if (reliefValveLever != null)
            {
                reliefValveLever.localRotation = leverInitialRot;
            }
        }

        public void Setup(
            Transform pLeft,
            Transform pRight,
            ParticleSystem steamVfx,
            Transform valveLever,
            Renderer[] manifolds,
            ParticleSystem frostVapor,
            AudioSource thrumSrc = null,
            AudioSource blowOffSrc = null)
        {
            this.pistonLeft = pLeft;
            this.pistonRight = pRight;
            this.reliefSteamVfx = steamVfx;
            this.reliefValveLever = valveLever;
            this.copperManifoldRenderers = manifolds;
            this.frostVaporVfx = frostVapor;
            if (thrumSrc != null) this.thrumAudioSource = thrumSrc;
            if (blowOffSrc != null) this.blowOffAudioSource = blowOffSrc;

            if (pistonLeft != null) leftInitialPos = pistonLeft.localPosition;
            if (pistonRight != null) rightInitialPos = pistonRight.localPosition;
            if (reliefValveLever != null) leverInitialRot = reliefValveLever.localRotation;
        }

        private void OnDestroy()
        {
            if (manifoldMatInstances != null)
            {
                foreach (var m in manifoldMatInstances)
                {
                    if (m != null) Destroy(m);
                }
            }
        }
    }
}
