using System;
using UnityEngine;

namespace Sector7.Core
{
    /// <summary>
    /// Bộ tổng hợp âm thanh thủ tục (Procedural SFX Synthesizer).
    /// Tự động sinh sóng âm toán học (Sine, Triangle, Noise, FM) trong bộ nhớ Unity
    /// để game CÓ ĐẦY ĐỦ ÂM THANH NGAY LẬP TỨC mà người dùng KHÔNG CẦN TẢI BẤT KỲ FILE ÂM THANH NGOÀI NÀO!
    /// Nếu có file âm thanh thật gán vào Inspector, hệ thống sẽ ưu tiên dùng file thật.
    /// </summary>
    public static class Sector7AudioSynthesizer
    {
        public enum SoundType
        {
            AlarmSiren,             // Còi báo động khẩn cấp
            PurgeKlaxon,            // Còi báo động thanh trừng buồng khử áp
            BoltUnlock,             // Tiếng cơ khí thủy lực thụt chốt
            DoorSlide,              // Tiếng cửa thép trượt nặng
            LaserHum,               // Tiếng vo ve điện từ của tia laser
            CoolantFlush,           // Tiếng xả áp nitơ lỏng
            KeyClick,               // Tiếng bấm phím terminal
            AccessGranted,          // Tiếng chuông chấp thuận mã
            AccessDenied,           // Tiếng chuông báo sai mã
            RadioChime,             // Tiếng chuông đài truyền thanh trước khi AI nói
            MetalCreak,             // Tiếng kim loại rít khi cạy cửa bảo trì
            HatchBurst,             // Tiếng nắp cửa bảo trì bật tung
            PowerPlugIn,            // Tiếng xẹt điện khi cắm pin vào socket
            SteamHiss,              // Tiếng xì hơi nước áp suất cao bỏng rát
            PneumaticHiss,          // Tiếng xả khí nén cần gạt cơ khí
            KnifeSwitchSnap,        // Tiếng đóng cầu dao cao thế và phóng hồ quang
            GeneratorTurbineStart,  // Tiếng động cơ máy phát điện gầm rú khởi động
            ValveRatcheting,        // Tiếng xoay vô lăng van kim loại răng cóc
            BiometricScan,          // Tiếng quét laser dấu vân tay sinh trắc học
            PressureDrop,           // Tiếng tụt áp suất buồng khí
            FacilitySirenPulse,     // Tiếng còi xung nhịp cảnh báo cơ sở nguy cấp
            CrtFlybackHum,          // 15kHz CRT high-voltage flyback transformer hum & buzz
            CompressorThrum,        // Heavy rhythmic industrial compressor mechanical thrum
            CompressorBlowOff,      // Violent high-pressure steam blow-off (CHHH-CLANK)
            FanWhoosh,              // Overhead industrial ventilation fan rhythmic air whoosh
            RelayClick,             // Heavy high-voltage electrical relay contact snap
            ReactorSubBass,         // Deep 35Hz-45Hz toroidal magnetic sub-bass drone
            AlarmKlaxon             // Heavy industrial warning emergency klaxon siren
        }

        private const int SAMPLE_RATE = 44100;
        private static readonly System.Collections.Generic.Dictionary<SoundType, AudioClip> cachedClips =
            new System.Collections.Generic.Dictionary<SoundType, AudioClip>();

        /// <summary>
        /// Phát âm thanh với fallback tự động sinh sóng âm nếu clip gốc bị null.
        /// </summary>
        public static void PlayClipOrSynth(AudioSource source, AudioClip clip, SoundType synthFallback, float volume = 1f)
        {
            if (source == null) return;

            AudioClip targetClip = clip != null ? clip : GetOrCreateSynthClip(synthFallback);
            if (targetClip != null)
            {
                source.PlayOneShot(targetClip, volume);
            }
        }

        /// <summary>
        /// Gán clip lặp (loop) với fallback tự động sinh.
        /// </summary>
        public static void PlayLoopOrSynth(AudioSource source, AudioClip clip, SoundType synthFallback, float volume = 1f)
        {
            if (source == null) return;

            AudioClip targetClip = clip != null ? clip : GetOrCreateSynthClip(synthFallback);
            if (targetClip == null) return;

            bool clipChanged = source.clip != targetClip;
            source.clip = targetClip;
            source.loop = true;
            source.volume = volume;
            if (clipChanged || !source.isPlaying)
            {
                source.Play();
            }
        }

        public static AudioClip GetOrCreateSynthClip(SoundType type)
        {
            if (cachedClips.TryGetValue(type, out AudioClip cached) && cached != null)
            {
                return cached;
            }

            AudioClip created = CreateSynthClipInternal(type);
            if (created != null)
            {
                cachedClips[type] = created;
            }
            return created;
        }

