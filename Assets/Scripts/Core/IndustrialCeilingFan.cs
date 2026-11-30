using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// IndustrialCeilingFan - Giant 6-blade industrial ventilation exhaust fan.
    /// Casts moving shadow blades across room floors and walls via an overhead spotlight
    /// with soft shadows (Dead Space / Half-Life: Alyx atmospheric standard).
    /// </summary>
    public class IndustrialCeilingFan : MonoBehaviour
    {
        [Header("Kinetic Components")]
        [SerializeField] private Transform rotorPivot;
        [SerializeField] private KineticRotator rotator;
        [SerializeField] private float operationalRpm = 110f;

        [Header("Cinematic Shadow Lighting")]
        [SerializeField] private Light shadowLight;
        [SerializeField] private float lightIntensity = 2.2f;
        [SerializeField] private Color lightColor = new Color(0.92f, 0.95f, 1.0f);

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private float maxVolume = 0.45f;

        private void Awake()
        {
            if (rotorPivot == null) rotorPivot = transform.Find("Fan_Rotor_Pivot");
            if (rotator == null && rotorPivot != null) rotator = rotorPivot.GetComponent<KineticRotator>();
            if (audioSource == null) audioSource = GetComponent<AudioSource>();

            SetupShadowLight();
        }

        private void Start()
        {
            if (audioSource != null)
            {
                Sector7AudioSynthesizer.PlayLoopOrSynth(
                    audioSource,
                    null,
                    Sector7AudioSynthesizer.SoundType.FanWhoosh,
                    maxVolume);
            }
        }

        private void SetupShadowLight()
        {
            if (shadowLight != null)
            {
                shadowLight.type = LightType.Spot;
                shadowLight.shadows = LightShadows.Soft;
                shadowLight.intensity = lightIntensity;
                shadowLight.color = lightColor;
                shadowLight.spotAngle = 80f;
                shadowLight.shadowStrength = 0.85f;
            }
        }

        public void Setup(
            Transform rotor,
            KineticRotator rotatorComp,
            Light light,
            AudioSource source = null)
        {
            this.rotorPivot = rotor;
            this.rotator = rotatorComp;
            this.shadowLight = light;
            if (source != null) this.audioSource = source;

            SetupShadowLight();
        }
    }
}
