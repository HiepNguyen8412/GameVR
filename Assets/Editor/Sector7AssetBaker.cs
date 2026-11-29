using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Sector7.EditorTools
{
    /// <summary>
    /// Công cụ nướng (Bake) toàn bộ tài nguyên game trực tiếp trong Unity (Zero Dependencies / Built-in RP):
    /// 1. Âm thanh WAV: 13 hiệu ứng SFX chuẩn 16-bit PCM (22050 Hz, Mono).
    /// 2. Họa tiết Textures: 9 file PNG + 9 file TGA (24-bit uncompressed Type-2 TGA đồng bộ pixel-for-pixel).
    /// 3. Mô hình 3D OBJ: 16 model Sci-Fi đầy đủ v, vt [0..1], vn hướng ra ngoài, và mặt tam giác v/vt/vn.
    /// 4. Vật liệu Materials: 14 Standard PBR / HDR Emissive Materials gắn sẵn Texture GUID hợp lệ.
    ///
    /// Menu: Sector 7 > Bake All Game Assets (Models, Audio, Textures, Materials)
    /// Ghi chú: Việc lắp ghép Prefabs và cảnh quay thuộc trách nhiệm của Sector7LevelBuilder.
    /// </summary>
    public static class Sector7AssetBaker
    {
        private const string AUDIO_DIR = "Assets/Audio";
        private const string TEXTURE_DIR = "Assets/Textures";
        private const string MODEL_DIR = "Assets/Models";
        private const string MATERIAL_DIR = "Assets/Materials";

        [MenuItem("Sector 7/Bake All Game Assets (Models, Audio, Textures, Materials)", false, 5)]
        public static void BakeAllAssets()
        {
            EnsureDirectories();

            EditorUtility.DisplayProgressBar("Sector 7 Asset Baker", "Generating 13 deterministic 16-bit PCM WAV files...", 0.2f);
            BakeAllAudio();

            EditorUtility.DisplayProgressBar("Sector 7 Asset Baker", "Generating 22 procedural textures (11 PNG + 11 TGA with Normal Maps)...", 0.45f);
            BakeAllTextures();
            AssetDatabase.Refresh();

            EditorUtility.DisplayProgressBar("Sector 7 Asset Baker", "Building 16 cohesive Sci-Fi 3D OBJ models...", 0.7f);
            BakeAllModels();
            AssetDatabase.Refresh();

            EditorUtility.DisplayProgressBar("Sector 7 Asset Baker", "Configuring 14 Built-in Standard materials...", 0.9f);
            BakeAllMaterials();

            // Prefab assembly is intentionally handled by Sector7LevelBuilder.
            EditorUtility.ClearProgressBar();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("<color=green>[Sector 7] Baked all assets successfully: 13 WAV, 22 Textures (11 PNG + 11 TGA with Normal Maps), 16 OBJ, 14 Materials.</color>");
        }

        private static void EnsureDirectories()
        {
            if (!Directory.Exists(AUDIO_DIR)) Directory.CreateDirectory(AUDIO_DIR);
            if (!Directory.Exists(TEXTURE_DIR)) Directory.CreateDirectory(TEXTURE_DIR);
            if (!Directory.Exists(MODEL_DIR)) Directory.CreateDirectory(MODEL_DIR);
            if (!Directory.Exists(MATERIAL_DIR)) Directory.CreateDirectory(MATERIAL_DIR);
        }

        // ==========================================
        // 1. DETERMINISTIC 16-BIT PCM WAV AUDIO (13)
        // ==========================================
        public static void BakeAllAudio()
        {
            EnsureDirectories();

            SaveWavFile($"{AUDIO_DIR}/Alarm_Siren.wav", 1.8f, 22050, (t, dur, rng) =>
            {
                float freq = Mathf.Lerp(450f, 850f, Mathf.PingPong(t * 1.5f, 1f));
                return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.45f;
            }, 101);

            SaveWavFile($"{AUDIO_DIR}/Purge_Klaxon.wav", 1.2f, 22050, (t, dur, rng) =>
            {
                float freq = (t % 0.6f < 0.3f) ? 920f : 680f;
                return Mathf.Sign(Mathf.Sin(2f * Mathf.PI * freq * t)) * 0.35f;
            }, 102);

            SaveWavFile($"{AUDIO_DIR}/Bolt_Unlock.wav", 0.6f, 22050, (t, dur, rng) =>
            {
                float decay = Mathf.Exp(-t * 8f);
                float low = Mathf.Sin(2f * Mathf.PI * 85f * t);
                float metal = Mathf.Sin(2f * Mathf.PI * 520f * t) * 0.4f;
                return (low + metal) * decay * 0.8f;
            }, 103);

            SaveWavFile($"{AUDIO_DIR}/Door_Slide.wav", 1.5f, 22050, (t, dur, rng) =>
            {
                float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.25f;
                float motor = Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.3f;
                return (noise + motor) * 0.6f;
            }, 104);

            SaveWavFile($"{AUDIO_DIR}/Laser_Hum.wav", 1.0f, 22050, (t, dur, rng) =>
            {
                float f1 = Mathf.Sin(2f * Mathf.PI * 340f * t);
                float f2 = Mathf.Sin(2f * Mathf.PI * 680f * t) * 0.35f;
                return (f1 + f2) * 0.32f;
            }, 105);

            SaveWavFile($"{AUDIO_DIR}/Coolant_Flush.wav", 1.4f, 22050, (t, dur, rng) =>
            {
                float decay = Mathf.Clamp01(1f - t / dur);
                float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.6f;
                return noise * decay * 0.7f;
            }, 106);

            SaveWavFile($"{AUDIO_DIR}/Key_Click.wav", 0.08f, 22050, (t, dur, rng) =>
            {
                float decay = Mathf.Exp(-t * 60f);
                return Mathf.Sin(2f * Mathf.PI * 1400f * t) * decay * 0.5f;
            }, 107);

            SaveWavFile($"{AUDIO_DIR}/Access_Granted.wav", 0.5f, 22050, (t, dur, rng) =>
            {
                float freq = (t < 0.25f) ? 660f : 990f;
                float decay = Mathf.Exp(-(t % 0.25f) * 8f);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * decay * 0.5f;
            }, 108);

            SaveWavFile($"{AUDIO_DIR}/Access_Denied.wav", 0.6f, 22050, (t, dur, rng) =>
            {
                float mod = (t % 0.2f < 0.1f) ? 1f : 0f;
                return Mathf.Sin(2f * Mathf.PI * 220f * t) * mod * 0.55f;
            }, 109);

            SaveWavFile($"{AUDIO_DIR}/Radio_Chime.wav", 0.6f, 22050, (t, dur, rng) =>
            {
                float freq = (t < 0.3f) ? 800f : 1200f;
                float decay = Mathf.Exp(-(t % 0.3f) * 6f);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * decay * 0.4f;
            }, 110);

            SaveWavFile($"{AUDIO_DIR}/Metal_Creak.wav", 0.45f, 22050, (t, dur, rng) =>
            {
                float freq = Mathf.Lerp(300f, 800f, t / dur) + Mathf.Sin(t * 50f) * 120f;
                float decay = Mathf.Sin((t / dur) * Mathf.PI);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * decay * 0.5f;
            }, 111);

            SaveWavFile($"{AUDIO_DIR}/Hatch_Burst.wav", 0.8f, 22050, (t, dur, rng) =>
            {
                float decay = Mathf.Exp(-t * 5f);
                float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.7f;
                float ring = Mathf.Sin(2f * Mathf.PI * 440f * t) * 0.4f;
                return (noise + ring) * decay * 0.8f;
            }, 112);

            SaveWavFile($"{AUDIO_DIR}/Power_PlugIn.wav", 0.7f, 22050, (t, dur, rng) =>
            {
                float decay = Mathf.Exp(-t * 7f);
                float spark = ((float)rng.NextDouble() * 2f - 1f) * 0.5f;
                float powerRise = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(60f, 240f, t / dur) * t);
                return (spark + powerRise) * decay * 0.7f;
            }, 113);
        }

        private static void SaveWavFile(string path, float duration, int sampleRate, Func<float, float, System.Random, float> sampleFunc, int seed)
        {
            int numSamples = Mathf.CeilToInt(duration * sampleRate);
            short numChannels = 1;
            short bitsPerSample = 16;
            int byteRate = sampleRate * numChannels * (bitsPerSample / 8);
            short blockAlign = (short)(numChannels * (bitsPerSample / 8));
            int subChunk2Size = numSamples * numChannels * (bitsPerSample / 8);
            int chunkSize = 36 + subChunk2Size;
            System.Random rng = new System.Random(seed);

            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(chunkSize);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));

                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1);
                bw.Write(numChannels);
                bw.Write(sampleRate);
                bw.Write(byteRate);
                bw.Write(blockAlign);
                bw.Write(bitsPerSample);

                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(subChunk2Size);

                for (int i = 0; i < numSamples; i++)
                {
                    float t = (float)i / sampleRate;
                    float val = Mathf.Clamp(sampleFunc(t, duration, rng), -1f, 1f);
                    bw.Write((short)(val * 32767f));
                }
            }
        }

        // ==========================================
        // 2. PROCEDURAL TEXTURES: 9 PNG + 9 TGA
        // ==========================================
        public static void BakeAllTextures()
        {
            EnsureDirectories();

            BakeHazardStripesTexture();
            BakeSciFiFloorTexture();
            BakeMetalWallTexture();
            BakeKeycardTexture();
            BakeComputerScreenTexture();
            BakeAudioLogLabelTexture();
            BakeBiohazardSignTexture();
            BakeBlastDoorCautionTexture();
            BakeGeneratorPanelTexture();

            AssetDatabase.Refresh();
            ConfigureAllTextureImportSettings();
        }

        private static void ConfigureAllTextureImportSettings()
        {
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Hazard_Stripes.png", isNormal: false, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_SciFi_Floor.png", isNormal: false, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Metal_Wall.png", isNormal: false, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Keycard.png", isNormal: false, isTileable: false);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Computer_Screen.png", isNormal: false, isTileable: false);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_AudioLog_Label.png", isNormal: false, isTileable: false);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Biohazard_Sign.png", isNormal: false, isTileable: false);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_BlastDoor_Caution.png", isNormal: false, isTileable: false);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Generator_Panel.png", isNormal: false, isTileable: false);

            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_SciFi_Floor_Normal.png", isNormal: true, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Metal_Wall_Normal.png", isNormal: true, isTileable: true);
        }

        private static void ConfigureTextureImporter(string assetPath, bool isNormal, bool isTileable)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            bool changed = false;
            TextureImporterType targetType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (importer.textureType != targetType)
            {
                importer.textureType = targetType;
                changed = true;
            }

            bool targetSRGB = !isNormal;
            if (importer.sRGBTexture != targetSRGB)
            {
                importer.sRGBTexture = targetSRGB;
                changed = true;
            }

            TextureWrapMode targetWrap = isTileable ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            if (importer.wrapMode != targetWrap)
            {
                importer.wrapMode = targetWrap;
                changed = true;
            }

            if (importer.filterMode != FilterMode.Trilinear)
            {
                importer.filterMode = FilterMode.Trilinear;
                changed = true;
            }

            int targetAniso = isTileable ? 8 : 4;
            if (importer.anisoLevel < targetAniso)
            {
                importer.anisoLevel = targetAniso;
                changed = true;
            }

            if (importer.maxTextureSize < 2048)
            {
                importer.maxTextureSize = 2048;
                changed = true;
            }

            if (changed)
            {
                importer.SaveAndReimport();
            }
        }

        private static void BakeHazardStripesTexture()
        {
            const int w = 1024, h = 1024;
            Color32 yellow = new Color32(245, 186, 8, 255);
            Color32 black  = new Color32(22, 24, 28, 255);
            Color32 groove = new Color32(12, 14, 18, 255);
            TextureCanvas c = new TextureCanvas(w, h, black);

            const int stripeWidth = 64;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int diag = x + y;
                    int stripeIdx = diag / stripeWidth;
                    int modInStripe = diag % stripeWidth;

                    Color32 baseCol = (stripeIdx % 2 == 0) ? yellow : black;
                    if (modInStripe <= 2 || modInStripe >= stripeWidth - 2)
                    {
                        baseCol = groove;
                    }

                    float noise = (TextureCanvas.Hash2D(x, y, 303) - 0.5f) * 12f;
                    byte r = (byte)Mathf.Clamp(Mathf.RoundToInt(baseCol.r + noise), 0, 255);
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(baseCol.g + noise * 1.05f), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(baseCol.b + noise * 1.15f), 0, 255);

                    c.SetPixelTopDown(x, y, new Color32(r, g, b, 255));
                }
            }
            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_Hazard_Stripes");
        }

        private static void BakeSciFiFloorTexture()
        {
            const int w = 1024, h = 1024;
            float[,] heights = new float[w, h];
            TextureCanvas c = new TextureCanvas(w, h, new Color32(32, 38, 48, 255));

            Color32 panelFace      = new Color32(38, 45, 56, 255);
            Color32 seamGroove     = new Color32(12, 14, 18, 255);
            Color32 bevelLight     = new Color32(70, 82, 100, 255);
            Color32 bevelDark      = new Color32(20, 24, 32, 255);
            Color32 rivetSocket    = new Color32(22, 26, 34, 255);
            Color32 rivetBody      = new Color32(84, 96, 114, 255);
            Color32 rivetHighlight = new Color32(160, 176, 204, 255);
            Color32 subPanelSeam   = new Color32(18, 22, 28, 255);
            Color32 gripSlit       = new Color32(14, 17, 22, 255);
            Color32 gripRib        = new Color32(50, 60, 74, 255);
            Color32 gripHighlight  = new Color32(80, 94, 118, 255);

            const int panelSize = 512;
            for (int ty = 0; ty < 2; ty++)
            {
                for (int tx = 0; tx < 2; tx++)
                {
                    int ox = tx * panelSize;
                    int oy = ty * panelSize;

                    for (int py = 0; py < panelSize; py++)
                    {
                        int gy = oy + py;
                        int distY = Mathf.Min(py, panelSize - 1 - py);

                        for (int px = 0; px < panelSize; px++)
                        {
                            int gx = ox + px;
                            int distX = Mathf.Min(px, panelSize - 1 - px);
                            int distBorder = Mathf.Min(distX, distY);

                            float heightVal;
                            Color32 col;

                            if (distBorder < 5)
                            {
                                heightVal = 0.10f;
                                col = seamGroove;
                            }
                            else if (distBorder < 16)
                            {
                                float t = (distBorder - 5) / 11f;
                                heightVal = Mathf.Lerp(0.10f, 0.65f, t);
                                bool isLightSide = (px == distBorder && px <= py) || (py == distBorder && py < px);
                                col = isLightSide ? Color32.Lerp(bevelDark, bevelLight, t) : Color32.Lerp(bevelDark, panelFace, t * 0.7f);
                            }
                            else
                            {
                                heightVal = 0.65f;
                                col = panelFace;

                                if (distBorder >= 52 && distBorder <= 58)
                                {
                                    heightVal = 0.40f;
                                    col = subPanelSeam;
                                }
                                else if (distBorder > 58 && distBorder < 64)
                                {
                                    col = Color32.Lerp(subPanelSeam, panelFace, (distBorder - 58) / 6f);
                                }

                                if (px >= 110 && px <= 401 && py >= 110 && py <= 401)
                                {
                                    int relY = py - 110;
                                    int modY = relY % 24;
                                    if (modY < 7)
                                    {
                                        heightVal = 0.25f;
                                        col = gripSlit;
                                    }
                                    else if (modY == 7 || modY == 8)
                                    {
                                        heightVal = 0.80f;
                                        col = gripHighlight;
                                    }
                                    else
                                    {
                                        heightVal = 0.75f;
                                        col = gripRib;
                                    }
                                }
                            }

                            float noise = (TextureCanvas.Hash2D(gx, gy / 2, 101) - 0.5f) * 14f;
                            byte r = (byte)Mathf.Clamp(Mathf.RoundToInt(col.r + noise), 0, 255);
                            byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(col.g + noise * 1.05f), 0, 255);
                            byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(col.b + noise * 1.15f), 0, 255);

                            c.SetPixelTopDown(gx, gy, new Color32(r, g, b, 255));
                            heights[gx, gy] = Mathf.Clamp01(heightVal + (TextureCanvas.Hash2D(gx, gy, 102) - 0.5f) * 0.015f);
                        }
                    }

                    int[] cornerX = { ox + 36, ox + 475, ox + 36, ox + 475 };
                    int[] cornerY = { oy + 36, oy + 36, oy + 475, oy + 475 };

                    for (int ri = 0; ri < 4; ri++)
                    {
                        int cx = cornerX[ri];
                        int cy = cornerY[ri];
                        const int socketR = 18;
                        const int headR = 12;

                        for (int dy = -socketR; dy <= socketR; dy++)
                        {
                            for (int dx = -socketR; dx <= socketR; dx++)
                            {
                                int px = cx + dx;
                                int py = cy + dy;
                                if (px < 0 || px >= w || py < 0 || py >= h) continue;

                                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                                if (dist <= socketR)
                                {
                                    if (dist > headR)
                                    {
                                        heights[px, py] = 0.30f;
                                        c.SetPixelTopDown(px, py, rivetSocket);
                                    }
                                    else
                                    {
                                        float dome = 1.0f - (dist / headR) * (dist / headR);
                                        heights[px, py] = 0.65f + dome * 0.32f;

                                        float lightDot = (-dx - dy) / (dist + 0.1f);
                                        Color32 boltCol = (lightDot > 0.4f)
                                            ? Color32.Lerp(rivetBody, rivetHighlight, lightDot)
                                            : Color32.Lerp(rivetSocket, rivetBody, Mathf.Clamp01(lightDot + 0.8f));

                                        c.SetPixelTopDown(px, py, boltCol);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_SciFi_Floor");

            TextureCanvas floorNorm = TextureCanvas.CreateNormalMapFromHeight(heights, w, h, 3.5f);
            floorNorm.SavePngAndTga($"{TEXTURE_DIR}/Tex_SciFi_Floor_Normal");
        }

        private static void BakeMetalWallTexture()
        {
            const int w = 1024, h = 1024;
            float[,] heights = new float[w, h];
            TextureCanvas c = new TextureCanvas(w, h, new Color32(36, 42, 52, 255));

            Color32 seamGroove     = new Color32(12, 14, 18, 255);
            Color32 frameCol       = new Color32(32, 36, 44, 255);
            Color32 plateCol       = new Color32(46, 52, 64, 255);
            Color32 beamCol        = new Color32(28, 32, 40, 255);
            Color32 bevelLight     = new Color32(75, 88, 105, 255);
            Color32 bevelDark      = new Color32(20, 24, 30, 255);
            Color32 boltSocket     = new Color32(18, 22, 28, 255);
            Color32 boltBody       = new Color32(90, 102, 120, 255);
            Color32 boltHighlight  = new Color32(165, 182, 210, 255);
            Color32 hatchCol       = new Color32(40, 46, 56, 255);
            Color32 latchGroove    = new Color32(14, 16, 20, 255);

            for (int y = 0; y < h; y++)
            {
                int distY = Mathf.Min(y, h - 1 - y);

                for (int x = 0; x < w; x++)
                {
                    int distX = Mathf.Min(x, w - 1 - x);
                    int distBorder = Mathf.Min(distX, distY);

                    float heightVal;
                    Color32 col;

                    if (distBorder < 4)
                    {
                        heightVal = 0.08f;
                        col = seamGroove;
                    }
                    else if (distBorder < 16)
                    {
                        float t = (distBorder - 4) / 12f;
                        heightVal = Mathf.Lerp(0.08f, 0.72f, t);
                        col = Color32.Lerp(bevelDark, frameCol, t);
                    }
                    else if (y >= 496 && y <= 527)
                    {
                        int beamDistY = Mathf.Min(y - 496, 527 - y);
                        if (beamDistY < 3)
                        {
                            heightVal = 0.35f;
                            col = seamGroove;
                        }
                        else
                        {
                            heightVal = 0.82f;
                            col = beamCol;
                        }
                    }
                    else if (y < 496)
                    {
                        int upperFrameDistY = Mathf.Min(y - 16, 496 - y);
                        int upperPlateDistX = (x < 512) ? Mathf.Min(x - 32, 492 - x) : Mathf.Min(x - 532, w - 32 - x);

                        if (x >= 496 && x <= 527)
                        {
                            heightVal = 0.75f;
                            col = frameCol;
                        }
                        else if (upperPlateDistX < 0 || upperFrameDistY < 16)
                        {
                            heightVal = 0.72f;
                            col = frameCol;
                        }
                        else if (upperPlateDistX < 12)
                        {
                            float t = upperPlateDistX / 12f;
                            heightVal = Mathf.Lerp(0.72f, 0.52f, t);
                            col = Color32.Lerp(bevelLight, plateCol, t);
                        }
                        else
                        {
                            heightVal = 0.52f;
                            col = plateCol;

                            if (y >= 100 && y <= 420 && (y % 32 < 6))
                            {
                                heightVal = 0.28f;
                                col = seamGroove;
                            }
                        }
                    }
                    else
                    {
                        int lowerFrameDistY = Mathf.Min(y - 528, h - 32 - y);
                        int lowerPlateDistX = Mathf.Min(x - 48, w - 48 - x);

                        if (lowerPlateDistX < 0 || lowerFrameDistY < 16)
                        {
                            heightVal = 0.72f;
                            col = frameCol;
                        }
                        else if (lowerPlateDistX < 14)
                        {
                            float t = lowerPlateDistX / 14f;
                            heightVal = Mathf.Lerp(0.72f, 0.52f, t);
                            col = Color32.Lerp(bevelLight, plateCol, t);
                        }
                        else
                        {
                            heightVal = 0.52f;
                            col = plateCol;

                            if (x >= 180 && x <= 844 && y >= 620 && y <= 920)
                            {
                                int hatchDistX = Mathf.Min(x - 180, 844 - x);
                                int hatchDistY = Mathf.Min(y - 620, 920 - y);
                                int hatchDist = Mathf.Min(hatchDistX, hatchDistY);

                                if (hatchDist < 6)
                                {
                                    heightVal = 0.22f;
                                    col = seamGroove;
                                }
                                else if (hatchDist < 14)
                                {
                                    float ht = (hatchDist - 6) / 8f;
                                    heightVal = Mathf.Lerp(0.22f, 0.62f, ht);
                                    col = Color32.Lerp(bevelDark, hatchCol, ht);
                                }
                                else
                                {
                                    heightVal = 0.62f;
                                    col = hatchCol;

                                    if (x >= 452 && x <= 572 && y >= 750 && y <= 790)
                                    {
                                        heightVal = 0.20f;
                                        col = latchGroove;
                                    }
                                }
                            }
                        }
                    }

                    float noise = (TextureCanvas.Hash2D(x, y, 202) - 0.5f) * 12f;
                    byte r = (byte)Mathf.Clamp(Mathf.RoundToInt(col.r + noise), 0, 255);
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(col.g + noise * 1.05f), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(col.b + noise * 1.15f), 0, 255);

                    c.SetPixelTopDown(x, y, new Color32(r, g, b, 255));
                    heights[x, y] = Mathf.Clamp01(heightVal + (TextureCanvas.Hash2D(x, y, 203) - 0.5f) * 0.015f);
                }
            }

            for (int bx = 32; bx < w; bx += 64)
            {
                DrawBolt(c, heights, bx, 512, 12, 8, boltSocket, boltBody, boltHighlight, w, h);
            }

            for (int by = 32; by < h; by += 64)
            {
                if (Mathf.Abs(by - 512) < 24) continue;
                DrawBolt(c, heights, 20, by, 10, 6, boltSocket, boltBody, boltHighlight, w, h);
                DrawBolt(c, heights, w - 20, by, 10, 6, boltSocket, boltBody, boltHighlight, w, h);
            }

            DrawBolt(c, heights, 205, 645, 12, 8, boltSocket, boltBody, boltHighlight, w, h);
            DrawBolt(c, heights, 819, 645, 12, 8, boltSocket, boltBody, boltHighlight, w, h);
            DrawBolt(c, heights, 205, 895, 12, 8, boltSocket, boltBody, boltHighlight, w, h);
            DrawBolt(c, heights, 819, 895, 12, 8, boltSocket, boltBody, boltHighlight, w, h);

            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_Metal_Wall");

            TextureCanvas wallNorm = TextureCanvas.CreateNormalMapFromHeight(heights, w, h, 3.5f);
            wallNorm.SavePngAndTga($"{TEXTURE_DIR}/Tex_Metal_Wall_Normal");
        }

        private static void DrawBolt(TextureCanvas c, float[,] heights, int cx, int cy, int socketR, int headR,
                                     Color32 socketCol, Color32 bodyCol, Color32 highlightCol, int w, int h)
        {
            for (int dy = -socketR; dy <= socketR; dy++)
            {
                for (int dx = -socketR; dx <= socketR; dx++)
                {
                    int px = cx + dx;
                    int py = cy + dy;
                    if (px < 0 || px >= w || py < 0 || py >= h) continue;

                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist <= socketR)
                    {
                        if (dist > headR)
                        {
                            heights[px, py] = 0.35f;
                            c.SetPixelTopDown(px, py, socketCol);
                        }
                        else
                        {
                            float dome = 1.0f - (dist / headR) * (dist / headR);
                            heights[px, py] = 0.70f + dome * 0.28f;

                            float lightDot = (-dx - dy) / (dist + 0.1f);
                            Color32 boltCol = (lightDot > 0.4f)
                                ? Color32.Lerp(bodyCol, highlightCol, lightDot)
                                : Color32.Lerp(socketCol, bodyCol, Mathf.Clamp01(lightDot + 0.8f));

                            c.SetPixelTopDown(px, py, boltCol);
                        }
                    }
                }
            }
        }

        private static void BakeKeycardTexture()
        {
            const int w = 1024, h = 640;
            Color32 bg = new Color32(236, 239, 244, 255);
            Color32 border = new Color32(176, 188, 204, 255);
            Color32 navy = new Color32(11, 34, 66, 255);
            Color32 white = new Color32(255, 255, 255, 255);
            Color32 cyan = new Color32(85, 214, 255, 255);
            Color32 gold = new Color32(205, 155, 28, 255);
            Color32 goldLine = new Color32(122, 92, 12, 255);
            Color32 textDark = new Color32(15, 27, 46, 255);
            Color32 textRed = new Color32(195, 38, 38, 255);
            Color32 boxBg = new Color32(184, 196, 212, 255);
            Color32 boxBorder = new Color32(46, 68, 102, 255);

            TextureCanvas c = new TextureCanvas(w, h, bg);
            c.DrawRectOutline(0, 0, w, h, 6, border);
            c.FillRect(0, 0, w, 168, navy);
            c.DrawText(48, 32, "SECTOR 7: RESEARCH FACILITY", 4, white, 4);
            c.DrawText(48, 96, "SECURITY CLEARANCE: LEVEL 5", 4, cyan, 4);

            // Gold EMV chip
            c.FillRect(48, 236, 196, 384, gold);
            c.DrawRectOutline(48, 236, 196, 384, 4, goldLine);
            c.FillRect(120, 236, 124, 384, goldLine);
            c.FillRect(48, 308, 196, 312, goldLine);

            c.DrawText(232, 232, "ID: CHIEF TECH #84-K", 4, textDark, 2);
            c.DrawText(232, 296, "UNIT: SECTOR 7", 4, textDark, 2);
            c.DrawText(232, 360, "STATUS: ACTIVE SHIFT", 4, textRed, 2);

            int[] widths = { 8, 4, 12, 4, 8, 4, 4, 12, 8, 4, 12, 4, 8, 8, 4, 12, 4, 8, 4, 12 };
            int bx = 232;
            for (int i = 0; i < widths.Length; i++)
            {
                int bw = widths[i];
                if (i % 2 == 0 && bx + bw <= 684)
                {
                    c.FillRect(bx, 432, bx + bw, 516, textDark);
                }
                bx += bw + 8;
            }

            // Right portrait frame
            c.FillRect(744, 216, 976, 544, boxBg);
            c.DrawRectOutline(744, 216, 976, 544, 6, boxBorder);
            c.FillCircle(860, 316, 44, boxBorder);
            c.FillRect(792, 376, 928, 460, boxBorder);
            c.FillRect(748, 480, 972, 540, navy);
            c.DrawTextCentered(860, 496, "84-K", 4, white, 4);

            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_Keycard");
        }

        private static void BakeComputerScreenTexture()
        {
            const int w = 1024, h = 1024;
            Color32 bg = new Color32(0, 11, 18, 255);
            Color32 cyan = new Color32(0, 235, 255, 255);
            Color32 red = new Color32(235, 65, 65, 255);

            TextureCanvas c = new TextureCanvas(w, h, bg);
            c.DrawRectOutline(16, 16, w - 16, h - 16, 6, cyan);
            c.FillRect(16, 128, w - 16, 134, cyan);
            c.DrawTextCentered(512, 56, ">> A.R.I.A TERMINAL v4.8 - SECTOR 7 <<", 4, cyan, 2);

            c.DrawText(52, 172, "[CORE STATUS]: CRITICAL OVERLOAD", 4, red, 2);
            c.DrawText(52, 236, "[HYDRAULIC BOLTS]: 3/3 ENGAGED", 4, cyan, 2);
            c.DrawText(52, 300, "[PROTOCOL]: QUARANTINE PURGE READY", 4, red, 2);

            c.DrawRectOutline(56, 384, 968, 532, 6, cyan);
            c.DrawTextCentered(512, 444, "ENTER OVERRIDE PIN: [    ]", 4, cyan, 4);

            string[,] keys = { { "1", "2", "3" }, { "4", "5", "6" }, { "7", "8", "9" } };
            const int bw = 148, bh = 84, gapX = 36, gapY = 24;
            int startX = (w - (3 * bw + 2 * gapX)) / 2;
            const int startY = 572;
            for (int r = 0; r < 3; r++)
            {
                for (int col = 0; col < 3; col++)
                {
                    int x0 = startX + col * (bw + gapX);
                    int y0 = startY + r * (bh + gapY);
                    c.DrawRectOutline(x0, y0, x0 + bw, y0 + bh, 6, cyan);
                    c.DrawTextCentered(x0 + bw / 2, y0 + 28, keys[r, col], 4, cyan, 4);
                }
            }
            int zx = startX + bw + gapX;
            int zy = startY + 3 * (bh + gapY);
            c.DrawRectOutline(zx, zy, zx + bw, zy + bh, 6, cyan);
            c.DrawTextCentered(zx + bw / 2, zy + 28, "0", 4, cyan, 4);

            for (int y = 0; y < h; y += 4)
            {
                for (int x = 0; x < w; x++)
                {
                    Color32 px = c.GetPixelTopDown(x, y);
                    c.SetPixelTopDown(x, y, new Color32((byte)(px.r * 0.82f), (byte)(px.g * 0.82f), (byte)(px.b * 0.82f), px.a));
                }
            }

            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_Computer_Screen");
        }

        private static void BakeAudioLogLabelTexture()
        {
            const int w = 1024, h = 512;
            Color32 shell = new Color32(32, 37, 45, 255);
            Color32 cream = new Color32(234, 229, 211, 255);
            Color32 ink = new Color32(18, 20, 24, 255);
            Color32 reelRim = new Color32(52, 58, 68, 255);

            TextureCanvas c = new TextureCanvas(w, h, shell);
            c.FillRect(76, 56, w - 76, h - 56, cream);
            c.DrawText(116, 96, "CONFIDENTIAL AUDIO RECORDING", 4, ink, 4);
            c.DrawText(116, 152, "DR. STERLING - DIARY #04", 4, ink, 4);

            c.FillRect(292, 228, 732, 312, ink);
            c.FillCircle(292, 270, 56, reelRim);
            c.FillCircle(292, 270, 44, ink);
            c.FillCircle(732, 270, 56, reelRim);
            c.FillCircle(732, 270, 44, ink);

            c.DrawText(116, 380, "SIDE A - 120 MIN", 4, ink, 4);
            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_AudioLog_Label");
        }

        private static void BakeBiohazardSignTexture()
        {
            const int w = 1024, h = 1024;
            Color32 amber = new Color32(242, 180, 0, 255);
            Color32 dark = new Color32(14, 18, 24, 255);

            TextureCanvas c = new TextureCanvas(w, h, amber);
            c.DrawRectOutline(8, 8, w - 8, h - 8, 20, dark);
            c.FillTriangle(new Vector2(512, 112), new Vector2(176, 484), new Vector2(848, 484), dark);
            c.FillRect(492, 216, 532, 376, amber);
            c.FillCircle(512, 428, 22, amber);

            c.DrawTextCentered(512, 552, "WARNING - BIOHAZARD", 6, dark, 4);
            c.DrawTextCentered(512, 672, "LEVEL 4 QUANTUM HAZARD", 4, dark, 4);
            c.DrawTextCentered(512, 752, "SECTOR 7: STRICT QUARANTINE", 4, dark, 4);
            c.DrawTextCentered(512, 868, "AUTHORIZED PERSONNEL ONLY", 4, dark, 4);
            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_Biohazard_Sign");
        }

        private static void BakeBlastDoorCautionTexture()
        {
            const int w = 1024, h = 512;
            Color32 slate = new Color32(28, 33, 42, 255);
            Color32 yellow = new Color32(242, 184, 0, 255);
            Color32 dark = new Color32(20, 24, 30, 255);
            Color32 white = new Color32(248, 250, 252, 255);
            Color32 yelText = new Color32(232, 232, 32, 255);
            Color32 redText = new Color32(230, 88, 82, 255);

            TextureCanvas c = new TextureCanvas(w, h, slate);
            for (int b = 0; b < 2; b++)
            {
                int y0 = (b == 0) ? 0 : h - 92;
                int y1 = (b == 0) ? 92 : h;
                for (int y = y0; y < y1; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        c.SetPixelTopDown(x, y, (((x + y) / 56) % 2 == 0) ? yellow : dark);
                    }
                }
            }
            c.DrawTextCentered(512, 152, "EMERGENCY BLAST DOOR - #07", 4, white, 4);
            c.DrawTextCentered(512, 244, "TRIPLE HYDRAULIC LOCKING SYSTEM", 4, yelText, 4);
            c.DrawTextCentered(512, 316, "AUTOMATIC SEAL ACTIVE DURING PURGE", 4, redText, 4);
            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_BlastDoor_Caution");
        }

        private static void BakeGeneratorPanelTexture()
        {
            const int w = 1024, h = 1024;
            Color32 steel = new Color32(32, 37, 45, 255);
            Color32 bezel = new Color32(56, 65, 78, 255);
            Color32 cyan = new Color32(0, 235, 255, 255);
            Color32 white = new Color32(240, 245, 250, 255);
            Color32 red = new Color32(235, 36, 36, 255);
            Color32 green = new Color32(18, 224, 96, 255);
            Color32 panelBg = new Color32(10, 14, 20, 255);

            TextureCanvas c = new TextureCanvas(w, h, steel);
            c.DrawRectOutline(40, 40, w - 40, h - 40, 6, bezel);

            c.DrawCircleOutline(284, 268, 156, 6, bezel);
            c.DrawCircleOutline(740, 268, 156, 6, bezel);
            c.DrawLine(284, 268, 360, 168, 8, red);
            c.DrawLine(740, 268, 664, 168, 8, red);

            c.DrawTextCentered(284, 324, "VOLTAGE", 4, white, 2);
            c.DrawTextCentered(284, 368, "0.0 kV", 4, cyan, 2);
            c.DrawTextCentered(740, 324, "OUTPUT", 4, white, 2);
            c.DrawTextCentered(740, 368, "STANDBY", 4, red, 2);

            c.FillRect(152, 500, 872, 864, panelBg);
            c.DrawRectOutline(152, 500, 872, 864, 6, cyan);
            c.DrawTextCentered(512, 548, "AUXILIARY CELL CRADLE", 4, cyan, 4);
            c.DrawTextCentered(512, 636, "INSERT POWER CELL HERE", 4, white, 4);
            c.FillCircle(272, 768, 26, red);
            c.DrawText(320, 752, "NO POWER", 4, red, 4);
            c.FillCircle(616, 768, 26, green);
            c.DrawText(664, 752, "CHARGED", 4, green, 4);

            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_Generator_Panel");
        }

        // ==========================================
        // 3. COHESIVE SCI-FI 3D OBJ MODELS (16)
        // ==========================================
        public static void BakeAllModels()
        {
            EnsureDirectories();

            BuildPowerCell($"{MODEL_DIR}/Model_PowerCell.obj");
            BuildKeycard($"{MODEL_DIR}/Model_Keycard.obj");
            BuildBlastDoor($"{MODEL_DIR}/Model_BlastDoor.obj");
            BuildLaserEmitter($"{MODEL_DIR}/Model_LaserEmitter.obj");
            BuildLaserReflector($"{MODEL_DIR}/Model_LaserReflector.obj");
            BuildCoolantReceiver($"{MODEL_DIR}/Model_CoolantReceiver.obj");
            BuildSecurityTerminal($"{MODEL_DIR}/Model_SecurityTerminal.obj");
            BuildEmergencyHatch($"{MODEL_DIR}/Model_EmergencyHatch.obj");
            BuildAudioLog($"{MODEL_DIR}/Model_AudioLog.obj");
            BuildGenerator($"{MODEL_DIR}/Model_Generator.obj");
            BuildResearchDesk($"{MODEL_DIR}/Model_ResearchDesk.obj");
            BuildCorePedestal($"{MODEL_DIR}/Model_CorePedestal.obj");
            BuildCoreContainmentPylons($"{MODEL_DIR}/Model_CoreContainmentPylons.obj");
            BuildCeilingLight($"{MODEL_DIR}/Model_CeilingLight.obj");
            BuildCoolantPipes($"{MODEL_DIR}/Model_CoolantPipes.obj");
            BuildStorageLocker($"{MODEL_DIR}/Model_StorageLocker.obj");
        }

        private static void BuildPowerCell(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Power Cell 3D Model");
            b.BeginObject("PowerCell");
            b.AddCylinderY(0f, 0f, -0.225f, -0.155f, 0.125f, 0.125f, 16);
            b.AddCylinderY(0f, 0f, -0.155f, -0.135f, 0.125f, 0.105f, 16, 0f, false, true);
            b.AddCylinderY(0f, 0f, -0.135f, 0.135f, 0.095f, 0.095f, 16, 0f, false, false);
            b.AddCylinderY(0f, 0f, 0.135f, 0.155f, 0.105f, 0.125f, 16, 0f, true, false);
            b.AddCylinderY(0f, 0f, 0.155f, 0.215f, 0.125f, 0.125f, 16, 0f, false, true);
            b.AddCylinderY(0f, 0f, 0.215f, 0.225f, 0.065f, 0.055f, 12, 0f, false, true);
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 0.5f + 0.25f) * Mathf.PI;
                float rx = Mathf.Cos(a) * 0.108f;
                float rz = Mathf.Sin(a) * 0.108f;
                b.AddBox(rx - 0.018f, -0.165f, rz - 0.018f, rx + 0.018f, 0.165f, rz + 0.018f);
            }
            b.Save(path);
        }

        private static void BuildKeycard(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Keycard 3D Model");
            b.BeginObject("Keycard");
            const float w = 0.080f, h = 0.004f, l = 0.128f;
            Vector2 e0 = new Vector2(0.02f, 0.02f), e1 = new Vector2(0.06f, 0.02f), e2 = new Vector2(0.06f, 0.06f), e3 = new Vector2(0.02f, 0.06f);

            b.AddQuad(new Vector3(-w, h, l), new Vector3(w, h, l), new Vector3(w, h, -l), new Vector3(-w, h, -l),
                new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), Vector3.up);
            b.AddQuad(new Vector3(w, -h, l), new Vector3(-w, -h, l), new Vector3(-w, -h, -l), new Vector3(w, -h, -l),
                new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f), Vector3.down);
            b.AddQuad(new Vector3(w, -h, -l), new Vector3(-w, -h, -l), new Vector3(-w, h, -l), new Vector3(w, h, -l), e0, e1, e2, e3, Vector3.back);
            b.AddQuad(new Vector3(-w, -h, l), new Vector3(w, -h, l), new Vector3(w, h, l), new Vector3(-w, h, l), e0, e1, e2, e3, Vector3.forward);
            b.AddQuad(new Vector3(-w, -h, -l), new Vector3(-w, -h, l), new Vector3(-w, h, l), new Vector3(-w, h, -l), e0, e1, e2, e3, Vector3.left);
            b.AddQuad(new Vector3(w, -h, l), new Vector3(w, -h, -l), new Vector3(w, h, -l), new Vector3(w, h, l), e0, e1, e2, e3, Vector3.right);
            b.Save(path);
        }

        private static void BuildBlastDoor(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Heavy Bulkhead Blast Door Leaf");
            b.BeginObject("BlastDoorLeaf");
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);
            Vector4 fullUv = new Vector4(0.00f, 0.00f, 1.00f, 1.00f);

            b.AddBox(-1.0f, 0.0f, -0.14f, 1.0f, 3.6f, 0.14f, fullUv, fullUv, steelUv, steelUv, hazardUv, hazardUv);
            b.AddBoxUniformUv(-1.0f, 0.0f, -0.17f, 1.0f, 0.24f, 0.17f, hazardUv);
            b.AddBoxUniformUv(-1.0f, 3.36f, -0.17f, 1.0f, 3.60f, 0.17f, hazardUv);
            b.AddBoxUniformUv(-1.0f, 0.24f, -0.165f, -0.84f, 3.36f, 0.165f, steelUv);
            b.AddBoxUniformUv(0.84f, 0.24f, -0.165f, 1.0f, 3.36f, 0.165f, steelUv);
            b.AddBoxUniformUv(0.58f, 1.45f, -0.185f, 0.98f, 2.15f, 0.185f, steelUv);
            b.AddBoxUniformUv(-0.76f, 2.65f, -0.16f, 0.76f, 2.82f, 0.16f, steelUv);
            b.AddBoxUniformUv(-0.76f, 0.78f, -0.16f, 0.76f, 0.95f, 0.16f, steelUv);
            b.Save(path);
        }

        private static void BuildLaserEmitter(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Laser Emitter Unit (+Z Forward)");
            b.BeginObject("LaserEmitter");
            b.AddBox(-0.24f, -0.28f, -0.42f, 0.24f, 0.26f, -0.18f);
            b.AddBox(-0.22f, -0.24f, -0.18f, 0.22f, 0.24f, 0.24f);
            b.AddBox(-0.18f, -0.34f, -0.26f, 0.18f, -0.24f, 0.18f);
            float[] fins = { -0.14f, 0.0f, 0.14f };
            foreach (float fx in fins)
            {
                b.AddBox(fx - 0.025f, 0.24f, -0.36f, fx + 0.025f, 0.30f, 0.16f);
            }
            b.AddBox(-0.26f, -0.12f, -0.12f, -0.22f, 0.12f, 0.14f);
            b.AddBox(0.22f, -0.12f, -0.12f, 0.26f, 0.12f, 0.14f);
            b.AddCylinderZ(0f, 0f, 0.24f, 0.38f, 0.15f, 0.125f, 12);
            b.AddCylinderZ(0f, 0f, 0.38f, 0.58f, 0.095f, 0.095f, 12, 0f, false, false);
            b.AddCylinderZ(0f, 0f, 0.58f, 0.65f, 0.115f, 0.105f, 12);
            b.Save(path);
        }

        private static void BuildLaserReflector(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Optical Reflector Pedestal and Mirror Frame");
            b.BeginObject("Pedestal");
            b.AddCylinderY(0f, 0f, 0.00f, 0.12f, 0.34f, 0.30f, 8, Mathf.PI / 8f);
            b.AddCylinderY(0f, 0f, 0.12f, 0.78f, 0.17f, 0.12f, 8, Mathf.PI / 8f, false, false);
            b.AddCylinderY(0f, 0f, 0.78f, 0.90f, 0.21f, 0.21f, 12);
            b.AddBox(-0.16f, 0.90f, -0.09f, 0.16f, 0.95f, 0.09f);

            b.BeginObject("MirrorFrame");
            b.AddBox(-0.34f, 0.98f, -0.02f, 0.34f, 1.42f, 0.02f);
            b.AddBox(-0.38f, 0.95f, -0.032f, 0.38f, 0.99f, 0.032f);
            b.AddBox(-0.38f, 1.41f, -0.032f, 0.38f, 1.45f, 0.032f);
            b.AddBox(-0.38f, 0.99f, -0.032f, -0.34f, 1.41f, 0.032f);
            b.AddBox(0.34f, 0.99f, -0.032f, 0.38f, 1.41f, 0.032f);
            b.Save(path);
        }

        private static void BuildCoolantReceiver(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Coolant Intake Exchanger");
            b.BeginObject("CoolantReceiver");
            b.AddBox(-0.82f, 0.00f, -0.52f, 0.82f, 0.16f, 0.52f);
            b.AddBox(-0.75f, 0.16f, -0.46f, 0.75f, 2.00f, 0.46f);
            b.AddBox(-0.66f, 2.00f, -0.40f, 0.66f, 2.20f, 0.40f);
            b.AddCylinderY(-0.56f, -0.28f, 0.20f, 1.94f, 0.18f, 0.18f, 12);
            b.AddCylinderY(0.56f, -0.28f, 0.20f, 1.94f, 0.18f, 0.18f, 12);
            b.AddBox(-0.28f, 0.92f, -0.53f, 0.28f, 1.48f, -0.46f);
            b.AddCylinderZ(0.0f, 1.20f, -0.58f, -0.52f, 0.18f, 0.21f, 12);
            b.Save(path);
        }

        private static void BuildSecurityTerminal(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Security Terminal (-Z Front)");
            b.BeginObject("TerminalChassis");
            Vector4 darkUv = new Vector4(0.08f, 0.08f, 0.14f, 0.14f);
            Vector2 d0 = new Vector2(0.08f, 0.08f), d1 = new Vector2(0.14f, 0.08f), d2 = new Vector2(0.14f, 0.14f), d3 = new Vector2(0.08f, 0.14f);

            b.AddBoxUniformUv(-0.38f, 0.00f, -0.24f, 0.38f, 0.06f, 0.24f, darkUv);
            const float wk = 0.36f;
            b.AddQuad(new Vector3(-wk, 0.06f, -0.40f), new Vector3(wk, 0.06f, -0.40f), new Vector3(wk, 0.13f, -0.14f), new Vector3(-wk, 0.13f, -0.14f),
                d0, d1, d2, d3, new Vector3(0f, 0.96f, -0.26f));
            b.AddQuad(new Vector3(-wk, 0.00f, -0.40f), new Vector3(wk, 0.00f, -0.40f), new Vector3(wk, 0.06f, -0.40f), new Vector3(-wk, 0.06f, -0.40f),
                d0, d1, d2, d3, Vector3.back);
            b.AddQuad(new Vector3(-wk, 0.00f, -0.14f), new Vector3(wk, 0.00f, -0.14f), new Vector3(wk, 0.00f, -0.40f), new Vector3(-wk, 0.00f, -0.40f),
                d0, d1, d2, d3, Vector3.down);
            b.AddQuad(new Vector3(-wk, 0.00f, -0.40f), new Vector3(-wk, 0.06f, -0.40f), new Vector3(-wk, 0.13f, -0.14f), new Vector3(-wk, 0.00f, -0.14f),
                d0, d1, d2, d3, Vector3.left);
            b.AddQuad(new Vector3(wk, 0.00f, -0.14f), new Vector3(wk, 0.13f, -0.14f), new Vector3(wk, 0.06f, -0.40f), new Vector3(wk, 0.00f, -0.40f),
                d0, d1, d2, d3, Vector3.right);

            b.AddBoxUniformUv(-0.22f, 0.06f, -0.14f, 0.22f, 0.20f, 0.14f, darkUv);
            b.AddBoxUniformUv(-0.40f, 0.18f, -0.05f, 0.40f, 0.72f, 0.24f, darkUv);
            b.AddBoxUniformUv(-0.28f, 0.24f, 0.24f, 0.28f, 0.62f, 0.30f, darkUv);

            AddSlopedTerminalBezelBar(b, -0.42f, 0.42f, 0.18f, 0.24f, d0);
            AddSlopedTerminalBezelBar(b, -0.42f, 0.42f, 0.66f, 0.72f, d0);
            AddSlopedTerminalBezelBar(b, -0.42f, -0.35f, 0.24f, 0.66f, d0);
            AddSlopedTerminalBezelBar(b, 0.35f, 0.42f, 0.24f, 0.66f, d0);

            b.BeginObject("TerminalScreen");
            const float sx = 0.35f, sy0 = 0.24f, sy1 = 0.66f, szBack = -0.02f;
            float sz0 = TerminalFrontZ(sy0) + 0.012f;
            float sz1 = TerminalFrontZ(sy1) + 0.012f;
            Vector3 fn = new Vector3(0f, 0.12f, -0.54f).normalized;

            b.AddQuad(new Vector3(sx, sy0, sz0), new Vector3(-sx, sy0, sz0), new Vector3(-sx, sy1, sz1), new Vector3(sx, sy1, sz1),
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f), fn);
            b.AddQuad(new Vector3(-sx, sy0, szBack), new Vector3(sx, sy0, szBack), new Vector3(sx, sy1, szBack), new Vector3(-sx, sy1, szBack),
                d0, d0, d0, d0, Vector3.forward);
            b.AddQuad(new Vector3(-sx, sy0, szBack), new Vector3(sx, sy0, szBack), new Vector3(sx, sy0, sz0), new Vector3(-sx, sy0, sz0),
                d0, d0, d0, d0, Vector3.down);
            b.AddQuad(new Vector3(-sx, sy1, sz1), new Vector3(sx, sy1, sz1), new Vector3(sx, sy1, szBack), new Vector3(-sx, sy1, szBack),
                d0, d0, d0, d0, Vector3.up);
            b.AddQuad(new Vector3(-sx, sy0, szBack), new Vector3(-sx, sy0, sz0), new Vector3(-sx, sy1, sz1), new Vector3(-sx, sy1, szBack),
                d0, d0, d0, d0, Vector3.left);
            b.AddQuad(new Vector3(sx, sy0, sz0), new Vector3(sx, sy0, szBack), new Vector3(sx, sy1, szBack), new Vector3(sx, sy1, sz1),
                d0, d0, d0, d0, Vector3.right);
            b.Save(path);
        }

        private static float TerminalFrontZ(float y)
        {
            float t = (y - 0.18f) / (0.72f - 0.18f);
            return -0.18f + t * (-0.06f - (-0.18f));
        }

        private static void AddSlopedTerminalBezelBar(ObjMeshBuilder b, float x0, float x1, float y0, float y1, Vector2 uv)
        {
            const float zBack = -0.04f;
            float z0 = TerminalFrontZ(y0);
            float z1 = TerminalFrontZ(y1);
            Vector3 fn = new Vector3(0f, 0.12f, -0.54f).normalized;

            b.AddQuad(new Vector3(x1, y0, z0), new Vector3(x0, y0, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), uv, uv, uv, uv, fn);
            b.AddQuad(new Vector3(x0, y0, zBack), new Vector3(x1, y0, zBack), new Vector3(x1, y1, zBack), new Vector3(x0, y1, zBack), uv, uv, uv, uv, Vector3.forward);
            b.AddQuad(new Vector3(x0, y0, zBack), new Vector3(x1, y0, zBack), new Vector3(x1, y0, z0), new Vector3(x0, y0, z0), uv, uv, uv, uv, Vector3.down);
            b.AddQuad(new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, zBack), new Vector3(x0, y1, zBack), uv, uv, uv, uv, Vector3.up);
            b.AddQuad(new Vector3(x0, y0, zBack), new Vector3(x0, y0, z0), new Vector3(x0, y1, z1), new Vector3(x0, y1, zBack), uv, uv, uv, uv, Vector3.left);
            b.AddQuad(new Vector3(x1, y0, z0), new Vector3(x1, y0, zBack), new Vector3(x1, y1, zBack), new Vector3(x1, y1, z1), uv, uv, uv, uv, Vector3.right);
        }

        private static void BuildEmergencyHatch(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Emergency Maintenance Hatch");
            b.BeginObject("EmergencyHatch");
            b.AddCylinderZ(0f, 0f, -0.05f, 0.05f, 0.65f, 0.65f, 8, Mathf.PI / 8f);
            b.AddCylinderZ(0f, 0f, -0.075f, 0.075f, 0.47f, 0.45f, 8, Mathf.PI / 8f);
            b.AddBox(-0.44f, -0.045f, -0.085f, 0.44f, 0.045f, 0.085f);
            b.AddBox(-0.045f, -0.44f, -0.085f, 0.045f, 0.44f, 0.085f);
            b.AddCylinderZ(0f, 0f, -0.10f, 0.10f, 0.14f, 0.14f, 12);
            b.AddBox(-0.64f, 0.15f, -0.06f, -0.55f, 0.35f, 0.06f);
            b.AddBox(-0.64f, -0.35f, -0.06f, -0.55f, -0.15f, 0.06f);
            b.Save(path);
        }

        private static void BuildAudioLog(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Audio Log Tape");
            b.BeginObject("AudioLog");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            b.AddBoxUniformUv(-0.08f, -0.02f, -0.12f, 0.08f, 0.02f, 0.12f, darkUv);
            b.AddBoxUniformUv(-0.075f, -0.025f, -0.12f, 0.075f, 0.024f, -0.082f, darkUv);
            b.AddQuad(new Vector3(-0.072f, 0.021f, 0.112f), new Vector3(0.072f, 0.021f, 0.112f), new Vector3(0.072f, 0.021f, -0.078f), new Vector3(-0.072f, 0.021f, -0.078f),
                new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), Vector3.up);
            b.AddCylinderY(0f, -0.030f, 0.020f, 0.028f, 0.018f, 0.018f, 12, 0f, true, true, darkUv);
            b.AddCylinderY(0f, 0.055f, 0.020f, 0.028f, 0.018f, 0.018f, 12, 0f, true, true, darkUv);
            float[] btns = { -0.04f, 0f, 0.04f };
            foreach (float bz in btns)
            {
                b.AddBoxUniformUv(0.08f, -0.008f, bz - 0.014f, 0.088f, 0.008f, bz + 0.014f, darkUv);
            }
            b.Save(path);
        }

        private static void BuildGenerator(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Auxiliary Emergency Generator");
            b.BeginObject("GeneratorUnit");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 panelPz = new Vector4(0.02f, 0.02f, 0.98f, 0.98f);
            b.AddBoxUniformUv(-0.82f, 0.00f, -0.62f, 0.82f, 0.16f, 0.62f, darkUv);
            b.AddBoxUniformUv(-0.78f, 0.16f, -0.58f, 0.78f, 1.80f, 0.58f, darkUv);
            b.AddBoxUniformUv(-0.62f, 1.80f, -0.42f, 0.62f, 1.92f, 0.42f, darkUv);
            b.AddCylinderY(-0.35f, 0f, 1.92f, 2.02f, 0.14f, 0.14f, 12, 0f, true, true, darkUv);
            b.AddCylinderY(0.35f, 0f, 1.92f, 2.02f, 0.14f, 0.14f, 12, 0f, true, true, darkUv);
            b.AddBox(0.20f, 0.86f, 0.58f, 0.72f, 1.44f, 0.63f, darkUv, panelPz, darkUv, darkUv, darkUv, darkUv);
            b.AddBoxUniformUv(0.78f, 0.95f, -0.22f, 0.90f, 1.45f, 0.22f, darkUv);
            b.Save(path);
        }

        private static void BuildResearchDesk(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Research Desk");
            b.BeginObject("ResearchDesk");
            b.AddBox(-1.20f, 0.88f, -0.50f, 1.20f, 1.00f, 0.50f);
            b.AddBox(-1.12f, 0.05f, -0.44f, -0.94f, 0.88f, 0.44f);
            b.AddBox(-1.16f, 0.00f, -0.48f, -0.90f, 0.05f, 0.48f);
            b.AddBox(0.94f, 0.05f, -0.44f, 1.12f, 0.88f, 0.44f);
            b.AddBox(0.90f, 0.00f, -0.48f, 1.16f, 0.05f, 0.48f);
            b.AddBox(0.56f, 0.20f, -0.42f, 0.94f, 0.88f, 0.42f);
            b.AddBox(-0.94f, 0.54f, 0.34f, 0.56f, 0.88f, 0.42f);
            b.Save(path);
        }

        private static void BuildCorePedestal(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Core Reactor Base Pedestal");
            b.BeginObject("CorePedestal");
            b.AddCylinderY(0f, 0f, 0.00f, 0.20f, 1.65f, 1.55f, 16);
            b.AddCylinderY(0f, 0f, 0.20f, 0.40f, 1.38f, 1.28f, 16, 0f, false, true);
            b.AddCylinderY(0f, 0f, 0.40f, 0.45f, 0.98f, 0.92f, 16, 0f, false, true);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                float cx = Mathf.Cos(a) * 1.42f;
                float cz = Mathf.Sin(a) * 1.42f;
                b.AddBox(cx - 0.12f, 0.00f, cz - 0.12f, cx + 0.12f, 0.36f, cz + 0.12f);
            }
            b.Save(path);
        }

        private static void BuildCoreContainmentPylons(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Magnetic Containment Pylons");
            b.BeginObject("ContainmentPylons");
            Vector2[] corners =
            {
                new Vector2(1.08f, 1.08f), new Vector2(-1.08f, 1.08f),
                new Vector2(-1.08f, -1.08f), new Vector2(1.08f, -1.08f)
            };
            foreach (Vector2 c in corners)
            {
                float sx = c.x > 0f ? 1f : -1f;
                float sz = c.y > 0f ? 1f : -1f;
                b.AddBox(c.x - 0.20f, 0.40f, c.y - 0.20f, c.x + 0.20f, 0.72f, c.y + 0.20f);
                b.AddBox(c.x - 0.15f, 0.72f, c.y - 0.15f, c.x + 0.15f, 2.70f, c.y + 0.15f);
                b.AddBox(c.x - 0.12f - sx * 0.14f, 1.15f, c.y - 0.12f - sz * 0.14f,
                         c.x + 0.12f - sx * 0.14f, 1.95f, c.y + 0.12f - sz * 0.14f);
                b.AddBox(c.x - 0.22f, 2.70f, c.y - 0.22f, c.x + 0.22f, 2.98f, c.y + 0.22f);
            }
            b.Save(path);
        }

        private static void BuildCeilingLight(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Industrial Ceiling Light Fixture");
            b.BeginObject("CeilingLight");
            b.AddBox(-0.20f, -0.05f, -0.82f, 0.20f, 0.00f, 0.82f);
            b.AddBox(-0.26f, -0.14f, -0.88f, 0.26f, -0.05f, 0.88f);
            b.AddBox(-0.14f, -0.18f, -0.78f, -0.04f, -0.14f, 0.78f);
            b.AddBox(0.04f, -0.18f, -0.78f, 0.14f, -0.14f, 0.78f);
            b.Save(path);
        }

        private static void BuildCoolantPipes(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Coolant Conduit Pipe Segment");
            b.BeginObject("CoolantPipes");
            b.AddCylinderZ(0.0f, 0.0f, 0.0f, 4.0f, 0.12f, 0.12f, 12);
            b.AddCylinderZ(0.18f, -0.04f, 0.0f, 4.0f, 0.055f, 0.055f, 10);
            float[] flanges = { 0.06f, 1.35f, 2.65f, 3.94f };
            foreach (float fz in flanges)
            {
                b.AddBox(-0.15f, -0.16f, fz - 0.05f, 0.26f, 0.16f, fz + 0.05f);
            }
            b.Save(path);
        }

        private static void BuildStorageLocker(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Technician Supply Locker");
            b.BeginObject("StorageLocker");
            b.AddBox(-0.45f, 0.00f, -0.31f, 0.45f, 0.10f, 0.31f);
            b.AddBox(-0.45f, 0.10f, -0.29f, 0.45f, 2.04f, 0.29f);
            b.AddBox(-0.46f, 2.04f, -0.32f, 0.46f, 2.10f, 0.32f);
            b.AddBox(-0.42f, 0.14f, -0.32f, -0.015f, 1.98f, -0.29f);
            b.AddBox(0.015f, 0.14f, -0.32f, 0.42f, 1.98f, -0.29f);
            b.AddBox(-0.10f, 0.92f, -0.34f, -0.05f, 1.18f, -0.32f);
            b.AddBox(0.05f, 0.92f, -0.34f, 0.10f, 1.18f, -0.32f);
            b.Save(path);
        }

        // ==========================================
        // 4. BUILT-IN STANDARD PBR MATERIALS (14)
        // ==========================================
        public static void BakeAllMaterials()
        {
            EnsureDirectories();

            Shader standardShader = Shader.Find("Standard")
                                 ?? Shader.Find("Universal Render Pipeline/Lit")
                                 ?? Shader.Find("Diffuse");

            // 8 Textured Materials
            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_SciFi_Floor.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_SciFi_Floor.png", 0.70f, 0.65f);
                mat.mainTextureScale = new Vector2(8f, 8f);
                if (mat.HasProperty("_MainTex")) mat.SetTextureScale("_MainTex", new Vector2(8f, 8f));
                ConfigureNormalMap(mat, $"{TEXTURE_DIR}/Tex_SciFi_Floor_Normal.png", new Vector2(8f, 8f), 1.0f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Metal_Wall.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Metal_Wall.png", 0.80f, 0.55f);
                mat.mainTextureScale = new Vector2(8f, 2f);
                if (mat.HasProperty("_MainTex")) mat.SetTextureScale("_MainTex", new Vector2(8f, 2f));
                ConfigureNormalMap(mat, $"{TEXTURE_DIR}/Tex_Metal_Wall_Normal.png", new Vector2(8f, 2f), 1.0f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Hazard_Stripes.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Hazard_Stripes.png", 0.20f, 0.40f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Keycard.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Keycard.png", 0.30f, 0.70f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Computer_Screen.mat", standardShader, mat =>
            {
                Texture2D tex = ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Computer_Screen.png", 0.10f, 0.80f);
                if (tex != null && mat.HasProperty("_EmissionMap")) mat.SetTexture("_EmissionMap", tex);
                ConfigureEmission(mat, new Color(0.35f, 2.00f, 2.40f));
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Biohazard_Sign.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Biohazard_Sign.png", 0.10f, 0.50f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Generator_Panel.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Generator_Panel.png", 0.60f, 0.60f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_BlastDoor_Caution.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_BlastDoor_Caution.png", 0.75f, 0.60f);
            });

            // 6 Non-Textured Metallic / HDR Emissive Materials
            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Optical_Mirror.mat", standardShader, mat =>
            {
                ClearEmission(mat);
                mat.color = new Color(0.95f, 0.98f, 1.00f);
                SetMetallic(mat, 0.95f);
                SetSmoothness(mat, 0.95f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_PowerCell_Core.mat", standardShader, mat =>
            {
                mat.color = new Color(0.10f, 0.85f, 1.00f);
                SetMetallic(mat, 0.20f);
                SetSmoothness(mat, 0.80f);
                ConfigureEmission(mat, new Color(0.10f, 0.90f, 1.00f) * 3.5f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_LED_Green.mat", standardShader, mat =>
            {
                mat.color = new Color(0.10f, 1.00f, 0.20f);
                SetMetallic(mat, 0.10f);
                SetSmoothness(mat, 0.90f);
                ConfigureEmission(mat, new Color(0.10f, 1.00f, 0.20f) * 4.0f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_LED_Red.mat", standardShader, mat =>
            {
                mat.color = new Color(1.00f, 0.10f, 0.10f);
                SetMetallic(mat, 0.10f);
                SetSmoothness(mat, 0.90f);
                ConfigureEmission(mat, new Color(1.00f, 0.10f, 0.10f) * 4.0f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Laser_Beam.mat", standardShader, mat =>
            {
                mat.color = new Color(0.20f, 1.00f, 1.00f);
                SetMetallic(mat, 0.00f);
                SetSmoothness(mat, 1.00f);
                ConfigureEmission(mat, new Color(0.20f, 1.00f, 1.00f) * 5.0f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Core_Glow.mat", standardShader, mat =>
            {
                mat.color = new Color(1.00f, 0.45f, 0.15f);
                SetMetallic(mat, 0.10f);
                SetSmoothness(mat, 0.90f);
                ConfigureEmission(mat, new Color(1.00f, 0.45f, 0.15f) * 4.5f);
            });
        }

        private static Texture2D ConfigureTexturedStandard(Material mat, string texturePath, float metallic, float smoothness)
        {
            ClearEmission(mat);
            mat.color = Color.white;
            SetMetallic(mat, metallic);
            SetSmoothness(mat, smoothness);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (tex != null)
            {
                mat.mainTexture = tex;
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            }
            return tex;
        }

        private static void ConfigureNormalMap(Material mat, string normalPath, Vector2 tiling, float bumpScale = 1.0f)
        {
            mat.EnableKeyword("_NORMALMAP");
            Texture2D normalTex = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);
            if (normalTex != null)
            {
                if (mat.HasProperty("_BumpMap"))
                {
                    mat.SetTexture("_BumpMap", normalTex);
                    mat.SetTextureScale("_BumpMap", tiling);
                }
            }
            if (mat.HasProperty("_BumpScale")) mat.SetFloat("_BumpScale", bumpScale);
        }

        private static void SetMetallic(Material mat, float value)
        {
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", value);
        }

        private static void SetSmoothness(Material mat, float value)
        {
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", value);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", value);
        }

        private static void ConfigureEmission(Material mat, Color hdrColor)
        {
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", hdrColor);
        }

        private static void ClearEmission(Material mat)
        {
            mat.DisableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.black);
        }

        private static void CreateOrUpdateMaterial(string path, Shader shader, Action<Material> configure)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                configure(mat);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                if (shader != null && mat.shader != shader) mat.shader = shader;
                configure(mat);
                EditorUtility.SetDirty(mat);
            }
        }

        // ==========================================
        // PROCEDURAL TEXTURE CANVAS + BITMAP FONT
        // ==========================================
        private sealed class TextureCanvas
        {
            private readonly int width;
            private readonly int height;
            private readonly Color32[] pixels;

            private static readonly Dictionary<char, byte[]> Font5x7 = new Dictionary<char, byte[]>
            {
                { ' ', new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 } },
                { '!', new byte[] { 0x04, 0x04, 0x04, 0x04, 0x04, 0x00, 0x04 } },
                { '#', new byte[] { 0x0A, 0x0A, 0x1F, 0x0A, 0x1F, 0x0A, 0x0A } },
                { '(', new byte[] { 0x02, 0x04, 0x08, 0x08, 0x08, 0x04, 0x02 } },
                { ')', new byte[] { 0x08, 0x04, 0x02, 0x02, 0x02, 0x04, 0x08 } },
                { '+', new byte[] { 0x00, 0x04, 0x04, 0x1F, 0x04, 0x04, 0x00 } },
                { '-', new byte[] { 0x00, 0x00, 0x00, 0x1F, 0x00, 0x00, 0x00 } },
                { '.', new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x0C, 0x0C } },
                { '/', new byte[] { 0x01, 0x01, 0x02, 0x04, 0x08, 0x10, 0x10 } },
                { ':', new byte[] { 0x00, 0x0C, 0x0C, 0x00, 0x0C, 0x0C, 0x00 } },
                { '<', new byte[] { 0x02, 0x04, 0x08, 0x10, 0x08, 0x04, 0x02 } },
                { '>', new byte[] { 0x08, 0x04, 0x02, 0x01, 0x02, 0x04, 0x08 } },
                { '[', new byte[] { 0x0E, 0x08, 0x08, 0x08, 0x08, 0x08, 0x0E } },
                { ']', new byte[] { 0x0E, 0x02, 0x02, 0x02, 0x02, 0x02, 0x0E } },
                { '_', new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x1F } },
                { '|', new byte[] { 0x04, 0x04, 0x04, 0x04, 0x04, 0x04, 0x04 } },
                { '0', new byte[] { 0x0E, 0x11, 0x13, 0x15, 0x19, 0x11, 0x0E } },
                { '1', new byte[] { 0x04, 0x0C, 0x04, 0x04, 0x04, 0x04, 0x0E } },
                { '2', new byte[] { 0x0E, 0x11, 0x01, 0x06, 0x08, 0x10, 0x1F } },
                { '3', new byte[] { 0x1F, 0x02, 0x04, 0x06, 0x01, 0x11, 0x0E } },
                { '4', new byte[] { 0x02, 0x06, 0x0A, 0x12, 0x1F, 0x02, 0x02 } },
                { '5', new byte[] { 0x1F, 0x10, 0x1E, 0x01, 0x01, 0x11, 0x0E } },
                { '6', new byte[] { 0x06, 0x08, 0x10, 0x1E, 0x11, 0x11, 0x0E } },
                { '7', new byte[] { 0x1F, 0x01, 0x02, 0x04, 0x08, 0x08, 0x08 } },
                { '8', new byte[] { 0x0E, 0x11, 0x11, 0x0E, 0x11, 0x11, 0x0E } },
                { '9', new byte[] { 0x0E, 0x11, 0x11, 0x0F, 0x01, 0x02, 0x0C } },
                { 'A', new byte[] { 0x0E, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11 } },
                { 'B', new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x11, 0x11, 0x1E } },
                { 'C', new byte[] { 0x0E, 0x11, 0x10, 0x10, 0x10, 0x11, 0x0E } },
                { 'D', new byte[] { 0x1E, 0x11, 0x11, 0x11, 0x11, 0x11, 0x1E } },
                { 'E', new byte[] { 0x1F, 0x10, 0x10, 0x1E, 0x10, 0x10, 0x1F } },
                { 'F', new byte[] { 0x1F, 0x10, 0x10, 0x1E, 0x10, 0x10, 0x10 } },
                { 'G', new byte[] { 0x0E, 0x11, 0x10, 0x17, 0x11, 0x11, 0x0F } },
                { 'H', new byte[] { 0x11, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11 } },
                { 'I', new byte[] { 0x0E, 0x04, 0x04, 0x04, 0x04, 0x04, 0x0E } },
                { 'J', new byte[] { 0x07, 0x02, 0x02, 0x02, 0x02, 0x12, 0x0C } },
                { 'K', new byte[] { 0x11, 0x12, 0x14, 0x18, 0x14, 0x12, 0x11 } },
                { 'L', new byte[] { 0x10, 0x10, 0x10, 0x10, 0x10, 0x10, 0x1F } },
                { 'M', new byte[] { 0x11, 0x1B, 0x15, 0x15, 0x11, 0x11, 0x11 } },
                { 'N', new byte[] { 0x11, 0x19, 0x15, 0x13, 0x11, 0x11, 0x11 } },
                { 'O', new byte[] { 0x0E, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E } },
                { 'P', new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x10, 0x10, 0x10 } },
                { 'Q', new byte[] { 0x0E, 0x11, 0x11, 0x11, 0x15, 0x12, 0x0D } },
                { 'R', new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x14, 0x12, 0x11 } },
                { 'S', new byte[] { 0x0F, 0x10, 0x10, 0x0E, 0x01, 0x01, 0x1E } },
                { 'T', new byte[] { 0x1F, 0x04, 0x04, 0x04, 0x04, 0x04, 0x04 } },
                { 'U', new byte[] { 0x11, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E } },
                { 'V', new byte[] { 0x11, 0x11, 0x11, 0x11, 0x11, 0x0A, 0x04 } },
                { 'W', new byte[] { 0x11, 0x11, 0x11, 0x15, 0x15, 0x1B, 0x11 } },
                { 'X', new byte[] { 0x11, 0x11, 0x0A, 0x04, 0x0A, 0x11, 0x11 } },
                { 'Y', new byte[] { 0x11, 0x11, 0x0A, 0x04, 0x04, 0x04, 0x04 } },
                { 'Z', new byte[] { 0x1F, 0x01, 0x02, 0x04, 0x08, 0x10, 0x1F } },
                { 'k', new byte[] { 0x10, 0x10, 0x12, 0x14, 0x18, 0x14, 0x12 } },
                { 'v', new byte[] { 0x00, 0x00, 0x11, 0x11, 0x11, 0x0A, 0x04 } }
            };

            public TextureCanvas(int width, int height, Color32 background)
            {
                this.width = width;
                this.height = height;
                pixels = new Color32[width * height];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = background;
            }

            public int Width => width;
            public int Height => height;

            public Color32 GetPixelTopDown(int x, int yTop)
            {
                if (x < 0 || x >= width || yTop < 0 || yTop >= height) return new Color32(0, 0, 0, 0);
                int yUnity = height - 1 - yTop;
                return pixels[yUnity * width + x];
            }

            public static float Hash2D(int x, int y, int seed = 1337)
            {
                uint h = (uint)seed ^ ((uint)x * 374761393u) + ((uint)y * 668265263u);
                h = (h ^ (h >> 13)) * 1274126177u;
                return (float)(h ^ (h >> 16)) / 4294967295f;
            }

            public static TextureCanvas CreateNormalMapFromHeight(float[,] heights, int width, int height, float strength = 3.5f)
            {
                TextureCanvas normCanvas = new TextureCanvas(width, height, new Color32(128, 128, 255, 255));
                for (int y = 0; y < height; y++)
                {
                    int yUp = (y - 1 + height) % height;
                    int yDown = (y + 1) % height;
                    for (int x = 0; x < width; x++)
                    {
                        int xLeft = (x - 1 + width) % width;
                        int xRight = (x + 1) % width;

                        float tl = heights[xLeft, yUp];
                        float l  = heights[xLeft, y];
                        float bl = heights[xLeft, yDown];

                        float tr = heights[xRight, yUp];
                        float r  = heights[xRight, y];
                        float br = heights[xRight, yDown];

                        float t  = heights[x, yUp];
                        float b  = heights[x, yDown];

                        float dx = (tr + 2f * r + br) - (tl + 2f * l + bl);
                        float dy = (bl + 2f * b + br) - (tl + 2f * t + tr);

                        Vector3 n = new Vector3(-dx * strength, dy * strength, 1.0f).normalized;

                        byte nr = (byte)Mathf.Clamp(Mathf.RoundToInt((n.x * 0.5f + 0.5f) * 255f), 0, 255);
                        byte ng = (byte)Mathf.Clamp(Mathf.RoundToInt((n.y * 0.5f + 0.5f) * 255f), 0, 255);
                        byte nb = (byte)Mathf.Clamp(Mathf.RoundToInt((n.z * 0.5f + 0.5f) * 255f), 0, 255);

                        normCanvas.SetPixelTopDown(x, y, new Color32(nr, ng, nb, 255));
                    }
                }
                return normCanvas;
            }

            public void SetPixelTopDown(int x, int yTop, Color32 col)
            {
                if (x < 0 || x >= width || yTop < 0 || yTop >= height) return;
                int yUnity = height - 1 - yTop;
                pixels[yUnity * width + x] = col;
            }

            public void FillRect(int x0, int y0, int x1, int y1, Color32 col)
            {
                int minX = Mathf.Max(0, x0);
                int maxX = Mathf.Min(width, x1);
                int minY = Mathf.Max(0, y0);
                int maxY = Mathf.Min(height, y1);
                for (int y = minY; y < maxY; y++)
                {
                    int row = (height - 1 - y) * width;
                    for (int x = minX; x < maxX; x++) pixels[row + x] = col;
                }
            }

            public void DrawRectOutline(int x0, int y0, int x1, int y1, int thickness, Color32 col)
            {
                FillRect(x0, y0, x1, y0 + thickness, col);
                FillRect(x0, y1 - thickness, x1, y1, col);
                FillRect(x0, y0, x0 + thickness, y1, col);
                FillRect(x1 - thickness, y0, x1, y1, col);
            }

            public void FillCircle(float cx, float cy, float r, Color32 col)
            {
                float r2 = r * r;
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - r - 1f));
                int maxY = Mathf.Min(height, Mathf.CeilToInt(cy + r + 1f));
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - r - 1f));
                int maxX = Mathf.Min(width, Mathf.CeilToInt(cx + r + 1f));
                for (int y = minY; y < maxY; y++)
                {
                    float dy = y - cy;
                    for (int x = minX; x < maxX; x++)
                    {
                        float dx = x - cx;
                        if (dx * dx + dy * dy <= r2) SetPixelTopDown(x, y, col);
                    }
                }
            }

            public void DrawCircleOutline(float cx, float cy, float r, float thickness, Color32 col)
            {
                float rOut2 = (r + thickness * 0.5f) * (r + thickness * 0.5f);
                float rIn = Mathf.Max(0f, r - thickness * 0.5f);
                float rIn2 = rIn * rIn;
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - r - thickness - 1f));
                int maxY = Mathf.Min(height, Mathf.CeilToInt(cy + r + thickness + 1f));
                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - r - thickness - 1f));
                int maxX = Mathf.Min(width, Mathf.CeilToInt(cx + r + thickness + 1f));
                for (int y = minY; y < maxY; y++)
                {
                    float dy = y - cy;
                    for (int x = minX; x < maxX; x++)
                    {
                        float dx = x - cx;
                        float d2 = dx * dx + dy * dy;
                        if (d2 >= rIn2 && d2 <= rOut2) SetPixelTopDown(x, y, col);
                    }
                }
            }

            public void DrawLine(float x0, float y0, float x1, float y1, float thickness, Color32 col)
            {
                float dx = x1 - x0;
                float dy = y1 - y0;
                int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) * 2f));
                float rad = thickness * 0.5f;
                for (int i = 0; i <= steps; i++)
                {
                    float t = (float)i / steps;
                    FillCircle(x0 + dx * t, y0 + dy * t, rad, col);
                }
            }

            public void FillTriangle(Vector2 p0, Vector2 p1, Vector2 p2, Color32 col)
            {
                int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(p0.x, Mathf.Min(p1.x, p2.x))));
                int maxX = Mathf.Min(width - 1, Mathf.CeilToInt(Mathf.Max(p0.x, Mathf.Max(p1.x, p2.x))));
                int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(p0.y, Mathf.Min(p1.y, p2.y))));
                int maxY = Mathf.Min(height - 1, Mathf.CeilToInt(Mathf.Max(p0.y, Mathf.Max(p1.y, p2.y))));
                float area = EdgeFunc(p0, p1, p2);
                if (Mathf.Abs(area) < 1e-5f) return;

                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        Vector2 p = new Vector2(x, y);
                        float w0 = EdgeFunc(p1, p2, p);
                        float w1 = EdgeFunc(p2, p0, p);
                        float w2 = EdgeFunc(p0, p1, p);
                        if ((area > 0f && w0 >= 0f && w1 >= 0f && w2 >= 0f) ||
                            (area < 0f && w0 <= 0f && w1 <= 0f && w2 <= 0f))
                        {
                            SetPixelTopDown(x, y, col);
                        }
                    }
                }
            }

            private static float EdgeFunc(Vector2 a, Vector2 b, Vector2 c)
            {
                return (c.x - a.x) * (b.y - a.y) - (c.y - a.y) * (b.x - a.x);
            }

            public int MeasureTextWidth(string text, int scale, int gapPx)
            {
                if (string.IsNullOrEmpty(text)) return 0;
                return text.Length * (5 * scale + gapPx) - gapPx;
            }

            public void DrawText(int x, int yTop, string text, int scale, Color32 col, int gapPx)
            {
                int cx = x;
                int step = 5 * scale + gapPx;
                foreach (char ch in text)
                {
                    byte[] glyph;
                    if (!Font5x7.TryGetValue(ch, out glyph) && !Font5x7.TryGetValue(char.ToUpperInvariant(ch), out glyph))
                    {
                        glyph = Font5x7[' '];
                    }
                    for (int row = 0; row < 7; row++)
                    {
                        byte bits = glyph[row];
                        for (int colIdx = 0; colIdx < 5; colIdx++)
                        {
                            if ((bits & (1 << (4 - colIdx))) != 0)
                            {
                                FillRect(cx + colIdx * scale, yTop + row * scale,
                                         cx + (colIdx + 1) * scale, yTop + (row + 1) * scale, col);
                            }
                        }
                    }
                    cx += step;
                }
            }

            public void DrawTextCentered(int centerX, int yTop, string text, int scale, Color32 col, int gapPx)
            {
                int tw = MeasureTextWidth(text, scale, gapPx);
                DrawText(centerX - tw / 2, yTop, text, scale, col, gapPx);
            }

            public void SavePngAndTga(string basePathWithoutExtension)
            {
                Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
                tex.SetPixels32(pixels);
                tex.Apply();

                File.WriteAllBytes(basePathWithoutExtension + ".png", tex.EncodeToPNG());
                WriteTga24(basePathWithoutExtension + ".tga", width, height, pixels);
                UnityEngine.Object.DestroyImmediate(tex);
            }

            private static void WriteTga24(string path, int w, int h, Color32[] bottomUpPixels)
            {
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    // 18-byte uncompressed true-color Type 2 TGA header (bottom-up BGR)
                    bw.Write((byte)0);
                    bw.Write((byte)0);
                    bw.Write((byte)2);
                    bw.Write((short)0);
                    bw.Write((short)0);
                    bw.Write((byte)0);
                    bw.Write((short)0);
                    bw.Write((short)0);
                    bw.Write((short)w);
                    bw.Write((short)h);
                    bw.Write((byte)24);
                    bw.Write((byte)0);

                    byte[] bgr = new byte[bottomUpPixels.Length * 3];
                    for (int i = 0; i < bottomUpPixels.Length; i++)
                    {
                        int o = i * 3;
                        bgr[o] = bottomUpPixels[i].b;
                        bgr[o + 1] = bottomUpPixels[i].g;
                        bgr[o + 2] = bottomUpPixels[i].r;
                    }
                    bw.Write(bgr);
                }
            }
        }

        // ==========================================
        // WAVEFRONT OBJ BUILDER (v, vt, vn, f v/vt/vn)
        // ==========================================
        private sealed class ObjMeshBuilder
        {
            private readonly string headerComment;
            private readonly List<Vector3> verts = new List<Vector3>();
            private readonly List<Vector2> uvs = new List<Vector2>();
            private readonly List<Vector3> normals = new List<Vector3>();
            private readonly List<KeyValuePair<string, List<int[]>>> objects = new List<KeyValuePair<string, List<int[]>>>();
            private List<int[]> currentFaces;

            public ObjMeshBuilder(string headerComment)
            {
                this.headerComment = headerComment;
            }

            public void BeginObject(string objectName)
            {
                currentFaces = new List<int[]>();
                objects.Add(new KeyValuePair<string, List<int[]>>(objectName, currentFaces));
            }

            private int AddV(Vector3 p) { verts.Add(p); return verts.Count; }
            private int AddVt(Vector2 t) { uvs.Add(new Vector2(Mathf.Clamp01(t.x), Mathf.Clamp01(t.y))); return uvs.Count; }
            private int AddVn(Vector3 n) { normals.Add(n.sqrMagnitude > 1e-10f ? n.normalized : Vector3.up); return normals.Count; }

            private void AddTri(int v0, int v1, int v2, int t0, int t1, int t2, int n0, int n1, int n2)
            {
                Vector3 p0 = verts[v0 - 1];
                Vector3 p1 = verts[v1 - 1];
                Vector3 p2 = verts[v2 - 1];
                Vector3 faceNormal = Vector3.Cross(p1 - p0, p2 - p0);
                if (Vector3.Dot(faceNormal, normals[n0 - 1]) < 0f)
                {
                    currentFaces.Add(new[] { v0, t0, n0, v2, t2, n2, v1, t1, n1 });
                }
                else
                {
                    currentFaces.Add(new[] { v0, t0, n0, v1, t1, n1, v2, t2, n2 });
                }
            }

            public void AddQuad(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
                                Vector2 uv0, Vector2 uv1, Vector2 uv2, Vector2 uv3, Vector3 outwardNormal)
            {
                int n = AddVn(outwardNormal);
                int v0 = AddV(p0), v1 = AddV(p1), v2 = AddV(p2), v3 = AddV(p3);
                int t0 = AddVt(uv0), t1 = AddVt(uv1), t2 = AddVt(uv2), t3 = AddVt(uv3);
                AddTri(v0, v1, v2, t0, t1, t2, n, n, n);
                AddTri(v0, v2, v3, t0, t2, t3, n, n, n);
            }

            public void AddBox(float x0, float y0, float z0, float x1, float y1, float z1)
            {
                Vector4 full = new Vector4(0f, 0f, 1f, 1f);
                AddBox(x0, y0, z0, x1, y1, z1, full, full, full, full, full, full);
            }

            public void AddBoxUniformUv(float x0, float y0, float z0, float x1, float y1, float z1, Vector4 uvRect)
            {
                AddBox(x0, y0, z0, x1, y1, z1, uvRect, uvRect, uvRect, uvRect, uvRect, uvRect);
            }

            public void AddBox(float x0, float y0, float z0, float x1, float y1, float z1,
                               Vector4 nz, Vector4 pz, Vector4 nx, Vector4 px, Vector4 ny, Vector4 py)
            {
                AddBoxFace(new Vector3(x1, y0, z0), new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), nz, Vector3.back);
                AddBoxFace(new Vector3(x0, y0, z1), new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), pz, Vector3.forward);
                AddBoxFace(new Vector3(x0, y0, z0), new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), nx, Vector3.left);
                AddBoxFace(new Vector3(x1, y0, z1), new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), px, Vector3.right);
                AddBoxFace(new Vector3(x0, y0, z0), new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), new Vector3(x0, y0, z1), ny, Vector3.down);
                AddBoxFace(new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0), new Vector3(x0, y1, z0), py, Vector3.up);
            }

            private void AddBoxFace(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector4 r, Vector3 normal)
            {
                AddQuad(p0, p1, p2, p3, new Vector2(r.x, r.y), new Vector2(r.z, r.y), new Vector2(r.z, r.w), new Vector2(r.x, r.w), normal);
            }

            public void AddCylinderY(float cx, float cz, float y0, float y1, float rBot, float rTop, int segments,
                                     float angleOffset = 0f, bool capBot = true, bool capTop = true)
            {
                AddCylinderY(cx, cz, y0, y1, rBot, rTop, segments, angleOffset, capBot, capTop, new Vector4(0f, 0f, 1f, 1f));
            }

            public void AddCylinderY(float cx, float cz, float y0, float y1, float rBot, float rTop, int segments,
                                     float angleOffset, bool capBot, bool capTop, Vector4 uvRect)
            {
                float dy = y1 - y0;
                float dr = rBot - rTop;
                int[] vB = new int[segments + 1], vT = new int[segments + 1];
                int[] tB = new int[segments + 1], tT = new int[segments + 1];
                int[] nS = new int[segments + 1];

                for (int i = 0; i <= segments; i++)
                {
                    float a = angleOffset + i * 2f * Mathf.PI / segments;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    vB[i] = AddV(new Vector3(cx + ca * rBot, y0, cz + sa * rBot));
                    vT[i] = AddV(new Vector3(cx + ca * rTop, y1, cz + sa * rTop));
                    float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)i / segments);
                    tB[i] = AddVt(new Vector2(u, uvRect.y));
                    tT[i] = AddVt(new Vector2(u, uvRect.w));
                    nS[i] = AddVn(new Vector3(ca * dy, dr, sa * dy));
                }

                for (int i = 0; i < segments; i++)
                {
                    AddTri(vB[i], vT[i], vT[i + 1], tB[i], tT[i], tT[i + 1], nS[i], nS[i], nS[i + 1]);
                    AddTri(vB[i], vT[i + 1], vB[i + 1], tB[i], tT[i + 1], tB[i + 1], nS[i], nS[i + 1], nS[i + 1]);
                }

                if (capBot && rBot > 1e-5f) AddCylinderCapY(cx, cz, y0, rBot, segments, angleOffset, false, uvRect);
                if (capTop && rTop > 1e-5f) AddCylinderCapY(cx, cz, y1, rTop, segments, angleOffset, true, uvRect);
            }

            private void AddCylinderCapY(float cx, float cz, float y, float r, int segments, float angleOffset, bool top, Vector4 uvRect)
            {
                int n = AddVn(top ? Vector3.up : Vector3.down);
                int vc = AddV(new Vector3(cx, y, cz));
                float uc = (uvRect.x + uvRect.z) * 0.5f, vcUv = (uvRect.y + uvRect.w) * 0.5f;
                int tc = AddVt(new Vector2(uc, vcUv));
                int[] cv = new int[segments + 1], ct = new int[segments + 1];
                for (int i = 0; i <= segments; i++)
                {
                    float a = angleOffset + i * 2f * Mathf.PI / segments;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    cv[i] = AddV(new Vector3(cx + ca * r, y, cz + sa * r));
                    ct[i] = AddVt(new Vector2(uc + 0.45f * (uvRect.z - uvRect.x) * ca, vcUv + 0.45f * (uvRect.w - uvRect.y) * sa));
                }
                for (int i = 0; i < segments; i++)
                {
                    if (top) AddTri(vc, cv[i], cv[i + 1], tc, ct[i], ct[i + 1], n, n, n);
                    else AddTri(vc, cv[i + 1], cv[i], tc, ct[i + 1], ct[i], n, n, n);
                }
            }

            public void AddCylinderZ(float cx, float cy, float z0, float z1, float r0, float r1, int segments,
                                     float angleOffset = 0f, bool capZ0 = true, bool capZ1 = true)
            {
                Vector4 uvRect = new Vector4(0f, 0f, 1f, 1f);
                float dz = z1 - z0;
                float dr = r0 - r1;
                int[] v0 = new int[segments + 1], v1 = new int[segments + 1];
                int[] t0 = new int[segments + 1], t1 = new int[segments + 1];
                int[] nS = new int[segments + 1];

                for (int i = 0; i <= segments; i++)
                {
                    float a = angleOffset + i * 2f * Mathf.PI / segments;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    v0[i] = AddV(new Vector3(cx + ca * r0, cy + sa * r0, z0));
                    v1[i] = AddV(new Vector3(cx + ca * r1, cy + sa * r1, z1));
                    float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)i / segments);
                    t0[i] = AddVt(new Vector2(u, uvRect.y));
                    t1[i] = AddVt(new Vector2(u, uvRect.w));
                    nS[i] = AddVn(new Vector3(ca * dz, sa * dz, dr));
                }

                for (int i = 0; i < segments; i++)
                {
                    AddTri(v0[i], v0[i + 1], v1[i + 1], t0[i], t0[i + 1], t1[i + 1], nS[i], nS[i + 1], nS[i + 1]);
                    AddTri(v0[i], v1[i + 1], v1[i], t0[i], t1[i + 1], t1[i], nS[i], nS[i + 1], nS[i]);
                }

                if (capZ0 && r0 > 1e-5f) AddCylinderCapZ(cx, cy, z0, r0, segments, angleOffset, false, uvRect);
                if (capZ1 && r1 > 1e-5f) AddCylinderCapZ(cx, cy, z1, r1, segments, angleOffset, true, uvRect);
            }

            private void AddCylinderCapZ(float cx, float cy, float z, float r, int segments, float angleOffset, bool frontPz, Vector4 uvRect)
            {
                int n = AddVn(frontPz ? Vector3.forward : Vector3.back);
                int vc = AddV(new Vector3(cx, cy, z));
                float uc = (uvRect.x + uvRect.z) * 0.5f, vcUv = (uvRect.y + uvRect.w) * 0.5f;
                int tc = AddVt(new Vector2(uc, vcUv));
                int[] cv = new int[segments + 1], ct = new int[segments + 1];
                for (int i = 0; i <= segments; i++)
                {
                    float a = angleOffset + i * 2f * Mathf.PI / segments;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    cv[i] = AddV(new Vector3(cx + ca * r, cy + sa * r, z));
                    ct[i] = AddVt(new Vector2(uc + 0.45f * (uvRect.z - uvRect.x) * ca, vcUv + 0.45f * (uvRect.w - uvRect.y) * sa));
                }
                for (int i = 0; i < segments; i++)
                {
                    if (frontPz) AddTri(vc, cv[i], cv[i + 1], tc, ct[i], ct[i + 1], n, n, n);
                    else AddTri(vc, cv[i + 1], cv[i], tc, ct[i + 1], ct[i], n, n, n);
                }
            }

            public void Save(string path)
            {
                StringBuilder sb = new StringBuilder();
                CultureInfo inv = CultureInfo.InvariantCulture;
                sb.AppendLine($"# {headerComment}");
                foreach (Vector3 p in verts)
                {
                    sb.AppendLine(string.Format(inv, "v {0:F5} {1:F5} {2:F5}", p.x, p.y, p.z));
                }
                foreach (Vector2 t in uvs)
                {
                    sb.AppendLine(string.Format(inv, "vt {0:F5} {1:F5}", t.x, t.y));
                }
                foreach (Vector3 n in normals)
                {
                    sb.AppendLine(string.Format(inv, "vn {0:F5} {1:F5} {2:F5}", n.x, n.y, n.z));
                }
                foreach (KeyValuePair<string, List<int[]>> obj in objects)
                {
                    sb.AppendLine($"o {obj.Key}");
                    foreach (int[] f in obj.Value)
                    {
                        sb.AppendLine(string.Format(inv, "f {0}/{1}/{2} {3}/{4}/{5} {6}/{7}/{8}",
                            f[0], f[1], f[2], f[3], f[4], f[5], f[6], f[7], f[8]));
                    }
                }
                File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  BakeAllPrefabs — saves 7 standalone prefabs to Assets/Prefabs/
        //  MenuItem priority 15 (after BakeAllAssets=5, GeneratePrototypeRoom=10)
        // ═══════════════════════════════════════════════════════════════════
        [MenuItem("Sector 7/Bake All Prefabs into Assets-Prefabs", false, 15)]
        public static void BakeAllPrefabs()
        {
            const string prefabDir = "Assets/Prefabs";
            if (!System.IO.Directory.Exists(prefabDir))
                System.IO.Directory.CreateDirectory(prefabDir);
            if (!AssetDatabase.IsValidFolder(prefabDir))
                AssetDatabase.CreateFolder("Assets", "Prefabs");

            // Map prefab filename → scene GameObject name → builder method
            var entries = new (string goName, string prefabName, System.Func<GameObject> builder)[]
            {
                ("Zone_Center_QuantumCore",        "Prefab_QuantumCore",           Sector7LevelBuilder.BuildQuantumCorePrefabRoot),
                ("Zone_A_BlastDoor",               "Prefab_BlastDoor",             Sector7LevelBuilder.BuildBlastDoorPrefabRoot),
                ("Zone_B_PowerSubstation",         "Prefab_PowerStation",          Sector7LevelBuilder.BuildPowerStationPrefabRoot),
                ("Zone_C_CoolingArray",            "Prefab_LaserCooling",          Sector7LevelBuilder.BuildCoolingArrayPrefabRoot),
                ("Zone_D_SecurityTerminal",        "Prefab_SecurityTerminal",      Sector7LevelBuilder.BuildSecurityTerminalPrefabRoot),
                ("Zone_E_DecompressionChamber",    "Prefab_DecompressionChamber",  Sector7LevelBuilder.BuildDecompressionChamberPrefabRoot),
                ("Player_FirstPersonRig",          "Prefab_PlayerRig",             Sector7LevelBuilder.BuildPlayerRigPrefabRoot),
            };

            int saved = 0;
            foreach (var (goName, prefabName, builder) in entries)
            {
                string path = $"{prefabDir}/{prefabName}.prefab";

                // Try finding existing scene GO first; build fresh if not found
                GameObject go = GameObject.Find(goName);
                bool createdTemp = false;
                if (go == null)
                {
                    go = builder();
                    createdTemp = true;
                }

                if (go == null)
                {
                    Debug.LogWarning($"[Sector 7] Cannot build '{goName}' for {prefabName}.prefab — skipped.");
                    continue;
                }

                bool success;
                PrefabUtility.SaveAsPrefabAssetAndConnect(
                    go, path, InteractionMode.AutomatedAction, out success);

                if (success)
                {
                    Debug.Log($"<color=cyan>[Sector 7] Saved {path}</color>");
                    saved++;
                }
                else
                {
                    Debug.LogWarning($"[Sector 7] Failed to save {path}");
                }

                if (createdTemp && go != null)
                    UnityEngine.Object.DestroyImmediate(go);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"<color=green>[Sector 7] BakeAllPrefabs complete — {saved}/7 prefabs saved to {prefabDir}/</color>");
        }
    }
}