        private static AudioClip CreateSynthClipInternal(SoundType type)
        {
            switch (type)
            {
                case SoundType.AlarmSiren:
                    return GenerateTone("Synth_AlarmSiren", 1.8f, (t, dur) => {
                        float freq = Mathf.Lerp(450f, 850f, Mathf.PingPong(t * 1.5f, 1f));
                        return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.45f;
                    });

                case SoundType.PurgeKlaxon:
                    return GenerateTone("Synth_PurgeKlaxon", 1.2f, (t, dur) => {
                        float freq = (t % 0.6f < 0.3f) ? 920f : 680f;
                        return Mathf.Sign(Mathf.Sin(2f * Mathf.PI * freq * t)) * 0.35f; // Sóng vuông gai góc
                    });

                case SoundType.BoltUnlock:
                    return GenerateTone("Synth_BoltUnlock", 0.6f, (t, dur) => {
                        float decay = Mathf.Exp(-t * 8f);
                        float lowThud = Mathf.Sin(2f * Mathf.PI * 85f * t);
                        float metallicRing = Mathf.Sin(2f * Mathf.PI * 520f * t) * 0.4f;
                        return (lowThud + metallicRing) * decay * 0.8f;
                    });

                case SoundType.DoorSlide:
                    return GenerateTone("Synth_DoorSlide", 1.5f, (t, dur) => {
                        float noise = (UnityEngine.Random.value * 2f - 1f) * 0.25f;
                        float motorHum = Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.3f;
                        return (noise + motorHum) * 0.6f;
                    });

                case SoundType.LaserHum:
                    return GenerateTone("Synth_LaserHum", 1.0f, (t, dur) => {
                        float f1 = Mathf.Sin(2f * Mathf.PI * 340f * t);
                        float f2 = Mathf.Sin(2f * Mathf.PI * 680f * t) * 0.35f;
                        return (f1 + f2) * 0.35f;
                    });

                case SoundType.CoolantFlush:
                    return GenerateTone("Synth_CoolantFlush", 1.4f, (t, dur) => {
                        float decay = Mathf.Clamp01(1f - t / dur);
                        float noise = (UnityEngine.Random.value * 2f - 1f) * 0.6f;
                        return noise * decay * 0.7f;
                    });

                case SoundType.KeyClick:
                    return GenerateTone("Synth_KeyClick", 0.08f, (t, dur) => {
                        float decay = Mathf.Exp(-t * 60f);
                        return Mathf.Sin(2f * Mathf.PI * 1400f * t) * decay * 0.5f;
                    });

                case SoundType.AccessGranted:
                    return GenerateTone("Synth_AccessGranted", 0.5f, (t, dur) => {
                        float freq = (t < 0.25f) ? 660f : 990f;
                        float decay = Mathf.Exp(-(t % 0.25f) * 8f);
                        return Mathf.Sin(2f * Mathf.PI * freq * t) * decay * 0.5f;
                    });

                case SoundType.AccessDenied:
                    return GenerateTone("Synth_AccessDenied", 0.6f, (t, dur) => {
                        float freq = 220f;
                        float mod = (t % 0.2f < 0.1f) ? 1f : 0f;
                        return Mathf.Sin(2f * Mathf.PI * freq * t) * mod * 0.55f;
                    });

                case SoundType.RadioChime:
                    return GenerateTone("Synth_RadioChime", 0.6f, (t, dur) => {
                        float freq = (t < 0.3f) ? 800f : 1200f;
                        float decay = Mathf.Exp(-(t % 0.3f) * 6f);
                        return Mathf.Sin(2f * Mathf.PI * freq * t) * decay * 0.4f;
                    });

                case SoundType.MetalCreak:
                    return GenerateTone("Synth_MetalCreak", 0.45f, (t, dur) => {
                        float freq = Mathf.Lerp(300f, 800f, t / dur) + Mathf.Sin(t * 50f) * 120f;
                        float decay = Mathf.Sin((t / dur) * Mathf.PI);
                        return Mathf.Sin(2f * Mathf.PI * freq * t) * decay * 0.5f;
                    });

                case SoundType.HatchBurst:
                    return GenerateTone("Synth_HatchBurst", 0.8f, (t, dur) => {
                        float decay = Mathf.Exp(-t * 5f);
                        float noise = (UnityEngine.Random.value * 2f - 1f) * 0.7f;
                        float ring = Mathf.Sin(2f * Mathf.PI * 440f * t) * 0.4f;
                        return (noise + ring) * decay * 0.8f;
                    });

                case SoundType.PowerPlugIn:
                    return GenerateTone("Synth_PowerPlugIn", 0.7f, (t, dur) => {
                        float decay = Mathf.Exp(-t * 7f);
                        float spark = (UnityEngine.Random.value * 2f - 1f) * 0.5f;
                        float powerRise = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(60f, 240f, t / dur) * t);
                        return (spark + powerRise) * decay * 0.7f;
                    });

                case SoundType.SteamHiss:
                    return GenerateTone("Synth_SteamHiss", 1.5f, (t, dur) => {
                        float noise = (UnityEngine.Random.value * 2f - 1f);
                        float flutter = 0.8f + 0.2f * Mathf.Sin(2f * Mathf.PI * 25f * t);
                        return noise * flutter * 0.6f;
                    });

                case SoundType.PneumaticHiss:
                    return GenerateTone("Synth_PneumaticHiss", 0.65f, (t, dur) => {
                        float decay = Mathf.Exp(-t * 5.5f);
                        float hiss = (UnityEngine.Random.value * 2f - 1f) * 0.65f;
                        float clank = (t < 0.1f) ? Mathf.Sin(2f * Mathf.PI * 350f * t) * 0.4f : 0f;
                        return (hiss + clank) * decay;
                    });

                case SoundType.KnifeSwitchSnap:
                    return GenerateTone("Synth_KnifeSwitchSnap", 0.9f, (t, dur) => {
                        float decay = Mathf.Exp(-t * 8f);
                        float slap = Mathf.Sin(2f * Mathf.PI * 180f * t) * 0.6f;
                        float arcSpark = (UnityEngine.Random.value * 2f - 1f) * (t < 0.4f ? 0.75f : 0.1f);
                        float buzz = Mathf.Sin(2f * Mathf.PI * 120f * t) * 0.5f;
                        return (slap + arcSpark + buzz) * decay;
                    });

                case SoundType.GeneratorTurbineStart:
                    return GenerateTone("Synth_GeneratorTurbineStart", 3.0f, (t, dur) => {
                        float speed = Mathf.Clamp01(t / 2.0f);
                        float hum = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(40f, 150f, speed) * t) * 0.45f;
                        float chug = Mathf.Sin(2f * Mathf.PI * 14f * t) * (1f - speed * 0.5f) * 0.35f;
                        float exhaust = (UnityEngine.Random.value * 2f - 1f) * 0.25f;
                        return (hum + chug + exhaust) * Mathf.Clamp01(t * 3f);
                    });

                case SoundType.ValveRatcheting:
                    return GenerateTone("Synth_ValveRatcheting", 0.4f, (t, dur) => {
                        float decay = Mathf.Exp(-t * 12f);
                        float squeak = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(600f, 400f, t / dur) * t) * 0.5f;
                        float click = (t < 0.05f) ? (UnityEngine.Random.value * 2f - 1f) * 0.6f : 0f;
                        return (squeak + click) * decay;
                    });

                case SoundType.BiometricScan:
                    return GenerateTone("Synth_BiometricScan", 0.8f, (t, dur) => {
                        float sweep = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(500f, 1200f, t / dur) * t) * 0.35f;
                        float pulse = (t > 0.6f) ? Mathf.Sin(2f * Mathf.PI * 1400f * t) * 0.5f : 0f;
                        return sweep + pulse;
                    });

                case SoundType.PressureDrop:
                    return GenerateTone("Synth_PressureDrop", 1.8f, (t, dur) => {
                        float decay = Mathf.Clamp01(1f - t / dur);
                        float hiss = (UnityEngine.Random.value * 2f - 1f) * decay * 0.5f;
                        float whistle = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(800f, 200f, t / dur) * t) * 0.25f * decay;
                        return hiss + whistle;
                    });

                case SoundType.FacilitySirenPulse:
                    return GenerateTone("Synth_FacilitySirenPulse", 1.4f, (t, dur) => {
                        float tone = (t % 0.7f < 0.35f) ? 580f : 440f;
                        float warble = Mathf.Sin(2f * Mathf.PI * 8f * t) * 30f;
                        return Mathf.Sin(2f * Mathf.PI * (tone + warble) * t) * 0.5f;
                    });

                case SoundType.CrtFlybackHum:
                    return GenerateTone("Synth_CrtFlybackHum", 2.0f, (t, dur) => {
                        float flybackWhine = Mathf.Sin(2f * Mathf.PI * 15625f * t) * 0.08f;
                        float mains60 = Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.16f;
                        float mains120 = Mathf.Sin(2f * Mathf.PI * 120f * t) * 0.08f;
                        float coilHiss = (UnityEngine.Random.value * 2f - 1f) * 0.015f;
                        return flybackWhine + mains60 + mains120 + coilHiss;
                    });

                case SoundType.CompressorThrum:
                    return GenerateTone("Synth_CompressorThrum", 1.5f, (t, dur) => {
                        float strokeMod = 0.6f + 0.4f * Mathf.Cos(2f * Mathf.PI * 2.2f * t);
                        float bassChug = Mathf.Sin(2f * Mathf.PI * 42f * t) * strokeMod * 0.55f;
                        float harmonic84 = Mathf.Sin(2f * Mathf.PI * 84f * t) * 0.22f;
                        float motor60 = Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.2f;
                        float mechanicalFriction = (UnityEngine.Random.value * 2f - 1f) * 0.06f * strokeMod;
                        return bassChug + harmonic84 + motor60 + mechanicalFriction;
                    });

                case SoundType.CompressorBlowOff:
                    return GenerateTone("Synth_CompressorBlowOff", 1.2f, (t, dur) => {
                        float initialPop = (t < 0.06f) ? (UnityEngine.Random.value * 2f - 1f) * 0.9f : 0f;
                        float metallicClank = 0f;
                        if (t >= 0.04f && t < 0.35f)
                        {
                            float clankTime = t - 0.04f;
                            float ring1 = Mathf.Sin(2f * Mathf.PI * 280f * clankTime) * Mathf.Exp(-clankTime * 20f);
                            float ring2 = Mathf.Sin(2f * Mathf.PI * 640f * clankTime) * Mathf.Exp(-clankTime * 32f);
                            metallicClank = (ring1 * 0.6f + ring2 * 0.4f);
                        }
                        float steamHiss = (UnityEngine.Random.value * 2f - 1f) * Mathf.Exp(-t * 3.5f) * 0.65f;
                        return Mathf.Clamp(initialPop + metallicClank + steamHiss, -1f, 1f);
                    });

                case SoundType.FanWhoosh:
                    return GenerateTone("Synth_FanWhoosh", 2.0f, (t, dur) => {
                        // 6 blades rotating at 120 RPM = 12 blade cuts per second
                        float bladePass = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 12f * t);
                        float windNoise = (UnityEngine.Random.value * 2f - 1f) * (0.20f + 0.20f * bladePass);
                        float lowBuffet = Mathf.Sin(2f * Mathf.PI * 68f * t) * (0.12f + 0.10f * bladePass);
                        return windNoise + lowBuffet;
                    });

                case SoundType.RelayClick:
                    return GenerateTone("Synth_RelayClick", 0.25f, (t, dur) => {
                        float decay = Mathf.Exp(-t * 35f);
                        float sharpSnap = (t < 0.03f) ? (UnityEngine.Random.value * 2f - 1f) * 0.75f : 0f;
                        float coilClack = Mathf.Sin(2f * Mathf.PI * 320f * t) * decay * 0.5f;
                        float bounce = (t > 0.045f && t < 0.09f) ? Mathf.Sin(2f * Mathf.PI * 540f * (t - 0.045f)) * 0.3f * Mathf.Exp(-(t - 0.045f) * 40f) : 0f;
                        return sharpSnap + coilClack + bounce;
                    });

                case SoundType.ReactorSubBass:
                    return GenerateTone("Synth_ReactorSubBass", 2.5f, (t, dur) => {
                        float sub36 = Mathf.Sin(2f * Mathf.PI * 36f * t) * 0.55f;
                        float beat36_5 = Mathf.Sin(2f * Mathf.PI * 36.5f * t) * 0.30f; // 0.5Hz beat phasing
                        float harm72 = Mathf.Sin(2f * Mathf.PI * 72f * t) * 0.18f;
                        float electroWarble = Mathf.Sin(2f * Mathf.PI * 144f * t + Mathf.Sin(t * 3.5f) * 2f) * 0.08f;
                        return (sub36 + beat36_5 + harm72 + electroWarble) * 0.85f;
                    });

                case SoundType.AlarmKlaxon:
                    return GenerateTone("Synth_AlarmKlaxon", 1.6f, (t, dur) => {
                        float tone = (t % 0.8f < 0.4f) ? 540f : 410f;
                        float toneWave = Mathf.Sin(2f * Mathf.PI * tone * t);
                        float harshness = Mathf.Sign(toneWave) * 0.15f + toneWave * 0.35f;
                        return harshness;
                    });

                default:
                    return null;
            }
        }

        private static AudioClip GenerateTone(string name, float duration, Func<float, float, float> sampleFunc)
        {
            int numSamples = Mathf.CeilToInt(duration * SAMPLE_RATE);
            float[] samples = new float[numSamples];

            for (int i = 0; i < numSamples; i++)
            {
                float t = (float)i / SAMPLE_RATE;
                samples[i] = Mathf.Clamp(sampleFunc(t, duration), -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, numSamples, 1, SAMPLE_RATE, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
