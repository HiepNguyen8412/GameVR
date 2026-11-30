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
    /// 2. Họa tiết Textures: 11 file PNG + 11 file TGA (24-bit uncompressed Type-2 TGA đồng bộ pixel-for-pixel).
    /// 3. Mô hình 3D OBJ: 22 model Sci-Fi đầy đủ v, vt [0..1], vn hướng ra ngoài, và mặt tam giác v/vt/vn.
    /// 4. Vật liệu Materials: 22 Standard PBR / HDR Emissive Materials gắn sẵn Texture GUID hợp lệ.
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

            EditorUtility.DisplayProgressBar("Sector 7 Asset Baker", "Generating procedural textures (PNG + TGA with Normal Maps)...", 0.45f);
            BakeAllTextures();
            AssetDatabase.Refresh();

            EditorUtility.DisplayProgressBar("Sector 7 Asset Baker", "Building 27 cohesive Sci-Fi 3D OBJ models...", 0.65f);
            BakeAllModels();
            AssetDatabase.Refresh();

            EditorUtility.DisplayProgressBar("Sector 7 Asset Baker", "Configuring Built-in Standard materials...", 0.82f);
            BakeAllMaterials();
            AssetDatabase.Refresh();

            EditorUtility.DisplayProgressBar("Sector 7 Asset Baker", "Baking all 12 standalone multi-material prefabs...", 0.95f);
            BakeAllPrefabs();

            EditorUtility.ClearProgressBar();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("<color=green>[Sector 7] Baked all assets successfully: 13 WAV, Textures, 27 OBJ models, 25 Materials, and 12 Prefabs.</color>");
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

            SaveWavFile($"{AUDIO_DIR}/CRT_Hum.wav", 2.0f, 22050, (t, dur, rng) =>
            {
                float flyback = Mathf.Sin(2f * Mathf.PI * 15625f * t) * 0.08f;
                float hum60 = Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.16f;
                float hum120 = Mathf.Sin(2f * Mathf.PI * 120f * t) * 0.08f;
                float hiss = ((float)rng.NextDouble() * 2f - 1f) * 0.015f;
                return flyback + hum60 + hum120 + hiss;
            }, 114);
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
            BakeFrostCryoTexture();
            BakeWeatheredMachineryTexture();
            BakeTechnicalDecalTexture();
            BakeCeramicFuseTexture();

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
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_FrostCryo.png", isNormal: false, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Weathered_Machinery.png", isNormal: false, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Technical_Decal.png", isNormal: false, isTileable: false);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Ceramic_Fuse.png", isNormal: false, isTileable: false);

            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_SciFi_Floor_Normal.png", isNormal: true, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Metal_Wall_Normal.png", isNormal: true, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_FrostCryo_Normal.png", isNormal: true, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Weathered_Machinery_Normal.png", isNormal: true, isTileable: true);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Technical_Decal_Normal.png", isNormal: true, isTileable: false);
            ConfigureTextureImporter($"{TEXTURE_DIR}/Tex_Ceramic_Fuse_Normal.png", isNormal: true, isTileable: false);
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

            // Photorealistic AAA Surface Weathering
            TextureCanvas.ApplyEdgeWear(c, heights, w, h, panelFace, new Color32(160, 175, 192, 255), new Color32(20, 24, 30, 255), 404);
            TextureCanvas.ApplyScratchMarks(c, heights, w, h, 40, new Color32(14, 18, 24, 255), new Color32(145, 155, 170, 255), 505);
            TextureCanvas.ApplySeamGrime(c, heights, w, h, new Color32(12, 11, 10, 255), 606);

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

            // Photorealistic AAA Weld Seam & Surface Weathering
            TextureCanvas.DrawWeldSeam(c, heights, 0, 512, w, 512, 6, new Color32(85, 96, 112, 255), new Color32(60, 72, 92, 255), 707);
            TextureCanvas.ApplyEdgeWear(c, heights, w, h, plateCol, new Color32(150, 162, 178, 255), new Color32(20, 24, 30, 255), 808);
            TextureCanvas.ApplyScratchMarks(c, heights, w, h, 35, new Color32(15, 18, 22, 255), new Color32(135, 145, 160, 255), 909);
            TextureCanvas.ApplySeamGrime(c, heights, w, h, new Color32(14, 13, 11, 255), 1010);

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
            Color32 bg = new Color32(2, 10, 6, 255);
            Color32 green = new Color32(45, 255, 110, 255);
            Color32 dimGreen = new Color32(22, 140, 55, 255);
            Color32 brightGreen = new Color32(180, 255, 205, 255);
            Color32 amber = new Color32(255, 180, 25, 255);
            Color32 red = new Color32(255, 55, 55, 255);

            TextureCanvas c = new TextureCanvas(w, h, bg);

            // Double outer CRT phosphor bezel border
            c.DrawRectOutline(16, 16, w - 16, h - 16, 6, dimGreen);
            c.DrawRectOutline(24, 24, w - 24, h - 24, 2, green);

            // Top Header: Sector 7 OS v4.2.1
            c.DrawTextCentered(512, 46, "SECTOR 7 MAINFRAME OS v4.2.1 // SEC-84-ALPHA", 4, brightGreen, 2);
            c.DrawTextCentered(512, 86, "SYS_TIME: 03:42:19 | POWER: AUX (480V) | CORE: ACTIVE [94.2K]", 3, dimGreen, 2);
            c.DrawLine(32, 114, w - 32, 114, 4, green);

            // 5 Facility Zones Real-time Telemetry
            c.DrawText(48, 136, ">> REAL-TIME FACILITY TELEMETRY <<", 3, amber, 2);
            c.DrawText(48, 178, "[ZONE A] CRYO LAB ....... [ 94.2 K ] FLOW: NOMINAL", 3, green, 2);
            c.DrawText(48, 218, "[ZONE B] POWER STATION .. [ 480 V  ] FUSE: 1000V OK", 3, green, 2);
            c.DrawText(48, 258, "[ZONE C] COOLANT ARRAY .. [ 85 PSI ] STEAM: ISOLATED", 3, green, 2);
            c.DrawText(48, 298, "[ZONE D] SECURITY POST .. [ LOCKED ] OVERRIDE: PENDING", 3, amber, 2);
            c.DrawText(48, 338, "[ZONE E] EVAC CHAMBER ... [ 0 PSI  ] ESCAPE: READY", 3, green, 2);

            // Main Directory Menu Box
            c.DrawRectOutline(36, 385, w - 36, 560, 4, dimGreen);
            c.DrawTextCentered(512, 405, "── MAIN DIRECTORY ──", 3, brightGreen, 2);
            c.DrawText(56, 450, "[1] FACILITY TELEMETRY", 3, green, 2);
            c.DrawText(540, 450, "[3] QUARANTINE OVERRIDE", 3, amber, 2);
            c.DrawText(56, 498, "[2] REACTOR CONTAINMENT", 3, green, 2);
            c.DrawText(540, 498, "[4] INCIDENT LOG ARCHIVE", 3, green, 2);

            // Emergency Override Block
            c.DrawRectOutline(36, 590, w - 36, 855, 6, amber);
            c.DrawTextCentered(512, 620, ">> ZONE D QUARANTINE BULKHEAD LOCKDOWN <<", 4, red, 2);
            c.DrawTextCentered(512, 672, "EMERGENCY OVERRIDE PASSCODE: [ 7 4 2 9 ]", 4, brightGreen, 3);
            c.DrawText(64, 735, "REQUISITES: [1] PIN [7429]  [2] KEYCARD  [3] THUMBPRINT", 3, amber, 2);
            c.DrawText(64, 778, "STATUS: ENTER 4-DIGIT PIN OR ENGAGE 3D KEYPAD CONSOLE", 3, green, 2);
            c.DrawText(64, 818, "PROMPT: AUTH_OVERRIDE_ [    ] █", 3, brightGreen, 2);

            // Bottom diagnostic status bar
            c.DrawLine(32, 880, w - 32, 880, 3, dimGreen);
            c.DrawTextCentered(512, 908, "CONFINEMENT FIELD: 4.85T (NOMINAL) // MEMORY: 640KB BASE OK", 3, dimGreen, 2);
            c.DrawTextCentered(512, 948, "DIRECTIVE 84-K ACTIVE // APEX DYNAMICS CENTRAL MAINFRAME", 3, dimGreen, 2);

            // Realistic horizontal CRT phosphor scanlines & corner curvature falloff
            for (int y = 0; y < h; y++)
            {
                bool isScanlineDark = (y % 3 == 0);
                float ny = (y - h * 0.5f) / (h * 0.5f);
                for (int x = 0; x < w; x++)
                {
                    Color32 px = c.GetPixelTopDown(x, y);
                    float nx = (x - w * 0.5f) / (w * 0.5f);
                    float r2 = nx * nx + ny * ny;
                    float vig = Mathf.Clamp01(1.0f - r2 * 0.28f);

                    float factor = vig * (isScanlineDark ? 0.72f : 1.0f);
                    c.SetPixelTopDown(x, y, new Color32(
                        (byte)Mathf.Clamp(Mathf.RoundToInt(px.r * factor), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(px.g * factor), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(px.b * factor), 0, 255),
                        px.a));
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

        private static void BakeFrostCryoTexture()
        {
            const int w = 512, h = 512;
            float[,] heights = new float[w, h];
            TextureCanvas c = new TextureCanvas(w, h, new Color32(217, 235, 250, 255));

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float val = 0.0f;
                    val += 0.35f * Mathf.Abs(Mathf.Sin(x * 0.08f) * Mathf.Cos(y * 0.08f));
                    val += 0.25f * Mathf.Abs(Mathf.Sin(x * 0.16f + 1.2f) * Mathf.Sin(y * 0.16f + 0.8f));
                    val += 0.15f * Mathf.Abs(Mathf.Sin((x + y) * 0.22f));
                    val += 0.10f * Mathf.Abs(Mathf.Sin((x - y) * 0.31f));
                    val += 0.08f * (Mathf.Sin(x * 0.65f) * Mathf.Cos(y * 0.65f));
                    heights[x, y] = val;

                    byte brightness = (byte)Mathf.Clamp(Mathf.RoundToInt(210f + val * 45f), 0, 255);
                    c.SetPixelTopDown(x, y, new Color32(brightness, (byte)Mathf.Min(255, brightness + 5), 255, 255));
                }
            }

            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_FrostCryo");

            TextureCanvas frostNorm = TextureCanvas.CreateNormalMapFromHeight(heights, w, h, 2.0f);
            frostNorm.SavePngAndTga($"{TEXTURE_DIR}/Tex_FrostCryo_Normal");
        }

        private static void BakeWeatheredMachineryTexture()
        {
            const int w = 1024, h = 1024;
            float[,] heights = new float[w, h];
            Color32 basePaint = new Color32(42, 54, 50, 255); // Heavy industrial machine green-slate enamel
            TextureCanvas c = new TextureCanvas(w, h, basePaint);

            Color32 frameCol      = new Color32(32, 40, 38, 255);
            Color32 seamGroove    = new Color32(12, 16, 15, 255);
            Color32 bevelLight    = new Color32(80, 98, 92, 255);
            Color32 bevelDark     = new Color32(18, 24, 22, 255);
            Color32 boltSocket    = new Color32(16, 20, 18, 255);
            Color32 boltBody      = new Color32(110, 124, 118, 255);
            Color32 boltHighlight = new Color32(175, 192, 185, 255);
            Color32 plateCol      = new Color32(48, 62, 58, 255);

            for (int y = 0; y < h; y++)
            {
                int distY = Mathf.Min(y, h - 1 - y);
                for (int x = 0; x < w; x++)
                {
                    int distX = Mathf.Min(x, w - 1 - x);
                    int distBorder = Mathf.Min(distX, distY);

                    float heightVal = 0.58f;
                    Color32 col = basePaint;

                    if (distBorder < 6)
                    {
                        heightVal = 0.12f;
                        col = seamGroove;
                    }
                    else if (distBorder < 24)
                    {
                        float t = (distBorder - 6) / 18f;
                        heightVal = Mathf.Lerp(0.12f, 0.72f, t);
                        col = Color32.Lerp(bevelDark, frameCol, t);
                    }
                    else
                    {
                        int crossX = Mathf.Abs(x - 512);
                        int crossY = Mathf.Abs(y - 512);
                        if (crossX < 8 || crossY < 8)
                        {
                            heightVal = 0.18f;
                            col = seamGroove;
                        }
                        else if (crossX < 18 || crossY < 18)
                        {
                            heightVal = 0.42f;
                            col = bevelDark;
                        }
                        else
                        {
                            heightVal = 0.60f;
                            col = plateCol;
                        }
                    }

                    float noise = (TextureCanvas.Hash2D(x, y, 701) - 0.5f) * 10f;
                    byte r = (byte)Mathf.Clamp(Mathf.RoundToInt(col.r + noise), 0, 255);
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(col.g + noise * 1.1f), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(col.b + noise * 1.05f), 0, 255);

                    c.SetPixelTopDown(x, y, new Color32(r, g, b, 255));
                    heights[x, y] = Mathf.Clamp01(heightVal + (TextureCanvas.Hash2D(x, y, 702) - 0.5f) * 0.015f);
                }
            }

            // Quadrant 1 (TL): Stamped cooling louvers
            TextureCanvas.DrawStampedLouvers(c, heights, 70, 70, 360, 22, 6, 12, plateCol, seamGroove, bevelLight);
            TextureCanvas.DrawStampedLouvers(c, heights, 70, 290, 360, 22, 6, 12, plateCol, seamGroove, bevelLight);

            // Quadrant 2 (TR): Maintenance hatch with weld seams and hex bolts
            c.FillRect(560, 70, 950, 450, new Color32(40, 52, 48, 255));
            for (int y = 70; y < 450; y++)
            {
                for (int x = 560; x < 950; x++)
                {
                    heights[x, y] = 0.52f;
                }
            }
            c.DrawRectOutline(560, 70, 950, 450, 6, seamGroove);
            TextureCanvas.DrawWeldSeam(c, heights, 560, 70, 950, 70, 6, new Color32(90, 105, 115, 255), new Color32(70, 85, 105, 255), 11);
            TextureCanvas.DrawWeldSeam(c, heights, 560, 450, 950, 450, 6, new Color32(90, 105, 115, 255), new Color32(70, 85, 105, 255), 22);
            TextureCanvas.DrawWeldSeam(c, heights, 560, 70, 560, 450, 6, new Color32(90, 105, 115, 255), new Color32(70, 85, 105, 255), 33);
            TextureCanvas.DrawWeldSeam(c, heights, 950, 70, 950, 450, 6, new Color32(90, 105, 115, 255), new Color32(70, 85, 105, 255), 44);

            TextureCanvas.DrawStampedHexBolt(c, heights, 600, 110, 16, 10, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 910, 110, 16, 10, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 600, 410, 16, 10, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 910, 410, 16, 10, boltSocket, boltBody, boltHighlight, w, h);

            c.DrawTextCentered(755, 240, "HYDRAULIC MANIFOLD 3000 PSI", 2, new Color32(180, 195, 190, 255), 1);
            c.DrawTextCentered(755, 270, "INSPECTION PORT - S7-04", 1, new Color32(140, 155, 150, 255), 1);

            // Quadrant 3 (BL): Diamond non-slip tread plate + hazard corner
            for (int y = 560; y < 940; y += 24)
            {
                for (int x = 80; x < 460; x += 24)
                {
                    c.DrawLine(x, y, x + 16, y + 16, 3, new Color32(65, 80, 74, 255));
                    c.DrawLine(x + 16, y, x, y + 16, 3, new Color32(65, 80, 74, 255));
                    for (int dy = 0; dy < 16; dy++)
                    {
                        for (int dx = 0; dx < 16; dx++)
                        {
                            if (x + dx < w && y + dy < h) heights[x + dx, y + dy] = 0.68f;
                        }
                    }
                }
            }
            for (int y = 840; y < 960; y++)
            {
                for (int x = 60; x < 240; x++)
                {
                    if ((x + y) / 20 % 2 == 0) c.SetPixelTopDown(x, y, new Color32(230, 175, 15, 255));
                    else c.SetPixelTopDown(x, y, new Color32(20, 24, 22, 255));
                }
            }

            // Quadrant 4 (BR): Circular pipe flange with radial hex bolts
            int cx = 755, cy = 755;
            c.FillCircle(cx, cy, 180, new Color32(50, 65, 60, 255));
            for (int dy = -180; dy <= 180; dy++)
            {
                for (int dx = -180; dx <= 180; dx++)
                {
                    int px = cx + dx;
                    int py = cy + dy;
                    if (px < 0 || px >= w || py < 0 || py >= h) continue;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d <= 180)
                    {
                        if (d > 100) heights[px, py] = 0.72f;
                        else heights[px, py] = 0.20f;
                    }
                }
            }
            c.FillCircle(cx, cy, 100, seamGroove);
            for (int b = 0; b < 8; b++)
            {
                float ang = b * (Mathf.PI * 2f / 8f);
                int bx = Mathf.RoundToInt(cx + Mathf.Cos(ang) * 140f);
                int by = Mathf.RoundToInt(cy + Mathf.Sin(ang) * 140f);
                TextureCanvas.DrawStampedHexBolt(c, heights, bx, by, 15, 9, boltSocket, boltBody, boltHighlight, w, h);
            }
            for (int bx = 60; bx < w; bx += 80)
            {
                TextureCanvas.DrawStampedHexBolt(c, heights, bx, 20, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
                TextureCanvas.DrawStampedHexBolt(c, heights, bx, h - 20, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
            }
            for (int by = 60; by < h; by += 80)
            {
                TextureCanvas.DrawStampedHexBolt(c, heights, 20, by, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
                TextureCanvas.DrawStampedHexBolt(c, heights, w - 20, by, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
            }

            // Surface Weathering
            TextureCanvas.ApplyEdgeWear(c, heights, w, h, basePaint, new Color32(165, 178, 172, 255), new Color32(24, 28, 26, 255), 707);
            TextureCanvas.ApplyScratchMarks(c, heights, w, h, 50, new Color32(16, 20, 18, 255), new Color32(150, 162, 158, 255), 808);
            TextureCanvas.ApplySeamGrime(c, heights, w, h, new Color32(14, 13, 11, 255), 909);

            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_Weathered_Machinery");
            TextureCanvas machNorm = TextureCanvas.CreateNormalMapFromHeight(heights, w, h, 3.8f);
            machNorm.SavePngAndTga($"{TEXTURE_DIR}/Tex_Weathered_Machinery_Normal");
        }

        private static void BakeTechnicalDecalTexture()
        {
            const int w = 1024, h = 1024;
            float[,] heights = new float[w, h];
            Color32 bgSlate = new Color32(24, 26, 30, 255);
            TextureCanvas c = new TextureCanvas(w, h, bgSlate);

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    heights[x, y] = 0.50f;

            Color32 boltSocket    = new Color32(18, 20, 22, 255);
            Color32 boltBody      = new Color32(140, 145, 150, 255);
            Color32 boltHighlight = new Color32(200, 205, 210, 255);

            // QUADRANT 1 (TL): OSHA HIGH VOLTAGE DANGER PLACARD
            c.FillRect(24, 24, 488, 488, new Color32(32, 34, 38, 255));
            c.DrawRectOutline(24, 24, 488, 488, 5, new Color32(80, 85, 92, 255));
            for (int y = 24; y < 488; y++)
                for (int x = 24; x < 488; x++)
                    heights[x, y] = 0.65f;

            TextureCanvas.DrawStampedHexBolt(c, heights, 48, 48, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 464, 48, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 48, 464, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 464, 464, 12, 7, boltSocket, boltBody, boltHighlight, w, h);

            Color32 dangerRed = new Color32(215, 35, 20, 255);
            c.FillRect(44, 44, 468, 130, dangerRed);
            c.DrawRectOutline(44, 44, 468, 130, 3, Color.white);
            c.DrawTextCentered(256, 60, "DANGER", 5, Color.white, 2);

            TextureCanvas.DrawWarningTriangle(c, heights, 125, 230, 80, new Color32(245, 195, 10, 255), Color.black, 4);
            TextureCanvas.DrawLightningBolt(c, heights, 125, 230, 48, Color.black);

            c.DrawText(195, 180, "HIGH VOLTAGE", 3, Color.white, 2);
            c.DrawText(195, 220, "10,000 VOLTS AC", 2, new Color32(245, 195, 10, 255), 1);
            c.DrawText(195, 250, "AUTHORIZED ONLY", 2, Color.white, 1);
            c.DrawTextCentered(256, 310, "LOCKOUT / TAGOUT REQUIRED", 2, Color.white, 1);
            c.DrawTextCentered(256, 345, "BEFORE ENTERING SUBSTATION", 2, Color.white, 1);
            c.DrawTextCentered(256, 385, "SECTOR 7 POWER DISTRIBUTION", 2, new Color32(245, 195, 10, 255), 1);
            c.DrawTextCentered(256, 425, "WILL CAUSE SEVERE BURNS OR DEATH", 1, Color.white, 1);

            // QUADRANT 2 (TR): RADIATION & BIOHAZARD PLACARD
            Color32 warnYellow = new Color32(245, 195, 10, 255);
            c.FillRect(536, 24, 1000, 488, warnYellow);
            for (int y = 24; y < 488; y++)
                for (int x = 536; x < 1000; x++)
                    heights[x, y] = 0.65f;

            for (int y = 24; y < 488; y++)
            {
                for (int x = 536; x < 1000; x++)
                {
                    int borderDist = Mathf.Min(Mathf.Min(x - 536, 1000 - x), Mathf.Min(y - 24, 488 - y));
                    if (borderDist < 18)
                    {
                        if ((x + y) / 16 % 2 == 0) c.SetPixelTopDown(x, y, Color.black);
                        else c.SetPixelTopDown(x, y, warnYellow);
                    }
                }
            }

            TextureCanvas.DrawStampedHexBolt(c, heights, 560, 48, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 976, 48, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 560, 464, 12, 7, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 976, 464, 12, 7, boltSocket, boltBody, boltHighlight, w, h);

            c.DrawTextCentered(768, 55, "CAUTION: RADIATION", 3, Color.black, 2);
            c.DrawTextCentered(768, 95, "CLASS 4 IONIZING FIELD", 2, Color.black, 1);

            TextureCanvas.DrawRadiationTrefoil(c, heights, 660, 210, 60, Color.black);
            TextureCanvas.DrawBiohazardSymbol(c, heights, 876, 210, 60, Color.black);

            c.DrawTextCentered(768, 295, "SECTOR 7 QUARANTINE ACTIVE", 2, Color.black, 1);
            c.DrawTextCentered(768, 330, "DOSIMETER & SUIT MANDATORY", 2, Color.black, 1);
            c.DrawTextCentered(768, 365, "AIRBORNE PATHOGEN LEVEL 5", 2, Color.black, 1);
            c.DrawTextCentered(768, 400, "DECONTAMINATION PURGE UPON EXIT", 2, Color.black, 1);
            c.DrawTextCentered(768, 435, "ARIA PROTOCOL: PURGE S7-BIO", 1, Color.black, 1);

            // QUADRANT 3 (BL): MIL-SPEC EQUIPMENT SPECIFICATION PLATE
            Color32 aluFace = new Color32(200, 206, 214, 255);
            c.FillRect(24, 536, 488, 1000, aluFace);
            c.DrawRectOutline(24, 536, 488, 1000, 4, new Color32(80, 85, 95, 255));
            for (int y = 536; y < 1000; y++)
                for (int x = 24; x < 488; x++)
                    heights[x, y] = 0.62f;

            TextureCanvas.DrawStampedHexBolt(c, heights, 48, 560, 10, 6, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 464, 560, 10, 6, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 48, 976, 10, 6, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 464, 976, 10, 6, boltSocket, boltBody, boltHighlight, w, h);

            c.DrawText(50, 560, "UNITED AEROSPACE - SECTOR 7", 2, Color.black, 1);
            c.DrawText(50, 595, "EQUIPMENT: POWER CONVERTER SUBSTATION", 1, Color.black, 1);
            c.DrawText(50, 620, "MODEL:     APD-8800-MK4 HEAVY", 2, Color.black, 1);
            c.DrawText(50, 650, "SERIAL NO: S7-8842-RX-B-2049", 2, Color.black, 1);
            c.DrawText(50, 685, "RATED VOLTAGE:  480V 3PH 60Hz 1200A", 1, Color.black, 1);
            c.DrawText(50, 710, "CRYO PRESSURE:  77K / 3500 PSI LN2", 1, Color.black, 1);
            c.DrawText(50, 735, "MFG DATE: 2049-11-04  EXP: 2099-12", 1, Color.black, 1);

            TextureCanvas.DrawBarcode(c, heights, 50, 765, 240, 55, 303, Color.black);
            for (int my = 0; my < 12; my++)
            {
                for (int mx = 0; mx < 12; mx++)
                {
                    if (TextureCanvas.Hash2D(mx, my, 888) > 0.45f)
                    {
                        c.FillRect(325 + mx * 5, 765 + my * 5, 325 + (mx + 1) * 5, 765 + (my + 1) * 5, Color.black);
                    }
                }
            }

            c.DrawCircleOutline(410, 915, 45, 3, new Color32(195, 35, 25, 255));
            c.DrawTextCentered(410, 895, "QC PASS", 2, new Color32(195, 35, 25, 255), 1);
            c.DrawTextCentered(410, 925, "ENG #09", 1, new Color32(195, 35, 25, 255), 1);

            // QUADRANT 4 (BR): CRISIS EMERGENCY OVERRIDE & FLOW STENCILS
            c.FillRect(536, 536, 1000, 1000, new Color32(30, 32, 36, 255));
            c.DrawRectOutline(536, 536, 1000, 1000, 4, dangerRed);
            for (int y = 536; y < 1000; y++)
                for (int x = 536; x < 1000; x++)
                    heights[x, y] = 0.65f;

            TextureCanvas.DrawStampedHexBolt(c, heights, 560, 560, 10, 6, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 976, 560, 10, 6, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 560, 976, 10, 6, boltSocket, boltBody, boltHighlight, w, h);
            TextureCanvas.DrawStampedHexBolt(c, heights, 976, 976, 10, 6, boltSocket, boltBody, boltHighlight, w, h);

            c.DrawTextCentered(768, 565, "EMERGENCY MANUAL OVERRIDE", 2, warnYellow, 1);
            c.DrawText(560, 610, "1. REPLACE BLOWN CERAMIC FUSE", 2, Color.white, 1);
            c.DrawText(560, 645, "2. ROTATE STEAM VALVE 3 TURNS", 2, Color.white, 1);
            c.DrawText(560, 680, "3. ALIGN LASER OPTICAL GIMBAL", 2, Color.white, 1);
            c.DrawText(560, 715, "4. ENTER KEYPAD CODE 7429", 2, warnYellow, 1);
            c.DrawText(560, 750, "5. DECOMPRESS PURGE CHAMBER", 2, Color.white, 1);

            TextureCanvas.DrawArrow(c, heights, 570, 810, 720, 810, 14, warnYellow);
            c.DrawText(740, 800, "COOLANT FLUSH ->", 2, warnYellow, 1);

            c.DrawText(560, 850, "NO STEP / DANGER ZONE", 2, dangerRed, 1);
            c.DrawText(560, 885, "MAX SYSTEM PRESSURE 500 BAR", 2, warnYellow, 1);
            c.DrawText(560, 920, "O2 CONCENTRATION LEVEL 21%", 2, Color.white, 1);

            TextureCanvas.ApplyEdgeWear(c, heights, w, h, bgSlate, new Color32(180, 190, 200, 255), new Color32(20, 22, 24, 255), 303);
            TextureCanvas.ApplyScratchMarks(c, heights, w, h, 40, new Color32(14, 16, 18, 255), new Color32(170, 175, 180, 255), 404);

            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_Technical_Decal");
            TextureCanvas decalNorm = TextureCanvas.CreateNormalMapFromHeight(heights, w, h, 3.5f);
            decalNorm.SavePngAndTga($"{TEXTURE_DIR}/Tex_Technical_Decal_Normal");
        }

        private static void BakeCeramicFuseTexture()
        {
            const int w = 1024, h = 512;
            float[,] heights = new float[w, h];
            TextureCanvas c = new TextureCanvas(w, h, new Color32(236, 234, 226, 255));

            Color32 brassBase      = new Color32(208, 162, 58, 255);
            Color32 brassDark      = new Color32(130, 95, 30, 255);
            Color32 brassHighlight = new Color32(245, 215, 120, 255);
            Color32 seamGroove     = new Color32(16, 18, 20, 255);
            Color32 navyText       = new Color32(18, 28, 48, 255);

            for (int y = 0; y < h; y++)
            {
                float yNorm = (float)y / h;
                float cylShade = Mathf.Sin(yNorm * Mathf.PI);

                for (int x = 0; x < w; x++)
                {
                    float heightVal;
                    Color32 col;

                    if (x < 240 || x > 784)
                    {
                        heightVal = 0.82f;
                        bool isKnurled = (x >= 40 && x <= 190) || (x >= 834 && x <= 984);
                        if (isKnurled)
                        {
                            int modX = x % 10;
                            int modY = y % 10;
                            bool diamond = (modX + modY == 9) || (modX - modY == 0);
                            if (diamond)
                            {
                                heightVal = 0.88f;
                                col = brassHighlight;
                            }
                            else
                            {
                                heightVal = 0.74f;
                                col = brassDark;
                            }
                        }
                        else
                        {
                            col = Color32.Lerp(brassDark, brassHighlight, cylShade);
                        }

                        if (Mathf.Abs(x - 240) < 6 || Mathf.Abs(x - 784) < 6)
                        {
                            heightVal = 0.35f;
                            col = seamGroove;
                        }
                    }
                    else
                    {
                        heightVal = 0.70f;
                        byte shade = (byte)Mathf.Clamp(Mathf.RoundToInt(210f + cylShade * 42f), 0, 255);
                        col = new Color32(shade, (byte)Mathf.Max(0, shade - 2), (byte)Mathf.Max(0, shade - 10), 255);
                    }

                    float noise = (TextureCanvas.Hash2D(x, y, 505) - 0.5f) * 6f;
                    byte r = (byte)Mathf.Clamp(Mathf.RoundToInt(col.r + noise), 0, 255);
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(col.g + noise), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(col.b + noise), 0, 255);

                    c.SetPixelTopDown(x, y, new Color32(r, g, b, 255));
                    heights[x, y] = Mathf.Clamp01(heightVal + (TextureCanvas.Hash2D(x, y, 506) - 0.5f) * 0.012f);
                }
            }

            c.FillCircle(512, 130, 22, new Color32(225, 30, 20, 255));
            c.DrawCircleOutline(512, 130, 22, 3, new Color32(70, 75, 80, 255));
            for (int dy = -22; dy <= 22; dy++)
            {
                for (int dx = -22; dx <= 22; dx++)
                {
                    if (dx * dx + dy * dy <= 484) heights[512 + dx, 130 + dy] = 0.62f;
                }
            }

            c.DrawTextCentered(512, 200, "BUSSMANN HRC HEAVY-DUTY", 2, navyText, 1);
            c.DrawTextCentered(512, 235, "MODEL: S7-CRYO-FUSE-100", 2, navyText, 1);
            c.DrawTextCentered(512, 270, "RATED: 600V AC / 100A FAST-ACTING", 2, navyText, 1);
            c.DrawTextCentered(512, 310, "INTERRUPTING CAP: 200kA RMS SYM", 1, navyText, 1);
            c.DrawTextCentered(512, 335, "SECTOR 7 CRYO SUBSTATION BUSS", 1, navyText, 1);
            c.DrawTextCentered(512, 360, "MANUFACTURED TO MIL-SPEC F-15160", 1, navyText, 1);

            for (int y = 195; y < 380; y++)
            {
                for (int x = 320; x < 704; x++)
                {
                    Color32 px = c.GetPixelTopDown(x, y);
                    if (px.r < 50 && px.b > 30)
                    {
                        heights[x, y] = 0.76f;
                    }
                }
            }

            TextureCanvas.ApplyScratchMarks(c, heights, w, h, 25, new Color32(40, 30, 10, 255), new Color32(240, 220, 140, 255), 909);

            c.SavePngAndTga($"{TEXTURE_DIR}/Tex_Ceramic_Fuse");
            TextureCanvas fuseNorm = TextureCanvas.CreateNormalMapFromHeight(heights, w, h, 3.2f);
            fuseNorm.SavePngAndTga($"{TEXTURE_DIR}/Tex_Ceramic_Fuse_Normal");
        }

        // ==========================================
        // 3. COHESIVE SCI-FI 3D OBJ MODELS (22)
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

            // New elaborate industrial models
            BuildServerRack($"{MODEL_DIR}/Model_ServerRack.obj");
            BuildCryoDewar($"{MODEL_DIR}/Model_CryoDewar.obj");
            BuildTransformerBox($"{MODEL_DIR}/Model_TransformerBox.obj");
            BuildOverheadGantry($"{MODEL_DIR}/Model_OverheadGantry.obj");
            BuildCableTray($"{MODEL_DIR}/Model_CableTray.obj");
            BuildFireExtinguisher($"{MODEL_DIR}/Model_FireExtinguisher.obj");

            // Tactile interaction props with smoothed normals and micro-bevels
            BuildFuse($"{MODEL_DIR}/Model_Fuse.obj");
            BuildFuseBlown($"{MODEL_DIR}/Model_Fuse_Blown.obj");
            BuildKnifeSwitch($"{MODEL_DIR}/Model_KnifeSwitch.obj");
            BuildSteamValve($"{MODEL_DIR}/Model_SteamValve.obj");
            BuildKeypadConsole($"{MODEL_DIR}/Model_KeypadConsole.obj");
        }

        private static void BuildPowerCell(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Industrial Power Cell Unit (Alyx / Dead Space Realism)");
            b.BeginObject("PowerCell");

            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            // 1. Lower & Upper Heavy Armored End-Cap Housings
            // Lower battery base hub (y = -0.225 to -0.150)
            b.AddCylinderY(0f, 0f, -0.225f, -0.210f, 0.122f, 0.122f, 16, 0f, true, false, darkUv); // Base bumper ring
            b.AddCylinderY(0f, 0f, -0.210f, -0.170f, 0.120f, 0.120f, 16, 0f, false, true, steelUv); // Lower shell casing
            b.AddCylinderY(0f, 0f, -0.170f, -0.150f, 0.120f, 0.100f, 16, 0f, false, true, darkUv);  // Tapered collar neck

            // Upper battery cap hub (y = 0.150 to 0.225)
            b.AddCylinderY(0f, 0f, 0.150f, 0.170f, 0.100f, 0.120f, 16, 0f, true, false, darkUv);   // Tapered collar neck
            b.AddCylinderY(0f, 0f, 0.170f, 0.210f, 0.120f, 0.120f, 16, 0f, false, true, steelUv);  // Upper shell casing
            b.AddCylinderY(0f, 0f, 0.210f, 0.225f, 0.122f, 0.105f, 16, 0f, false, true, darkUv);  // Crown bevel bumper

            // Top terminal boss & heavy twist-lock pull lanyard handle
            b.AddCylinderY(0f, 0f, 0.225f, 0.242f, 0.065f, 0.055f, 12, 0f, true, true, steelUv);  // Top anode boss
            b.AddCylinderY(0f, 0f, 0.242f, 0.248f, 0.040f, 0.040f, 8, 0f, true, true, darkUv);
            // Ergonomic VR grab handle / lanyard loop on top cap
            b.AddTorusZ(0f, 0.258f, 0f, 0.038f, 0.008f, 16, 8);
            b.AddBoxUniformUv(-0.012f, 0.235f, -0.015f, 0.012f, 0.250f, 0.015f, steelUv); // Handle mounting base

            // 2. Cylindrical Electrolyte Core with Internal Electrodes & Energy Plates
            // Outer hermetic containment sleeve (y = -0.150 to 0.150)
            b.AddCylinderY(0f, 0f, -0.150f, 0.150f, 0.088f, 0.088f, 16, 0f, false, false, steelUv);
            // Core central electrode rod
            b.AddCylinderY(0f, 0f, -0.145f, 0.145f, 0.030f, 0.030f, 12, 0f, true, true, darkUv);
            // 5 Internal energy capacitor disc rings stacked inside electrolyte chamber
            float[] discY = { -0.10f, -0.05f, 0.00f, 0.05f, 0.10f };
            foreach (float dy in discY)
            {
                b.AddCylinderY(0f, 0f, dy - 0.006f, dy + 0.006f, 0.076f, 0.076f, 12, 0f, true, true, steelUv);
                b.AddTorusY(0f, dy, 0f, 0.062f, 0.008f, 12, 6);
            }
            // Hermetic seal collar rings
            b.AddCylinderY(0f, 0f, -0.155f, -0.148f, 0.096f, 0.096f, 16, 0f, true, true, darkUv);
            b.AddCylinderY(0f, 0f, 0.148f, 0.155f, 0.096f, 0.096f, 16, 0f, true, true, darkUv);

            // 3. Contoured Rubber Grip Sleeves with Ergonomic Tactile Ribbing
            // Molded anti-slip rubber grip ribs wrapped around midsection (y = -0.12 to 0.12)
            for (int r = 0; r < 7; r++)
            {
                float ry = -0.09f + r * 0.030f;
                // Toroidal rubber grip ring
                b.AddTorusY(0f, ry, 0f, 0.092f, 0.006f, 16, 6);
            }
            // Left & Right ergonomic rubber palm grip pads
            float[] padAngles = { 0f, Mathf.PI };
            foreach (float pa in padAngles)
            {
                float px = Mathf.Cos(pa) * 0.089f;
                float pz = Mathf.Sin(pa) * 0.089f;
                b.AddCylinderY(px, pz, -0.10f, 0.10f, 0.016f, 0.016f, 8, 0f, true, true, darkUv);
            }

            // 4. 4-Strut Heavy Protective Roll-Cage & Hex Mounting Bolts
            // 4 heavy structural struts at 45, 135, 225, 315 degrees
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 0.5f + 0.25f) * Mathf.PI;
                float rx = Mathf.Cos(a) * 0.110f;
                float rz = Mathf.Sin(a) * 0.110f;

                // Main vertical structural strut bar
                b.AddBoxUniformUv(rx - 0.016f, -0.165f, rz - 0.016f, rx + 0.016f, 0.165f, rz + 0.016f, steelUv);
                // Exterior chamfered spine ribbing on each strut
                b.AddCylinderY(rx * 1.08f, rz * 1.08f, -0.155f, 0.155f, 0.008f, 0.008f, 6, 0f, true, true, darkUv);

                // Lower clevis clamp bracket on base
                b.AddBoxUniformUv(rx - 0.022f, -0.185f, rz - 0.022f, rx + 0.022f, -0.165f, rz + 0.022f, darkUv);
                // Lower hex socket cap screw
                b.AddCylinderY(rx, rz, -0.198f, -0.185f, 0.009f, 0.009f, 6, 0f, true, true, steelUv);

                // Upper clevis clamp bracket on cap
                b.AddBoxUniformUv(rx - 0.022f, 0.165f, rz - 0.022f, rx + 0.022f, 0.185f, rz + 0.022f, darkUv);
                // Upper hex socket cap screw
                b.AddCylinderY(rx, rz, 0.185f, 0.198f, 0.009f, 0.009f, 6, 0f, true, true, steelUv);

                // Rubber standoff vibration damper between strut and core
                b.AddCylinderY(rx * 0.85f, rz * 0.85f, -0.015f, 0.015f, 0.010f, 0.010f, 6, 0f, true, true, darkUv);
            }

            // 5. Heavy Polarized Brass Contact Prongs & Base Interface
            // Center ground terminal button
            b.AddCylinderY(0f, 0f, -0.238f, -0.225f, 0.038f, 0.038f, 12, 0f, true, true, steelUv);
            b.AddCylinderY(0f, 0f, -0.245f, -0.238f, 0.024f, 0.024f, 8, 0f, true, true, darkUv);
            // Insulating ceramic ring boss
            b.AddCylinderY(0f, 0f, -0.232f, -0.225f, 0.075f, 0.075f, 12, 0f, true, true, darkUv);

            // Dual Heavy Polarized Brass Contact Prongs (Keyed for Socket)
            float[] prongX = { -0.052f, 0.052f };
            foreach (float px in prongX)
            {
                // Brass prong blade extending downward
                b.AddBoxUniformUv(px - 0.008f, -0.255f, -0.018f, px + 0.008f, -0.225f, 0.018f, steelUv);
                // 45-degree lead-in chamfer at tip of prong
                Vector2 chA = new Vector2(px - 0.008f, -0.248f);
                Vector2 chB = new Vector2(px + 0.008f, -0.248f);
                Vector2 chC = new Vector2(px, -0.258f);
                b.AddExtrudedTriangleZ(chA, chB, chC, -0.016f, 0.016f);
                // Insulating collar socket at prong base
                b.AddBoxUniformUv(px - 0.014f, -0.232f, -0.024f, px + 0.014f, -0.225f, 0.024f, darkUv);
            }
            // 4 Peripheral spring-loaded contact pins
            for (int p = 0; p < 4; p++)
            {
                float pa = p * Mathf.PI * 0.5f;
                float px = Mathf.Cos(pa) * 0.082f;
                float pz = Mathf.Sin(pa) * 0.082f;
                b.AddCylinderY(px, pz, -0.236f, -0.225f, 0.007f, 0.007f, 6, 0f, true, true, steelUv);
            }

            // 6. 3-Pip Charge Indicator Array with Bezel Housing
            // Recessed gauge housing along front face (+Z = 0.118m)
            const float pipZ = 0.118f;
            b.AddBoxUniformUv(-0.038f, -0.075f, pipZ - 0.006f, 0.038f, 0.075f, pipZ + 0.008f, darkUv); // Bezel frame
            b.AddBoxUniformUv(-0.032f, -0.070f, pipZ + 0.008f, 0.032f, 0.070f, pipZ + 0.012f, steelUv); // Inset trench
            // 3 discrete charge pips (Low, Mid, High)
            float[] pipY = { -0.045f, 0.000f, 0.045f };
            foreach (float py in pipY)
            {
                // Raised pip bezel rim
                b.AddBoxUniformUv(-0.022f, py - 0.012f, pipZ + 0.010f, 0.022f, py + 0.012f, pipZ + 0.016f, darkUv);
                // Illuminated LED pip lens jewel
                b.AddBoxUniformUv(-0.017f, py - 0.008f, pipZ + 0.012f, 0.017f, py + 0.008f, pipZ + 0.019f, hazardUv);
                // Level graduation tick beside each pip
                b.AddBoxUniformUv(0.024f, py - 0.003f, pipZ + 0.009f, 0.030f, py + 0.003f, pipZ + 0.015f, steelUv);
            }

            // 7. Keyed Alignment Guide Rails & Safety Placards
            // Primary keyed alignment spine on rear face (-Z = -0.122m)
            b.AddBoxUniformUv(-0.014f, -0.180f, -0.134f, 0.014f, 0.170f, -0.118f, steelUv);
            // 45-degree lead-in entry ramp at bottom of guide rail
            Vector2 rampA = new Vector2(-0.014f, -0.160f);
            Vector2 rampB = new Vector2(0.014f, -0.160f);
            Vector2 rampC = new Vector2(0f, -0.190f);
            b.AddExtrudedTriangleZ(rampA, rampB, rampC, -0.132f, -0.120f);
            // Lateral stabilizer guide ribs on left and right flanks
            b.AddBoxUniformUv(-0.132f, -0.150f, -0.008f, -0.120f, 0.150f, 0.008f, steelUv);
            b.AddBoxUniformUv(0.120f, -0.150f, -0.008f, 0.132f, 0.150f, 0.008f, steelUv);
            // Hazard voltage caution decal bands on upper and lower collar
            b.AddBoxUniformUv(-0.06f, 0.180f, 0.115f, 0.06f, 0.200f, 0.124f, hazardUv);
            b.AddBoxUniformUv(-0.06f, -0.200f, 0.115f, 0.06f, -0.180f, 0.124f, hazardUv);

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
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);

            // 1. Core Armored Bulkhead Slab
            b.AddBox(-1.0f, 0.0f, -0.14f, 1.0f, 3.6f, 0.14f, fullUv, fullUv, steelUv, steelUv, hazardUv, hazardUv);

            // Heavy Structural Perimeter Bolt Flanges (Top, Bottom, and Wall Jamb)
            // Top Heavy Structural Track Guide Flange
            b.AddBoxUniformUv(-1.0f, 3.36f, -0.19f, 1.0f, 3.60f, 0.19f, hazardUv);
            // Bottom Heavy Floor Track Guide Flange
            b.AddBoxUniformUv(-1.0f, 0.00f, -0.19f, 1.0f, 0.24f, 0.19f, hazardUv);
            // Left Wall Jamb Heavy Structural Bolt Flange Plate
            b.AddBoxUniformUv(-1.02f, 0.20f, -0.18f, -0.82f, 3.40f, 0.18f, steelUv);
            b.AddBoxUniformUv(0.82f, 0.24f, -0.165f, 1.0f, 3.36f, 0.165f, steelUv); // Meeting edge stiffener

            // Heavy Structural Bolt Array along Flanges:
            // Top Flange Double-Row Hex Bolts (Front and Rear)
            for (int r = 0; r < 11; r++)
            {
                float bx = -0.85f + r * 0.17f;
                b.AddCylinderZ(bx, 3.52f, 0.190f, 0.210f, 0.015f, 0.015f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(bx, 3.52f, -0.210f, -0.190f, 0.015f, 0.015f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(bx, 0.08f, 0.190f, 0.210f, 0.015f, 0.015f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(bx, 0.08f, -0.210f, -0.190f, 0.015f, 0.015f, 6, 0f, true, true, steelUv);
            }
            // Left Wall Jamb Vertical Array of 14 Heavy Anchor Hex Bolts
            for (int r = 0; r < 14; r++)
            {
                float by = 0.32f + r * 0.22f;
                b.AddCylinderZ(-0.92f, by, 0.180f, 0.198f, 0.016f, 0.016f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(-0.92f, by, -0.198f, -0.180f, 0.016f, 0.016f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(-0.92f, by, 0.178f, 0.182f, 0.024f, 0.024f, 8, 0f, true, true, darkUv); // Washer
                b.AddCylinderZ(-0.92f, by, -0.182f, -0.178f, 0.024f, 0.024f, 8, 0f, true, true, darkUv); // Washer
            }

            // Heavy Horizontal & Diagonal Armor Cross-Ribs (Front & Rear)
            b.AddBoxUniformUv(-0.84f, 2.65f, -0.165f, 0.84f, 2.82f, 0.165f, steelUv);
            b.AddBoxUniformUv(-0.84f, 0.78f, -0.165f, 0.84f, 0.95f, 0.165f, steelUv);
            b.AddBoxUniformUv(-0.84f, 1.70f, -0.165f, 0.84f, 1.84f, 0.165f, steelUv); // Mid girder

            // 2. Interlocking Chevron Teeth Seam along Meeting Edge (x = 1.0f, y = 0.40 to 3.20m)
            // 5 Heavy interlocking V-shaped chevron wedge teeth protruding past x = 1.0f
            float[] toothY = { 0.55f, 1.15f, 1.75f, 2.35f, 2.95f };
            foreach (float ty in toothY)
            {
                // Chevron V-Wedge Tooth Geometry:
                // Upper 45-deg angled shear wedge
                Vector2 chvTopA = new Vector2(0.98f, ty);
                Vector2 chvTopB = new Vector2(1.13f, ty);
                Vector2 chvTopC = new Vector2(0.98f, ty + 0.12f);
                b.AddExtrudedTriangleZ(chvTopA, chvTopB, chvTopC, -0.09f, 0.09f);

                // Lower 45-deg angled shear wedge
                Vector2 chvBotA = new Vector2(0.98f, ty);
                Vector2 chvBotB = new Vector2(0.98f, ty - 0.12f);
                Vector2 chvBotC = new Vector2(1.13f, ty);
                b.AddExtrudedTriangleZ(chvBotA, chvBotB, chvBotC, -0.09f, 0.09f);

                // Hardened tungsten wear plate collar at base of chevron
                b.AddBoxUniformUv(0.94f, ty - 0.14f, -0.115f, 0.99f, ty + 0.14f, 0.115f, darkUv);

                // Hardened steel alignment guide dowel pin protruding from chevron tip
                b.AddCylinderX(ty, 0f, 1.13f, 1.165f, 0.016f, 0.016f, 8, 0f, true, true, steelUv);
                b.AddCylinderX(ty, 0f, 1.165f, 1.175f, 0.016f, 0.008f, 8, 0f, true, true, darkUv); // Chamfered nose
            }

            // Recessed Mortise Mating Seal Gasket Channels between chevron teeth
            for (int m = 0; m < 4; m++)
            {
                float my0 = toothY[m] + 0.12f;
                float my1 = toothY[m + 1] - 0.12f;
                // Mortise channel pocket
                b.AddBoxUniformUv(0.94f, my0, -0.07f, 1.00f, my1, 0.07f, darkUv);
                // Continuous heavy elastomer pressure seal bead
                b.AddCylinderY(0.98f, 0f, my0, my1, 0.028f, 0.028f, 10, 0f, true, true, steelUv);
            }

            // 3. Top & Bottom Heavy Track Roller Assemblies
            float[] rollerX = { -0.65f, 0.55f };
            // Top Track Rollers (y = 3.55 to 3.75m)
            foreach (float rx in rollerX)
            {
                // Dual clevis mounting brackets on top edge
                b.AddBoxUniformUv(rx - 0.09f, 3.55f, -0.09f, rx + 0.09f, 3.66f, 0.09f, steelUv);
                // Axle trunnion pin
                b.AddCylinderZ(rx, 3.68f, -0.11f, 0.11f, 0.022f, 0.022f, 8, 0f, true, true, steelUv);
                // Flanged heavy track roller wheel
                b.AddCylinderX(3.68f, 0f, rx - 0.06f, rx + 0.06f, 0.062f, 0.062f, 16, 0f, true, true, steelUv);
                // Dual wheel retaining flanges
                b.AddCylinderX(3.68f, 0f, rx - 0.062f, rx - 0.048f, 0.078f, 0.078f, 16, 0f, true, true, steelUv);
                b.AddCylinderX(3.68f, 0f, rx + 0.048f, rx + 0.062f, 0.078f, 0.078f, 16, 0f, true, true, steelUv);
            }
            // Bottom Floor Track Guide Inverted Rollers (y = -0.06 to 0.08m)
            foreach (float rx in rollerX)
            {
                b.AddBoxUniformUv(rx - 0.08f, -0.04f, -0.08f, rx + 0.08f, 0.06f, 0.08f, steelUv);
                b.AddCylinderX(0.01f, 0f, rx - 0.05f, rx + 0.05f, 0.052f, 0.052f, 16, 0f, true, true, steelUv);
                b.AddBoxUniformUv(rx - 0.10f, -0.02f, -0.09f, rx + 0.10f, 0.02f, 0.09f, hazardUv);
            }

            // 4. Heavy Hydraulic Cylinder Mounts & Dual Clevis Actuators (Front & Rear)
            float[] clevisY = { 1.25f, 2.25f };
            foreach (float cy in clevisY)
            {
                // Front Heavy Clevis Base Plate (z = 0.14m)
                b.AddBoxUniformUv(-0.72f, cy - 0.15f, 0.14f, -0.38f, cy + 0.15f, 0.20f, steelUv);
                // 6 Heavy Grade 8 Hex Mounting Bolts on clevis base plate
                float[] cbX = { -0.68f, -0.55f, -0.42f };
                float[] cbY = { cy - 0.11f, cy + 0.11f };
                foreach (float cx in cbX)
                {
                    foreach (float cby in cbY)
                    {
                        b.AddCylinderZ(cx, cby, 0.20f, 0.222f, 0.015f, 0.015f, 6, 0f, true, true, steelUv);
                        b.AddCylinderZ(cx, cby, 0.198f, 0.202f, 0.022f, 0.022f, 8, 0f, true, true, darkUv); // Washer
                    }
                }

                // Twin Heavy Clevis Lugs extending forward to z = 0.32m with Gusset Braces
                b.AddBoxUniformUv(-0.60f, cy - 0.09f, 0.20f, -0.53f, cy + 0.09f, 0.31f, steelUv);
                b.AddBoxUniformUv(-0.45f, cy - 0.09f, 0.20f, -0.38f, cy + 0.09f, 0.31f, steelUv);
                // Diagonal gusset stiffeners supporting clevis lugs
                Vector2 gTopA = new Vector2(-0.53f, 0.20f);
                Vector2 gTopB = new Vector2(-0.53f, 0.28f);
                Vector2 gTopC = new Vector2(-0.47f, 0.20f);
                b.AddExtrudedTriangleY(gTopA, gTopB, gTopC, cy + 0.09f, cy + 0.13f);

                // Hardened Vertical Pivot Trunnion Pin & Castle Retaining Nuts
                b.AddCylinderY(-0.49f, 0.26f, cy - 0.16f, cy + 0.16f, 0.025f, 0.025f, 12, 0f, true, true, steelUv);
                b.AddCylinderY(-0.49f, 0.26f, cy + 0.16f, cy + 0.190f, 0.034f, 0.034f, 6, 0f, true, true, steelUv); // Top nut
                b.AddCylinderY(-0.49f, 0.26f, cy - 0.190f, cy - 0.16f, 0.034f, 0.034f, 6, 0f, true, true, steelUv); // Bottom nut
                // Hydraulic Cylinder Actuator Spherical Rod-End Eye
                b.AddCylinderZ(-0.49f, cy, 0.22f, 0.29f, 0.052f, 0.052f, 16, 0f, true, true, darkUv);
                b.AddCylinderZ(-0.49f, cy, 0.23f, 0.28f, 0.060f, 0.060f, 12, 0f, true, true, steelUv); // Bushing ring

                // High-Pressure Hydraulic Fluid Manifold Block & Braided Hose JIC Elbow
                b.AddBoxUniformUv(-0.76f, cy - 0.05f, 0.19f, -0.70f, cy + 0.05f, 0.25f, darkUv);
                b.AddCylinderX(cy, 0.22f, -0.78f, -0.70f, 0.016f, 0.016f, 8, 0f, true, true, steelUv); // Fitting
                b.AddCylinderY(-0.76f, 0.22f, cy, cy + 0.12f, 0.014f, 0.014f, 8, 0f, true, true, steelUv);  // Elbow
            }

            // 5. Emergency Manual Override Handwheel (Front Face, x = 0.08m, y = 1.76m)
            const float whX = 0.08f, whY = 1.76f;
            b.AddCylinderZ(whX, whY, 0.14f, 0.19f, 0.22f, 0.22f, 16, 0f, true, true, steelUv);
            b.AddCylinderZ(whX, whY, 0.15f, 0.195f, 0.195f, 0.195f, 16, 0f, true, true, darkUv); // Well cavity
            b.AddCylinderZ(whX, whY, 0.19f, 0.24f, 0.055f, 0.055f, 12, 0f, true, true, steelUv); // Hub boss
            b.AddCylinderZ(whX, whY, 0.24f, 0.275f, 0.024f, 0.024f, 8, 0f, true, true, steelUv); // Shaft
            // Cast-Steel Manual Override Handwheel (Torus Rim at z = 0.26m)
            b.AddTorusZ(whX, whY, 0.26f, 0.165f, 0.016f, 16, 8);
            // 4 Cross-Spokes connecting hub to rim
            b.AddBoxUniformUv(whX - 0.165f, whY - 0.012f, 0.252f, whX + 0.165f, whY + 0.012f, 0.268f, steelUv);
            b.AddBoxUniformUv(whX - 0.012f, whY - 0.165f, 0.252f, whX + 0.012f, whY + 0.165f, 0.268f, steelUv);
            b.AddCylinderZ(whX, whY, 0.275f, 0.29f, 0.038f, 0.038f, 6, 0f, true, true, steelUv); // Center retaining bolt
            b.AddBoxUniformUv(whX - 0.18f, whY - 0.26f, 0.14f, whX + 0.18f, whY - 0.22f, 0.16f, hazardUv); // Directional arrow

            // 6. Intricate Micro-Geometry: Welded Seam Beads & Safety Placards
            float[] weldY = { 0.78f, 0.95f, 1.70f, 1.84f, 2.65f, 2.82f };
            foreach (float wy in weldY)
            {
                b.AddBoxUniformUv(-0.84f, wy - 0.005f, 0.160f, 0.84f, wy + 0.005f, 0.168f, darkUv);
                b.AddBoxUniformUv(-0.84f, wy - 0.005f, -0.168f, 0.84f, wy + 0.005f, -0.160f, darkUv);
            }
            b.AddBoxUniformUv(0.35f, 1.70f, 0.142f, 0.65f, 1.84f, 0.150f, hazardUv);

            b.Save(path);
        }

        private static void BuildLaserEmitter(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Heavy Industrial Laser Emitter Unit (+Z Forward)");
            b.BeginObject("LaserEmitter");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            // 1. Heavy Optical Bench Mount & Kinematic Leveling Feet
            // Heavy black anodized optical breadboard table plate
            b.AddBoxUniformUv(-0.28f, -0.40f, -0.48f, 0.28f, -0.32f, 0.44f, steelUv);
            // Precision dovetail central sliding rail
            b.AddBoxUniformUv(-0.18f, -0.32f, -0.46f, 0.18f, -0.26f, 0.42f, darkUv);

            // 4 Corner Kinematic Leveling Feet with Knurled Thumbwheels
            float[] footX = { -0.24f, 0.24f };
            float[] footZ = { -0.42f, 0.38f };
            foreach (float fx in footX)
            {
                foreach (float fz in footZ)
                {
                    // Jack screw threaded stud
                    b.AddCylinderY(fx, fz, -0.44f, -0.40f, 0.016f, 0.016f, 8, 0f, true, true, steelUv);
                    // Knurled leveling thumbwheel lock ring
                    b.AddCylinderY(fx, fz, -0.43f, -0.41f, 0.030f, 0.030f, 12, 0f, true, true, darkUv);
                    // Spherical foot pad / puck
                    b.AddCylinderY(fx, fz, -0.46f, -0.44f, 0.034f, 0.034f, 10, 0f, true, true, steelUv);
                }
            }

            // M6 optical tapped hole grid on breadboard perimeter
            float[] gridX = { -0.23f, 0.23f };
            float[] gridZ = { -0.40f, -0.25f, -0.10f, 0.05f, 0.20f, 0.35f };
            foreach (float gx in gridX)
            {
                foreach (float gz in gridZ)
                {
                    b.AddCylinderY(gx, gz, -0.322f, -0.318f, 0.012f, 0.012f, 8, 0f, true, true, darkUv);
                }
            }
            // Dovetail rail clamp shoes & knurled thumbscrew adjustment locks
            float[] clampZ = { -0.20f, 0.16f };
            foreach (float cz in clampZ)
            {
                // Left clamp shoe & thumbscrew
                b.AddBoxUniformUv(-0.23f, -0.28f, cz - 0.045f, -0.16f, -0.19f, cz + 0.045f, steelUv);
                b.AddCylinderX(-0.235f, cz, -0.29f, -0.23f, 0.018f, 0.018f, 10, 0f, true, true, steelUv);
                b.AddCylinderX(-0.235f, cz, -0.31f, -0.29f, 0.026f, 0.026f, 12, 0f, true, true, darkUv);
                // Right clamp shoe & thumbscrew
                b.AddBoxUniformUv(0.16f, -0.28f, cz - 0.045f, 0.23f, -0.19f, cz + 0.045f, steelUv);
                b.AddCylinderX(-0.235f, cz, 0.23f, 0.29f, 0.018f, 0.018f, 10, 0f, true, true, steelUv);
                b.AddCylinderX(-0.235f, cz, 0.29f, 0.31f, 0.026f, 0.026f, 12, 0f, true, true, darkUv);
            }
            // Heavy vertical mounting riser blocks
            b.AddBoxUniformUv(-0.15f, -0.26f, -0.38f, 0.15f, -0.19f, -0.16f, steelUv);
            b.AddBoxUniformUv(-0.15f, -0.26f, 0.00f, 0.15f, -0.19f, 0.22f, steelUv);

            // 2. Main Laser Resonator Chassis & Cavity Housing with Cooling Fins
            b.AddBoxUniformUv(-0.22f, -0.19f, -0.42f, 0.22f, 0.24f, -0.16f, darkUv); // Rear chamber
            b.AddBoxUniformUv(-0.20f, -0.19f, -0.16f, 0.20f, 0.22f, 0.24f, darkUv);  // Mid chamber
            // Armored cylindrical resonator tube core
            b.AddCylinderZ(0f, 0.02f, -0.38f, 0.24f, 0.145f, 0.145f, 16, 0f, true, true, steelUv);

            // Top Longitudinal Extruded Cooling Fin Blades (Heat sink array)
            float[] topFinsX = { -0.15f, -0.075f, 0.0f, 0.075f, 0.15f };
            foreach (float tfx in topFinsX)
            {
                b.AddBoxUniformUv(tfx - 0.012f, 0.22f, -0.36f, tfx + 0.012f, 0.32f, 0.20f, steelUv);
            }
            // Left & Right Flank Cooling Fin Louver Banks
            for (int lf = 0; lf < 4; lf++)
            {
                float lfy = -0.06f + lf * 0.05f;
                b.AddBoxUniformUv(-0.235f, lfy - 0.006f, -0.36f, -0.205f, lfy + 0.006f, 0.18f, steelUv);
                b.AddBoxUniformUv(0.205f, lfy - 0.006f, -0.36f, 0.235f, lfy + 0.006f, 0.18f, steelUv);
            }

            // Side diagnostic sensor pods
            b.AddBoxUniformUv(-0.26f, -0.08f, -0.10f, -0.20f, 0.12f, 0.14f, steelUv);
            b.AddBoxUniformUv(0.20f, -0.08f, -0.10f, 0.26f, 0.12f, 0.14f, steelUv);
            // Diagnostic status LED bezels on side pod
            b.AddCylinderX(0.06f, 0.02f, 0.26f, 0.275f, 0.016f, 0.016f, 8, 0f, true, true, steelUv);
            b.AddCylinderX(-0.02f, 0.02f, 0.26f, 0.275f, 0.016f, 0.016f, 8, 0f, true, true, steelUv);

            // 3. Layered Heat Sink Cooling Fins Along Barrel (+Z from 0.24 to 0.58)
            // Barrel root transitional cone
            b.AddCylinderZ(0f, 0f, 0.24f, 0.28f, 0.15f, 0.125f, 16, 0f, true, true, steelUv);
            // Main barrel inner cylinder
            b.AddCylinderZ(0f, 0f, 0.28f, 0.58f, 0.090f, 0.090f, 16, 0f, false, false, darkUv);
            // 9 Radial Annular Cooling Fin Disks along barrel
            for (int i = 0; i < 9; i++)
            {
                float fz = 0.285f + i * 0.032f;
                // Outer cooling fin disk
                b.AddCylinderZ(0f, 0f, fz - 0.004f, fz + 0.004f, 0.152f, 0.152f, 16, 0f, true, true, steelUv);
                // Spacer hub ring
                b.AddCylinderZ(0f, 0f, fz + 0.004f, fz + 0.028f, 0.102f, 0.102f, 12, 0f, false, false, darkUv);
            }
            // 4 Longitudinal fin tie-rods binding the heat sink assembly
            float[] tieAngles = { Mathf.PI * 0.25f, Mathf.PI * 0.75f, Mathf.PI * 1.25f, Mathf.PI * 1.75f };
            foreach (float ta in tieAngles)
            {
                float tx = Mathf.Cos(ta) * 0.138f;
                float ty = Mathf.Sin(ta) * 0.138f;
                b.AddCylinderZ(tx, ty, 0.28f, 0.57f, 0.008f, 0.008f, 8, 0f, true, true, steelUv);
                // Front and rear tie-rod acorn nuts
                b.AddCylinderZ(tx, ty, 0.57f, 0.582f, 0.014f, 0.014f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(tx, ty, 0.268f, 0.28f, 0.014f, 0.014f, 6, 0f, true, true, steelUv);
            }

            // 4. Precision Knurled Micrometer Knobs (Elevation & Azimuth Beam Steering)
            // Top Elevation Vernier Micrometer Assembly (y = 0.22 to 0.40, z = 0.04)
            const float micZ = 0.04f;
            b.AddBoxUniformUv(-0.045f, 0.22f, micZ - 0.045f, 0.045f, 0.26f, micZ + 0.045f, steelUv); // Base clamp collar
            // Fixed calibrated thimble barrel with etched scale graduations
            b.AddCylinderY(0f, micZ, 0.26f, 0.32f, 0.022f, 0.022f, 12, 0f, true, true, steelUv);
            // Large Knurled Thumb Dial Drum (with diamond grip knurl ribs)
            b.AddCylinderY(0f, micZ, 0.32f, 0.37f, 0.032f, 0.032f, 16, 0f, true, true, darkUv);
            for (int kr = 0; kr < 16; kr++)
            {
                float kra = kr * Mathf.PI / 8f;
                float krx = Mathf.Cos(kra) * 0.032f;
                float krz = micZ + Mathf.Sin(kra) * 0.032f;
                b.AddCylinderY(krx, krz, 0.322f, 0.368f, 0.004f, 0.004f, 6, 0f, true, true, steelUv);
            }
            // Ratchet stop thimble cap & locking lever
            b.AddCylinderY(0f, micZ, 0.37f, 0.395f, 0.018f, 0.018f, 8, 0f, true, true, steelUv);
            b.AddBoxUniformUv(0.020f, 0.24f, micZ - 0.006f, 0.065f, 0.255f, micZ + 0.006f, darkUv); // Spindle lock lever

            // Right Azimuth Vernier Micrometer Assembly (x = 0.20 to 0.38, y = 0.02, z = 0.04)
            b.AddBoxUniformUv(0.20f, -0.025f, micZ - 0.040f, 0.24f, 0.065f, micZ + 0.040f, steelUv); // Base mount
            b.AddCylinderX(0.02f, micZ, 0.24f, 0.30f, 0.020f, 0.020f, 12, 0f, true, true, steelUv); // Sleeve
            b.AddCylinderX(0.02f, micZ, 0.30f, 0.355f, 0.028f, 0.028f, 16, 0f, true, true, darkUv); // Knurled dial
            for (int kr = 0; kr < 12; kr++)
            {
                float kra = kr * Mathf.PI / 6f;
                float kry = 0.02f + Mathf.Cos(kra) * 0.028f;
                float krz = micZ + Mathf.Sin(kra) * 0.028f;
                b.AddCylinderX(kry, krz, 0.302f, 0.353f, 0.004f, 0.004f, 6, 0f, true, true, steelUv);
            }
            b.AddCylinderX(0.02f, micZ, 0.355f, 0.375f, 0.016f, 0.016f, 8, 0f, true, true, steelUv); // End stop

            // 5. Aperture Safety Iris Shroud & Anti-Glare Lens Hood (z = 0.58 to 0.76)
            // Heavy knurled focus adjustment collar sleeve
            b.AddCylinderZ(0f, 0f, 0.58f, 0.65f, 0.125f, 0.125f, 16, 0f, true, true, steelUv);
            // Knurled grip ribs around focus collar
            for (int k = 0; k < 12; k++)
            {
                float ka = k * Mathf.PI / 6f;
                float kx = Mathf.Cos(ka) * 0.125f;
                float ky = Mathf.Sin(ka) * 0.125f;
                b.AddCylinderZ(kx, ky, 0.585f, 0.645f, 0.008f, 0.008f, 6, 0f, true, true, darkUv);
            }
            // Stepped lens retention bezel ring
            b.AddCylinderZ(0f, 0f, 0.65f, 0.685f, 0.118f, 0.108f, 16, 0f, true, true, steelUv);

            // Deep Aperture Safety Iris Shroud Cowl (protects lens from dust and stray beam scatter)
            b.AddCylinderZ(0f, 0f, 0.685f, 0.755f, 0.112f, 0.096f, 16, 0f, true, true, darkUv);
            // Protective octagonal safety shroud outer ring
            b.AddCylinderZ(0f, 0f, 0.735f, 0.760f, 0.118f, 0.118f, 8, 0f, true, true, steelUv);
            // Multi-leaf mechanical iris aperture blades visible inside throat
            for (int ir = 0; ir < 6; ir++)
            {
                float ira = ir * Mathf.PI / 3f;
                float irx0 = Mathf.Cos(ira) * 0.092f, iry0 = Mathf.Sin(ira) * 0.092f;
                float irx1 = Mathf.Cos(ira + 0.65f) * 0.092f, iry1 = Mathf.Sin(ira + 0.65f) * 0.092f;
                float irx2 = Mathf.Cos(ira + 0.35f) * 0.048f, iry2 = Mathf.Sin(ira + 0.35f) * 0.048f;
                b.AddExtrudedTriangleZ(new Vector2(irx0, iry0), new Vector2(irx1, iry1), new Vector2(irx2, iry2), 0.710f, 0.715f);
            }
            // Anti-reflective Coated Optical Focal Lens Disk (inset behind iris)
            b.AddCylinderZ(0f, 0f, 0.695f, 0.704f, 0.082f, 0.082f, 16, 0f, true, true, steelUv);

            // Hinged Protective Safety Iris Visor Hood (projecting over top of aperture)
            b.AddBoxUniformUv(-0.08f, 0.085f, 0.670f, 0.08f, 0.125f, 0.765f, hazardUv);
            // Hinge pivot bolt & ears on top of shroud
            b.AddCylinderX(0.095f, 0.675f, -0.09f, 0.09f, 0.010f, 0.010f, 8, 0f, true, true, steelUv);
            b.AddBoxUniformUv(-0.085f, 0.080f, 0.665f, -0.065f, 0.110f, 0.685f, darkUv);
            b.AddBoxUniformUv(0.065f, 0.080f, 0.665f, 0.085f, 0.110f, 0.685f, darkUv);

            // 6. 90-Degree Heavy Cast Conduit Elbow & Rear Power Service Inlet
            const float rearZ = -0.42f;
            // High-voltage junction gland boss on rear bulkhead
            b.AddCylinderZ(0f, -0.04f, -0.46f, rearZ, 0.065f, 0.065f, 6, 0f, true, true, steelUv);
            // Hexagonal packing gland nut
            b.AddCylinderZ(0f, -0.04f, -0.50f, -0.46f, 0.054f, 0.054f, 6, 0f, true, true, steelUv);

            // 90-Degree Curved Conduit Elbow transitioning downward towards the bench:
            // Bolted flange collar connecting elbow
            b.AddCylinderZ(0f, -0.04f, -0.52f, -0.50f, 0.062f, 0.062f, 8, 0f, true, true, steelUv);
            // 5 segmented sweep sections forming smooth 90-degree elbow bend from -Z to -Y
            const int elbowSegs = 5;
            float elbowR = 0.10f; // Bend radius
            float bendCenterZ = -0.52f;
            float bendCenterY = -0.14f;
            for (int s = 0; s < elbowSegs; s++)
            {
                float a0 = s * (Mathf.PI * 0.5f) / elbowSegs;
                float a1 = (s + 1) * (Mathf.PI * 0.5f) / elbowSegs;
                float y0 = bendCenterY + Mathf.Cos(a0) * elbowR;
                float z0 = bendCenterZ - Mathf.Sin(a0) * elbowR;
                float y1 = bendCenterY + Mathf.Cos(a1) * elbowR;
                float z1 = bendCenterZ - Mathf.Sin(a1) * elbowR;
                b.AddBoxUniformUv(-0.038f, Mathf.Min(y0, y1) - 0.02f, Mathf.Min(z0, z1) - 0.02f,
                                  0.038f, Mathf.Max(y0, y1) + 0.02f, Mathf.Max(z0, z1) + 0.02f, steelUv);
            }
            // Vertical conduit pipe descending from elbow into bench table (y = -0.14 to -0.32)
            b.AddCylinderY(0f, bendCenterZ - elbowR, -0.32f, -0.14f, 0.036f, 0.036f, 12, 0f, true, true, darkUv);
            // Corrugated conduit rings along vertical drop
            for (int cr = 0; cr < 5; cr++)
            {
                float cry = -0.16f - cr * 0.030f;
                b.AddCylinderY(0f, bendCenterZ - elbowR, cry - 0.005f, cry + 0.005f, 0.042f, 0.042f, 10, 0f, true, true, steelUv);
            }
            // Flanged bench pass-through collar with 4 mounting bolts
            b.AddCylinderY(0f, bendCenterZ - elbowR, -0.325f, -0.315f, 0.058f, 0.058f, 8, 0f, true, true, steelUv);

            // Rear service warning plate & ground grounding busbar lug
            b.AddBoxUniformUv(-0.16f, 0.08f, rearZ - 0.015f, 0.16f, 0.18f, rearZ, hazardUv);
            b.AddCylinderZ(0.12f, -0.12f, -0.44f, rearZ, 0.018f, 0.018f, 6, 0f, true, true, steelUv);

            // 7. Cryo Quick-Disconnects & Optical Alignment Vernier Scales
            float[] qdSide = { -0.16f, 0.16f };
            foreach (float qx in qdSide)
            {
                b.AddCylinderY(qx, -0.10f, -0.27f, -0.21f, 0.020f, 0.020f, 6, 0f, true, true, steelUv);
                b.AddCylinderY(qx, -0.10f, -0.32f, -0.27f, 0.025f, 0.025f, 8, 0f, true, true, darkUv);
                b.AddCylinderZ(qx, -0.30f, -0.25f, -0.10f, 0.012f, 0.012f, 8, 0f, true, true, steelUv);
            }
            b.AddBoxUniformUv(-0.06f, 0.12f, 0.25f, 0.06f, 0.20f, 0.27f, hazardUv);
            for (int im = 0; im < 12; im++)
            {
                float ima = im * Mathf.PI / 6f;
                float imx = Mathf.Cos(ima) * 0.112f;
                float imy = Mathf.Sin(ima) * 0.112f;
                b.AddCylinderZ(imx, imy, 0.675f, 0.690f, 0.004f, 0.004f, 6, 0f, true, true, darkUv);
            }

            b.Save(path);
        }

        private static void BuildLaserReflector(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Precision Optical Reflector Pedestal and Gimbal Mirror");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            // ──────────────────────────────────────────
            // Object 1: Heavy Bolted Pedestal & Base Turret
            // ──────────────────────────────────────────
            b.BeginObject("Pedestal");

            // 1. Heavy Bolted Base Foundation Flange (Octagonal Footing)
            b.AddCylinderY(0f, 0f, 0.00f, 0.06f, 0.44f, 0.42f, 12, 0f, true, true, steelUv);
            b.AddCylinderY(0f, 0f, 0.06f, 0.14f, 0.42f, 0.35f, 12, 0f, true, true, steelUv);

            // 4 Corner Kinematic Leveling Jack Screws under Base Flange
            float[] jackOffset = { -0.28f, 0.28f };
            foreach (float jx in jackOffset)
            {
                foreach (float jz in jackOffset)
                {
                    // Leveling jack screw stud
                    b.AddCylinderY(jx, jz, -0.04f, 0.06f, 0.018f, 0.018f, 8, 0f, true, true, steelUv);
                    // Knurled leveling thumb dial lock ring
                    b.AddCylinderY(jx, jz, -0.02f, 0.01f, 0.032f, 0.032f, 12, 0f, true, true, darkUv);
                    // Spherical leveling foot pad
                    b.AddCylinderY(jx, jz, -0.06f, -0.04f, 0.036f, 0.036f, 10, 0f, true, true, steelUv);
                }
            }

            // 8 Heavy Perimeter Anchor Bolts with Washers
            for (int i = 0; i < 8; i++)
            {
                float ba = (i * 0.25f + 0.125f) * Mathf.PI;
                float bx = Mathf.Cos(ba) * 0.38f;
                float bz = Mathf.Sin(ba) * 0.38f;
                b.AddCylinderY(bx, bz, 0.14f, 0.150f, 0.034f, 0.034f, 8, 0f, true, true, steelUv); // Washer
                b.AddCylinderY(bx, bz, 0.15f, 0.178f, 0.024f, 0.024f, 6, 0f, true, true, steelUv); // Hex Bolt
            }
            // 4 Heavy Gusset Stiffener Ribs bracing central column
            for (int g = 0; g < 4; g++)
            {
                float ga = g * Mathf.PI * 0.5f;
                float gx = Mathf.Cos(ga);
                float gz = Mathf.Sin(ga);
                b.AddExtrudedTriangleY(new Vector2(gx * 0.15f - gz * 0.015f, gz * 0.15f + gx * 0.015f),
                                       new Vector2(gx * 0.34f - gz * 0.015f, gz * 0.34f + gx * 0.015f),
                                       new Vector2(gx * 0.15f + gz * 0.015f, gz * 0.15f - gx * 0.015f),
                                       0.14f, 0.48f);
            }

            // 2. Central Column & Azimuth Housing
            b.AddCylinderY(0f, 0f, 0.14f, 0.68f, 0.18f, 0.14f, 16, 0f, false, false, darkUv);
            b.AddCylinderY(0f, 0f, 0.68f, 0.74f, 0.15f, 0.19f, 16, 0f, true, true, steelUv); // Column crown

            // 3. Precision Indexed Rotation Collar & Azimuth Gear Ring
            b.AddCylinderY(0f, 0f, 0.74f, 0.88f, 0.23f, 0.23f, 24, 0f, true, true, steelUv);
            // 24 Radial Spur Gear Teeth around Azimuth Turret Ring
            for (int t = 0; t < 24; t++)
            {
                float ta = t * 2f * Mathf.PI / 24f;
                float tca = Mathf.Cos(ta), tsa = Mathf.Sin(ta);
                float rInner = 0.228f, rOuter = 0.252f;
                Vector3 tg0 = new Vector3(tca * rInner - tsa * 0.014f, 0.76f, tsa * rInner + tca * 0.014f);
                Vector3 tg1 = new Vector3(tca * rInner + tsa * 0.014f, 0.76f, tsa * rInner - tca * 0.014f);
                Vector3 tg2 = new Vector3(tca * rOuter + tsa * 0.009f, 0.76f, tsa * rOuter - tca * 0.009f);
                Vector3 tg3 = new Vector3(tca * rOuter - tsa * 0.009f, 0.76f, tsa * rOuter + tca * 0.009f);
                b.AddQuad(tg0, tg1, tg2, tg3, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f), Vector3.up);
                Vector3 tg0Top = tg0 + Vector3.up * 0.09f;
                Vector3 tg1Top = tg1 + Vector3.up * 0.09f;
                Vector3 tg2Top = tg2 + Vector3.up * 0.09f;
                Vector3 tg3Top = tg3 + Vector3.up * 0.09f;
                b.AddQuad(tg3Top, tg2Top, tg1Top, tg0Top, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f), new Vector2(0f, 0f), Vector3.down);
                b.AddQuad(tg3, tg2, tg2Top, tg3Top, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector3(tca, 0f, tsa));
            }
            // 360-Degree Degree Index Collar Hash Marks (12 main dial ticks)
            for (int k = 0; k < 12; k++)
            {
                float ka = k * Mathf.PI / 6f;
                float kx = Mathf.Cos(ka) * 0.232f;
                float kz = Mathf.Sin(ka) * 0.232f;
                b.AddCylinderY(kx, kz, 0.855f, 0.875f, 0.004f, 0.004f, 6, 0f, true, true, darkUv);
            }
            // Azimuth Angle Vernier Scale Marker & Zero-Index Fiducial Plate
            b.AddBoxUniformUv(-0.025f, 0.86f, 0.23f, 0.025f, 0.91f, 0.265f, hazardUv);
            // Brass Indexing Click-Detent Spring Housing with Knurled Thumb Lock
            b.AddBoxUniformUv(-0.16f, 0.78f, 0.22f, -0.09f, 0.85f, 0.27f, steelUv);
            b.AddCylinderZ(-0.125f, 0.815f, 0.27f, 0.31f, 0.016f, 0.016f, 12, 0f, true, true, darkUv); // Knurled thumb screw

            // 4. Upper Rotating Gimbal Turret Fork / Yoke (y = 0.88 to 1.34)
            b.AddCylinderY(0f, 0f, 0.88f, 0.94f, 0.25f, 0.25f, 16, 0f, true, true, steelUv);
            b.AddBoxUniformUv(-0.36f, 0.92f, -0.07f, 0.36f, 0.98f, 0.07f, steelUv); // Yoke crossbar
            // Left & Right Heavy Yoke Arms
            b.AddBoxUniformUv(-0.39f, 0.98f, -0.06f, -0.33f, 1.32f, 0.06f, steelUv);
            b.AddBoxUniformUv(0.33f, 0.98f, -0.06f, 0.39f, 1.32f, 0.06f, steelUv);
            // Left Trunnion Bearing Hub (y = 1.20m)
            b.AddCylinderX(1.20f, 0f, -0.44f, -0.32f, 0.052f, 0.052f, 12, 0f, true, true, steelUv);
            b.AddCylinderX(1.20f, 0f, -0.45f, -0.44f, 0.038f, 0.038f, 8, 0f, true, true, darkUv);
            // Right Trunnion Bearing Hub
            b.AddCylinderX(1.20f, 0f, 0.32f, 0.44f, 0.052f, 0.052f, 12, 0f, true, true, steelUv);

            // 5. Precision Knurled Micrometer Thumb Dials (Dual Differential Stabilization)
            // Right Side Elevation Micrometer Assembly (x = 0.36 to 0.65)
            b.AddBoxUniformUv(0.36f, 1.14f, 0.05f, 0.44f, 1.26f, 0.14f, steelUv);
            // Fixed Vernier Thimble Barrel with pitch graduations
            b.AddCylinderX(1.20f, 0.095f, 0.44f, 0.52f, 0.022f, 0.022f, 12, 0f, true, true, steelUv);
            // Rotating Micrometer Adjustment Drum with Diamond Knurl Ribs
            b.AddCylinderX(1.20f, 0.095f, 0.52f, 0.585f, 0.030f, 0.030f, 16, 0f, true, true, darkUv);
            for (int kr = 0; kr < 12; kr++)
            {
                float kra = kr * Mathf.PI / 6f;
                float kry = 1.20f + Mathf.Cos(kra) * 0.030f;
                float krz = 0.095f + Mathf.Sin(kra) * 0.030f;
                b.AddCylinderX(kry, krz, 0.522f, 0.583f, 0.003f, 0.003f, 6, 0f, true, true, steelUv);
            }
            // Knurled Fine-Pitch Thimble Knob & Ratchet Stop End Cap
            b.AddCylinderX(1.20f, 0.095f, 0.585f, 0.618f, 0.024f, 0.024f, 12, 0f, true, true, steelUv);
            b.AddCylinderX(1.20f, 0.095f, 0.618f, 0.640f, 0.016f, 0.016f, 8, 0f, true, true, darkUv);

            // Left Side Matching Elevation Micrometer (x = -0.36 to -0.65)
            b.AddBoxUniformUv(-0.44f, 1.14f, 0.05f, -0.36f, 1.26f, 0.14f, steelUv);
            b.AddCylinderX(1.20f, 0.095f, -0.52f, -0.44f, 0.022f, 0.022f, 12, 0f, true, true, steelUv);
            b.AddCylinderX(1.20f, 0.095f, -0.585f, -0.52f, 0.030f, 0.030f, 16, 0f, true, true, darkUv);
            for (int kr = 0; kr < 12; kr++)
            {
                float kra = kr * Mathf.PI / 6f;
                float kry = 1.20f + Mathf.Cos(kra) * 0.030f;
                float krz = 0.095f + Mathf.Sin(kra) * 0.030f;
                b.AddCylinderX(kry, krz, -0.583f, -0.522f, 0.003f, 0.003f, 6, 0f, true, true, steelUv);
            }
            b.AddCylinderX(1.20f, 0.095f, -0.618f, -0.585f, 0.024f, 0.024f, 12, 0f, true, true, steelUv);
            b.AddCylinderX(1.20f, 0.095f, -0.640f, -0.618f, 0.016f, 0.016f, 8, 0f, true, true, darkUv);

            // Dual Knurled Azimuth Locking Levers on Yoke Crossbar
            b.AddCylinderZ(-0.20f, 0.95f, 0.07f, 0.12f, 0.010f, 0.010f, 8, 0f, true, true, steelUv);
            b.AddCylinderZ(-0.20f, 0.95f, 0.12f, 0.145f, 0.018f, 0.018f, 12, 0f, true, true, darkUv);
            b.AddCylinderZ(0.20f, 0.95f, 0.07f, 0.12f, 0.010f, 0.010f, 8, 0f, true, true, steelUv);
            b.AddCylinderZ(0.20f, 0.95f, 0.12f, 0.145f, 0.018f, 0.018f, 12, 0f, true, true, darkUv);

            // ──────────────────────────────────────────
            // Object 2: Gimbal Mounting Ring & Mirror Frame
            // ──────────────────────────────────────────
            b.BeginObject("MirrorFrame");

            // 6. Dual-Axis Kinematic Gimbal Mount Rings
            // Outer Elevation Gimbal Ring surrounding mirror (TorusZ, radius 0.35m)
            b.AddTorusZ(0f, 1.20f, 0f, 0.35f, 0.024f, 20, 8);
            // Outer trunnion mounting blocks at x = ±0.35, y = 1.20
            b.AddBoxUniformUv(-0.37f, 1.16f, -0.04f, -0.32f, 1.24f, 0.04f, steelUv);
            b.AddBoxUniformUv(0.32f, 1.16f, -0.04f, 0.37f, 1.24f, 0.04f, steelUv);

            // Inner Pitch/Yaw Gimbal Ring (TorusZ, radius 0.29m, orthogonal pivot)
            b.AddTorusZ(0f, 1.20f, 0f, 0.29f, 0.018f, 18, 8);
            // Vertical kinematic pivot trunnion pins connecting inner to outer gimbal rings
            b.AddCylinderY(0f, 0f, 1.48f, 1.56f, 0.015f, 0.015f, 8, 0f, true, true, steelUv); // Top pivot
            b.AddCylinderY(0f, 0f, 0.84f, 0.92f, 0.015f, 0.015f, 8, 0f, true, true, steelUv); // Bottom pivot
            b.AddCylinderY(0f, 0f, 1.55f, 1.57f, 0.022f, 0.022f, 6, 0f, true, true, darkUv);  // Nut
            b.AddCylinderY(0f, 0f, 0.83f, 0.85f, 0.022f, 0.022f, 6, 0f, true, true, darkUv);  // Nut

            // 7. Mirror Bezel with Anti-Glare Bevel & First-Surface Mirror Housing
            // Heavy CNC machined mirror chassis plate
            b.AddBoxUniformUv(-0.32f, 0.98f, -0.025f, 0.32f, 1.42f, 0.025f, darkUv); // Substrate
            // Outer Frame Bezel Border
            b.AddBoxUniformUv(-0.36f, 0.94f, -0.035f, 0.36f, 0.98f, 0.035f, steelUv); // Bottom border
            b.AddBoxUniformUv(-0.36f, 1.42f, -0.035f, 0.36f, 1.46f, 0.035f, steelUv); // Top border
            b.AddBoxUniformUv(-0.36f, 0.98f, -0.035f, -0.32f, 1.42f, 0.035f, steelUv); // Left border
            b.AddBoxUniformUv(0.32f, 0.98f, -0.035f, 0.36f, 1.42f, 0.035f, steelUv);  // Right border

            // 45-Degree Anti-Glare Light-Trap Inner Bevels (prevents stray reflections)
            // Bottom 45-deg bevel
            b.AddExtrudedTriangleX(new Vector2(0.98f, 0.025f), new Vector2(0.98f, 0.040f), new Vector2(1.00f, 0.025f), -0.32f, 0.32f);
            // Top 45-deg bevel
            b.AddExtrudedTriangleX(new Vector2(1.42f, 0.025f), new Vector2(1.42f, 0.040f), new Vector2(1.40f, 0.025f), -0.32f, 0.32f);
            // Left 45-deg bevel
            b.AddExtrudedTriangleY(new Vector2(-0.32f, 0.025f), new Vector2(-0.32f, 0.040f), new Vector2(-0.30f, 0.025f), 0.98f, 1.42f);
            // Right 45-deg bevel
            b.AddExtrudedTriangleY(new Vector2(0.32f, 0.025f), new Vector2(0.32f, 0.040f), new Vector2(0.30f, 0.025f), 0.98f, 1.42f);

            // 4 Corner Retention Clamp Brackets with Knurled Thumbscrews
            float[] clX = { -0.34f, 0.34f };
            float[] clY = { 0.96f, 1.44f };
            foreach (float cx in clX)
            {
                foreach (float cy in clY)
                {
                    b.AddBoxUniformUv(cx - 0.028f, cy - 0.028f, 0.030f, cx + 0.028f, cy + 0.028f, 0.044f, steelUv);
                    b.AddCylinderZ(cx, cy, 0.044f, 0.052f, 0.014f, 0.014f, 12, 0f, true, true, darkUv); // Knurled thumb dial
                }
            }

            // Rear Structural Cross Truss & Thermal Heat Dissipation Ribs
            b.AddBoxUniformUv(-0.30f, 1.185f, -0.055f, 0.30f, 1.215f, -0.025f, steelUv);
            b.AddBoxUniformUv(-0.015f, 1.00f, -0.055f, 0.015f, 1.40f, -0.025f, steelUv);
            b.AddCylinderZ(0f, 1.20f, -0.065f, -0.025f, 0.060f, 0.060f, 12, 0f, true, true, darkUv); // Center optical boss

            // Additional Mid-Edge Optical Retention Clips (4 total)
            b.AddBoxUniformUv(-0.025f, 0.94f, 0.030f, 0.025f, 0.98f, 0.042f, steelUv);
            b.AddBoxUniformUv(-0.025f, 1.42f, 0.030f, 0.025f, 1.46f, 0.042f, steelUv);
            b.AddBoxUniformUv(-0.36f, 1.175f, 0.030f, -0.32f, 1.225f, 0.042f, steelUv);
            b.AddBoxUniformUv(0.32f, 1.175f, 0.030f, 0.36f, 1.225f, 0.042f, steelUv);

            // Thermal Heat Dissipation Micro-Fins on Mirror Rear Substrate
            for (int fin = 0; fin < 6; fin++)
            {
                float fy = 1.05f + fin * 0.06f;
                b.AddBoxUniformUv(-0.28f, fy - 0.004f, -0.045f, 0.28f, fy + 0.004f, -0.025f, steelUv);
            }

            // Counterweight Balance Cylinder on Elevation Axis
            b.AddCylinderX(1.20f, -0.08f, -0.22f, 0.22f, 0.028f, 0.028f, 12, 0f, true, true, darkUv);

            // Optical Alignment Etched Crosshairs with Concentric Ring on Center of Mirror Face
            b.AddBoxUniformUv(-0.06f, 1.198f, 0.024f, 0.06f, 1.202f, 0.026f, steelUv);
            b.AddBoxUniformUv(-0.002f, 1.14f, 0.024f, 0.002f, 1.26f, 0.026f, steelUv);
            b.AddTorusZ(0f, 1.20f, 0.025f, 0.04f, 0.002f, 16, 4);

            b.Save(path);
        }

        private static void BuildCoolantReceiver(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Cryogenic Coolant Exchanger & Thermal Receptor");
            b.BeginObject("CoolantReceiver");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            // 1. Heavy Base Skid & Seismic Foundation
            b.AddBoxUniformUv(-0.86f, 0.00f, -0.54f, 0.86f, 0.16f, 0.54f, steelUv);
            // Skid footer beams
            b.AddBoxUniformUv(-0.88f, 0.00f, -0.56f, -0.76f, 0.18f, 0.56f, steelUv);
            b.AddBoxUniformUv(0.76f, 0.00f, -0.56f, 0.88f, 0.18f, 0.56f, steelUv);
            // 4 Base anchor bolt flanges
            float[] bBoltX = { -0.80f, 0.80f };
            float[] bBoltZ = { -0.48f, 0.48f };
            foreach (float bx in bBoltX)
            {
                foreach (float bz in bBoltZ)
                {
                    b.AddCylinderY(bx, bz, 0.16f, 0.19f, 0.032f, 0.032f, 6, 0f, true, true, steelUv);
                }
            }

            // 2. Main Heat Exchanger Housing & Core Radiator Grids
            b.AddBoxUniformUv(-0.76f, 0.16f, -0.46f, 0.76f, 2.02f, 0.46f, darkUv);
            b.AddBoxUniformUv(-0.68f, 2.02f, -0.40f, 0.68f, 2.22f, 0.40f, steelUv); // Top crown
            // Vertical structural corner reinforcements
            b.AddBoxUniformUv(-0.78f, 0.16f, -0.48f, -0.72f, 2.04f, -0.42f, steelUv);
            b.AddBoxUniformUv(0.72f, 0.16f, -0.48f, 0.78f, 2.04f, -0.42f, steelUv);
            b.AddBoxUniformUv(-0.78f, 0.16f, 0.42f, -0.72f, 2.04f, 0.48f, steelUv);
            b.AddBoxUniformUv(0.72f, 0.16f, 0.42f, 0.78f, 2.04f, 0.48f, steelUv);

            // Rear cooling radiator core grille slats
            for (int s = 0; s < 6; s++)
            {
                float sy = 0.50f + s * 0.24f;
                b.AddBoxUniformUv(-0.60f, sy, 0.46f, 0.60f, sy + 0.12f, 0.49f, steelUv);
            }

            // 3. Dual Cryogenic Accumulator Expansion Columns (Front Flanks)
            float[] colX = { -0.56f, 0.56f };
            const float colZ = -0.28f;
            foreach (float cx in colX)
            {
                // Bottom mounting saddle
                b.AddCylinderY(cx, colZ, 0.16f, 0.22f, 0.21f, 0.21f, 12, 0f, true, true, steelUv);
                // Main insulated cryogenic tank cylinder
                b.AddCylinderY(cx, colZ, 0.22f, 1.94f, 0.18f, 0.18f, 16, 0f, false, false, darkUv);
                // Top domed pressure head
                b.AddCylinderY(cx, colZ, 1.94f, 2.06f, 0.18f, 0.10f, 16, 0f, true, true, steelUv);
                // Heavy thermal insulation retention clamp bands
                float[] bandY = { 0.55f, 1.05f, 1.55f };
                foreach (float by in bandY)
                {
                    b.AddCylinderY(cx, colZ, by - 0.025f, by + 0.025f, 0.195f, 0.195f, 16, 0f, true, true, steelUv);
                    // Clamping bolt flange on band
                    b.AddBoxUniformUv(cx - 0.03f, by - 0.03f, colZ - 0.23f, cx + 0.03f, by + 0.03f, colZ - 0.19f, steelUv);
                }
            }

            // 4. Frosted Coolant Pipe Manifold (Top Header & Lower Return Loops)
            // Upper horizontal high-pressure manifold header
            b.AddCylinderX(1.82f, colZ, -0.66f, 0.66f, 0.065f, 0.065f, 16, 0f, true, true, steelUv);
            // Lower horizontal return manifold header
            b.AddCylinderX(0.38f, colZ, -0.66f, 0.66f, 0.065f, 0.065f, 16, 0f, true, true, steelUv);
            // 4 Pipe coupling connection flanges with bolts
            float[] flangeX = { -0.46f, 0.46f };
            foreach (float fx in flangeX)
            {
                b.AddCylinderX(1.82f, colZ, fx - 0.025f, fx + 0.025f, 0.095f, 0.095f, 8, 0f, true, true, steelUv);
                b.AddCylinderX(0.38f, colZ, fx - 0.025f, fx + 0.025f, 0.095f, 0.095f, 8, 0f, true, true, steelUv);
            }
            // Vertical interconnecting bypass riser pipe
            b.AddCylinderY(0f, -0.42f, 0.38f, 1.82f, 0.042f, 0.042f, 12, 0f, true, true, steelUv);
            // Elbow joints bridging vertical pipe into upper and lower manifolds
            b.AddCylinderZ(0f, 1.82f, -0.42f, colZ, 0.045f, 0.045f, 10, 0f, true, true, steelUv);
            b.AddCylinderZ(0f, 0.38f, -0.42f, colZ, 0.045f, 0.045f, 10, 0f, true, true, steelUv);

            // 5. Analog Pressure Dial & Monitoring Gauge (Front Face, Left Side)
            const float dialX = -0.32f, dialY = 1.58f;
            // Gauge mounting boss
            b.AddCylinderZ(dialX, dialY, -0.48f, -0.46f, 0.10f, 0.10f, 6, 0f, true, true, steelUv);
            // Cylindrical gauge casing
            b.AddCylinderZ(dialX, dialY, -0.54f, -0.48f, 0.092f, 0.092f, 16, 0f, false, false, steelUv);
            // Chrome bezel retaining ring
            b.AddCylinderZ(dialX, dialY, -0.56f, -0.54f, 0.098f, 0.086f, 16, 0f, true, false, steelUv);
            // Inset dial face plate
            b.AddCylinderZ(dialX, dialY, -0.545f, -0.540f, 0.078f, 0.078f, 12, 0f, true, true, darkUv);
            // 3D Dial Needle Indicator (red pointer at ~60° reading operating cryogenic pressure)
            b.AddBoxUniformUv(dialX - 0.005f, dialY - 0.005f, -0.550f, dialX + 0.042f, dialY + 0.045f, -0.545f, steelUv);
            b.AddCylinderZ(dialX, dialY, -0.552f, -0.545f, 0.012f, 0.012f, 8, 0f, true, true, steelUv);

            // 6. Cryogenic Purge Valve Stem & Handwheel (Front Face, Right Side)
            const float valveX = 0.32f, valveY = 1.62f;
            // Hexagonal valve body & bonnet boss
            b.AddCylinderZ(valveX, valveY, -0.52f, -0.46f, 0.052f, 0.052f, 6, 0f, true, true, steelUv);
            // Packing gland nut
            b.AddCylinderZ(valveX, valveY, -0.56f, -0.52f, 0.042f, 0.042f, 6, 0f, true, true, steelUv);
            // Threaded valve stem rod
            b.AddCylinderZ(valveX, valveY, -0.63f, -0.56f, 0.020f, 0.020f, 10, 0f, true, true, steelUv);
            // 4-Spoke Cryogenic Purge Handwheel (Torus Rim at z = -0.63f)
            b.AddTorusZ(valveX, valveY, -0.63f, 0.072f, 0.011f, 14, 6);
            // Handwheel cross-spokes
            b.AddBoxUniformUv(valveX - 0.072f, valveY - 0.008f, -0.636f, valveX + 0.072f, valveY + 0.008f, -0.624f, steelUv);
            b.AddBoxUniformUv(valveX - 0.008f, valveY - 0.072f, -0.636f, valveX + 0.008f, valveY + 0.072f, -0.624f, steelUv);
            b.AddCylinderZ(valveX, valveY, -0.642f, -0.624f, 0.022f, 0.022f, 8, 0f, true, true, steelUv); // Wheel center hub
            // Down-facing purge exhaust vent nozzle
            b.AddCylinderY(valveX, -0.49f, 1.48f, 1.58f, 0.028f, 0.028f, 8, 0f, true, true, steelUv);
            b.AddCylinderY(valveX, -0.49f, 1.45f, 1.48f, 0.035f, 0.035f, 8, 0f, true, true, steelUv); // Nozzle lip

            // 7. Reinforced Optical Sensor Frame & Thermal Receptor Lens (Center, y = 1.20m, z = -0.52 to -0.60m)
            const float lensY = 1.20f;
            // Octagonal armored sensor frame casing
            b.AddCylinderZ(0f, lensY, -0.54f, -0.46f, 0.28f, 0.30f, 8, Mathf.PI / 8f, true, true, steelUv);
            // 4 Reinforced corner gusset brackets with hex bolts
            for (int k = 0; k < 4; k++)
            {
                float ka = (k * 0.5f + 0.25f) * Mathf.PI;
                float kx = Mathf.Cos(ka) * 0.28f;
                float ky = lensY + Mathf.Sin(ka) * 0.28f;
                b.AddBoxUniformUv(kx - 0.03f, ky - 0.03f, -0.55f, kx + 0.03f, ky + 0.03f, -0.46f, steelUv);
                b.AddCylinderZ(kx, ky, -0.565f, -0.55f, 0.016f, 0.016f, 6, 0f, true, true, steelUv); // Corner Bolt
            }
            // Stepped protective sensor aperture shroud
            b.AddCylinderZ(0f, lensY, -0.58f, -0.54f, 0.21f, 0.25f, 16, 0f, true, true, steelUv);
            b.AddCylinderZ(0f, lensY, -0.61f, -0.58f, 0.19f, 0.21f, 16, 0f, true, true, darkUv);
            // Target Optical Receptor Lens (laser impact target surface)
            b.AddCylinderZ(0f, lensY, -0.58f, -0.55f, 0.165f, 0.165f, 16, 0f, true, true, steelUv);
            // 3 Thermal Sensor Probes / Thermocouple pins surrounding lens
            float[] probeAngles = { 0f, Mathf.PI * 0.66f, Mathf.PI * 1.33f };
            foreach (float pa in probeAngles)
            {
                float px = Mathf.Cos(pa) * 0.215f;
                float py = lensY + Mathf.Sin(pa) * 0.215f;
                b.AddCylinderZ(px, py, -0.62f, -0.54f, 0.016f, 0.016f, 8, 0f, true, true, steelUv);
                b.AddCylinderZ(px, py, -0.63f, -0.62f, 0.008f, 0.008f, 6, 0f, true, true, steelUv);
            }

            // 8. Intricate Micro-Geometry: Manifold Bolt Rings, Frost Welds, Thermocouple Wiring Harness
            // 8-Bolt circular flange rings on all 4 manifold connections
            float[] flgY = { 1.82f, 0.38f };
            foreach (float fy in flgY)
            {
                foreach (float fx in flangeX)
                {
                    for (int fb = 0; fb < 8; fb++)
                    {
                        float fba = fb * Mathf.PI / 4f;
                        float fby = fy + Mathf.Sin(fba) * 0.082f;
                        float fbz = colZ + Mathf.Cos(fba) * 0.082f;
                        b.AddCylinderX(fby, fbz, fx - 0.038f, fx + 0.038f, 0.008f, 0.008f, 6, 0f, true, true, darkUv);
                    }
                }
            }
            // Vertical longitudinal weld seams and frost ring lips on accumulator columns
            foreach (float cx in colX)
            {
                b.AddBoxUniformUv(cx - 0.006f, 0.22f, colZ - 0.184f, cx + 0.006f, 1.94f, colZ - 0.178f, steelUv);
                b.AddTorusY(cx, 1.93f, colZ, 0.182f, 0.008f, 16, 6); // Top frost ring
                b.AddTorusY(cx, 0.23f, colZ, 0.182f, 0.008f, 16, 6); // Bottom frost ring
            }
            // Concentric target crosshairs on receptor lens
            b.AddTorusZ(0f, lensY, -0.582f, 0.08f, 0.003f, 16, 4);
            b.AddTorusZ(0f, lensY, -0.582f, 0.13f, 0.003f, 16, 4);
            // Shielded thermocouple wire harness routing down from probes to skid
            b.AddCylinderY(0.22f, -0.46f, 0.18f, lensY - 0.15f, 0.012f, 0.012f, 8, 0f, true, true, darkUv);
            // Double-locking nuts on skid foundation bolts
            foreach (float bx in bBoltX)
            {
                foreach (float bz in bBoltZ)
                {
                    b.AddCylinderY(bx, bz, 0.19f, 0.215f, 0.026f, 0.026f, 6, 0f, true, true, darkUv);
                }
            }

            b.Save(path);
        }

        private static void BuildSecurityTerminal(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Security Mainframe Terminal (-Z Front)");
            Vector4 darkUv = new Vector4(0.08f, 0.08f, 0.14f, 0.14f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f); // Yellow sticky note & hazard accents
            Vector4 chromeUv = new Vector4(0.70f, 0.70f, 0.95f, 0.95f);
            Vector2 d0 = new Vector2(0.08f, 0.08f), d1 = new Vector2(0.14f, 0.08f), d2 = new Vector2(0.14f, 0.14f), d3 = new Vector2(0.08f, 0.14f);

            // ──────────────────────────────────────────
            // Object 1: Terminal Chassis, Frame & Accessories
            // ──────────────────────────────────────────
            b.BeginObject("TerminalChassis");

            // 1. Heavy Workstation Console Base & Rubber Mounting Feet
            b.AddBeveledBox(-0.46f, 0.00f, -0.30f, 0.46f, 0.065f, 0.30f, 0.008f, steelUv);
            // Armor corner bumpers
            float[] bumperX = { -0.45f, 0.45f };
            float[] bumperZ = { -0.29f, 0.29f };
            foreach (float bx in bumperX)
            {
                foreach (float bz in bumperZ)
                {
                    b.AddBeveledBox(bx - 0.025f, -0.005f, bz - 0.025f, bx + 0.025f, 0.075f, bz + 0.025f, 0.004f, darkUv);
                }
            }
            // 4 Heavy Industrial Rubber Vibration Isolator Feet
            float[] footX = { -0.38f, 0.38f };
            float[] footZ = { -0.22f, 0.22f };
            foreach (float fx in footX)
            {
                foreach (float fz in footZ)
                {
                    b.AddBeveledCylinderY(fx, fz, -0.020f, 0.00f, 0.038f, 0.004f, 16, 0f, true, true, darkUv);
                }
            }

            // 2. Articulated Swivel Neck & Coiled Rubber Cabling
            // Swivel Base Flange on Console Deck
            b.AddBeveledCylinderY(0f, 0.08f, 0.065f, 0.115f, 0.145f, 0.008f, 20, 0f, true, true, steelUv);
            // Swivel indexing ring with calibration detents
            b.AddBeveledCylinderY(0f, 0.08f, 0.115f, 0.130f, 0.125f, 0.004f, 24, 0f, false, true, darkUv);
            // Dual-Ear Swivel Neck Yoke
            b.AddBeveledBox(-0.115f, 0.115f, 0.02f, -0.075f, 0.275f, 0.14f, 0.006f, darkUv);
            b.AddBeveledBox( 0.075f, 0.115f, 0.02f,  0.115f, 0.275f, 0.14f, 0.006f, darkUv);
            // Transverse Swivel Axle Pin through Yoke
            b.AddBeveledCylinderX(0.245f, 0.08f, -0.135f, 0.135f, 0.022f, 0.003f, 16, 0f, true, true, steelUv);
            // Knurled Friction Clamp Handwheel on axle right side
            b.AddBeveledCylinderX(0.245f, 0.08f, 0.135f, 0.155f, 0.032f, 0.004f, 16, 0f, true, true, darkUv);
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI * 2f / 8f;
                b.AddBeveledBox(0.135f, 0.245f + Mathf.Sin(a) * 0.028f - 0.003f, 0.08f + Mathf.Cos(a) * 0.028f - 0.003f,
                                0.155f, 0.245f + Mathf.Sin(a) * 0.028f + 0.003f, 0.08f + Mathf.Cos(a) * 0.028f + 0.003f, 0.001f, steelUv);
            }

            // Coiled Rubber High-Voltage Cabling (Bellows boot + Helical loops behind neck)
            for (int boot = 0; boot < 5; boot++)
            {
                float by = 0.14f + boot * 0.024f;
                b.AddTorusY(0f, by, 0.08f, 0.052f, 0.009f, 16, 8);
            }
            b.AddCylinderY(0f, 0.08f, 0.13f, 0.27f, 0.042f, 0.042f, 12, 0f, false, false, darkUv);

            // Coiled High-Voltage Cable Loop exiting base into rear of monitor
            for (int coil = 0; coil < 7; coil++)
            {
                float cy = 0.14f + coil * 0.042f;
                float cz = 0.22f + Mathf.Sin(coil * 0.45f) * 0.03f;
                b.AddTorusY(0f, cy, cz, 0.034f, 0.007f, 16, 8);
            }
            b.AddBeveledCylinderY(0f, 0.22f, 0.065f, 0.085f, 0.022f, 0.002f, 12, 0f, true, true, darkUv);
            b.AddBeveledCylinderZ(0f, 0.42f, 0.26f, 0.285f, 0.024f, 0.003f, 12, 0f, true, true, darkUv);

            // 3. Ergonomic Sloped Keyboard Deck with Angled Palm Rest
            const float wk = 0.38f;
            b.AddQuad(new Vector3(-wk, 0.06f, -0.45f), new Vector3(wk, 0.06f, -0.45f), new Vector3(wk, 0.145f, -0.15f), new Vector3(-wk, 0.145f, -0.15f),
                d0, d1, d2, d3, new Vector3(0f, 0.96f, -0.26f));
            b.AddQuad(new Vector3(-wk, 0.00f, -0.45f), new Vector3(wk, 0.00f, -0.45f), new Vector3(wk, 0.06f, -0.45f), new Vector3(-wk, 0.06f, -0.45f),
                d0, d1, d2, d3, Vector3.back);
            b.AddQuad(new Vector3(-wk, 0.00f, -0.15f), new Vector3(wk, 0.00f, -0.15f), new Vector3(wk, 0.00f, -0.45f), new Vector3(-wk, 0.00f, -0.45f),
                d0, d1, d2, d3, Vector3.down);
            b.AddQuad(new Vector3(-wk, 0.00f, -0.45f), new Vector3(-wk, 0.06f, -0.45f), new Vector3(-wk, 0.145f, -0.15f), new Vector3(-wk, 0.00f, -0.15f),
                d0, d1, d2, d3, Vector3.left);
            b.AddQuad(new Vector3(wk, 0.00f, -0.15f), new Vector3(wk, 0.145f, -0.15f), new Vector3(wk, 0.06f, -0.45f), new Vector3(wk, 0.00f, -0.45f),
                d0, d1, d2, d3, Vector3.right);

            // Ergonomic Palm Rest with Ribbed Rubber Wrist Pad
            b.AddBeveledBox(-0.37f, 0.06f, -0.45f, 0.37f, 0.084f, -0.395f, 0.004f, darkUv);
            for (int rip = 0; rip < 6; rip++)
            {
                float rz = -0.44f + rip * 0.008f;
                b.AddBeveledBox(-0.35f, 0.084f, rz, 0.35f, 0.087f, rz + 0.004f, 0.001f, steelUv);
            }

            // 4. 3D Mechanical Keyboard with Dished Keycaps
            // Recessed Keyboard Switch Tray
            b.AddBeveledBox(-0.35f, 0.065f, -0.390f, 0.35f, 0.084f, -0.165f, 0.003f, darkUv);

            // Function Keys Row (F1 - F8)
            for (int f = 0; f < 8; f++)
            {
                float fx = -0.30f + f * 0.052f;
                b.AddBeveledBox(fx, 0.132f, -0.185f, fx + 0.038f, 0.148f, -0.158f, 0.002f, darkUv);
                b.AddBeveledBox(fx + 0.004f, 0.147f, -0.181f, fx + 0.034f, 0.150f, -0.162f, 0.001f, (f == 0 || f == 7) ? hazardUv : steelUv);
            }

            // Main Alphanumeric Rows (3 rows of dished mechanical keycaps)
            for (int row = 0; row < 3; row++)
            {
                float kz = -0.330f + row * 0.046f;
                float ky = 0.088f + row * 0.016f;
                for (int col = 0; col < 8; col++)
                {
                    float kx = -0.31f + col * 0.048f;
                    // Stepped keycap body
                    b.AddBeveledBox(kx, ky, kz, kx + 0.036f, ky + 0.016f, kz + 0.036f, 0.002f, darkUv);
                    // Dished concave top surface
                    b.AddBeveledBox(kx + 0.004f, ky + 0.016f, kz + 0.004f, kx + 0.032f, ky + 0.018f, kz + 0.032f, 0.001f, steelUv);
                }
            }

            // Stepped Spacebar (Full-width dished mechanical keycap)
            b.AddBeveledBox(-0.13f, 0.084f, -0.380f, 0.13f, 0.103f, -0.345f, 0.003f, steelUv);
            b.AddBeveledBox(-0.11f, 0.103f, -0.375f, 0.11f, 0.106f, -0.350f, 0.001f, darkUv);

            // Numpad / Arrow Cluster
            for (int r = 0; r < 3; r++)
            {
                float nz = -0.330f + r * 0.046f;
                float ny = 0.088f + r * 0.016f;
                for (int c = 0; c < 3; c++)
                {
                    float nx = 0.125f + c * 0.045f;
                    b.AddBeveledBox(nx, ny, nz, nx + 0.034f, ny + 0.016f, nz + 0.034f, 0.002f, darkUv);
                    b.AddBeveledBox(nx + 0.004f, ny + 0.016f, nz + 0.004f, nx + 0.030f, ny + 0.018f, nz + 0.030f, 0.001f, (r == 2 && c == 2) ? hazardUv : steelUv);
                }
            }

            // Coiled Keyboard Wire to Mainframe
            for (int kw = 0; kw < 4; kw++)
            {
                float kx = 0.28f + kw * 0.012f;
                b.AddTorusX(kx, 0.085f, -0.155f, 0.012f, 0.003f, 12, 6);
            }

            // 5. Magnetic Tape Drive / Disk Bay (Right Console Deck)
            b.AddBeveledBox(0.24f, 0.065f, -0.05f, 0.44f, 0.18f, 0.25f, 0.006f, steelUv);
            // Dual 8-inch disk drive mouth slots
            b.AddBeveledBox(0.26f, 0.125f, 0.02f, 0.42f, 0.140f, 0.22f, 0.002f, darkUv);
            b.AddBeveledBox(0.26f, 0.085f, 0.02f, 0.42f, 0.100f, 0.22f, 0.002f, darkUv);
            // Drive Latch Handles
            b.AddBeveledCylinderX(0.133f, 0.12f, 0.38f, 0.42f, 0.006f, 0.001f, 8, 0f, true, true, darkUv);
            b.AddBeveledCylinderX(0.093f, 0.12f, 0.38f, 0.42f, 0.006f, 0.001f, 8, 0f, true, true, darkUv);
            // Drive Activity LEDs
            float[] dLedZ = { 0.04f, 0.08f, 0.14f, 0.18f };
            for (int dl = 0; dl < 4; dl++)
            {
                Vector4 ledCol = (dl == 0) ? hazardUv : ((dl == 1) ? steelUv : ((dl == 2) ? darkUv : hazardUv));
                b.AddBeveledCylinderY(0.435f, dLedZ[dl], 0.180f, 0.190f, 0.006f, 0.001f, 8, 0f, false, true, ledCol);
            }

            // Stamped Metal Asset Tag Plate (Left Console Wing)
            b.AddBeveledBox(-0.43f, 0.065f, 0.04f, -0.27f, 0.072f, 0.16f, 0.001f, chromeUv);
            // 4 Corner Mounting Rivets on Asset Tag
            float[] rvx = { -0.42f, -0.28f };
            float[] rvz = { 0.055f, 0.145f };
            foreach (float rx in rvx)
            {
                foreach (float rz in rvz)
                {
                    b.AddBeveledCylinderY(rx, rz, 0.070f, 0.076f, 0.004f, 0.001f, 8, 0f, false, true, darkUv);
                }
            }

            // 6. Articulated CRT Monitor Housing & Deep Hooded Visor
            // Main CRT Housing on Swivel Neck
            b.AddBeveledBox(-0.43f, 0.18f, -0.05f, 0.43f, 0.74f, 0.26f, 0.012f, darkUv);
            b.AddBeveledBox(-0.32f, 0.24f, 0.26f, 0.32f, 0.70f, 0.34f, 0.008f, steelUv); // Electron gun rear bay
            // Rear Stamped Ventilation Louvers
            for (int v = 0; v < 5; v++)
            {
                float vy = 0.32f + v * 0.075f;
                b.AddBeveledBox(-0.26f, vy, 0.34f, 0.26f, vy + 0.035f, 0.355f, 0.002f, darkUv);
            }

            // Deep Hooded Anti-Glare Sunshade Visor Cowl:
            // Top hood overhang projecting forward to z = -0.28m
            b.AddBeveledBox(-0.44f, 0.72f, -0.28f, 0.44f, 0.76f, 0.10f, 0.006f, steelUv);
            // Left & Right Angled Visor Side Wings shielding CRT
            Vector2 vwTop = new Vector2(0.74f, -0.28f);
            Vector2 vwBot = new Vector2(0.20f, -0.19f);
            Vector2 vwBack = new Vector2(0.74f, -0.05f);
            b.AddExtrudedTriangleX(vwTop, vwBot, vwBack, -0.44f, -0.41f);
            b.AddExtrudedTriangleX(vwTop, vwBot, vwBack, 0.41f, 0.44f);
            // Protective Rubberized Cowl Edge Trim along top visor lip
            b.AddCylinderX(0.74f, -0.28f, -0.45f, 0.45f, 0.012f, 0.012f, 8, 0f, true, true, darkUv);

            // CRT Screen Bezel Perimeter Frame
            AddSlopedTerminalBezelBar(b, -0.42f, 0.42f, 0.18f, 0.24f, d0);
            AddSlopedTerminalBezelBar(b, -0.42f, 0.42f, 0.66f, 0.72f, d0);
            AddSlopedTerminalBezelBar(b, -0.42f, -0.35f, 0.24f, 0.66f, d0);
            AddSlopedTerminalBezelBar(b, 0.35f, 0.42f, 0.24f, 0.66f, d0);

            // CRT Chin Controls:
            // Knurled Brightness dial
            b.AddBeveledCylinderZ(-0.24f, 0.205f, -0.19f, -0.168f, 0.016f, 0.003f, 16, 0f, true, true, steelUv);
            // Knurled Contrast dial
            b.AddBeveledCylinderZ(-0.16f, 0.205f, -0.19f, -0.168f, 0.016f, 0.003f, 16, 0f, true, true, steelUv);
            // Degauss Push-Button (Red/Hazard push button with bezel collar)
            b.AddBeveledCylinderZ(-0.08f, 0.205f, -0.19f, -0.182f, 0.015f, 0.002f, 12, 0f, true, true, darkUv);
            b.AddBeveledCylinderZ(-0.08f, 0.205f, -0.182f, -0.170f, 0.011f, 0.002f, 10, 0f, false, true, hazardUv);
            // Illuminated Power Toggle Switch with Indicator Lens
            b.AddBeveledCylinderZ(0.24f, 0.205f, -0.19f, -0.180f, 0.014f, 0.002f, 12, 0f, true, true, darkUv);
            b.AddCylinderZ(0.24f, 0.205f, -0.180f, -0.155f, 0.005f, 0.005f, 8, 0f, true, true, steelUv);
            b.AddBeveledCylinderZ(0.28f, 0.205f, -0.19f, -0.178f, 0.008f, 0.002f, 8, 0f, true, true, hazardUv); // Power LED

            // 7. Yellow Sticky Note Pinned to Bezel ("EMERGENCY CODE: 7429")
            b.AddBeveledBox(0.22f, 0.67f, -0.210f, 0.33f, 0.74f, -0.205f, 0.001f, hazardUv);
            b.AddQuad(new Vector3(0.22f, 0.67f, -0.210f), new Vector3(0.25f, 0.67f, -0.210f),
                      new Vector3(0.22f, 0.70f, -0.210f), new Vector3(0.22f, 0.67f, -0.220f),
                      d0, d1, d2, d3, Vector3.back);

            // 8. Motorized Keycard Reader Slot (Right Wing)
            b.AddBeveledBox(0.36f, 0.20f, -0.24f, 0.45f, 0.54f, -0.07f, 0.005f, steelUv);
            b.AddBeveledBox(0.37f, 0.22f, -0.25f, 0.44f, 0.52f, -0.21f, 0.003f, darkUv);
            b.AddBoxUniformUv(0.392f, 0.24f, -0.26f, 0.418f, 0.50f, -0.12f, darkUv);
            b.AddBeveledCylinderY(0.405f, -0.18f, 0.38f, 0.46f, 0.014f, 0.002f, 10, 0f, true, true, darkUv);
            b.AddBeveledCylinderY(0.405f, -0.18f, 0.28f, 0.36f, 0.014f, 0.002f, 10, 0f, true, true, darkUv);

            // 9. Dedicated Emergency Switch Housing & Toggle Station
            const float eswX = 0.28f, eswZ = -0.34f, eswY = 0.09f;
            b.AddBeveledBox(eswX - 0.045f, eswY, eswZ - 0.045f, eswX + 0.045f, eswY + 0.035f, eswZ + 0.045f, 0.003f, darkUv);
            b.AddBeveledBox(eswX - 0.050f, eswY + 0.035f, eswZ - 0.050f, eswX + 0.050f, eswY + 0.038f, eswZ + 0.050f, 0.002f, hazardUv);
            b.AddBeveledBox(eswX - 0.028f, eswY + 0.038f, eswZ - 0.032f, eswX + 0.028f, eswY + 0.075f, eswZ + 0.032f, 0.002f, hazardUv);
            b.AddCylinderY(eswX, eswZ, eswY + 0.038f, eswY + 0.072f, 0.006f, 0.006f, 8, 0f, true, true, steelUv);
            b.AddCylinderY(eswX, eswZ, eswY + 0.072f, eswY + 0.084f, 0.010f, 0.007f, 8, 0f, true, true, steelUv);

            // Biometric Thumbprint Scanner Platen
            b.AddBeveledBox(-0.34f, 0.08f, -0.36f, -0.28f, 0.10f, -0.30f, 0.002f, steelUv);
            b.AddBeveledBox(-0.33f, 0.09f, -0.35f, -0.29f, 0.105f, -0.31f, 0.001f, darkUv);

            // ──────────────────────────────────────────
            // Object 2: TerminalScreen (Convex Curved CRT Glass Face)
            // ──────────────────────────────────────────
            b.BeginObject("TerminalScreen");
            const float sx = 0.35f, sy0 = 0.24f, sy1 = 0.66f;
            const int gridX = 8, gridY = 8;
            Vector3[,] gridVerts = new Vector3[gridX + 1, gridY + 1];
            Vector2[,] gridUvs = new Vector2[gridX + 1, gridY + 1];
            Vector3[,] gridNormals = new Vector3[gridX + 1, gridY + 1];

            for (int gy = 0; gy <= gridY; gy++)
            {
                float v = (float)gy / gridY;
                float y = Mathf.Lerp(sy0, sy1, v);
                float baseZ = TerminalFrontZ(y) + 0.012f;
                float nyNorm = (v - 0.5f) * 2f;

                for (int gx = 0; gx <= gridX; gx++)
                {
                    float u = (float)gx / gridX;
                    float x = Mathf.Lerp(-sx, sx, u);
                    float nxNorm = (u - 0.5f) * 2f;

                    // Authentic convex CRT bulbous screen curvature (bulges forward by 18mm at center)
                    float bulge = (1.0f - Mathf.Clamp01(nxNorm * nxNorm * 0.65f + nyNorm * nyNorm * 0.55f)) * 0.018f;
                    float z = baseZ - bulge;

                    gridVerts[gx, gy] = new Vector3(x, y, z);
                    gridUvs[gx, gy] = new Vector2(u, v);
                    gridNormals[gx, gy] = Vector3.Normalize(new Vector3(-nxNorm * 0.35f, -nyNorm * 0.25f, -1.0f));
                }
            }

            // Build smooth curved grid quads
            for (int gy = 0; gy < gridY; gy++)
            {
                for (int gx = 0; gx < gridX; gx++)
                {
                    Vector3 p00 = gridVerts[gx, gy];
                    Vector3 p10 = gridVerts[gx + 1, gy];
                    Vector3 p11 = gridVerts[gx + 1, gy + 1];
                    Vector3 p01 = gridVerts[gx, gy + 1];

                    Vector2 uv00 = gridUvs[gx, gy];
                    Vector2 uv10 = gridUvs[gx + 1, gy];
                    Vector2 uv11 = gridUvs[gx + 1, gy + 1];
                    Vector2 uv01 = gridUvs[gx, gy + 1];

                    Vector3 nAvg = (gridNormals[gx, gy] + gridNormals[gx + 1, gy] + gridNormals[gx + 1, gy + 1] + gridNormals[gx, gy + 1]).normalized;

                    b.AddQuad(p10, p00, p01, p11, uv10, uv00, uv01, uv11, nAvg);
                }
            }

            // Screen Back Quad & Side Insets
            const float szBack = -0.02f;
            b.AddQuad(new Vector3(-sx, sy0, szBack), new Vector3(sx, sy0, szBack), new Vector3(sx, sy1, szBack), new Vector3(-sx, sy1, szBack),
                d0, d0, d0, d0, Vector3.forward);
            b.AddQuad(new Vector3(-sx, sy0, szBack), new Vector3(sx, sy0, szBack), gridVerts[gridX, 0], gridVerts[0, 0],
                d0, d0, d0, d0, Vector3.down);
            b.AddQuad(gridVerts[0, gridY], gridVerts[gridX, gridY], new Vector3(sx, sy1, szBack), new Vector3(-sx, sy1, szBack),
                d0, d0, d0, d0, Vector3.up);
            b.AddQuad(new Vector3(-sx, sy0, szBack), gridVerts[0, 0], gridVerts[0, gridY], new Vector3(-sx, sy1, szBack),
                d0, d0, d0, d0, Vector3.left);
            b.AddQuad(gridVerts[gridX, 0], new Vector3(sx, sy0, szBack), new Vector3(sx, sy1, szBack), gridVerts[gridX, gridY],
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
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Heavy Armored Emergency Maintenance Hatch");
            b.BeginObject("EmergencyHatch");
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);

            // 1. Heavy Octagonal Bulkhead Frame & Outer Rim
            b.AddCylinderZ(0f, 0f, -0.06f, 0.06f, 0.66f, 0.66f, 8, Mathf.PI / 8f, true, true, steelUv);
            // Inset Armored Hatch Face Plate
            b.AddCylinderZ(0f, 0f, -0.075f, 0.075f, 0.52f, 0.50f, 8, Mathf.PI / 8f, true, true, hazardUv);
            // 8 Perimeter Seal Retention Hex Bolts
            for (int i = 0; i < 8; i++)
            {
                float a = (i * 0.25f + 0.125f) * Mathf.PI;
                float bx = Mathf.Cos(a) * 0.59f;
                float by = Mathf.Sin(a) * 0.59f;
                b.AddCylinderZ(bx, by, 0.060f, 0.082f, 0.020f, 0.020f, 6, 0f, true, true, steelUv);
            }

            // 2. Central Rotary Linkage Hub & Actuator Mechanism
            b.AddCylinderZ(0f, 0f, 0.06f, 0.11f, 0.17f, 0.17f, 12, 0f, true, true, steelUv); // Linkage hub plate
            b.AddCylinderZ(0f, 0f, 0.11f, 0.135f, 0.09f, 0.09f, 6, 0f, true, true, darkUv);   // Center lock nut
            b.AddCylinderZ(0f, 0f, 0.135f, 0.145f, 0.035f, 0.035f, 8, 0f, true, true, steelUv); // Pivot cap

            // 3. Heavy Locking Dog Latch Bars (4 Radial Hardened Steel Wedges)
            // Latch 1: Right (+X, opposite hinge) - main bulkhead engagement dog
            b.AddBoxUniformUv(0.12f, -0.038f, 0.07f, 0.68f, 0.038f, 0.105f, steelUv);
            // Chamfered locking wedge tip extending into jamb
            b.AddBoxUniformUv(0.68f, -0.032f, 0.072f, 0.74f, 0.032f, 0.102f, darkUv);
            // Latch 2: Left (-X, linkage drive arm)
            b.AddBoxUniformUv(-0.52f, -0.038f, 0.07f, -0.12f, 0.038f, 0.105f, steelUv);
            // Latch 3: Top (+Y, vertical ceiling dog)
            b.AddBoxUniformUv(-0.038f, 0.12f, 0.07f, 0.038f, 0.68f, 0.105f, steelUv);
            b.AddBoxUniformUv(-0.032f, 0.68f, 0.072f, 0.032f, 0.74f, 0.102f, darkUv);
            // Latch 4: Bottom (-Y, vertical floor dog)
            b.AddBoxUniformUv(-0.038f, -0.68f, 0.07f, 0.038f, -0.12f, 0.105f, steelUv);
            b.AddBoxUniformUv(-0.032f, -0.74f, 0.072f, 0.032f, -0.68f, 0.102f, darkUv);

            // 4 Heavy Guide Brackets / Keeper Sleeves holding latch bars near rim
            b.AddBoxUniformUv(0.44f, -0.065f, 0.065f, 0.56f, 0.065f, 0.12f, steelUv);
            b.AddBoxUniformUv(-0.50f, -0.065f, 0.065f, -0.38f, 0.065f, 0.12f, steelUv);
            b.AddBoxUniformUv(-0.065f, 0.44f, 0.065f, 0.065f, 0.56f, 0.12f, steelUv);
            b.AddBoxUniformUv(-0.065f, -0.56f, 0.065f, 0.065f, -0.44f, 0.12f, steelUv);
            // Hex cap mounting bolts on guide brackets
            float[] guideBoltOff = { -0.048f, 0.048f };
            foreach (float gbo in guideBoltOff)
            {
                b.AddCylinderZ(0.50f, gbo, 0.12f, 0.132f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(-0.44f, gbo, 0.12f, 0.132f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(gbo, 0.50f, 0.12f, 0.132f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(gbo, -0.50f, 0.12f, 0.132f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
            }

            // 4. Reinforced Dual-Clevis Hinge Brackets (Left Edge, x = -0.68 to -0.52m)
            float[] hingeY = { 0.26f, -0.26f };
            foreach (float hy in hingeY)
            {
                // Hatch-side heavy hinge knuckle
                b.AddBoxUniformUv(-0.64f, hy - 0.06f, -0.06f, -0.52f, hy + 0.06f, 0.06f, steelUv);
                // Fixed bulkhead jamb hinge mounting blocks (top & bottom clevis lugs)
                b.AddBoxUniformUv(-0.68f, hy + 0.06f, -0.07f, -0.56f, hy + 0.13f, 0.07f, darkUv);
                b.AddBoxUniformUv(-0.68f, hy - 0.13f, -0.07f, -0.56f, hy - 0.06f, 0.07f, darkUv);
                // Hardened vertical hinge pivot pin
                b.AddCylinderY(-0.60f, 0f, hy - 0.15f, hy + 0.15f, 0.024f, 0.024f, 10, 0f, true, true, steelUv);
                b.AddCylinderY(-0.60f, 0f, hy + 0.15f, hy + 0.17f, 0.032f, 0.032f, 6, 0f, true, true, steelUv); // Top pin cap
                b.AddCylinderY(-0.60f, 0f, hy - 0.17f, hy - 0.15f, 0.032f, 0.032f, 6, 0f, true, true, steelUv); // Bottom pin cap
                // Grease zerk lubrication fitting nipple
                b.AddCylinderX(hy, 0f, -0.70f, -0.68f, 0.008f, 0.008f, 6, 0f, true, true, steelUv);
            }

            // 5. Heavy Industrial Grab Handle (Front Face, x = 0.24m)
            const float handleX = 0.24f;
            // Upper and Lower Mounting Standoff Bosses
            b.AddCylinderZ(handleX, 0.18f, 0.075f, 0.175f, 0.024f, 0.024f, 10, 0f, true, true, steelUv);
            b.AddCylinderZ(handleX, -0.18f, 0.075f, 0.175f, 0.024f, 0.024f, 10, 0f, true, true, steelUv);
            // Hex flange plates at standoff bases
            b.AddCylinderZ(handleX, 0.18f, 0.075f, 0.088f, 0.036f, 0.036f, 6, 0f, true, true, steelUv);
            b.AddCylinderZ(handleX, -0.18f, 0.075f, 0.088f, 0.036f, 0.036f, 6, 0f, true, true, steelUv);
            // Vertical tubular grab bar (z = 0.175m)
            b.AddCylinderY(handleX, 0.175f, -0.18f, 0.18f, 0.022f, 0.022f, 12, 0f, true, true, steelUv);
            // Knurled anti-slip center grip section
            b.AddCylinderY(handleX, 0.175f, -0.11f, 0.11f, 0.027f, 0.027f, 12, 0f, true, true, darkUv);

            // 6. Inspection Viewport & Pressure Equalization Purge Valve
            // Reinforced Circular Inspection Viewport (upper quadrant, x = -0.18m, y = 0.28m)
            b.AddCylinderZ(-0.18f, 0.28f, 0.07f, 0.105f, 0.10f, 0.10f, 16, 0f, true, true, steelUv);
            b.AddCylinderZ(-0.18f, 0.28f, 0.08f, 0.110f, 0.075f, 0.075f, 16, 0f, true, true, darkUv); // Glass disk
            // Cryogenic Pressure Equalization Purge Valve (lower quadrant, x = -0.18m, y = -0.28m)
            b.AddCylinderZ(-0.18f, -0.28f, 0.07f, 0.11f, 0.038f, 0.038f, 6, 0f, true, true, steelUv);
            b.AddCylinderZ(-0.18f, -0.28f, 0.11f, 0.14f, 0.022f, 0.022f, 8, 0f, true, true, darkUv); // Knurled cap

            // 7. Intricate Micro-Geometry: Viewport 6-Bolt Bezel Ring, Linkage Circlips, Calibration Scale
            // 6 Allen socket screws around inspection viewport bezel
            for (int vb = 0; vb < 6; vb++)
            {
                float vba = vb * Mathf.PI / 3f;
                float vbx = -0.18f + Mathf.Cos(vba) * 0.088f;
                float vby = 0.28f + Mathf.Sin(vba) * 0.088f;
                b.AddCylinderZ(vbx, vby, 0.100f, 0.112f, 0.008f, 0.008f, 6, 0f, true, true, steelUv);
            }
            // Calibrated dial ring behind purge valve
            b.AddCylinderZ(-0.18f, -0.28f, 0.108f, 0.112f, 0.032f, 0.032f, 12, 0f, true, true, steelUv);
            // Hardened linkage pivot pins with snap-ring circlips on all 4 locking dogs
            float[] dogPinX = { 0.16f, -0.16f, 0f, 0f };
            float[] dogPinY = { 0f, 0f, 0.16f, -0.16f };
            for (int dp = 0; dp < 4; dp++)
            {
                b.AddCylinderZ(dogPinX[dp], dogPinY[dp], 0.10f, 0.125f, 0.015f, 0.015f, 8, 0f, true, true, steelUv);
                b.AddCylinderZ(dogPinX[dp], dogPinY[dp], 0.125f, 0.132f, 0.020f, 0.020f, 8, 0f, true, true, darkUv); // Circlip collar
            }
            // Perimeter seal compression adjustment bolts on dog guide sleeves
            float[] dogGuideX = { 0.50f, -0.44f, 0f, 0f };
            float[] dogGuideY = { 0f, 0f, 0.50f, -0.50f };
            for (int dg = 0; dg < 4; dg++)
            {
                b.AddCylinderZ(dogGuideX[dg], dogGuideY[dg], 0.115f, 0.138f, 0.010f, 0.010f, 6, 0f, true, true, steelUv);
            }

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
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Heavy-Duty Industrial Auxiliary Generator");
            b.BeginObject("GeneratorUnit");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 panelPz = new Vector4(0.02f, 0.02f, 0.98f, 0.98f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            // 1. Heavy Base Skid & Industrial Structural Frame
            b.AddBoxUniformUv(-0.86f, 0.00f, -0.66f, 0.86f, 0.16f, 0.66f, steelUv);
            // Heavy I-Beam Skid Runners with Flanges
            b.AddBoxUniformUv(-0.88f, 0.00f, -0.68f, -0.74f, 0.18f, 0.68f, steelUv);
            b.AddBoxUniformUv(0.74f, 0.00f, -0.68f, 0.88f, 0.18f, 0.68f, steelUv);
            // 4 Corner Hoisting / Crane Lifting Eye Lugs
            float[] lugX = { -0.82f, 0.82f };
            float[] lugZ = { -0.62f, 0.62f };
            foreach (float lx in lugX)
            {
                foreach (float lz in lugZ)
                {
                    b.AddBoxUniformUv(lx - 0.035f, 0.16f, lz - 0.035f, lx + 0.035f, 0.28f, lz + 0.035f, steelUv);
                    b.AddCylinderY(lx, lz, 0.28f, 0.32f, 0.035f, 0.035f, 8, 0f, true, true, steelUv);
                }
            }

            // 2. Main Reinforced Chassis & Heavy Industrial Angle Girders
            b.AddBoxUniformUv(-0.78f, 0.16f, -0.58f, 0.78f, 1.80f, 0.58f, darkUv);
            // Structural corner angle girders with gusset brackets
            b.AddBoxUniformUv(-0.80f, 0.16f, -0.60f, -0.74f, 1.82f, -0.54f, steelUv);
            b.AddBoxUniformUv(0.74f, 0.16f, -0.60f, 0.80f, 1.82f, -0.54f, steelUv);
            b.AddBoxUniformUv(-0.80f, 0.16f, 0.54f, -0.74f, 1.82f, 0.60f, steelUv);
            b.AddBoxUniformUv(0.74f, 0.16f, 0.54f, 0.80f, 1.82f, 0.60f, steelUv);

            // 3. Cast Exhaust Collector Manifold & Dual Heavy Silencer Stacks
            // Roof deck plate
            b.AddBoxUniformUv(-0.64f, 1.80f, -0.44f, 0.64f, 1.94f, 0.44f, steelUv);
            // Central Multi-Branch Exhaust Collector Header Manifold Barrel
            b.AddCylinderX(1.88f, 0.00f, -0.48f, 0.48f, 0.082f, 0.082f, 12, 0f, true, true, darkUv);
            // 4 Engine Cylinder Exhaust Branch Runners feeding into header
            float[] runnerX = { -0.32f, -0.11f, 0.11f, 0.32f };
            foreach (float rx in runnerX)
            {
                b.AddCylinderZ(rx, 1.88f, -0.18f, 0.00f, 0.042f, 0.042f, 8, 0f, true, true, steelUv);
                // Flanged manifold mounting bolt collars
                b.AddCylinderZ(rx, 1.88f, -0.20f, -0.18f, 0.054f, 0.054f, 6, 0f, true, true, steelUv);
            }
            // Thermal insulation lagging wrap bands around manifold
            for (int lb = 0; lb < 5; lb++)
            {
                float lbx = -0.40f + lb * 0.20f;
                b.AddCylinderX(1.88f, 0.00f, lbx - 0.015f, lbx + 0.015f, 0.090f, 0.090f, 12, 0f, true, true, steelUv);
            }

            // Dual vertical exhaust stacks with flanged collars
            float[] exX = { -0.35f, 0.35f };
            foreach (float ex in exX)
            {
                b.AddCylinderY(ex, 0f, 1.94f, 1.98f, 0.18f, 0.18f, 12, 0f, true, true, steelUv); // Base flange
                b.AddCylinderY(ex, 0f, 1.98f, 2.14f, 0.14f, 0.14f, 12, 0f, true, true, darkUv);  // Exhaust pipe
                b.AddCylinderY(ex, 0f, 2.14f, 2.18f, 0.16f, 0.16f, 12, 0f, true, true, steelUv); // Crown lip
                b.AddCylinderY(ex, 0f, 2.18f, 2.22f, 0.08f, 0.02f, 8, 0f, true, true, steelUv);  // Rain deflector cone
            }

            // 4. Stamped 3D Industrial Cooling Louvers (Right Flank & Rear Panel)
            // Right Side Cooling Louver Array (6 angled downward-slanted louvers, x = 0.785m)
            for (int lv = 0; lv < 6; lv++)
            {
                float lvy = 0.40f + lv * 0.08f;
                // Louver frame slot
                b.AddBoxUniformUv(0.775f, lvy, -0.30f, 0.785f, lvy + 0.065f, 0.30f, darkUv);
                // 3D Angled Louver Slat (deflecting downward for rain protection)
                Vector2 lA = new Vector2(lvy + 0.065f, 0.785f);
                Vector2 lB = new Vector2(lvy + 0.025f, 0.815f);
                Vector2 lC = new Vector2(lvy + 0.020f, 0.810f);
                b.AddExtrudedTriangleZ(lA, lB, lC, -0.29f, 0.29f);
            }
            // Rear Service Bay Stamped Louvers (5 louvers, z = -0.585m)
            for (int rlv = 0; rlv < 5; rlv++)
            {
                float rlvy = 0.35f + rlv * 0.09f;
                b.AddBoxUniformUv(-0.35f, rlvy, -0.590f, 0.35f, rlvy + 0.055f, -0.580f, darkUv);
                b.AddBoxUniformUv(-0.34f, rlvy + 0.015f, -0.605f, 0.34f, rlvy + 0.055f, -0.590f, steelUv);
            }

            // Left Flank Large Cooling Fan Shroud & Radial Blades (x = -0.78f)
            const float fanY = 1.05f, fanZ = 0.0f;
            b.AddCylinderX(fanY, fanZ, -0.84f, -0.78f, 0.38f, 0.40f, 16, 0f, false, false, steelUv);
            b.AddCylinderX(fanY, fanZ, -0.86f, -0.84f, 0.42f, 0.38f, 16, 0f, true, true, steelUv); // Outer protective lip
            // Center fan hub spinner
            b.AddCylinderX(fanY, fanZ, -0.85f, -0.78f, 0.10f, 0.12f, 12, 0f, true, true, darkUv);
            b.AddCylinderX(fanY, fanZ, -0.87f, -0.85f, 0.06f, 0.10f, 12, 0f, true, true, steelUv);
            // 6 Aerodynamic Fan Blades angled inside shroud
            for (int i = 0; i < 6; i++)
            {
                float ang = i * Mathf.PI / 3f;
                float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                float rIn = 0.11f, rOut = 0.36f;
                Vector3 p0 = new Vector3(-0.80f, fanY + sa * rIn - ca * 0.02f, fanZ + ca * rIn + sa * 0.02f);
                Vector3 p1 = new Vector3(-0.83f, fanY + sa * rIn + ca * 0.02f, fanZ + ca * rIn - sa * 0.02f);
                Vector3 p2 = new Vector3(-0.83f, fanY + sa * rOut + ca * 0.03f, fanZ + ca * rOut - sa * 0.03f);
                Vector3 p3 = new Vector3(-0.80f, fanY + sa * rOut - ca * 0.03f, fanZ + ca * rOut + sa * 0.03f);
                b.AddQuad(p0, p1, p2, p3, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f), Vector3.left);
                b.AddQuad(p3, p2, p1, p0, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f), new Vector2(0f, 0f), Vector3.right);
            }
            // Protective Wire Mesh Grill (Cross Struts + Ring)
            b.AddBoxUniformUv(-0.865f, fanY - 0.012f, fanZ - 0.38f, -0.855f, fanY + 0.012f, fanZ + 0.38f, steelUv);
            b.AddBoxUniformUv(-0.865f, fanY - 0.38f, fanZ - 0.012f, -0.855f, fanY + 0.38f, fanZ + 0.012f, steelUv);
            b.AddCylinderX(fanY, fanZ, -0.862f, -0.858f, 0.25f, 0.25f, 16, 0f, false, false, steelUv);

            // 5. Heavy Analog Dial Mounts & 3D Gauge Cluster (Front Upper Dashboard)
            // Recessed instrument cluster sub-panel bezel
            b.AddBoxUniformUv(-0.54f, 1.46f, 0.575f, 0.08f, 1.72f, 0.595f, darkUv);
            b.AddBoxUniformUv(-0.55f, 1.45f, 0.570f, -0.53f, 1.73f, 0.600f, steelUv); // Left trim
            b.AddBoxUniformUv(0.07f, 1.45f, 0.570f, 0.09f, 1.73f, 0.600f, steelUv);  // Right trim
            b.AddBoxUniformUv(-0.55f, 1.71f, 0.570f, 0.09f, 1.73f, 0.600f, steelUv);  // Top trim
            b.AddBoxUniformUv(-0.55f, 1.45f, 0.570f, 0.09f, 1.47f, 0.600f, steelUv);  // Bottom trim

            // Cluster of 3 Large Round Analog Instrument Dials (Oil Pressure, Core Temp, Voltage)
            float[] gaugeX = { -0.42f, -0.23f, -0.04f };
            const float gaugeY = 1.58f;
            foreach (float gx in gaugeX)
            {
                // Hex mounting boss
                b.AddCylinderZ(gx, gaugeY, 0.58f, 0.605f, 0.088f, 0.088f, 6, 0f, true, true, steelUv);
                // Cylindrical gauge barrel body
                b.AddCylinderZ(gx, gaugeY, 0.605f, 0.648f, 0.082f, 0.082f, 16, 0f, false, false, steelUv);
                // Chrome / brass gauge bezel rim with anti-glare bevel
                b.AddCylinderZ(gx, gaugeY, 0.648f, 0.668f, 0.088f, 0.078f, 16, 0f, true, false, steelUv);
                // Inset dial faceplate
                b.AddCylinderZ(gx, gaugeY, 0.650f, 0.658f, 0.072f, 0.072f, 12, 0f, true, true, darkUv);
                // 3D Dial Needle Pointer (angled indicator hand)
                b.AddBoxUniformUv(gx - 0.004f, gaugeY - 0.004f, 0.658f, gx + 0.042f, gaugeY + 0.042f, 0.663f, steelUv);
                b.AddCylinderZ(gx, gaugeY, 0.658f, 0.665f, 0.012f, 0.012f, 8, 0f, true, true, steelUv); // Spindle hub
            }

            // 6. Industrial Rotary Breaker Switch Disconnect Box & Operating Handle
            const float swX0 = -0.70f, swX1 = -0.44f;
            const float swY0 = 0.88f, swY1 = 1.34f;
            b.AddBoxUniformUv(swX0, swY0, 0.58f, swX1, swY1, 0.68f, steelUv); // NEMA breaker enclosure
            b.AddBoxUniformUv(swX0 + 0.025f, swY0 + 0.025f, 0.68f, swX1 - 0.025f, swY1 - 0.025f, 0.695f, darkUv); // Inset door panel
            // Enclosure door hinges and compression latches
            b.AddCylinderY(swX0 + 0.01f, 0.66f, swY0 + 0.06f, swY0 + 0.12f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
            b.AddCylinderY(swX0 + 0.01f, 0.66f, swY1 - 0.12f, swY1 - 0.06f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);

            // Heavy 3-Position Rotary Disconnect Cam-Switch Handle (Center of Breaker Box)
            const float rotX = -0.57f, rotY = 1.18f;
            // Rotary escutcheon dial plate with detent scale markings
            b.AddCylinderZ(rotX, rotY, 0.695f, 0.708f, 0.055f, 0.055f, 16, 0f, true, true, steelUv);
            b.AddCylinderZ(rotX, rotY, 0.708f, 0.718f, 0.045f, 0.045f, 12, 0f, true, true, darkUv);
            // Padlock lockout hasp ring
            b.AddTorusZ(rotX - 0.035f, rotY - 0.025f, 0.715f, 0.012f, 0.003f, 8, 4);
            // High-visibility Rotary Pointer Handle (angled across dial)
            b.AddBoxUniformUv(rotX - 0.015f, rotY - 0.050f, 0.718f, rotX + 0.015f, rotY + 0.050f, 0.748f, hazardUv);
            b.AddCylinderZ(rotX, rotY, 0.718f, 0.755f, 0.022f, 0.018f, 8, 0f, true, true, darkUv); // Center grip knob

            // Auxiliary Heavy Angled Throw-Arm Breaker Lever (Lower Section of Breaker Box)
            b.AddBoxUniformUv(-0.62f, 0.94f, 0.695f, -0.52f, 0.99f, 0.730f, steelUv); // Fulcrum bracket
            b.AddCylinderX(0.965f, 0.712f, -0.63f, -0.51f, 0.012f, 0.012f, 8, 0f, true, true, steelUv);
            Vector2 pArmA = new Vector2(0.95f, 0.70f);
            Vector2 pArmB = new Vector2(0.98f, 0.72f);
            Vector2 pArmC = new Vector2(1.08f, 0.78f);
            b.AddExtrudedTriangleX(pArmA, pArmB, pArmC, -0.59f, -0.55f);
            // Insulated red cylindrical T-grip handle
            b.AddCylinderX(1.08f, 0.78f, -0.65f, -0.49f, 0.020f, 0.020f, 12, 0f, true, true, darkUv);
            b.AddCylinderX(1.08f, 0.78f, -0.66f, -0.64f, 0.026f, 0.026f, 8, 0f, true, true, steelUv);
            b.AddCylinderX(1.08f, 0.78f, -0.50f, -0.48f, 0.026f, 0.026f, 8, 0f, true, true, steelUv);

            // 7. Copper Conduit Fittings & High-Voltage Interconnect Pipe
            const float conduitX = -0.66f, conduitZ = 0.59f;
            b.AddCylinderY(conduitX, conduitZ, 0.20f, 1.68f, 0.032f, 0.032f, 10, 0f, true, true, steelUv);
            float[] fitY = { 0.35f, 0.85f, 1.40f };
            foreach (float fy in fitY)
            {
                b.AddCylinderY(conduitX, conduitZ, fy - 0.03f, fy + 0.03f, 0.048f, 0.048f, 6, 0f, true, true, steelUv);
                b.AddBoxUniformUv(conduitX - 0.04f, fy - 0.02f, 0.58f, conduitX + 0.04f, fy + 0.02f, conduitZ, steelUv);
            }
            b.AddCylinderZ(conduitX, 1.68f, 0.44f, conduitZ, 0.032f, 0.032f, 10, 0f, true, true, steelUv);
            b.AddCylinderX(1.85f, 0.20f, 0.35f, 0.82f, 0.028f, 0.028f, 10, 0f, true, true, steelUv);
            b.AddCylinderX(1.85f, 0.20f, 0.60f, 0.65f, 0.042f, 0.042f, 6, 0f, true, true, steelUv);

            // 8. Battery Docking Slot with Pneumatic Clamp Arms (Zone B Battery Socket Area)
            b.AddBox(0.20f, 0.86f, 0.58f, 0.72f, 1.44f, 0.63f, darkUv, panelPz, darkUv, darkUv, darkUv, darkUv);
            b.AddBoxUniformUv(0.18f, 0.84f, 0.58f, 0.20f, 1.46f, 0.64f, steelUv);
            b.AddBoxUniformUv(0.72f, 0.84f, 0.58f, 0.74f, 1.46f, 0.64f, steelUv);
            b.AddBoxUniformUv(0.20f, 1.44f, 0.58f, 0.72f, 1.46f, 0.64f, steelUv);
            b.AddBoxUniformUv(0.20f, 0.84f, 0.58f, 0.72f, 0.86f, 0.64f, steelUv);

            // Heavy Battery Docking Cradle Tray
            b.AddBoxUniformUv(0.30f, 0.74f, 0.58f, 0.62f, 0.84f, 0.82f, steelUv);
            b.AddBoxUniformUv(0.28f, 0.84f, 0.80f, 0.64f, 0.88f, 0.84f, hazardUv);
            // Dual Pneumatic Clamp Arms (Left & Right of Dock)
            float[] clampX = { 0.26f, 0.66f };
            foreach (float cx in clampX)
            {
                float dir = (cx < 0.46f) ? 1f : -1f;
                b.AddCylinderY(cx, 0.72f, 0.88f, 1.28f, 0.032f, 0.032f, 8, 0f, true, true, steelUv);
                b.AddCylinderY(cx, 0.72f, 1.28f, 1.34f, 0.040f, 0.040f, 8, 0f, true, true, darkUv);
                b.AddCylinderY(cx, 0.72f, 1.34f, 1.44f, 0.020f, 0.020f, 8, 0f, true, true, steelUv);
                b.AddBoxUniformUv(cx - 0.03f, 1.42f, 0.66f, cx + 0.03f, 1.48f, 0.78f, steelUv);
                b.AddBoxUniformUv(cx, 1.40f, 0.68f, cx + dir * 0.07f, 1.46f, 0.76f, darkUv);
            }

            // 9. Cable Connector Sockets & Industrial Junction Terminal (Lower Front)
            b.AddBoxUniformUv(-0.36f, 0.24f, 0.58f, 0.16f, 0.50f, 0.65f, steelUv);
            b.AddBoxUniformUv(-0.34f, 0.26f, 0.65f, 0.14f, 0.48f, 0.66f, darkUv);
            float[] sockX = { -0.24f, -0.10f, 0.04f };
            foreach (float sx in sockX)
            {
                b.AddCylinderZ(sx, 0.37f, 0.65f, 0.68f, 0.052f, 0.052f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(sx, 0.37f, 0.68f, 0.72f, 0.042f, 0.040f, 12, 0f, false, false, steelUv);
                b.AddCylinderZ(sx, 0.37f, 0.70f, 0.72f, 0.030f, 0.026f, 8, 0f, true, true, darkUv);
                b.AddCylinderZ(sx, 0.37f, 0.67f, 0.70f, 0.046f, 0.046f, 8, 0f, true, true, darkUv);
            }

            // 10. Spring Isolators, Rain Caps, Dipstick & Placards
            float[] cWeldX = { -0.74f, 0.74f };
            float[] cWeldZ = { -0.54f, 0.54f };
            foreach (float cwx in cWeldX)
            {
                foreach (float cwz in cWeldZ)
                {
                    b.AddBoxUniformUv(cwx - 0.006f, 0.16f, cwz - 0.006f, cwx + 0.006f, 1.80f, cwz + 0.006f, steelUv);
                }
            }
            foreach (float lx in lugX)
            {
                foreach (float lz in lugZ)
                {
                    b.AddTorusY(lx, 0.04f, lz, 0.035f, 0.008f, 12, 6);
                    b.AddTorusY(lx, 0.08f, lz, 0.035f, 0.008f, 12, 6);
                    b.AddTorusY(lx, 0.12f, lz, 0.035f, 0.008f, 12, 6);
                    b.AddCylinderY(lx, lz, 0.14f, 0.18f, 0.018f, 0.018f, 6, 0f, true, true, darkUv);
                }
            }
            // Exhaust rain cap counterweight arms and flappers
            foreach (float ex in exX)
            {
                b.AddCylinderY(ex, 0.14f, 2.14f, 2.22f, 0.010f, 0.010f, 8, 0f, true, true, steelUv);
                b.AddCylinderX(2.22f, 0.14f, ex - 0.02f, ex + 0.02f, 0.006f, 0.006f, 6, 0f, true, true, darkUv);
                b.AddBoxUniformUv(ex - 0.08f, 2.22f, -0.10f, ex + 0.08f, 2.235f, 0.10f, steelUv);
            }
            // 12 Hex bolts around fan shroud mounting rim
            for (int fb = 0; fb < 12; fb++)
            {
                float fba = fb * Mathf.PI / 6f;
                float fby = fanY + Mathf.Sin(fba) * 0.40f;
                float fbz = fanZ + Mathf.Cos(fba) * 0.40f;
                b.AddCylinderX(fby, fbz, -0.865f, -0.850f, 0.010f, 0.010f, 6, 0f, true, true, steelUv);
            }
            // Yellow T-handle oil dipstick tube & oil filler neck
            b.AddCylinderY(0.70f, 0.48f, 0.18f, 0.95f, 0.015f, 0.015f, 8, 0f, true, true, steelUv);
            b.AddTorusZ(0.70f, 0.98f, 0.48f, 0.022f, 0.005f, 12, 6);
            b.AddCylinderY(0.66f, 0.38f, 0.80f, 0.88f, 0.035f, 0.035f, 8, 0f, true, true, steelUv);
            b.AddCylinderY(0.66f, 0.38f, 0.88f, 0.91f, 0.042f, 0.042f, 6, 0f, true, true, darkUv);
            // Danger placards on flanks
            b.AddBoxUniformUv(-0.785f, 1.45f, -0.25f, -0.775f, 1.65f, 0.05f, hazardUv);
            b.AddBoxUniformUv(0.775f, 1.55f, -0.20f, 0.785f, 1.72f, 0.10f, hazardUv);

            b.Save(path);
        }

        private static void BuildResearchDesk(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Industrial Research Desk & Sub-Desk Mainframe");
            b.BeginObject("ResearchDesk");
            Vector4 darkUv = new Vector4(0.08f, 0.08f, 0.14f, 0.14f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            // 1. Heavy Tabletop & Cable Pass-Through Grommet
            b.AddBoxUniformUv(-1.20f, 0.88f, -0.50f, 1.20f, 1.00f, 0.50f, darkUv);
            // Front & Side Tabletop Bullnose Edge Trim Bars
            b.AddBoxUniformUv(-1.22f, 0.87f, -0.52f, 1.22f, 0.99f, -0.49f, steelUv);
            b.AddBoxUniformUv(-1.22f, 0.87f, -0.50f, -1.19f, 0.99f, 0.50f, steelUv);
            b.AddBoxUniformUv(1.19f, 0.87f, -0.50f, 1.22f, 0.99f, 0.50f, steelUv);
            // Circular Cable Egress Desk Grommet (center rear at z = 0.35m)
            b.AddCylinderY(0f, 0.35f, 0.998f, 1.008f, 0.055f, 0.055f, 16, 0f, true, true, steelUv);
            b.AddCylinderY(0f, 0.35f, 1.002f, 1.009f, 0.038f, 0.038f, 12, 0f, true, true, darkUv); // Cable hole

            // 2. Heavy Welded Structural Legs & Footings
            // Left leg
            b.AddBoxUniformUv(-1.14f, 0.05f, -0.44f, -0.96f, 0.88f, 0.44f, steelUv);
            b.AddBoxUniformUv(-1.18f, 0.00f, -0.48f, -0.92f, 0.05f, 0.48f, steelUv); // Left foot
            // Right leg
            b.AddBoxUniformUv(0.96f, 0.05f, -0.44f, 1.14f, 0.88f, 0.44f, steelUv);
            b.AddBoxUniformUv(0.92f, 0.00f, -0.48f, 1.18f, 0.05f, 0.48f, steelUv); // Right foot
            // 4 Leveling feet hex bolts
            float[] feetX = { -1.05f, 1.05f };
            float[] feetZ = { -0.38f, 0.38f };
            foreach (float fx in feetX)
            {
                foreach (float fz in feetZ)
                {
                    b.AddCylinderY(fx, fz, -0.015f, 0.01f, 0.024f, 0.024f, 6, 0f, true, true, darkUv);
                }
            }
            // Rear Steel Modesty & Cable Shield Panel
            b.AddBoxUniformUv(-0.96f, 0.54f, 0.36f, 0.56f, 0.88f, 0.42f, steelUv);

            // 3. Right Pedestal 3-Drawer Unit (x = 0.56 to 0.96)
            b.AddBoxUniformUv(0.56f, 0.16f, -0.44f, 0.96f, 0.88f, 0.44f, darkUv); // Cabinet casing
            // 3 Drawers with Recessed Handles
            float[] drawerY = { 0.20f, 0.42f, 0.64f };
            foreach (float dy in drawerY)
            {
                // Drawer face plate
                b.AddBoxUniformUv(0.58f, dy, -0.455f, 0.94f, dy + 0.19f, -0.44f, steelUv);
                // Recessed horizontal pull handle
                b.AddBoxUniformUv(0.70f, dy + 0.08f, -0.475f, 0.82f, dy + 0.11f, -0.455f, darkUv);
                b.AddBoxUniformUv(0.72f, dy + 0.085f, -0.470f, 0.80f, dy + 0.105f, -0.450f, steelUv);
            }
            // Key Lock Cylinder on top drawer
            b.AddCylinderZ(0.88f, 0.78f, -0.465f, -0.452f, 0.012f, 0.012f, 8, 0f, true, true, steelUv);

            // 4. Sub-Desk Mainframe PC Chassis & Cable Egress System (Left Bay, x = -0.90 to -0.56)
            // Suspension cradle shelf
            b.AddBoxUniformUv(-0.92f, 0.08f, -0.40f, -0.54f, 0.13f, 0.38f, steelUv);
            b.AddBoxUniformUv(-0.92f, 0.13f, -0.40f, -0.88f, 0.80f, 0.38f, steelUv); // Side bracket
            // Main PC Tower Chassis
            b.AddBoxUniformUv(-0.88f, 0.13f, -0.38f, -0.56f, 0.78f, 0.36f, darkUv);

            // Front PC Bezel (z = -0.38m)
            b.AddBoxUniformUv(-0.87f, 0.15f, -0.395f, -0.57f, 0.76f, -0.38f, steelUv);
            // Intake cooling honeycomb ventilation mesh slots
            for (int slot = 0; slot < 5; slot++)
            {
                float sy = 0.18f + slot * 0.055f;
                b.AddBoxUniformUv(-0.84f, sy, -0.402f, -0.60f, sy + 0.035f, -0.394f, darkUv);
            }
            // Dual Optical / Holographic Data Cartridge Drive Trays
            b.AddBoxUniformUv(-0.85f, 0.52f, -0.402f, -0.59f, 0.58f, -0.393f, darkUv);
            b.AddBoxUniformUv(-0.85f, 0.60f, -0.402f, -0.59f, 0.66f, -0.393f, darkUv);
            // Power Button, Reset Switch & Activity LEDs
            b.AddCylinderZ(-0.63f, 0.71f, -0.405f, -0.395f, 0.015f, 0.015f, 8, 0f, true, true, steelUv); // Power
            b.AddCylinderZ(-0.68f, 0.71f, -0.402f, -0.395f, 0.008f, 0.008f, 8, 0f, true, true, darkUv);  // Reset
            b.AddCylinderZ(-0.73f, 0.71f, -0.402f, -0.395f, 0.006f, 0.006f, 6, 0f, true, true, steelUv); // Power LED
            b.AddCylinderZ(-0.76f, 0.71f, -0.402f, -0.395f, 0.006f, 0.006f, 6, 0f, true, true, steelUv); // HDD LED

            // Rear PC Face (z = +0.36m) & Exhaust Cooling Fan
            b.AddCylinderZ(-0.72f, 0.55f, 0.36f, 0.38f, 0.085f, 0.085f, 16, 0f, true, true, steelUv);
            b.AddCylinderZ(-0.72f, 0.55f, 0.37f, 0.385f, 0.075f, 0.075f, 12, 0f, true, true, darkUv); // Fan cavity
            // Power Supply Unit (PSU) high-voltage inlet socket & rocker switch
            b.AddBoxUniformUv(-0.84f, 0.20f, 0.36f, -0.66f, 0.32f, 0.385f, steelUv);
            b.AddCylinderZ(-0.75f, 0.26f, 0.38f, 0.395f, 0.018f, 0.018f, 6, 0f, true, true, darkUv);

            // 5. Heavy Cable Egress Harness & Wire Management Trunk
            // Main Cable Gland exiting PC rear
            b.AddCylinderZ(-0.72f, 0.38f, 0.36f, 0.44f, 0.045f, 0.045f, 10, 0f, true, true, steelUv);
            // Thick Bundled Cable Harness routing upward to tabletop grommet
            b.AddCylinderY(-0.72f, 0.44f, 0.38f, 0.88f, 0.038f, 0.038f, 10, 0f, true, true, darkUv);
            // Curved harness segment entering underside of tabletop grommet
            b.AddCylinderZ(-0.72f, 0.88f, 0.35f, 0.44f, 0.035f, 0.035f, 8, 0f, true, true, darkUv);
            // Secondary Lower Cable Egress Trunk routing into floor grommet
            b.AddCylinderY(-0.72f, 0.44f, 0.00f, 0.38f, 0.038f, 0.038f, 10, 0f, true, true, darkUv);
            // Floor Grommet Collar
            b.AddCylinderY(-0.72f, 0.44f, 0.00f, 0.025f, 0.065f, 0.065f, 12, 0f, true, true, steelUv);
            // Cable Management Strain Relief Mounting Clamps along modesty panel
            float[] clampY = { 0.60f, 0.78f };
            foreach (float cy in clampY)
            {
                b.AddBoxUniformUv(-0.75f, cy, 0.42f, -0.69f, cy + 0.035f, 0.47f, steelUv);
            }

            // 6. Intricate Micro-Geometry: Tabletop Power Strip, Leg Gussets, PC Rear I/O Shield, Slide Rails
            // Structural welded gusset plates at leg-to-tabletop junctions
            float[] legGussetX = { -1.05f, 1.05f };
            foreach (float lgx in legGussetX)
            {
                b.AddBoxUniformUv(lgx - 0.08f, 0.82f, -0.42f, lgx + 0.08f, 0.88f, -0.38f, steelUv);
                b.AddBoxUniformUv(lgx - 0.08f, 0.82f, 0.38f, lgx + 0.08f, 0.88f, 0.42f, steelUv);
                b.AddCylinderY(lgx, -0.40f, 0.81f, 0.83f, 0.008f, 0.008f, 6, 0f, true, true, darkUv);
                b.AddCylinderY(lgx, 0.40f, 0.81f, 0.83f, 0.008f, 0.008f, 6, 0f, true, true, darkUv);
            }
            // Ball-bearing drawer slide rails visible along drawer flanks
            foreach (float dy in drawerY)
            {
                b.AddBoxUniformUv(0.55f, dy + 0.08f, -0.42f, 0.56f, dy + 0.11f, 0.40f, steelUv);
                b.AddBoxUniformUv(0.96f, dy + 0.08f, -0.42f, 0.97f, dy + 0.11f, 0.40f, steelUv);
            }
            // Heavy Multi-Outlet Surge Protector Power Strip on tabletop rear
            b.AddBoxUniformUv(0.20f, 1.00f, 0.38f, 0.52f, 1.035f, 0.46f, steelUv);
            b.AddBoxUniformUv(0.22f, 1.035f, 0.39f, 0.25f, 1.045f, 0.41f, hazardUv); // Master rocker switch
            b.AddCylinderY(0.235f, 0.44f, 1.035f, 1.042f, 0.006f, 0.006f, 8, 0f, true, true, darkUv); // Circuit breaker
            for (int ac = 0; ac < 4; ac++)
            {
                float acx = 0.30f + ac * 0.05f;
                b.AddBoxUniformUv(acx - 0.015f, 1.035f, 0.405f, acx + 0.015f, 1.038f, 0.435f, darkUv); // Outlet socket
            }
            // PC Tower Motherboard Rear I/O Shield Plate & Ports Cluster
            b.AddBoxUniformUv(-0.84f, 0.35f, 0.362f, -0.68f, 0.52f, 0.370f, steelUv);
            // Dual RJ45 Ethernet ports
            b.AddBoxUniformUv(-0.82f, 0.46f, 0.368f, -0.76f, 0.50f, 0.378f, darkUv);
            // 4 USB 3.0 ports
            b.AddBoxUniformUv(-0.82f, 0.40f, 0.368f, -0.74f, 0.44f, 0.376f, darkUv);
            // 3.5mm audio jacks
            for (int aj = 0; aj < 3; aj++)
            {
                float ajy = 0.365f + aj * 0.02f;
                b.AddCylinderZ(-0.71f, ajy, 0.368f, 0.376f, 0.005f, 0.005f, 8, 0f, true, true, steelUv);
            }
            // Rear knurled chassis thumbscrews on PC case corners
            b.AddCylinderZ(-0.86f, 0.74f, 0.36f, 0.375f, 0.008f, 0.008f, 8, 0f, true, true, steelUv);
            b.AddCylinderZ(-0.86f, 0.16f, 0.36f, 0.375f, 0.008f, 0.008f, 8, 0f, true, true, steelUv);
            // Wire management basket under tabletop
            b.AddBoxUniformUv(-0.50f, 0.82f, 0.32f, 0.50f, 0.84f, 0.44f, darkUv);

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

        private static void BuildServerRack(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 19-Inch Industrial Server Cabinet & Compute Blades");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            b.BeginObject("ServerRackCabinet");

            // 1. Base Plinth, Heavy Casters & Leveling Feet
            b.AddBoxUniformUv(-0.42f, 0.00f, -0.52f, 0.42f, 0.08f, 0.52f, steelUv);
            float[] cX = { -0.34f, 0.34f };
            float[] cZ = { -0.42f, 0.42f };
            foreach (float cx in cX)
            {
                foreach (float cz in cZ)
                {
                    b.AddBoxUniformUv(cx - 0.05f, -0.015f, cz - 0.05f, cx + 0.05f, 0.00f, cz + 0.05f, darkUv);
                    b.AddBoxUniformUv(cx - 0.04f, -0.07f, cz - 0.02f, cx - 0.025f, -0.015f, cz + 0.02f, steelUv);
                    b.AddBoxUniformUv(cx + 0.025f, -0.07f, cz - 0.02f, cx + 0.04f, -0.015f, cz + 0.02f, steelUv);
                    b.AddCylinderX(-0.06f, cz, cx - 0.045f, cx + 0.045f, 0.010f, 0.010f, 8, 0f, true, true, steelUv);
                    b.AddCylinderX(-0.06f, cz, cx - 0.038f, cx - 0.005f, 0.042f, 0.042f, 16, 0f, true, true, darkUv);
                    b.AddCylinderX(-0.06f, cz, cx + 0.005f, cx + 0.038f, 0.042f, 0.042f, 16, 0f, true, true, darkUv);
                    float fx = cx > 0 ? cx - 0.09f : cx + 0.09f;
                    b.AddCylinderY(fx, cz, -0.08f, 0.02f, 0.014f, 0.014f, 8, 0f, true, true, steelUv);
                    b.AddCylinderY(fx, cz, -0.09f, -0.08f, 0.035f, 0.035f, 6, 0f, true, true, darkUv);
                }
            }

            // 2. Main Structural Cabinet Frame & Corner Pillars
            b.AddBoxUniformUv(-0.40f, 0.08f, -0.50f, 0.40f, 2.05f, 0.50f, darkUv);
            b.AddBoxUniformUv(-0.42f, 0.08f, -0.52f, -0.36f, 2.05f, -0.46f, steelUv);
            b.AddBoxUniformUv(0.36f, 0.08f, -0.52f, 0.42f, 2.05f, -0.46f, steelUv);
            b.AddBoxUniformUv(-0.42f, 0.08f, 0.46f, -0.36f, 2.05f, 0.52f, steelUv);
            b.AddBoxUniformUv(0.36f, 0.08f, 0.46f, 0.42f, 2.05f, 0.52f, steelUv);

            // Side Removable Panels with Horizontal Stamped Louvers and Flush Latches
            float[] sideX = { -0.405f, 0.405f };
            foreach (float sx in sideX)
            {
                b.AddCylinderX(0.50f, 0.0f, sx - 0.005f, sx + 0.005f, 0.022f, 0.022f, 8, 0f, true, true, steelUv);
                b.AddCylinderX(1.60f, 0.0f, sx - 0.005f, sx + 0.005f, 0.022f, 0.022f, 8, 0f, true, true, steelUv);
                for (int l = 0; l < 8; l++)
                {
                    float ly = 0.20f + l * 0.045f;
                    b.AddBoxUniformUv(sx - 0.005f, ly, -0.30f, sx + 0.005f, ly + 0.025f, 0.30f, steelUv);
                    float ly2 = 1.30f + l * 0.045f;
                    b.AddBoxUniformUv(sx - 0.005f, ly2, -0.30f, sx + 0.005f, ly2 + 0.025f, 0.30f, steelUv);
                }
            }

            // Top Roof Cowl with Triple Exhaust Fans
            b.AddBoxUniformUv(-0.42f, 2.05f, -0.52f, 0.42f, 2.12f, 0.52f, steelUv);
            foreach (float cx in cX)
            {
                foreach (float cz in cZ)
                {
                    b.AddCylinderY(cx, cz, 2.12f, 2.14f, 0.025f, 0.025f, 6, 0f, true, true, steelUv);
                    b.AddTorusZ(cx, 2.17f, cz, 0.028f, 0.006f, 12, 6);
                }
            }
            float[] fanZ = { -0.26f, 0.0f, 0.26f };
            foreach (float fz in fanZ)
            {
                b.AddCylinderY(0f, fz, 2.115f, 2.135f, 0.12f, 0.12f, 16, 0f, false, false, steelUv);
                b.AddCylinderY(0f, fz, 2.105f, 2.120f, 0.04f, 0.04f, 12, 0f, true, true, darkUv);
                b.AddTorusY(0f, 2.13f, fz, 0.06f, 0.004f, 16, 6);
                b.AddTorusY(0f, 2.13f, fz, 0.09f, 0.004f, 16, 6);
                b.AddBoxUniformUv(-0.11f, 2.128f, fz - 0.003f, 0.11f, 2.132f, fz + 0.003f, steelUv);
                b.AddBoxUniformUv(-0.003f, 2.128f, fz - 0.11f, 0.003f, 2.132f, fz + 0.11f, steelUv);
            }
            b.AddBoxUniformUv(-0.28f, 2.115f, -0.45f, -0.12f, 2.13f, -0.40f, darkUv);
            b.AddBoxUniformUv(0.12f, 2.115f, -0.45f, 0.28f, 2.13f, -0.40f, darkUv);

            // 3. Front Perforated Mesh Door & Swing Lock Handle
            b.AddBoxUniformUv(-0.38f, 0.10f, -0.525f, -0.32f, 2.03f, -0.505f, steelUv);
            b.AddBoxUniformUv(0.32f, 0.10f, -0.525f, 0.38f, 2.03f, -0.505f, steelUv);
            b.AddBoxUniformUv(-0.38f, 0.10f, -0.525f, 0.38f, 0.16f, -0.505f, steelUv);
            b.AddBoxUniformUv(-0.38f, 1.97f, -0.525f, 0.38f, 2.03f, -0.505f, steelUv);
            float[] hY = { 0.25f, 1.05f, 1.85f };
            foreach (float hy in hY)
            {
                b.AddCylinderY(-0.37f, -0.52f, hy - 0.04f, hy + 0.04f, 0.016f, 0.016f, 8, 0f, true, true, steelUv);
            }
            b.AddBoxUniformUv(0.33f, 0.95f, -0.540f, 0.37f, 1.15f, -0.525f, darkUv);
            b.AddCylinderZ(0.35f, 1.10f, -0.545f, -0.535f, 0.010f, 0.010f, 8, 0f, true, true, steelUv);
            b.AddBoxUniformUv(0.34f, 0.96f, -0.555f, 0.36f, 1.08f, -0.538f, steelUv);
            for (int g = 0; g < 28; g++)
            {
                float gy = 0.19f + g * 0.063f;
                b.AddBoxUniformUv(-0.32f, gy, -0.518f, 0.32f, gy + 0.012f, -0.512f, steelUv);
            }
            for (int gx = 0; gx < 9; gx++)
            {
                float gxp = -0.28f + gx * 0.07f;
                b.AddBoxUniformUv(gxp - 0.005f, 0.16f, -0.517f, gxp + 0.005f, 1.97f, -0.513f, darkUv);
            }

            // 4. Internal 19-Inch EIA-310 Vertical Mounting Rails
            float[] rX = { -0.24f, 0.24f };
            foreach (float rx in rX)
            {
                b.AddBoxUniformUv(rx - 0.015f, 0.10f, -0.44f, rx + 0.015f, 2.00f, -0.40f, steelUv);
                b.AddBoxUniformUv(rx - 0.015f, 0.10f, 0.40f, rx + 0.015f, 2.00f, 0.44f, steelUv);
                for (int s = 0; s < 4; s++)
                {
                    float sy = 0.30f + s * 0.50f;
                    b.AddBoxUniformUv(rx - 0.015f, sy, -0.40f, rx + 0.015f, sy + 0.03f, 0.40f, steelUv);
                }
            }

            // 5. Stacked Server Units
            // Unit A (Bottom, 4U): Heavy Dual UPS Unit
            b.AddBoxUniformUv(-0.23f, 0.16f, -0.43f, 0.23f, 0.34f, 0.38f, darkUv);
            b.AddBoxUniformUv(-0.235f, 0.165f, -0.445f, 0.235f, 0.335f, -0.43f, steelUv);
            b.AddBoxUniformUv(-0.22f, 0.20f, -0.485f, -0.20f, 0.30f, -0.445f, steelUv);
            b.AddBoxUniformUv(0.20f, 0.20f, -0.485f, 0.22f, 0.30f, -0.445f, steelUv);
            b.AddBoxUniformUv(-0.06f, 0.22f, -0.450f, 0.06f, 0.28f, -0.443f, darkUv);
            for (int bLed = 0; bLed < 5; bLed++)
            {
                float bx = -0.04f + bLed * 0.02f;
                b.AddCylinderZ(bx, 0.235f, -0.453f, -0.448f, 0.005f, 0.005f, 6, 0f, true, true, steelUv);
            }
            b.AddBoxUniformUv(0.12f, 0.22f, -0.455f, 0.16f, 0.28f, -0.445f, hazardUv);

            // Unit B (3U): High-Density SAN Storage Array
            b.AddBoxUniformUv(-0.23f, 0.36f, -0.43f, 0.23f, 0.49f, 0.38f, darkUv);
            b.AddBoxUniformUv(-0.235f, 0.365f, -0.445f, 0.235f, 0.485f, -0.43f, steelUv);
            for (int row = 0; row < 3; row++)
            {
                float dy = 0.375f + row * 0.038f;
                for (int col = 0; col < 4; col++)
                {
                    float dx = -0.19f + col * 0.10f;
                    b.AddBoxUniformUv(dx - 0.042f, dy - 0.015f, -0.452f, dx + 0.042f, dy + 0.015f, -0.444f, darkUv);
                    b.AddBoxUniformUv(dx - 0.038f, dy - 0.010f, -0.456f, dx - 0.015f, dy + 0.010f, -0.451f, steelUv);
                    b.AddCylinderZ(dx + 0.030f, dy, -0.455f, -0.450f, 0.004f, 0.004f, 6, 0f, true, true, steelUv);
                }
            }

            // Unit C (2U): Main Compute Blade
            b.AddBoxUniformUv(-0.23f, 0.51f, -0.43f, 0.23f, 0.60f, 0.38f, darkUv);
            b.AddBoxUniformUv(-0.235f, 0.515f, -0.445f, 0.235f, 0.595f, -0.43f, steelUv);
            b.AddBoxUniformUv(-0.20f, 0.53f, -0.450f, -0.04f, 0.58f, -0.444f, darkUv);
            b.AddBoxUniformUv(0.00f, 0.53f, -0.450f, 0.10f, 0.58f, -0.444f, darkUv);
            b.AddCylinderZ(0.14f, 0.555f, -0.455f, -0.445f, 0.008f, 0.008f, 8, 0f, true, true, steelUv);
            b.AddCylinderZ(0.17f, 0.565f, -0.453f, -0.445f, 0.004f, 0.004f, 6, 0f, true, true, steelUv);
            b.AddCylinderZ(0.17f, 0.545f, -0.453f, -0.445f, 0.004f, 0.004f, 6, 0f, true, true, steelUv);

            // Unit D (1U): 24-Port Switch
            b.AddBoxUniformUv(-0.23f, 0.62f, -0.43f, 0.23f, 0.665f, 0.35f, darkUv);
            b.AddBoxUniformUv(-0.235f, 0.622f, -0.445f, 0.235f, 0.663f, -0.43f, steelUv);
            for (int p = 0; p < 12; p++)
            {
                float px = -0.18f + p * 0.016f;
                b.AddBoxUniformUv(px - 0.006f, 0.630f, -0.452f, px + 0.006f, 0.655f, -0.444f, darkUv);
                b.AddCylinderZ(px, 0.658f, -0.450f, -0.445f, 0.0025f, 0.0025f, 6, 0f, true, true, steelUv);
            }
            for (int sfp = 0; sfp < 4; sfp++)
            {
                float sx = 0.08f + sfp * 0.032f;
                b.AddBoxUniformUv(sx - 0.012f, 0.628f, -0.455f, sx + 0.012f, 0.655f, -0.444f, steelUv);
            }

            // Unit E (1U): Fiber Optic Patch Panel
            b.AddBoxUniformUv(-0.23f, 0.68f, -0.43f, 0.23f, 0.725f, 0.35f, darkUv);
            b.AddBoxUniformUv(-0.235f, 0.682f, -0.445f, 0.235f, 0.723f, -0.43f, steelUv);
            for (int f = 0; f < 8; f++)
            {
                float fx = -0.16f + f * 0.042f;
                b.AddBoxUniformUv(fx - 0.016f, 0.690f, -0.455f, fx + 0.016f, 0.715f, -0.444f, steelUv);
                b.AddCylinderZ(fx - 0.006f, 0.702f, -0.460f, -0.454f, 0.004f, 0.004f, 8, 0f, true, true, darkUv);
                b.AddCylinderZ(fx + 0.006f, 0.702f, -0.460f, -0.454f, 0.004f, 0.004f, 8, 0f, true, true, darkUv);
            }

            // Unit F (2U): Industrial Firewall
            b.AddBoxUniformUv(-0.23f, 0.74f, -0.43f, 0.23f, 0.83f, 0.38f, darkUv);
            b.AddBoxUniformUv(-0.235f, 0.745f, -0.445f, 0.235f, 0.825f, -0.43f, steelUv);
            b.AddCylinderZ(-0.14f, 0.785f, -0.460f, -0.445f, 0.018f, 0.018f, 10, 0f, true, true, darkUv);
            b.AddCylinderZ(-0.06f, 0.785f, -0.458f, -0.445f, 0.012f, 0.012f, 8, 0f, true, true, steelUv);
            b.AddBoxUniformUv(0.02f, 0.76f, -0.452f, 0.18f, 0.81f, -0.444f, darkUv);

            // Unit G (1U): KVM Console Shelf
            b.AddBoxUniformUv(-0.23f, 0.845f, -0.43f, 0.23f, 0.89f, 0.40f, steelUv);
            b.AddBoxUniformUv(-0.235f, 0.848f, -0.450f, 0.235f, 0.887f, -0.43f, darkUv);
            b.AddBoxUniformUv(-0.06f, 0.855f, -0.460f, 0.06f, 0.875f, -0.450f, steelUv);

            // Unit H (3U): Quantum Coprocessor Interconnect
            b.AddBoxUniformUv(-0.23f, 0.91f, -0.43f, 0.23f, 1.05f, 0.38f, darkUv);
            b.AddBoxUniformUv(-0.235f, 0.915f, -0.445f, 0.235f, 1.045f, -0.43f, steelUv);
            for (int hp = 0; hp < 6; hp++)
            {
                float hx = -0.16f + hp * 0.065f;
                b.AddCylinderY(hx, -0.448f, 0.93f, 1.03f, 0.008f, 0.008f, 8, 0f, true, true, steelUv);
            }

            // Blanking Panels (y = 1.07 to 1.75m)
            for (int bp = 0; bp < 5; bp++)
            {
                float bpy = 1.07f + bp * 0.13f;
                b.AddBoxUniformUv(-0.235f, bpy, -0.445f, 0.235f, bpy + 0.12f, -0.43f, (bp % 2 == 0) ? darkUv : steelUv);
                b.AddCylinderZ(-0.22f, bpy + 0.02f, -0.455f, -0.445f, 0.007f, 0.007f, 8, 0f, true, true, steelUv);
                b.AddCylinderZ(-0.22f, bpy + 0.10f, -0.455f, -0.445f, 0.007f, 0.007f, 8, 0f, true, true, steelUv);
                b.AddCylinderZ(0.22f, bpy + 0.02f, -0.455f, -0.445f, 0.007f, 0.007f, 8, 0f, true, true, steelUv);
                b.AddCylinderZ(0.22f, bpy + 0.10f, -0.455f, -0.445f, 0.007f, 0.007f, 8, 0f, true, true, steelUv);
            }

            // 6. Fiber Optic Patch Cables & Routing
            float[] dRingY = { 0.64f, 0.70f, 0.76f, 0.82f };
            foreach (float dy in dRingY)
            {
                b.AddBoxUniformUv(-0.225f, dy - 0.015f, -0.470f, -0.205f, dy + 0.015f, -0.445f, steelUv);
                b.AddBoxUniformUv(0.205f, dy - 0.015f, -0.470f, 0.225f, dy + 0.015f, -0.445f, steelUv);
            }
            float[] fiberX = { -0.12f, -0.06f, 0.02f, 0.10f };
            foreach (float fx in fiberX)
            {
                b.AddCylinderZ(fx, 0.70f, -0.475f, -0.460f, 0.005f, 0.005f, 6, 0f, true, true, steelUv);
                b.AddCylinderY(fx + 0.015f, -0.475f, 0.65f, 0.70f, 0.005f, 0.005f, 6, 0f, true, true, steelUv);
                b.AddCylinderZ(fx + 0.015f, 0.64f, -0.475f, -0.455f, 0.005f, 0.005f, 6, 0f, true, true, steelUv);
            }

            b.Save(path);
        }

        private static void BuildCryoDewar(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Cryogenic Liquid Nitrogen Dewar Tank");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            b.BeginObject("CryoDewar");

            // 1. Lower Transport Caster Base Dolly & Bumper Ring
            b.AddTorusY(0f, 0.08f, 0f, 0.32f, 0.018f, 20, 8);
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 0.5f + 0.25f) * Mathf.PI;
                float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                float cx = ca * 0.31f, cz = sa * 0.31f;

                b.AddBoxUniformUv(cx - 0.035f, 0.06f, cz - 0.035f, cx + 0.035f, 0.10f, cz + 0.035f, steelUv);
                b.AddCylinderY(cx, cz, 0.02f, 0.06f, 0.022f, 0.022f, 8, 0f, true, true, darkUv);
                b.AddCylinderX(0.03f, cz, cx - 0.025f, cx + 0.025f, 0.032f, 0.032f, 12, 0f, true, true, steelUv);
            }

            // 2. Main Cryogenic Vacuum Insulated Tank Body
            b.AddDomeY(0f, 0.14f, 0f, 0.28f, 0.06f, false, 6, 20, steelUv);
            b.AddCylinderY(0f, 0f, 0.14f, 0.96f, 0.28f, 0.28f, 20, 0f, false, false, steelUv);
            float[] bandY = { 0.30f, 0.60f, 0.88f };
            foreach (float by in bandY)
            {
                b.AddCylinderY(0f, 0f, by - 0.012f, by + 0.012f, 0.288f, 0.288f, 20, 0f, true, true, darkUv);
            }
            b.AddDomeY(0f, 0.96f, 0f, 0.28f, 0.10f, true, 6, 20, steelUv);
            b.AddBoxUniformUv(-0.16f, 0.65f, -0.286f, 0.16f, 0.80f, -0.278f, hazardUv);

            // 3. Vacuum Collar & Neck Assembly
            b.AddCylinderY(0f, 0f, 1.04f, 1.18f, 0.095f, 0.095f, 16, 0f, true, true, darkUv);
            b.AddCylinderY(0f, 0f, 1.14f, 1.18f, 0.125f, 0.125f, 16, 0f, true, true, steelUv);
            for (int cb = 0; cb < 8; cb++)
            {
                float cba = cb * Mathf.PI / 4f;
                float cbx = Mathf.Cos(cba) * 0.11f, cbz = Mathf.Sin(cba) * 0.11f;
                b.AddCylinderY(cbx, cbz, 1.18f, 1.198f, 0.010f, 0.010f, 6, 0f, true, true, steelUv);
            }
            b.AddCylinderX(1.08f, 0.0f, 0.09f, 0.14f, 0.018f, 0.018f, 8, 0f, true, true, steelUv);
            b.AddCylinderX(1.08f, 0.0f, 0.14f, 0.16f, 0.022f, 0.022f, 12, 0f, true, true, darkUv);

            // 4. Stainless Steel Tubular Halo Ring Handle
            b.AddTorusY(0f, 1.32f, 0f, 0.30f, 0.016f, 20, 8);
            for (int leg = 0; leg < 4; leg++)
            {
                float la = leg * Mathf.PI * 0.5f;
                float lca = Mathf.Cos(la), lsa = Mathf.Sin(la);
                Vector3 botPos = new Vector3(lca * 0.22f, 1.02f, lsa * 0.22f);
                Vector3 topPos = new Vector3(lca * 0.30f, 1.32f, lsa * 0.30f);
                b.AddCylinderY(botPos.x, botPos.z, 1.01f, 1.03f, 0.024f, 0.024f, 8, 0f, true, true, steelUv);
                b.AddBoxUniformUv(botPos.x - 0.012f, 1.03f, botPos.z - 0.012f, topPos.x + 0.012f, 1.31f, topPos.z + 0.012f, steelUv);
            }

            // 5. Cryogenic Manifold Block, Valves & Relief Tree
            b.AddBoxUniformUv(-0.06f, 1.18f, -0.06f, 0.06f, 1.28f, 0.06f, steelUv);

            // Liquid Withdrawal Valve (Left, -X)
            b.AddCylinderX(1.23f, 0f, -0.14f, -0.06f, 0.018f, 0.018f, 8, 0f, true, true, steelUv);
            b.AddCylinderX(1.23f, 0f, -0.18f, -0.14f, 0.024f, 0.024f, 6, 0f, true, true, darkUv);
            b.AddCylinderX(1.23f, 0f, -0.24f, -0.18f, 0.012f, 0.012f, 8, 0f, true, true, steelUv);
            b.AddTorusX(-0.24f, 1.23f, 0f, 0.045f, 0.008f, 12, 6);
            b.AddBoxUniformUv(-0.245f, 1.226f, -0.045f, -0.235f, 1.234f, 0.045f, steelUv);
            b.AddBoxUniformUv(-0.245f, 1.185f, -0.004f, -0.235f, 1.275f, 0.004f, steelUv);

            // Gas Vent Valve (Right, +X)
            b.AddCylinderX(1.23f, 0f, 0.06f, 0.14f, 0.018f, 0.018f, 8, 0f, true, true, steelUv);
            b.AddCylinderX(1.23f, 0f, 0.14f, 0.18f, 0.024f, 0.024f, 6, 0f, true, true, darkUv);
            b.AddCylinderX(1.23f, 0f, 0.18f, 0.24f, 0.012f, 0.012f, 8, 0f, true, true, steelUv);
            b.AddTorusX(0.24f, 1.23f, 0f, 0.045f, 0.008f, 12, 6);
            b.AddBoxUniformUv(0.235f, 1.226f, -0.045f, 0.245f, 1.234f, 0.045f, steelUv);
            b.AddBoxUniformUv(0.235f, 1.185f, -0.004f, 0.245f, 1.275f, 0.004f, steelUv);

            // Pressure Relief Valve Stack & Burst Disk (Rear, +Z)
            b.AddCylinderZ(0f, 1.23f, 0.06f, 0.15f, 0.020f, 0.020f, 8, 0f, true, true, steelUv);
            b.AddCylinderY(0f, 0.14f, 1.23f, 1.34f, 0.018f, 0.018f, 8, 0f, true, true, steelUv);
            b.AddCylinderY(0f, 0.14f, 1.34f, 1.36f, 0.026f, 0.026f, 6, 0f, true, true, darkUv);
            b.AddCylinderZ(0.04f, 1.20f, 0.06f, 0.12f, 0.016f, 0.016f, 6, 0f, true, true, steelUv);

            // 6. Analog Pressure Relief Gauge with Dial & Level Sight Float
            b.AddCylinderZ(0f, 1.23f, -0.12f, -0.06f, 0.016f, 0.016f, 6, 0f, true, true, steelUv);
            b.AddCylinderZ(0f, 1.23f, -0.17f, -0.12f, 0.055f, 0.055f, 16, 0f, false, false, steelUv);
            b.AddCylinderZ(0f, 1.23f, -0.185f, -0.17f, 0.058f, 0.050f, 16, 0f, true, false, steelUv);
            b.AddCylinderZ(0f, 1.23f, -0.178f, -0.172f, 0.046f, 0.046f, 12, 0f, true, true, darkUv);
            b.AddBoxUniformUv(-0.003f, 1.228f, -0.180f, 0.025f, 1.250f, -0.175f, steelUv);

            // 7. CGA Cryo Transfer Quick-Disconnect Coupling & Frost Collar
            b.AddCylinderZ(-0.08f, 1.15f, -0.15f, -0.06f, 0.020f, 0.020f, 8, 0f, true, true, steelUv);
            b.AddCylinderZ(-0.08f, 1.15f, -0.18f, -0.15f, 0.028f, 0.028f, 6, 0f, true, true, darkUv);
            b.AddTorusY(0f, 1.13f, 0f, 0.10f, 0.012f, 16, 6);

            b.Save(path);
        }

        private static void BuildTransformerBox(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Step-Up Electrical Transformer Unit");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            b.BeginObject("TransformerBox");

            // 1. Heavy C-Channel Base Skid & Grounding Busbar
            b.AddBoxUniformUv(-0.52f, 0.00f, -0.44f, -0.40f, 0.14f, 0.44f, steelUv);
            b.AddBoxUniformUv(0.40f, 0.00f, -0.44f, 0.52f, 0.14f, 0.44f, steelUv);
            b.AddBoxUniformUv(-0.40f, 0.02f, -0.42f, 0.40f, 0.12f, -0.34f, steelUv);
            b.AddBoxUniformUv(-0.40f, 0.02f, 0.34f, 0.40f, 0.12f, 0.42f, steelUv);
            float[] abX = { -0.46f, 0.46f };
            float[] abZ = { -0.38f, 0.38f };
            foreach (float ax in abX)
            {
                foreach (float az in abZ)
                {
                    b.AddCylinderY(ax, az, 0.14f, 0.17f, 0.022f, 0.022f, 6, 0f, true, true, steelUv);
                }
            }
            b.AddBoxUniformUv(-0.35f, 0.05f, -0.45f, -0.25f, 0.09f, -0.42f, steelUv);
            b.AddCylinderZ(-0.30f, 0.07f, -0.465f, -0.440f, 0.010f, 0.010f, 6, 0f, true, true, darkUv);

            // 2. Main Oil Tank Body & Bolted Lid Flange
            b.AddBoxUniformUv(-0.42f, 0.14f, -0.34f, 0.42f, 1.45f, 0.34f, darkUv);
            b.AddBoxUniformUv(-0.44f, 0.14f, -0.36f, -0.38f, 1.45f, -0.30f, steelUv);
            b.AddBoxUniformUv(0.38f, 0.14f, -0.36f, 0.44f, 1.45f, -0.30f, steelUv);
            b.AddBoxUniformUv(-0.44f, 0.14f, 0.30f, -0.38f, 1.45f, 0.36f, steelUv);
            b.AddBoxUniformUv(0.38f, 0.14f, 0.30f, 0.44f, 1.45f, 0.36f, steelUv);
            b.AddBoxUniformUv(-0.46f, 1.45f, -0.38f, 0.46f, 1.50f, 0.38f, steelUv);
            b.AddBoxUniformUv(-0.44f, 1.50f, -0.36f, 0.44f, 1.54f, 0.36f, darkUv);
            for (int i = 0; i < 6; i++)
            {
                float bx = -0.38f + i * 0.152f;
                b.AddCylinderY(bx, -0.36f, 1.50f, 1.525f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
                b.AddCylinderY(bx, 0.36f, 1.50f, 1.525f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
            }
            for (int j = 0; j < 2; j++)
            {
                float bz = -0.15f + j * 0.30f;
                b.AddCylinderY(-0.44f, bz, 1.50f, 1.525f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
                b.AddCylinderY(0.44f, bz, 1.50f, 1.525f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
            }
            b.AddCylinderZ(0.28f, 0.22f, -0.40f, -0.34f, 0.035f, 0.035f, 8, 0f, true, true, steelUv);
            b.AddCylinderZ(0.28f, 0.22f, -0.42f, -0.40f, 0.050f, 0.050f, 6, 0f, true, true, darkUv);

            // 3. External Oil Cooling Radiator Fin Banks
            float[] radX = { -0.42f, 0.42f };
            foreach (float rx in radX)
            {
                float dir = rx < 0 ? -1f : 1f;
                b.AddCylinderZ(rx + dir * 0.12f, 1.30f, -0.28f, 0.28f, 0.040f, 0.040f, 12, 0f, true, true, steelUv);
                b.AddCylinderZ(rx + dir * 0.12f, 0.35f, -0.28f, 0.28f, 0.040f, 0.040f, 12, 0f, true, true, steelUv);
                b.AddCylinderX(1.30f, 0.0f, rx, rx + dir * 0.12f, 0.035f, 0.035f, 8, 0f, true, true, steelUv);
                b.AddCylinderX(0.35f, 0.0f, rx, rx + dir * 0.12f, 0.035f, 0.035f, 8, 0f, true, true, steelUv);
                for (int fin = 0; fin < 8; fin++)
                {
                    float fz = -0.24f + fin * 0.068f;
                    float x0 = dir > 0 ? rx + 0.02f : rx - 0.22f;
                    float x1 = dir > 0 ? rx + 0.22f : rx - 0.02f;
                    b.AddBoxUniformUv(x0, 0.28f, fz - 0.006f, x1, 1.37f, fz + 0.006f, steelUv);
                    b.AddBoxUniformUv(dir > 0 ? x1 - 0.012f : x0, 0.26f, fz - 0.012f, dir > 0 ? x1 : x0 + 0.012f, 1.39f, fz + 0.012f, darkUv);
                }
            }

            // 4. Conservator Expansion Tank & Buchholz Relay
            b.AddBoxUniformUv(-0.30f, 1.54f, 0.15f, -0.22f, 1.70f, 0.25f, steelUv);
            b.AddBoxUniformUv(0.22f, 1.54f, 0.15f, 0.30f, 1.70f, 0.25f, steelUv);
            b.AddCylinderX(1.78f, 0.20f, -0.36f, 0.36f, 0.11f, 0.11f, 16, 0f, true, true, steelUv);
            b.AddDomeY(-0.36f, 1.78f, 0.20f, 0.11f, 0.03f, false, 4, 12, steelUv);
            b.AddDomeY(0.36f, 1.78f, 0.20f, 0.11f, 0.03f, true, 4, 12, steelUv);
            b.AddCylinderY(0f, 0.20f, 1.54f, 1.68f, 0.028f, 0.028f, 8, 0f, true, true, steelUv);
            b.AddBoxUniformUv(-0.05f, 1.58f, 0.15f, 0.05f, 1.66f, 0.25f, darkUv);
            b.AddCylinderZ(0.26f, 1.78f, 0.08f, 0.10f, 0.035f, 0.035f, 10, 0f, true, true, steelUv);
            b.AddCylinderY(0.38f, 0.20f, 1.35f, 1.62f, 0.035f, 0.035f, 10, 0f, true, true, darkUv);
            b.AddCylinderX(1.62f, 0.20f, 0.34f, 0.38f, 0.015f, 0.015f, 6, 0f, true, true, steelUv);

            // 5. Porcelain High-Voltage Bushings (3 Primary HV Bushings on Top)
            float[] hvX = { -0.24f, 0.0f, 0.24f };
            const float hvZ = -0.12f;
            foreach (float hx in hvX)
            {
                b.AddCylinderY(hx, hvZ, 1.54f, 1.62f, 0.085f, 0.080f, 12, 0f, true, true, steelUv);
                b.AddCylinderY(hx, hvZ, 1.62f, 1.64f, 0.095f, 0.095f, 6, 0f, true, true, darkUv);
                b.AddCylinderY(hx, hvZ, 1.64f, 2.12f, 0.038f, 0.028f, 16, 0f, false, false, darkUv);
                for (int shed = 0; shed < 4; shed++)
                {
                    float sy = 1.70f + shed * 0.095f;
                    b.AddCylinderY(hx, hvZ, sy - 0.015f, sy, 0.075f - shed * 0.005f, 0.040f, 16, 0f, true, true, darkUv);
                    b.AddCylinderY(hx, hvZ, sy, sy + 0.012f, 0.040f, 0.040f, 12, 0f, false, false, darkUv);
                }
                b.AddCylinderY(hx, hvZ, 2.12f, 2.16f, 0.032f, 0.032f, 8, 0f, true, true, steelUv);
                b.AddBoxUniformUv(hx - 0.025f, 2.16f, hvZ - 0.015f, hx + 0.025f, 2.22f, hvZ + 0.015f, steelUv);
                b.AddCylinderZ(hx - 0.012f, 2.19f, hvZ - 0.025f, hvZ + 0.025f, 0.006f, 0.006f, 6, 0f, true, true, darkUv);
                b.AddCylinderZ(hx + 0.012f, 2.19f, hvZ - 0.025f, hvZ + 0.025f, 0.006f, 0.006f, 6, 0f, true, true, darkUv);
            }

            // 4 Low-Voltage Secondary Bushings
            for (int lv = 0; lv < 4; lv++)
            {
                float lx = -0.225f + lv * 0.15f;
                const float lz = 0.02f;
                b.AddCylinderY(lx, lz, 1.54f, 1.58f, 0.045f, 0.045f, 10, 0f, true, true, steelUv);
                b.AddCylinderY(lx, lz, 1.58f, 1.78f, 0.024f, 0.020f, 12, 0f, false, false, darkUv);
                b.AddCylinderY(lx, lz, 1.63f, 1.65f, 0.042f, 0.024f, 12, 0f, true, true, darkUv);
                b.AddCylinderY(lx, lz, 1.71f, 1.73f, 0.038f, 0.022f, 12, 0f, true, true, darkUv);
                b.AddCylinderY(lx, lz, 1.78f, 1.83f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
            }

            // 6. Marshalling Box, Access Doors & Warning Placard
            b.AddBoxUniformUv(-0.32f, 0.50f, -0.42f, 0.32f, 1.15f, -0.34f, steelUv);
            b.AddBoxUniformUv(-0.30f, 0.52f, -0.435f, 0.30f, 1.13f, -0.415f, darkUv);
            b.AddBoxUniformUv(-0.005f, 0.52f, -0.440f, 0.005f, 1.13f, -0.425f, steelUv);
            b.AddCylinderZ(0f, 0.82f, -0.460f, -0.430f, 0.018f, 0.018f, 8, 0f, true, true, steelUv);
            b.AddBoxUniformUv(-0.05f, 0.81f, -0.470f, 0.05f, 0.83f, -0.455f, steelUv);
            b.AddBoxUniformUv(-0.24f, 0.90f, -0.442f, -0.06f, 1.06f, -0.434f, hazardUv);
            b.AddBoxUniformUv(0.06f, 0.90f, -0.442f, 0.24f, 1.06f, -0.434f, steelUv);
            b.AddCylinderZ(0.18f, 0.68f, -0.455f, -0.430f, 0.040f, 0.040f, 12, 0f, true, true, steelUv);
            b.AddCylinderZ(0.18f, 0.68f, -0.460f, -0.452f, 0.032f, 0.032f, 10, 0f, true, true, darkUv);

            b.Save(path);
        }

        private static void BuildOverheadGantry(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Heavy Structural Overhead Gantry Carriage & Hoist Hook");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            b.BeginObject("OverheadGantry");

            // 1. Dual Heavy Structural Bridge I-Beams (Span X = -1.20 to +1.20m)
            float[] beamZ = { -0.32f, 0.32f };
            foreach (float bz in beamZ)
            {
                b.AddBoxUniformUv(-1.20f, 0.94f, bz - 0.12f, 1.20f, 1.00f, bz + 0.12f, steelUv);
                b.AddBoxUniformUv(-1.20f, 0.74f, bz - 0.02f, 1.20f, 0.94f, bz + 0.02f, darkUv);
                b.AddBoxUniformUv(-1.20f, 0.68f, bz - 0.12f, 1.20f, 0.74f, bz + 0.12f, steelUv);
                for (int stiff = 0; stiff < 7; stiff++)
                {
                    float sx = -0.90f + stiff * 0.30f;
                    b.AddBoxUniformUv(sx - 0.01f, 0.74f, bz - 0.10f, sx + 0.01f, 0.94f, bz + 0.10f, steelUv);
                }
            }
            float[] endX = { -1.18f, 1.18f };
            foreach (float ex in endX)
            {
                float dir = ex < 0 ? -1f : 1f;
                b.AddBoxUniformUv(ex - 0.05f, 0.65f, -0.48f, ex + 0.05f, 1.02f, 0.48f, steelUv);
                b.AddCylinderX(0.72f, -0.32f, ex + dir * 0.05f, ex + dir * 0.10f, 0.045f, 0.045f, 10, 0f, true, true, darkUv);
                b.AddCylinderX(0.72f, 0.32f, ex + dir * 0.05f, ex + dir * 0.10f, 0.045f, 0.045f, 10, 0f, true, true, darkUv);
            }

            // 2. Motorized Trolley Frame & Flanged Wheels
            b.AddBoxUniformUv(-0.45f, 0.72f, -0.38f, 0.45f, 0.78f, 0.38f, steelUv);
            float[] wX = { -0.32f, 0.32f };
            float[] wZ = { -0.32f, 0.32f };
            foreach (float wx in wX)
            {
                foreach (float wz in wZ)
                {
                    b.AddBoxUniformUv(wx - 0.05f, 0.73f, wz - 0.04f, wx + 0.05f, 0.81f, wz + 0.04f, steelUv);
                    b.AddCylinderX(0.76f, wz, wx - 0.08f, wx + 0.08f, 0.018f, 0.018f, 8, 0f, true, true, steelUv);
                    b.AddCylinderZ(wx, 0.76f, wz - 0.04f, wz + 0.04f, 0.065f, 0.065f, 16, 0f, true, true, steelUv);
                    b.AddCylinderZ(wx, 0.76f, wz - 0.048f, wz - 0.040f, 0.082f, 0.082f, 16, 0f, true, true, darkUv);
                    b.AddCylinderZ(wx, 0.76f, wz + 0.040f, wz + 0.048f, 0.082f, 0.082f, 16, 0f, true, true, darkUv);
                }
            }

            // 3. Hoist Drive Motor, Brake & Grooved Wire Rope Drum
            b.AddCylinderX(0.88f, 0.22f, -0.42f, -0.10f, 0.12f, 0.12f, 16, 0f, true, true, darkUv);
            for (int mf = 0; mf < 8; mf++)
            {
                float ma = mf * Mathf.PI / 4f;
                float my = 0.88f + Mathf.Sin(ma) * 0.125f;
                float mz = 0.22f + Mathf.Cos(ma) * 0.125f;
                b.AddBoxUniformUv(-0.40f, my - 0.006f, mz - 0.006f, -0.12f, my + 0.006f, mz + 0.006f, steelUv);
            }
            b.AddCylinderX(0.88f, 0.22f, -0.48f, -0.42f, 0.13f, 0.13f, 12, 0f, true, true, steelUv);
            b.AddBoxUniformUv(-0.10f, 0.75f, 0.08f, 0.08f, 1.02f, 0.32f, steelUv);
            b.AddCylinderX(0.88f, -0.10f, -0.32f, 0.32f, 0.13f, 0.13f, 18, 0f, true, true, darkUv);
            for (int gw = 0; gw < 14; gw++)
            {
                float gx = -0.28f + gw * 0.042f;
                b.AddCylinderX(0.88f, -0.10f, gx - 0.008f, gx + 0.008f, 0.138f, 0.138f, 16, 0f, false, false, steelUv);
            }
            b.AddBoxUniformUv(-0.38f, 0.74f, -0.20f, -0.32f, 0.98f, -0.00f, steelUv);
            b.AddBoxUniformUv(0.32f, 0.74f, -0.20f, 0.38f, 0.98f, -0.00f, steelUv);

            // 4. Dropping Wire Ropes to Lower Sheave Pulley Block
            b.AddCylinderY(-0.12f, -0.10f, 0.28f, 0.88f, 0.008f, 0.008f, 8, 0f, true, true, steelUv);
            b.AddCylinderY(0.12f, -0.10f, 0.28f, 0.88f, 0.008f, 0.008f, 8, 0f, true, true, steelUv);

            // 5. Traveling Sheave Pulley Block
            const float blockY = 0.24f, blockZ = -0.10f;
            b.AddBoxUniformUv(-0.16f, blockY - 0.12f, blockZ - 0.08f, 0.16f, blockY + 0.08f, blockZ - 0.05f, hazardUv);
            b.AddBoxUniformUv(-0.16f, blockY - 0.12f, blockZ + 0.05f, 0.16f, blockY + 0.08f, blockZ + 0.08f, hazardUv);
            b.AddCylinderZ(0f, blockY, blockZ - 0.10f, blockZ + 0.10f, 0.024f, 0.024f, 8, 0f, true, true, steelUv);
            b.AddCylinderZ(0f, blockY, blockZ - 0.11f, blockZ - 0.10f, 0.008f, 0.008f, 6, 0f, true, true, steelUv);
            b.AddCylinderZ(-0.06f, blockY, blockZ - 0.045f, blockZ + 0.045f, 0.075f, 0.075f, 16, 0f, true, true, steelUv);
            b.AddCylinderZ(0.06f, blockY, blockZ - 0.045f, blockZ + 0.045f, 0.075f, 0.075f, 16, 0f, true, true, steelUv);
            b.AddBoxUniformUv(-0.08f, blockY - 0.16f, blockZ - 0.06f, 0.08f, blockY - 0.10f, blockZ + 0.06f, steelUv);
            b.AddCylinderY(0f, blockZ, blockY - 0.20f, blockY - 0.16f, 0.038f, 0.038f, 12, 0f, true, true, darkUv);

            // 6. Heavy Forged Steel Crane Hook Assembly
            const float hookTopY = blockY - 0.20f;
            b.AddCylinderY(0f, blockZ, hookTopY - 0.08f, hookTopY, 0.032f, 0.032f, 12, 0f, true, true, steelUv);
            b.AddTorusZ(0f, hookTopY - 0.18f, blockZ, 0.09f, 0.028f, 16, 8);
            b.AddCylinderY(0.09f, blockZ, hookTopY - 0.16f, hookTopY - 0.08f, 0.024f, 0.012f, 10, 0f, true, true, steelUv);
            b.AddBoxUniformUv(-0.02f, hookTopY - 0.12f, blockZ - 0.008f, 0.09f, hookTopY - 0.10f, blockZ + 0.008f, steelUv);

            b.Save(path);
        }

        private static void BuildCableTray(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Modular Perforated Cable Tray & High-Voltage Trunk");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            b.BeginObject("CableTray");

            // 1. C-Channel Siderails (Left & Right)
            float[] sideX = { -0.25f, 0.25f };
            foreach (float sx in sideX)
            {
                b.AddBoxUniformUv(sx - 0.008f, 0.00f, 0.0f, sx + 0.008f, 0.12f, 3.0f, steelUv);
                b.AddBoxUniformUv(sx < 0 ? sx : sx - 0.035f, 0.11f, 0.0f, sx < 0 ? sx + 0.035f : sx, 0.12f, 3.0f, steelUv);
                b.AddBoxUniformUv(sx < 0 ? sx : sx - 0.035f, 0.00f, 0.0f, sx < 0 ? sx + 0.035f : sx, 0.01f, 3.0f, steelUv);
                for (int p = 0; p < 15; p++)
                {
                    float pz = 0.10f + p * 0.19f;
                    b.AddBoxUniformUv(sx - 0.012f, 0.03f, pz, sx + 0.012f, 0.09f, pz + 0.10f, darkUv);
                }
            }

            // 2. Transverse Ladder Rungs (10 rungs along length)
            for (int r = 0; r < 10; r++)
            {
                float rz = 0.15f + r * 0.30f;
                b.AddCylinderX(0.02f, rz, -0.24f, 0.24f, 0.012f, 0.012f, 8, 0f, true, true, steelUv);
                b.AddBoxUniformUv(-0.245f, 0.008f, rz - 0.02f, -0.235f, 0.04f, rz + 0.02f, darkUv);
                b.AddBoxUniformUv(0.235f, 0.008f, rz - 0.02f, 0.245f, 0.04f, rz + 0.02f, darkUv);
            }

            // End Splice Plates
            float[] endZ = { 0.01f, 2.99f };
            foreach (float ez in endZ)
            {
                foreach (float sx in sideX)
                {
                    b.AddBoxUniformUv(sx - 0.015f, 0.015f, ez - 0.03f, sx + 0.015f, 0.105f, ez + 0.03f, steelUv);
                    b.AddCylinderX(0.04f, ez - 0.015f, sx - 0.022f, sx + 0.022f, 0.007f, 0.007f, 6, 0f, true, true, steelUv);
                    b.AddCylinderX(0.08f, ez + 0.015f, sx - 0.022f, sx + 0.022f, 0.007f, 0.007f, 6, 0f, true, true, steelUv);
                }
            }

            // 3. Dense Packed Industrial Cabling Runs
            // Bundle A: 3-Phase Heavy Armored High-Voltage Power Cables
            float[] hvX = { -0.16f, -0.09f, -0.02f };
            foreach (float hx in hvX)
            {
                b.AddCylinderZ(hx, 0.048f, 0.0f, 3.0f, 0.026f, 0.026f, 12, 0f, false, false, darkUv);
                for (int c = 0; c < 30; c++)
                {
                    float cz = 0.05f + c * 0.10f;
                    b.AddCylinderZ(hx, 0.048f, cz - 0.008f, cz + 0.008f, 0.029f, 0.029f, 10, 0f, false, false, steelUv);
                }
            }

            // Bundle B: Cryogenic Sensor / Control Multicore Line
            b.AddCylinderZ(0.06f, 0.042f, 0.0f, 3.0f, 0.018f, 0.018f, 10, 0f, false, false, steelUv);

            // Bundle C: High-Speed Fiber Optic Bundle
            float[] foX = { 0.12f, 0.15f, 0.18f };
            float[] foY = { 0.035f, 0.055f, 0.038f };
            for (int fo = 0; fo < 3; fo++)
            {
                b.AddCylinderZ(foX[fo], foY[fo], 0.0f, 3.0f, 0.009f, 0.009f, 8, 0f, false, false, steelUv);
            }

            // Bundle D: Bare Copper Grounding Conductor
            b.AddCylinderZ(-0.23f, 0.06f, 0.0f, 3.0f, 0.006f, 0.006f, 6, 0f, false, false, steelUv);

            // 4. Cable Zip-Ties & Hold-Down Straps
            for (int r = 0; r < 10; r++)
            {
                float rz = 0.15f + r * 0.30f;
                b.AddBoxUniformUv(-0.19f, 0.076f, rz - 0.008f, 0.20f, 0.084f, rz + 0.008f, darkUv);
                b.AddBoxUniformUv(-0.06f, 0.082f, rz - 0.010f, -0.04f, 0.092f, rz + 0.010f, steelUv);
            }

            // 5. Ceiling Trapeze Suspension Hangers
            float[] trapZ = { 0.50f, 2.50f };
            foreach (float tz in trapZ)
            {
                b.AddBoxUniformUv(-0.32f, -0.04f, tz - 0.025f, 0.32f, -0.005f, tz + 0.025f, steelUv);
                float[] rodX = { -0.29f, 0.29f };
                foreach (float rx in rodX)
                {
                    b.AddCylinderY(rx, tz, -0.04f, 0.50f, 0.008f, 0.008f, 8, 0f, true, true, steelUv);
                    b.AddCylinderY(rx, tz, -0.055f, -0.040f, 0.015f, 0.015f, 6, 0f, true, true, steelUv);
                    b.AddCylinderY(rx, tz, -0.005f, 0.010f, 0.015f, 0.015f, 6, 0f, true, true, steelUv);
                }
            }

            b.Save(path);
        }

        private static void BuildFireExtinguisher(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Wall-Mounted Pressurized Halon/CO2 Fire Extinguisher");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 steelUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            b.BeginObject("FireExtinguisher");

            const float cylZ = 0.0f;
            const float cylR = 0.085f;

            // 1. High-Pressure Cylinder Vessel
            b.AddCylinderY(0f, cylZ, 0.02f, 0.08f, cylR, cylR, 18, 0f, true, true, darkUv);
            b.AddDomeY(0f, 0.08f, cylZ, cylR, 0.04f, false, 4, 18, darkUv);
            b.AddCylinderY(0f, cylZ, 0.08f, 0.48f, cylR, cylR, 18, 0f, false, false, hazardUv);
            b.AddDomeY(0f, 0.48f, cylZ, cylR, 0.06f, true, 6, 18, hazardUv);
            b.AddCylinderY(0f, cylZ, 0.54f, 0.58f, 0.032f, 0.032f, 12, 0f, true, true, steelUv);
            b.AddCylinderY(0f, cylZ, 0.22f, 0.38f, cylR + 0.002f, cylR + 0.002f, 18, 0f, false, false, steelUv);

            // 2. Brass Discharge Valve Body & Operating Levers
            b.AddBoxUniformUv(-0.025f, 0.58f, -0.04f, 0.025f, 0.64f, 0.04f, steelUv);
            b.AddCylinderY(0f, 0f, 0.58f, 0.64f, 0.025f, 0.025f, 8, 0f, true, true, steelUv);
            b.AddBoxUniformUv(-0.015f, 0.62f, 0.00f, 0.015f, 0.64f, 0.12f, darkUv);
            b.AddBoxUniformUv(-0.015f, 0.58f, 0.10f, 0.015f, 0.63f, 0.12f, darkUv);
            b.AddCylinderX(0.635f, 0.02f, -0.02f, 0.02f, 0.006f, 0.006f, 8, 0f, true, true, steelUv);
            b.AddBoxUniformUv(-0.016f, 0.64f, -0.01f, 0.016f, 0.655f, 0.11f, darkUv);
            b.AddBoxUniformUv(-0.018f, 0.638f, 0.09f, 0.018f, 0.658f, 0.12f, darkUv);
            b.AddCylinderX(0.630f, 0.05f, -0.035f, 0.035f, 0.004f, 0.004f, 8, 0f, true, true, steelUv);
            b.AddTorusX(0.045f, 0.630f, 0.05f, 0.018f, 0.003f, 12, 6);
            b.AddBoxUniformUv(0.035f, 0.605f, 0.045f, 0.045f, 0.625f, 0.055f, hazardUv);

            // 3. Miniature Bourdon Pressure Gauge
            b.AddCylinderZ(0f, 0.61f, -0.075f, -0.04f, 0.012f, 0.012f, 6, 0f, true, true, steelUv);
            b.AddCylinderZ(0f, 0.61f, -0.095f, -0.075f, 0.024f, 0.024f, 12, 0f, true, true, steelUv);
            b.AddCylinderZ(0f, 0.61f, -0.098f, -0.094f, 0.020f, 0.020f, 10, 0f, true, true, darkUv);
            b.AddBoxUniformUv(-0.002f, 0.608f, -0.100f, 0.010f, 0.620f, -0.096f, steelUv);

            // 4. Flexible Discharge Hose & Flared Horn / Nozzle
            b.AddCylinderX(0.60f, -0.01f, 0.025f, 0.065f, 0.012f, 0.012f, 8, 0f, true, true, steelUv);
            b.AddCylinderZ(0.065f, 0.60f, -0.01f, 0.03f, 0.010f, 0.010f, 8, 0f, true, true, steelUv);
            b.AddCylinderY(0.082f, 0.02f, 0.16f, 0.60f, 0.011f, 0.011f, 10, 0f, true, true, darkUv);
            b.AddCylinderZ(0.078f, 0.16f, -0.02f, 0.04f, 0.011f, 0.011f, 8, 0f, true, true, darkUv);
            b.AddBoxUniformUv(cylR - 0.005f, 0.30f, 0.00f, cylR + 0.015f, 0.325f, 0.04f, steelUv);
            b.AddCylinderY(0.078f, -0.02f, 0.18f, 0.28f, 0.014f, 0.028f, 12, 0f, true, true, darkUv);
            b.AddCylinderY(0.078f, -0.02f, 0.28f, 0.30f, 0.028f, 0.030f, 12, 0f, true, true, steelUv);

            // 5. Heavy Quick-Release Wall Bracket
            b.AddBoxUniformUv(-0.04f, 0.10f, 0.115f, 0.04f, 0.52f, 0.125f, steelUv);
            b.AddCylinderZ(0f, 0.14f, 0.110f, 0.125f, 0.008f, 0.008f, 6, 0f, true, true, darkUv);
            b.AddCylinderZ(0f, 0.48f, 0.110f, 0.125f, 0.008f, 0.008f, 6, 0f, true, true, darkUv);
            b.AddBoxUniformUv(-0.05f, 0.03f, 0.04f, 0.05f, 0.05f, 0.12f, steelUv);
            b.AddBoxUniformUv(-0.05f, 0.05f, 0.04f, 0.05f, 0.09f, 0.055f, steelUv);
            b.AddTorusY(0f, 0.36f, cylZ, cylR + 0.006f, 0.004f, 16, 6);
            b.AddBoxUniformUv(-0.02f, 0.345f, -cylR - 0.018f, 0.02f, 0.375f, -cylR - 0.006f, steelUv);
            b.AddBoxUniformUv(-0.015f, 0.340f, -cylR - 0.024f, 0.015f, 0.360f, -cylR - 0.014f, hazardUv);

            b.Save(path);
        }

        private static void BuildFuse(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Heavy Industrial Ceramic Cartridge Fuse (Intact)");
            Vector4 ceramicUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 brassUv = new Vector4(0.20f, 0.75f, 0.40f, 0.95f);
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 copperUv = new Vector4(0.50f, 0.50f, 0.80f, 0.80f);
            Vector4 redUv = new Vector4(0.00f, 0.00f, 0.10f, 0.10f);

            // Object 1: Ceramic Cartridge Body
            b.BeginObject("Fuse_CeramicBody");
            // Heavy ceramic barrel
            b.AddBeveledCylinderY(0f, 0f, -0.045f, 0.045f, 0.022f, 0.002f, 24, 0f, false, false, ceramicUv);
            // Label / spec band recess in center
            b.AddCylinderY(0f, 0f, -0.020f, 0.020f, 0.0224f, 0.0224f, 24, 0f, false, false, darkUv);
            // Glazed ring shoulders
            b.AddTorusY(0f, -0.035f, 0f, 0.0222f, 0.0012f, 24, 8);
            b.AddTorusY(0f, 0.035f, 0f, 0.0222f, 0.0012f, 24, 8);
            // Sight window aperture frame
            b.AddBoxUniformUv(-0.008f, -0.015f, 0.020f, 0.008f, 0.015f, 0.0228f, darkUv);

            // Object 2: Brass End Caps & Terminal Blades
            b.BeginObject("Fuse_BrassCaps");
            // Lower brass end cap with beveled rim
            b.AddBeveledCylinderY(0f, 0f, -0.075f, -0.045f, 0.024f, 0.003f, 24, 0f, true, false, brassUv);
            // Lower ferrule crimp ring
            b.AddTorusY(0f, -0.048f, 0f, 0.0245f, 0.0015f, 24, 8);
            // Lower terminal contact blade tab (heavy brass knife blade)
            b.AddBeveledBox(-0.0035f, -0.098f, -0.015f, 0.0035f, -0.075f, 0.015f, 0.001f, brassUv);
            // Mounting bolt hole through lower blade
            b.AddCylinderX(-0.086f, 0f, -0.004f, 0.004f, 0.0035f, 0.0035f, 12, 0f, true, true, darkUv);

            // Upper brass end cap with beveled rim
            b.AddBeveledCylinderY(0f, 0f, 0.045f, 0.075f, 0.024f, 0.003f, 24, 0f, false, true, brassUv);
            // Upper ferrule crimp ring
            b.AddTorusY(0f, 0.048f, 0f, 0.0245f, 0.0015f, 24, 8);
            // Upper terminal contact blade tab
            b.AddBeveledBox(-0.0035f, 0.075f, -0.015f, 0.0035f, 0.098f, 0.015f, 0.001f, brassUv);
            // Mounting bolt hole through upper blade
            b.AddCylinderX(0.086f, 0f, -0.004f, 0.004f, 0.0035f, 0.0035f, 12, 0f, true, true, darkUv);

            // Knurled tactile grip ridges around brass caps
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI * 2f / 16f;
                float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                b.AddBoxUniformUv(ca * 0.024f - 0.001f, -0.070f, sa * 0.024f - 0.001f,
                                  ca * 0.024f + 0.001f, -0.052f, sa * 0.024f + 0.001f, brassUv);
                b.AddBoxUniformUv(ca * 0.024f - 0.001f, 0.052f, sa * 0.024f - 0.001f,
                                  ca * 0.024f + 0.001f, 0.070f, sa * 0.024f + 0.001f, brassUv);
            }

            // Object 3: Fuse Element (Intact silver/copper element wire & status indicator)
            b.BeginObject("Fuse_Element");
            // Visible fuse element strip inside sight window
            b.AddBeveledBox(-0.002f, -0.038f, 0.016f, 0.002f, 0.038f, 0.019f, 0.0006f, copperUv);
            // Calibrated constriction notches on element strip
            b.AddBeveledBox(-0.003f, -0.004f, 0.015f, 0.003f, 0.004f, 0.020f, 0.0005f, copperUv);
            // Intact flush spring indicator pin at top cap
            b.AddBeveledCylinderY(0f, 0f, 0.075f, 0.080f, 0.006f, 0.001f, 16, 0f, false, true, redUv);

            b.Save(path);
        }

        private static void BuildFuseBlown(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Heavy Industrial Ceramic Cartridge Fuse (Blown & Charred)");
            Vector4 ceramicUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 brassUv = new Vector4(0.20f, 0.75f, 0.40f, 0.95f);
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 copperUv = new Vector4(0.50f, 0.50f, 0.80f, 0.80f);
            Vector4 redUv = new Vector4(0.00f, 0.00f, 0.10f, 0.10f);

            // Object 1: Ceramic Cartridge Body
            b.BeginObject("Fuse_CeramicBody");
            // Heavy ceramic barrel
            b.AddBeveledCylinderY(0f, 0f, -0.045f, 0.045f, 0.022f, 0.002f, 24, 0f, false, false, ceramicUv);
            // Label band
            b.AddCylinderY(0f, 0f, -0.020f, 0.020f, 0.0224f, 0.0224f, 24, 0f, false, false, darkUv);
            b.AddTorusY(0f, -0.035f, 0f, 0.0222f, 0.0012f, 24, 8);
            b.AddTorusY(0f, 0.035f, 0f, 0.0222f, 0.0012f, 24, 8);
            // Sight window aperture frame
            b.AddBoxUniformUv(-0.008f, -0.015f, 0.020f, 0.008f, 0.015f, 0.0228f, darkUv);

            // Object 2: Brass End Caps & Terminal Blades (Heat-discolored)
            b.BeginObject("Fuse_BrassCaps");
            b.AddBeveledCylinderY(0f, 0f, -0.075f, -0.045f, 0.024f, 0.003f, 24, 0f, true, false, brassUv);
            b.AddTorusY(0f, -0.048f, 0f, 0.0245f, 0.0015f, 24, 8);
            b.AddBeveledBox(-0.0035f, -0.098f, -0.015f, 0.0035f, -0.075f, 0.015f, 0.001f, brassUv);
            b.AddCylinderX(-0.086f, 0f, -0.004f, 0.004f, 0.0035f, 0.0035f, 12, 0f, true, true, darkUv);

            b.AddBeveledCylinderY(0f, 0f, 0.045f, 0.075f, 0.024f, 0.003f, 24, 0f, false, true, brassUv);
            b.AddTorusY(0f, 0.048f, 0f, 0.0245f, 0.0015f, 24, 8);
            b.AddBeveledBox(-0.0035f, 0.075f, -0.015f, 0.0035f, 0.098f, 0.015f, 0.001f, brassUv);
            b.AddCylinderX(0.086f, 0f, -0.004f, 0.004f, 0.0035f, 0.0035f, 12, 0f, true, true, darkUv);

            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI * 2f / 16f;
                float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                b.AddBoxUniformUv(ca * 0.024f - 0.001f, -0.070f, sa * 0.024f - 0.001f,
                                  ca * 0.024f + 0.001f, -0.052f, sa * 0.024f + 0.001f, brassUv);
                b.AddBoxUniformUv(ca * 0.024f - 0.001f, 0.052f, sa * 0.024f - 0.001f,
                                  ca * 0.024f + 0.001f, 0.070f, sa * 0.024f + 0.001f, brassUv);
            }

            // Object 3: Charred Scorch Marks & Vaporized Element & Popped Indicator Pin
            b.BeginObject("Fuse_Scorch");
            // Heavy black blast scorch marks around cartridge midsection
            b.AddCylinderY(0f, 0f, -0.028f, 0.028f, 0.0227f, 0.0227f, 24, 0f, false, false, darkUv);
            // Secondary scorch plume expanding toward upper cap
            b.AddCylinderY(0f, 0f, 0.028f, 0.048f, 0.0232f, 0.0245f, 24, 0f, false, false, darkUv);
            // Ruptured/vaporized element wire stubs (melted beads at ends with void in center)
            b.AddBeveledBox(-0.002f, -0.038f, 0.016f, 0.002f, -0.012f, 0.019f, 0.0006f, darkUv);
            b.AddDomeY(0f, -0.012f, 0.0175f, 0.0035f, 0.003f, true, 4, 8, darkUv);
            b.AddBeveledBox(-0.002f, 0.012f, 0.016f, 0.002f, 0.038f, 0.019f, 0.0006f, darkUv);
            b.AddDomeY(0f, 0.012f, 0.0175f, 0.0035f, 0.003f, false, 4, 8, darkUv);
            // Popped/extended red trip indicator pin showing fuse has blown
            b.AddBeveledCylinderY(0f, 0f, 0.075f, 0.096f, 0.006f, 0.001f, 16, 0f, false, true, redUv);
            // Blackened charred tip on popped pin
            b.AddCylinderY(0f, 0f, 0.093f, 0.096f, 0.0062f, 0.0062f, 16, 0f, false, true, darkUv);

            b.Save(path);
        }

        private static void BuildKnifeSwitch(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Dual-Blade High-Voltage Knife Switch");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 copperUv = new Vector4(0.50f, 0.50f, 0.80f, 0.80f);
            Vector4 brassUv = new Vector4(0.20f, 0.75f, 0.40f, 0.95f);
            Vector4 redUv = new Vector4(0.00f, 0.00f, 0.10f, 0.10f);
            Vector4 ceramicUv = new Vector4(0.08f, 0.60f, 0.92f, 0.72f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);

            // Object 1: Base Slate / Phenolic Insulator Slab
            b.BeginObject("KnifeSwitch_Base");
            // Heavy beveled mounting base slab
            b.AddBeveledBox(-0.14f, -0.19f, -0.030f, 0.14f, 0.19f, 0.0f, 0.005f, darkUv);
            // 4 Corner wall standoff mounting lugs
            float[] cx = { -0.115f, 0.115f };
            float[] cy = { -0.165f, 0.165f };
            foreach (float x in cx)
            {
                foreach (float y in cy)
                {
                    b.AddBeveledCylinderZ(x, y, -0.045f, -0.030f, 0.014f, 0.002f, 16, 0f, true, false, darkUv);
                    b.AddCylinderZ(x, y, -0.045f, -0.025f, 0.006f, 0.006f, 12, 0f, true, true, brassUv);
                }
            }
            // Warning hazard banner decal placard
            b.AddBoxUniformUv(-0.08f, -0.180f, 0.001f, 0.08f, -0.155f, 0.003f, hazardUv);

            // Object 2: Arc Chute Barriers (Ceramic flashover dividers)
            b.BeginObject("KnifeSwitch_ArcBarriers");
            // 3 Heavy vertical insulating fins separating Phase A, Phase B, and outer perimeter
            float[] barrierX = { -0.125f, 0.0f, 0.125f };
            foreach (float bx in barrierX)
            {
                b.AddBeveledBox(bx - 0.005f, -0.13f, 0.0f, bx + 0.005f, 0.17f, 0.135f, 0.002f, ceramicUv);
                for (int r = 0; r < 4; r++)
                {
                    float ry = -0.08f + r * 0.06f;
                    b.AddBeveledBox(bx - 0.008f, ry - 0.006f, 0.03f, bx + 0.008f, ry + 0.006f, 0.12f, 0.001f, ceramicUv);
                }
            }

            // Object 3: Copper Contact Jaws (Stationary)
            b.BeginObject("KnifeSwitch_CopperJaws");
            float[] phaseX = { -0.062f, 0.062f };
            foreach (float px in phaseX)
            {
                // Lower hinge pivot pedestal
                b.AddBeveledBox(px - 0.016f, -0.130f, 0.001f, px + 0.016f, -0.080f, 0.036f, 0.002f, copperUv);
                // Hinge pivot cheeks
                b.AddBeveledBox(px - 0.016f, -0.080f, 0.008f, px - 0.007f, -0.050f, 0.036f, 0.002f, copperUv);
                b.AddBeveledBox(px + 0.007f, -0.080f, 0.008f, px + 0.016f, -0.050f, 0.036f, 0.002f, copperUv);

                // Upper stationary contact jaws (dual spring-loaded copper leaves)
                b.AddBeveledBox(px - 0.016f, 0.070f, 0.001f, px + 0.016f, 0.120f, 0.036f, 0.002f, copperUv);
                // Left contact clip leaf
                b.AddBeveledBox(px - 0.015f, 0.120f, 0.010f, px - 0.006f, 0.155f, 0.034f, 0.0015f, copperUv);
                // Right contact clip leaf
                b.AddBeveledBox(px + 0.006f, 0.120f, 0.010f, px + 0.015f, 0.155f, 0.034f, 0.0015f, copperUv);
                // Arc quenching flare horns
                b.AddBeveledBox(px - 0.020f, 0.150f, 0.008f, px - 0.010f, 0.168f, 0.036f, 0.001f, copperUv);
                b.AddBeveledBox(px + 0.010f, 0.150f, 0.008f, px + 0.020f, 0.168f, 0.036f, 0.001f, copperUv);

                // Cable terminal lugs (lower and upper)
                b.AddBeveledCylinderY(px, 0.018f, -0.160f, -0.130f, 0.012f, 0.002f, 16, 0f, true, true, copperUv);
                b.AddBeveledCylinderY(px, 0.018f, 0.120f, 0.150f, 0.012f, 0.002f, 16, 0f, true, true, copperUv);
            }

            // Object 4: Movable Knife Blades (Hinged at y = -0.065, z = 0.022)
            b.BeginObject("KnifeSwitch_Blades");
            foreach (float px in phaseX)
            {
                b.AddBeveledBox(px - 0.005f, -0.065f, 0.014f, px + 0.005f, 0.148f, 0.030f, 0.0015f, copperUv);
            }

            // Object 5: Insulated Red Throw Handle & Cross Tie Bar
            b.BeginObject("KnifeSwitch_Handle");
            // Insulated phenolic tie-bar spanning across both knife blades
            b.AddBeveledBox(-0.078f, 0.100f, 0.028f, 0.078f, 0.128f, 0.046f, 0.0025f, darkUv);
            // Handle mounting ferrule collar
            b.AddBeveledCylinderZ(0f, 0.114f, 0.046f, 0.070f, 0.018f, 0.002f, 16, 0f, false, true, darkUv);
            // Handguard safety rim
            b.AddBeveledCylinderZ(0f, 0.114f, 0.070f, 0.078f, 0.032f, 0.002f, 20, 0f, true, true, redUv);
            // Main ergonomic contoured throw grip handle (safety red)
            b.AddBeveledCylinderZ(0f, 0.114f, 0.078f, 0.180f, 0.020f, 0.003f, 20, 0f, false, true, redUv);
            // Ergonomic finger grooves around handle
            for (int g = 0; g < 3; g++)
            {
                float gz = 0.098f + g * 0.024f;
                b.AddTorusZ(0f, 0.114f, gz, 0.0205f, 0.0025f, 20, 8);
            }
            // Rounded pommel end-cap
            b.AddDomeZ(0f, 0.114f, 0.180f, 0.020f, 0.012f, true, 4, 16, redUv);

            // Object 6: Hardware Fasteners & Springs
            b.BeginObject("KnifeSwitch_Hardware");
            foreach (float px in phaseX)
            {
                // Hinge cross-pin through blade pivot
                b.AddBeveledCylinderX(-0.065f, 0.022f, px - 0.022f, px + 0.022f, 0.005f, 0.001f, 12, 0f, true, true, brassUv);
                // Jaw tension leaf spring
                b.AddBeveledCylinderX(0.135f, 0.022f, px - 0.022f, px + 0.022f, 0.004f, 0.001f, 12, 0f, true, true, brassUv);
                // Hex terminal clamping bolts
                b.AddBeveledCylinderZ(px, -0.145f, 0.028f, 0.038f, 0.007f, 0.001f, 6, 0f, true, true, brassUv);
                b.AddBeveledCylinderZ(px, 0.135f, 0.028f, 0.038f, 0.007f, 0.001f, 6, 0f, true, true, brassUv);
            }

            b.Save(path);
        }

        private static void BuildSteamValve(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Heavy Industrial 4-Spoke Cast-Iron Steam Valve");
            Vector4 redUv = new Vector4(0.00f, 0.00f, 0.10f, 0.10f);
            Vector4 brassUv = new Vector4(0.20f, 0.75f, 0.40f, 0.95f);
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 chromeUv = new Vector4(0.85f, 0.85f, 0.95f, 0.95f);

            // Object 1: Cast-Iron 4-Spoke Handwheel
            b.BeginObject("SteamValve_Wheel");
            // Heavy outer torus wheel rim (Z-facing)
            b.AddTorusZ(0f, 0f, 0.165f, 0.120f, 0.014f, 32, 12);
            // 8 Tactile finger grip scallops around the rim
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 2f / 8f;
                float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                b.AddDomeZ(ca * 0.120f, sa * 0.120f, 0.178f, 0.011f, 0.004f, true, 4, 12, redUv);
            }

            // Central wheel hub boss
            b.AddBeveledCylinderZ(0f, 0f, 0.148f, 0.180f, 0.036f, 0.003f, 24, 0f, true, true, redUv);

            // 4 Heavy cast-iron spokes at 0, 90, 180, 270 degrees
            b.AddBeveledBox(0.030f, -0.012f, 0.156f, 0.110f, 0.012f, 0.174f, 0.002f, redUv);
            b.AddBeveledBox(-0.110f, -0.012f, 0.156f, -0.030f, 0.012f, 0.174f, 0.002f, redUv);
            b.AddBeveledBox(-0.012f, 0.030f, 0.156f, 0.012f, 0.110f, 0.174f, 0.002f, redUv);
            b.AddBeveledBox(-0.012f, -0.110f, 0.156f, 0.012f, -0.030f, 0.174f, 0.002f, redUv);

            // Embossed directional arrow indicators on spokes:
            // "OPEN <-"
            b.AddExtrudedTriangleZ(new Vector2(-0.020f, 0.075f), new Vector2(-0.005f, 0.088f), new Vector2(-0.005f, 0.062f), 0.174f, 0.180f);
            b.AddBeveledBox(-0.005f, 0.070f, 0.174f, 0.025f, 0.080f, 0.180f, 0.0008f, chromeUv);
            // "SHUT ->"
            b.AddExtrudedTriangleZ(new Vector2(0.020f, -0.075f), new Vector2(0.005f, -0.062f), new Vector2(0.005f, -0.088f), 0.174f, 0.180f);
            b.AddBeveledBox(-0.025f, -0.080f, 0.174f, 0.005f, -0.070f, 0.180f, 0.0008f, chromeUv);

            // Object 2: Acme Threaded Brass Rising Stem
            b.BeginObject("SteamValve_Stem");
            b.AddCylinderZ(0f, 0f, 0.020f, 0.200f, 0.014f, 0.014f, 24, 0f, false, true, brassUv);
            // 18 Acme screw threads
            for (int t = 0; t < 18; t++)
            {
                float tz = 0.032f + t * 0.007f;
                b.AddTorusZ(0f, 0f, tz, 0.0148f, 0.0018f, 20, 6);
            }

            // Object 3: Valve Bonnet & Packing Gland Yoke Body
            b.BeginObject("SteamValve_Bonnet");
            b.AddBeveledCylinderZ(0f, 0f, 0.0f, 0.028f, 0.088f, 0.004f, 24, 0f, true, true, darkUv);
            for (int bIdx = 0; bIdx < 6; bIdx++)
            {
                float ba = bIdx * Mathf.PI * 2f / 6f;
                float bx = Mathf.Cos(ba) * 0.072f;
                float by = Mathf.Sin(ba) * 0.072f;
                b.AddBeveledCylinderZ(bx, by, 0.024f, 0.038f, 0.007f, 0.001f, 6, 0f, true, true, chromeUv);
            }
            b.AddCylinderZ(0f, 0f, 0.028f, 0.075f, 0.052f, 0.038f, 24, 0f, false, true, darkUv);
            b.AddBeveledCylinderZ(0f, 0f, 0.070f, 0.095f, 0.040f, 0.003f, 24, 0f, true, true, darkUv);

            b.AddBeveledBox(-0.052f, -0.016f, 0.075f, -0.034f, 0.016f, 0.150f, 0.002f, darkUv);
            b.AddBeveledBox(0.034f, -0.016f, 0.075f, 0.052f, 0.016f, 0.150f, 0.002f, darkUv);
            b.AddBeveledBox(-0.052f, -0.022f, 0.140f, 0.052f, 0.022f, 0.152f, 0.002f, darkUv);

            // Object 4: Hardware: Gland Follower, Eyebolts, & Stem Locknut
            b.BeginObject("SteamValve_Hardware");
            b.AddBeveledBox(-0.045f, -0.018f, 0.092f, 0.045f, 0.018f, 0.104f, 0.002f, darkUv);
            b.AddBeveledCylinderZ(-0.036f, 0f, 0.070f, 0.115f, 0.004f, 0.001f, 12, 0f, true, true, chromeUv);
            b.AddBeveledCylinderZ(-0.036f, 0f, 0.102f, 0.114f, 0.007f, 0.001f, 6, 0f, true, true, brassUv);
            b.AddBeveledCylinderZ(0.036f, 0f, 0.070f, 0.115f, 0.004f, 0.001f, 12, 0f, true, true, chromeUv);
            b.AddBeveledCylinderZ(0.036f, 0f, 0.102f, 0.114f, 0.007f, 0.001f, 6, 0f, true, true, brassUv);

            b.AddBeveledCylinderZ(0f, 0f, 0.180f, 0.198f, 0.022f, 0.002f, 6, 0f, true, true, brassUv);
            b.AddBeveledCylinderZ(0f, 0f, 0.178f, 0.181f, 0.026f, 0.001f, 20, 0f, true, true, brassUv);

            b.Save(path);
        }

        private static void BuildKeypadConsole(string path)
        {
            ObjMeshBuilder b = new ObjMeshBuilder("Sector 7 Industrial Security Keypad Console");
            Vector4 darkUv = new Vector4(0.01f, 0.01f, 0.04f, 0.04f);
            Vector4 rubberUv = new Vector4(0.05f, 0.05f, 0.15f, 0.15f);
            Vector4 greenUv = new Vector4(0.10f, 0.80f, 0.20f, 0.90f);
            Vector4 redUv = new Vector4(0.00f, 0.00f, 0.10f, 0.10f);
            Vector4 hazardUv = new Vector4(0.00f, 0.00f, 1.00f, 0.16f);
            Vector4 chromeUv = new Vector4(0.85f, 0.85f, 0.95f, 0.95f);
            Vector4 brassUv = new Vector4(0.20f, 0.75f, 0.40f, 0.95f);

            // Object 1: Housing & Angled Chassis
            b.BeginObject("Keypad_Housing");
            b.AddBeveledBox(-0.130f, -0.170f, -0.020f, 0.130f, 0.170f, 0.0f, 0.004f, darkUv);
            b.AddBeveledBox(-0.125f, -0.165f, 0.0f, 0.125f, 0.0f, 0.042f, 0.004f, darkUv);
            b.AddBeveledBox(-0.125f, 0.0f, 0.0f, 0.125f, 0.165f, 0.075f, 0.004f, darkUv);

            float[] scx = { -0.110f, 0.110f };
            float[] scy = { -0.150f, 0.145f };
            foreach (float sx in scx)
            {
                foreach (float sy in scy)
                {
                    float sz = sy > 0f ? 0.075f : 0.042f;
                    b.AddBeveledCylinderZ(sx, sy, sz - 0.006f, sz + 0.001f, 0.0055f, 0.001f, 12, 0f, true, true, darkUv);
                    b.AddCylinderZ(sx, sy, sz - 0.006f, sz - 0.001f, 0.0035f, 0.0035f, 6, 0f, true, true, chromeUv);
                }
            }
            b.AddBeveledCylinderY(0f, 0.015f, -0.205f, -0.165f, 0.020f, 0.002f, 16, 0f, true, true, brassUv);
            b.AddCylinderY(0f, 0.015f, -0.180f, -0.170f, 0.024f, 0.024f, 6, 0f, true, true, brassUv);

            // Object 2: LED Readout Display & Hooded Sunvisor
            b.BeginObject("Keypad_Display");
            b.AddBeveledBox(-0.095f, 0.065f, 0.070f, 0.095f, 0.148f, 0.096f, 0.003f, darkUv);
            b.AddBoxUniformUv(-0.085f, 0.075f, 0.075f, 0.085f, 0.138f, 0.078f, darkUv);

            void AddSegment(float sx, float sy, float sw, float sh)
            {
                b.AddBeveledBox(sx - sw * 0.5f, sy - sh * 0.5f, 0.078f,
                                sx + sw * 0.5f, sy + sh * 0.5f, 0.082f, 0.0006f, greenUv);
            }

            void Draw7Segment(float dx, float dy, bool a, bool bSeg, bool c, bool d, bool e, bool fSeg, bool g)
            {
                float wH = 0.018f, hH = 0.003f;
                float wV = 0.003f, hV = 0.014f;
                float dY = 0.013f, dX = 0.009f;
                if (a) AddSegment(dx, dy + dY * 2f, wH, hH);
                if (bSeg) AddSegment(dx + dX, dy + dY, wV, hV);
                if (c) AddSegment(dx + dX, dy - dY, wV, hV);
                if (d) AddSegment(dx, dy - dY * 2f, wH, hH);
                if (e) AddSegment(dx - dX, dy - dY, wV, hV);
                if (fSeg) AddSegment(dx - dX, dy + dY, wV, hV);
                if (g) AddSegment(dx, dy, wH, hH);
            }

            // Display "7 4 2 9"
            Draw7Segment(-0.055f, 0.106f, true, true, true, false, false, false, false);
            Draw7Segment(-0.018f, 0.106f, false, true, true, false, false, true, true);
            Draw7Segment( 0.018f, 0.106f, true, true, false, true, true, false, true);
            Draw7Segment( 0.055f, 0.106f, true, true, true, true, false, true, true);

            b.AddBeveledCylinderZ(0.076f, 0.125f, 0.076f, 0.082f, 0.0035f, 0.001f, 12, 0f, true, true, redUv);
            b.AddBeveledCylinderZ(0.076f, 0.088f, 0.076f, 0.082f, 0.0035f, 0.001f, 12, 0f, true, true, greenUv);

            // Object 3: Tactile 3D Number Buttons (1-9 and 0)
            b.BeginObject("Keypad_Keys");
            float[] colX = { -0.056f, 0.0f, 0.056f };
            float[] rowY = { 0.022f, -0.025f, -0.072f };
            for (int r = 0; r < 3; r++)
            {
                float ky = rowY[r];
                float kz = ky > 0f ? 0.054f : (ky > -0.05f ? 0.046f : 0.038f);
                for (int c = 0; c < 3; c++)
                {
                    float kx = colX[c];
                    b.AddBoxUniformUv(kx - 0.021f, ky - 0.017f, kz - 0.002f, kx + 0.021f, ky + 0.017f, kz + 0.001f, darkUv);
                    b.AddBeveledBox(kx - 0.019f, ky - 0.015f, kz, kx + 0.019f, ky + 0.015f, kz + 0.011f, 0.002f, rubberUv);
                    if (r == 1 && c == 1)
                    {
                        b.AddBeveledCylinderZ(kx, ky, kz + 0.011f, kz + 0.0135f, 0.002f, 0.0005f, 8, 0f, true, true, chromeUv);
                    }
                }
            }
            float k0y = -0.119f;
            float k0z = 0.030f;
            b.AddBoxUniformUv(0f - 0.021f, k0y - 0.017f, k0z - 0.002f, 0f + 0.021f, k0y + 0.017f, k0z + 0.001f, darkUv);
            b.AddBeveledBox(0f - 0.019f, k0y - 0.015f, k0z, 0f + 0.019f, k0y + 0.015f, k0z + 0.011f, 0.002f, rubberUv);

            // Object 4: Special Action Key: CLEAR (Hazard Yellow)
            b.BeginObject("Keypad_Key_Clear");
            float kcy = -0.119f;
            float kcz = 0.030f;
            b.AddBoxUniformUv(-0.056f - 0.021f, kcy - 0.017f, kcz - 0.002f, -0.056f + 0.021f, kcy + 0.017f, kcz + 0.001f, darkUv);
            b.AddBeveledBox(-0.056f - 0.019f, kcy - 0.015f, kcz, -0.056f + 0.019f, kcy + 0.015f, kcz + 0.012f, 0.002f, hazardUv);

            // Object 5: Special Action Key: ENTER (Safety Green)
            b.BeginObject("Keypad_Key_Enter");
            float key = -0.119f;
            float kez = 0.030f;
            b.AddBoxUniformUv(0.056f - 0.021f, key - 0.017f, kez - 0.002f, 0.056f + 0.021f, key + 0.017f, kez + 0.001f, darkUv);
            b.AddBeveledBox(0.056f - 0.019f, key - 0.015f, kez, 0.056f + 0.019f, key + 0.015f, kez + 0.012f, 0.002f, greenUv);

            // Object 6: Stainless Steel Perimeter Bezel & Biometric Sensor Platen
            b.BeginObject("Keypad_Bezel");
            b.AddBeveledBox(-0.118f, -0.158f, 0.010f, 0.118f, 0.158f, 0.022f, 0.003f, chromeUv);
            b.AddBeveledBox(0.088f, -0.060f, 0.038f, 0.116f, -0.005f, 0.048f, 0.002f, darkUv);
            b.AddBeveledBox(0.091f, -0.056f, 0.047f, 0.113f, -0.009f, 0.050f, 0.001f, greenUv);

            b.Save(path);
        }

        // ==========================================
        // 4. BUILT-IN STANDARD PBR MATERIALS (22)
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
                Texture2D tex = ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Computer_Screen.png", 0.10f, 0.85f);
                if (tex != null && mat.HasProperty("_EmissionMap")) mat.SetTexture("_EmissionMap", tex);
                ConfigureEmission(mat, new Color(0.40f, 2.40f, 0.90f));
            });

            Shader crtShader = Shader.Find("Sector7/CRTDisplay") ?? standardShader;
            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_CRT_Display.mat", crtShader, mat =>
            {
                Texture2D tex = ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Computer_Screen.png", 0.05f, 0.90f);
                if (tex != null && mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
                if (mat.HasProperty("_PhosphorColor")) mat.SetColor("_PhosphorColor", new Color(0.35f, 1.0f, 0.55f, 1.0f));
                if (mat.HasProperty("_EmissionGain")) mat.SetFloat("_EmissionGain", 2.4f);
                if (mat.HasProperty("_ScanlineIntensity")) mat.SetFloat("_ScanlineIntensity", 0.35f);
                if (mat.HasProperty("_Curvature")) mat.SetFloat("_Curvature", 0.06f);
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

            // 8 Specialized Physically Accurate Industrial PBR Materials
            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Copper_PBR.mat", standardShader, mat =>
            {
                ClearEmission(mat);
                mat.color = new Color(0.95f, 0.64f, 0.54f);
                SetMetallic(mat, 0.95f);
                SetSmoothness(mat, 0.88f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Chrome_PBR.mat", standardShader, mat =>
            {
                ClearEmission(mat);
                mat.color = new Color(0.95f, 0.95f, 0.95f);
                SetMetallic(mat, 1.00f);
                SetSmoothness(mat, 0.96f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Industrial_Rubber.mat", standardShader, mat =>
            {
                ClearEmission(mat);
                mat.color = new Color(0.11f, 0.11f, 0.13f);
                SetMetallic(mat, 0.00f);
                SetSmoothness(mat, 0.18f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_PowderCoat_Black.mat", standardShader, mat =>
            {
                ClearEmission(mat);
                mat.color = new Color(0.16f, 0.18f, 0.20f);
                SetMetallic(mat, 0.35f);
                SetSmoothness(mat, 0.45f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Brass_PBR.mat", standardShader, mat =>
            {
                ClearEmission(mat);
                mat.color = new Color(0.88f, 0.74f, 0.38f);
                SetMetallic(mat, 0.92f);
                SetSmoothness(mat, 0.82f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Hazard_Yellow.mat", standardShader, mat =>
            {
                ClearEmission(mat);
                mat.color = new Color(0.92f, 0.72f, 0.08f);
                SetMetallic(mat, 0.25f);
                SetSmoothness(mat, 0.60f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_GaugeDial_PBR.mat", standardShader, mat =>
            {
                mat.color = new Color(0.95f, 0.95f, 0.92f);
                SetMetallic(mat, 0.10f);
                SetSmoothness(mat, 0.85f);
                ConfigureEmission(mat, new Color(0.90f, 0.90f, 0.85f) * 1.2f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_FrostCryo_PBR.mat", standardShader, mat =>
            {
                ClearEmission(mat);
                mat.color = new Color(0.85f, 0.92f, 0.98f);
                SetMetallic(mat, 0.10f);
                SetSmoothness(mat, 0.25f);
                ConfigureNormalMap(mat, $"{TEXTURE_DIR}/Tex_FrostCryo_Normal.png", new Vector2(4f, 4f), 1.0f);
            });

            // Specialized Tactile & Weathered Materials (worker-art-pbr)
            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Ceramic_Fuse.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Ceramic_Fuse.png", 0.65f, 0.88f);
                ConfigureNormalMap(mat, $"{TEXTURE_DIR}/Tex_Ceramic_Fuse_Normal.png", new Vector2(1f, 1f), 1.1f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Ceramic_Fuse_Blown.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Ceramic_Fuse.png", 0.35f, 0.25f);
                mat.color = new Color(0.22f, 0.20f, 0.18f); // Charred scorched body
                ConfigureNormalMap(mat, $"{TEXTURE_DIR}/Tex_Ceramic_Fuse_Normal.png", new Vector2(1f, 1f), 1.1f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_CastIron_Valve.mat", standardShader, mat =>
            {
                ClearEmission(mat);
                mat.color = new Color(0.82f, 0.12f, 0.10f);
                SetMetallic(mat, 0.28f);
                SetSmoothness(mat, 0.58f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Weathered_Machinery.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Weathered_Machinery.png", 0.82f, 0.62f);
                ConfigureNormalMap(mat, $"{TEXTURE_DIR}/Tex_Weathered_Machinery_Normal.png", new Vector2(1f, 1f), 1.2f);
            });

            CreateOrUpdateMaterial($"{MATERIAL_DIR}/Mat_Technical_Decal.mat", standardShader, mat =>
            {
                ConfigureTexturedStandard(mat, $"{TEXTURE_DIR}/Tex_Technical_Decal.png", 0.35f, 0.65f);
                ConfigureNormalMap(mat, $"{TEXTURE_DIR}/Tex_Technical_Decal_Normal.png", new Vector2(1f, 1f), 1.0f);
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
                { 'v', new byte[] { 0x00, 0x00, 0x11, 0x11, 0x11, 0x0A, 0x04 } },
                { ',', new byte[] { 0x00, 0x00, 0x00, 0x00, 0x0C, 0x04, 0x08 } },
                { '=', new byte[] { 0x00, 0x1F, 0x00, 0x1F, 0x00, 0x00, 0x00 } },
                { '%', new byte[] { 0x19, 0x19, 0x02, 0x04, 0x08, 0x13, 0x13 } }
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

            public static void DrawStampedHexBolt(TextureCanvas c, float[,] heights, int cx, int cy, int socketR, int boltR, Color32 socketCol, Color32 bodyCol, Color32 highlightCol, int w, int h)
            {
                float rSocket2 = socketR * socketR;
                float rBolt2 = boltR * boltR;
                for (int dy = -socketR; dy <= socketR; dy++)
                {
                    for (int dx = -socketR; dx <= socketR; dx++)
                    {
                        int px = cx + dx;
                        int py = cy + dy;
                        if (px < 0 || px >= w || py < 0 || py >= h) continue;

                        float d2 = dx * dx + dy * dy;
                        if (d2 <= rSocket2)
                        {
                            float ax = Mathf.Abs(dx);
                            float ay = Mathf.Abs(dy);
                            bool inHex = (ax <= boltR * 0.866f) && (ax * 0.5f + ay * 0.866f <= boltR * 0.866f);

                            if (inHex)
                            {
                                float dome = 1.0f - (d2 / rBolt2) * 0.35f;
                                heights[px, py] = Mathf.Clamp01(0.68f + dome * 0.28f);

                                float lightDot = (-dx - dy) / (Mathf.Sqrt(d2) + 0.1f);
                                Color32 boltCol = (lightDot > 0.3f)
                                    ? Color32.Lerp(bodyCol, highlightCol, lightDot)
                                    : Color32.Lerp(socketCol, bodyCol, Mathf.Clamp01(lightDot + 0.7f));
                                c.SetPixelTopDown(px, py, boltCol);
                            }
                            else
                            {
                                heights[px, py] = 0.25f;
                                c.SetPixelTopDown(px, py, socketCol);
                            }
                        }
                    }
                }
            }

            public static void DrawStampedLouvers(TextureCanvas c, float[,] heights, int x0, int y0, int lw, int lh, int count, int gap, Color32 baseCol, Color32 slotCol, Color32 highlightCol)
            {
                for (int k = 0; k < count; k++)
                {
                    int lTop = y0 + k * (lh + gap);
                    for (int ly = 0; ly < lh; ly++)
                    {
                        int py = lTop + ly;
                        float yNorm = (float)ly / lh;
                        float hVal = Mathf.Lerp(0.18f, 0.82f, yNorm);
                        Color32 col = (yNorm < 0.25f)
                            ? slotCol
                            : ((yNorm > 0.85f) ? highlightCol : Color32.Lerp(baseCol, highlightCol, yNorm * 0.5f));

                        for (int lx = 0; lx < lw; lx++)
                        {
                            int px = x0 + lx;
                            if (px < 0 || px >= c.Width || py < 0 || py >= c.Height) continue;

                            float endDist = Mathf.Min(lx, lw - 1 - lx);
                            float taper = Mathf.Clamp01(endDist / 6.0f);

                            heights[px, py] = Mathf.Lerp(0.50f, hVal, taper);
                            c.SetPixelTopDown(px, py, Color32.Lerp(baseCol, col, taper));
                        }
                    }
                }
            }

            public static void DrawWeldSeam(TextureCanvas c, float[,] heights, int x0, int y0, int x1, int y1, int beadRadius, Color32 weldSteel, Color32 heatTint, int seed)
            {
                float dx = x1 - x0;
                float dy = y1 - y0;
                float len = Mathf.Sqrt(dx * dx + dy * dy);
                int steps = Mathf.Max(1, Mathf.RoundToInt(len / (beadRadius * 0.65f)));

                for (int i = 0; i <= steps; i++)
                {
                    float t = (float)i / steps;
                    float jitterX = (Hash2D(i, seed, 77) - 0.5f) * (beadRadius * 0.4f);
                    float jitterY = (Hash2D(i, seed, 88) - 0.5f) * (beadRadius * 0.4f);
                    float cx = x0 + dx * t + jitterX;
                    float cy = y0 + dy * t + jitterY;
                    float curRadius = beadRadius * (0.85f + Hash2D(i, seed, 99) * 0.35f);
                    float r2 = curRadius * curRadius;

                    int minX = Mathf.Max(0, Mathf.FloorToInt(cx - curRadius - 2f));
                    int maxX = Mathf.Min(c.Width - 1, Mathf.CeilToInt(cx + curRadius + 2f));
                    int minY = Mathf.Max(0, Mathf.FloorToInt(cy - curRadius - 2f));
                    int maxY = Mathf.Min(c.Height - 1, Mathf.CeilToInt(cy + curRadius + 2f));

                    for (int py = minY; py <= maxY; py++)
                    {
                        float distY = py - cy;
                        for (int px = minX; px <= maxX; px++)
                        {
                            float distX = px - cx;
                            float d2 = distX * distX + distY * distY;
                            if (d2 <= r2)
                            {
                                float dNorm = Mathf.Sqrt(d2) / curRadius;
                                float ripple = 1.0f - dNorm * dNorm;
                                float existingH = heights[px, py];
                                float newH = 0.55f + ripple * 0.35f;
                                if (newH > existingH) heights[px, py] = newH;

                                Color32 col = (dNorm > 0.70f)
                                    ? Color32.Lerp(weldSteel, heatTint, (dNorm - 0.70f) / 0.30f)
                                    : weldSteel;
                                c.SetPixelTopDown(px, py, col);
                            }
                        }
                    }
                }
            }

            public static void ApplyEdgeWear(TextureCanvas c, float[,] heights, int w, int h, Color32 paintCol, Color32 bareMetal, Color32 darkPrimer, int seed)
            {
                for (int y = 1; y < h - 1; y++)
                {
                    for (int x = 1; x < w - 1; x++)
                    {
                        float curH = heights[x, y];
                        float grad = Mathf.Abs(heights[x + 1, y] - curH) +
                                     Mathf.Abs(heights[x - 1, y] - curH) +
                                     Mathf.Abs(heights[x, y + 1] - curH) +
                                     Mathf.Abs(heights[x, y - 1] - curH);

                        if (grad > 0.12f)
                        {
                            float noise = Hash2D(x, y, seed);
                            if (noise > 0.45f)
                            {
                                if (noise > 0.75f)
                                {
                                    c.SetPixelTopDown(x, y, bareMetal);
                                    heights[x, y] = Mathf.Max(0.15f, curH - 0.04f);
                                }
                                else
                                {
                                    c.SetPixelTopDown(x, y, darkPrimer);
                                    heights[x, y] = Mathf.Max(0.12f, curH - 0.06f);
                                }
                            }
                        }
                    }
                }
            }

            public static void ApplyScratchMarks(TextureCanvas c, float[,] heights, int w, int h, int numScratches, Color32 scratchDark, Color32 scratchBright, int seed)
            {
                for (int s = 0; s < numScratches; s++)
                {
                    float sx = Hash2D(s, seed, 101) * (w - 40) + 20;
                    float sy = Hash2D(s, seed, 102) * (h - 40) + 20;
                    float angle = Hash2D(s, seed, 103) * Mathf.PI * 2f;
                    float length = 15f + Hash2D(s, seed, 104) * 55f;

                    float ex = sx + Mathf.Cos(angle) * length;
                    float ey = sy + Mathf.Sin(angle) * length;

                    int steps = Mathf.Max(2, Mathf.RoundToInt(length * 1.5f));
                    for (int i = 0; i <= steps; i++)
                    {
                        float t = (float)i / steps;
                        int px = Mathf.RoundToInt(Mathf.Lerp(sx, ex, t));
                        int py = Mathf.RoundToInt(Mathf.Lerp(sy, ey, t));
                        if (px < 0 || px >= w || py < 0 || py >= h) continue;

                        heights[px, py] = Mathf.Max(0.1f, heights[px, py] - 0.05f);
                        c.SetPixelTopDown(px, py, scratchDark);

                        int hx = px + 1;
                        if (hx < w)
                        {
                            c.SetPixelTopDown(hx, py, scratchBright);
                            heights[hx, py] = Mathf.Clamp01(heights[hx, py] + 0.03f);
                        }
                    }
                }
            }

            public static void ApplySeamGrime(TextureCanvas c, float[,] heights, int w, int h, Color32 grimeCol, int seed)
            {
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        float curH = heights[x, y];
                        if (curH < 0.35f)
                        {
                            float grimeFactor = (0.35f - curH) / 0.35f;
                            float noise = Hash2D(x, y, seed);
                            if (noise < grimeFactor * 0.85f)
                            {
                                Color32 existing = c.GetPixelTopDown(x, y);
                                c.SetPixelTopDown(x, y, Color32.Lerp(existing, grimeCol, grimeFactor * 0.75f));
                            }
                        }
                    }
                }
            }

            public static void DrawWarningTriangle(TextureCanvas c, float[,] heights, int cx, int cy, int size, Color32 fillColor, Color32 borderColor, int borderThick)
            {
                float th = size * 0.866f;
                Vector2 p0 = new Vector2(cx, cy - th * 0.6f);
                Vector2 p1 = new Vector2(cx - size * 0.5f, cy + th * 0.4f);
                Vector2 p2 = new Vector2(cx + size * 0.5f, cy + th * 0.4f);

                c.FillTriangle(p0, p1, p2, borderColor);
                c.DrawLine(p0.x, p0.y, p1.x, p1.y, borderThick * 2, borderColor);
                c.DrawLine(p1.x, p1.y, p2.x, p2.y, borderThick * 2, borderColor);
                c.DrawLine(p2.x, p2.y, p0.x, p0.y, borderThick * 2, borderColor);

                float innerScale = (size - borderThick * 4f) / (float)size;
                Vector2 center = (p0 + p1 + p2) / 3f;
                Vector2 ip0 = center + (p0 - center) * innerScale;
                Vector2 ip1 = center + (p1 - center) * innerScale;
                Vector2 ip2 = center + (p2 - center) * innerScale;
                c.FillTriangle(ip0, ip1, ip2, fillColor);

                int minX = Mathf.Max(0, Mathf.FloorToInt(p1.x));
                int maxX = Mathf.Min(c.Width - 1, Mathf.CeilToInt(p2.x));
                int minY = Mathf.Max(0, Mathf.FloorToInt(p0.y));
                int maxY = Mathf.Min(c.Height - 1, Mathf.CeilToInt(p1.y));
                for (int y = minY; y <= maxY; y++)
                    for (int x = minX; x <= maxX; x++)
                        heights[x, y] = 0.72f;
            }

            public static void DrawLightningBolt(TextureCanvas c, float[,] heights, int cx, int cy, int size, Color32 boltColor)
            {
                float hs = size * 0.5f;
                Vector2[] pts = new Vector2[]
                {
                    new Vector2(cx + hs * 0.15f, cy - hs),
                    new Vector2(cx - hs * 0.45f, cy + hs * 0.05f),
                    new Vector2(cx - hs * 0.05f, cy + hs * 0.05f),
                    new Vector2(cx - hs * 0.25f, cy + hs),
                    new Vector2(cx + hs * 0.45f, cy - hs * 0.05f),
                    new Vector2(cx + hs * 0.05f, cy - hs * 0.05f)
                };

                c.FillTriangle(pts[0], pts[1], pts[2], boltColor);
                c.FillTriangle(pts[2], pts[3], pts[4], boltColor);
                c.FillTriangle(pts[2], pts[4], pts[5], boltColor);

                int minX = Mathf.Max(0, Mathf.FloorToInt(cx - hs));
                int maxX = Mathf.Min(c.Width - 1, Mathf.CeilToInt(cx + hs));
                int minY = Mathf.Max(0, Mathf.FloorToInt(cy - hs));
                int maxY = Mathf.Min(c.Height - 1, Mathf.CeilToInt(cy + hs));
                for (int y = minY; y <= maxY; y++)
                    for (int x = minX; x <= maxX; x++)
                        heights[x, y] = 0.78f;
            }

            public static void DrawRadiationTrefoil(TextureCanvas c, float[,] heights, int cx, int cy, int radius, Color32 symbolColor)
            {
                float rCenter = radius * 0.25f;
                float rInner = radius * 0.35f;
                float rOuter = radius * 0.95f;

                c.FillCircle(cx, cy, rCenter, symbolColor);

                for (int b = 0; b < 3; b++)
                {
                    float centerAng = b * (Mathf.PI * 2f / 3f) - Mathf.PI * 0.5f;

                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        for (int dx = -radius; dx <= radius; dx++)
                        {
                            int px = cx + dx;
                            int py = cy + dy;
                            if (px < 0 || px >= c.Width || py < 0 || py >= c.Height) continue;

                            float d = Mathf.Sqrt(dx * dx + dy * dy);
                            if (d >= rInner && d <= rOuter)
                            {
                                float ang = Mathf.Atan2(dy, dx);
                                float diff = Mathf.DeltaAngle(centerAng * Mathf.Rad2Deg, ang * Mathf.Rad2Deg);
                                if (Mathf.Abs(diff) <= 30f)
                                {
                                    c.SetPixelTopDown(px, py, symbolColor);
                                    heights[px, py] = 0.75f;
                                }
                            }
                        }
                    }
                }
            }

            public static void DrawBiohazardSymbol(TextureCanvas c, float[,] heights, int cx, int cy, int radius, Color32 symbolColor)
            {
                float ringDist = radius * 0.45f;
                float ringR = radius * 0.48f;
                float ringThick = radius * 0.12f;

                for (int b = 0; b < 3; b++)
                {
                    float ang = b * (Mathf.PI * 2f / 3f) - Mathf.PI * 0.5f;
                    int rcx = Mathf.RoundToInt(cx + Mathf.Cos(ang) * ringDist);
                    int rcy = Mathf.RoundToInt(cy + Mathf.Sin(ang) * ringDist);
                    c.DrawCircleOutline(rcx, rcy, ringR, ringThick, symbolColor);
                }

                c.DrawCircleOutline(cx, cy, radius * 0.35f, ringThick * 0.8f, symbolColor);
                c.FillCircle(cx, cy, radius * 0.12f, symbolColor);

                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        int px = cx + dx;
                        int py = cy + dy;
                        if (px >= 0 && px < c.Width && py >= 0 && py < c.Height)
                        {
                            if (dx * dx + dy * dy <= radius * radius) heights[px, py] = 0.75f;
                        }
                    }
                }
            }

            public static void DrawBarcode(TextureCanvas c, float[,] heights, int x, int y, int bw, int bh, int seed, Color32 barColor)
            {
                int curX = x;
                int endX = x + bw;
                int idx = 0;
                while (curX < endX)
                {
                    int barW = Mathf.RoundToInt(2 + Hash2D(idx, seed, 909) * 6);
                    bool isBar = Hash2D(idx, seed, 101) > 0.4f;
                    if (isBar)
                    {
                        c.FillRect(curX, y, Mathf.Min(endX, curX + barW), y + bh, barColor);
                        for (int by = y; by < y + bh; by++)
                        {
                            for (int bx = curX; bx < Mathf.Min(endX, curX + barW); bx++)
                            {
                                if (bx < c.Width && by < c.Height) heights[bx, by] = 0.55f;
                            }
                        }
                    }
                    curX += barW + 2;
                    idx++;
                }
            }

            public static void DrawArrow(TextureCanvas c, float[,] heights, int x0, int y0, int x1, int y1, int headSize, Color32 col)
            {
                c.DrawLine(x0, y0, x1, y1, headSize * 0.5f, col);
                Vector2 dir = new Vector2(x1 - x0, y1 - y0).normalized;
                Vector2 normal = new Vector2(-dir.y, dir.x);
                Vector2 pTip = new Vector2(x1, y1);
                Vector2 pBase1 = pTip - dir * headSize + normal * (headSize * 0.7f);
                Vector2 pBase2 = pTip - dir * headSize - normal * (headSize * 0.7f);
                c.FillTriangle(pTip, pBase1, pBase2, col);

                int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(x0, x1) - headSize));
                int maxX = Mathf.Min(c.Width - 1, Mathf.CeilToInt(Mathf.Max(x0, x1) + headSize));
                int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(y0, y1) - headSize));
                int maxY = Mathf.Min(c.Height - 1, Mathf.CeilToInt(Mathf.Max(y0, y1) + headSize));
                for (int y = minY; y <= maxY; y++)
                    for (int x = minX; x <= maxX; x++)
                        heights[x, y] = 0.75f;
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

            public void AddBeveledBox(float x0, float y0, float z0, float x1, float y1, float z1, float bevel, Vector4 uvRect = default)
            {
                if (uvRect == default) uvRect = new Vector4(0f, 0f, 1f, 1f);
                float dx = Mathf.Abs(x1 - x0), dy = Mathf.Abs(y1 - y0), dz = Mathf.Abs(z1 - z0);
                float b = Mathf.Clamp(bevel, 0f, Mathf.Min(dx, Mathf.Min(dy, dz)) * 0.45f);
                if (b <= 1e-5f)
                {
                    AddBoxUniformUv(x0, y0, z0, x1, y1, z1, uvRect);
                    return;
                }

                Vector2 uvMid = new Vector2((uvRect.x + uvRect.z) * 0.5f, (uvRect.y + uvRect.w) * 0.5f);
                Vector2 uv0 = new Vector2(uvRect.x, uvRect.y), uv1 = new Vector2(uvRect.z, uvRect.y);
                Vector2 uv2 = new Vector2(uvRect.z, uvRect.w), uv3 = new Vector2(uvRect.x, uvRect.w);

                // 6 Inset Planar Faces
                AddQuad(new Vector3(x1 - b, y0 + b, z0), new Vector3(x0 + b, y0 + b, z0), new Vector3(x0 + b, y1 - b, z0), new Vector3(x1 - b, y1 - b, z0), uv0, uv1, uv2, uv3, Vector3.back);
                AddQuad(new Vector3(x0 + b, y0 + b, z1), new Vector3(x1 - b, y0 + b, z1), new Vector3(x1 - b, y1 - b, z1), new Vector3(x0 + b, y1 - b, z1), uv0, uv1, uv2, uv3, Vector3.forward);
                AddQuad(new Vector3(x0, y0 + b, z0 + b), new Vector3(x0, y0 + b, z1 - b), new Vector3(x0, y1 - b, z1 - b), new Vector3(x0, y1 - b, z0 + b), uv0, uv1, uv2, uv3, Vector3.left);
                AddQuad(new Vector3(x1, y0 + b, z1 - b), new Vector3(x1, y0 + b, z0 + b), new Vector3(x1, y1 - b, z0 + b), new Vector3(x1, y1 - b, z1 - b), uv0, uv1, uv2, uv3, Vector3.right);
                AddQuad(new Vector3(x0 + b, y0, z0 + b), new Vector3(x1 - b, y0, z0 + b), new Vector3(x1 - b, y0, z1 - b), new Vector3(x0 + b, y0, z1 - b), uv0, uv1, uv2, uv3, Vector3.down);
                AddQuad(new Vector3(x0 + b, y1, z1 - b), new Vector3(x1 - b, y1, z1 - b), new Vector3(x1 - b, y1, z0 + b), new Vector3(x0 + b, y1, z0 + b), uv0, uv1, uv2, uv3, Vector3.up);

                // 12 Chamfer Edge Strips (45 degree normal)
                // Along X (4 strips)
                AddQuad(new Vector3(x0 + b, y1, z1 - b), new Vector3(x1 - b, y1, z1 - b), new Vector3(x1 - b, y1 - b, z1), new Vector3(x0 + b, y1 - b, z1), uv0, uv1, uv2, uv3, new Vector3(0f, 1f, 1f).normalized);
                AddQuad(new Vector3(x1 - b, y1, z0 + b), new Vector3(x0 + b, y1, z0 + b), new Vector3(x0 + b, y1 - b, z0), new Vector3(x1 - b, y1 - b, z0), uv0, uv1, uv2, uv3, new Vector3(0f, 1f, -1f).normalized);
                AddQuad(new Vector3(x1 - b, y0, z1 - b), new Vector3(x0 + b, y0, z1 - b), new Vector3(x0 + b, y0 + b, z1), new Vector3(x1 - b, y0 + b, z1), uv0, uv1, uv2, uv3, new Vector3(0f, -1f, 1f).normalized);
                AddQuad(new Vector3(x0 + b, y0, z0 + b), new Vector3(x1 - b, y0, z0 + b), new Vector3(x1 - b, y0 + b, z0), new Vector3(x0 + b, y0 + b, z0), uv0, uv1, uv2, uv3, new Vector3(0f, -1f, -1f).normalized);

                // Along Y (4 strips)
                AddQuad(new Vector3(x1, y0 + b, z1 - b), new Vector3(x1, y1 - b, z1 - b), new Vector3(x1 - b, y1 - b, z1), new Vector3(x1 - b, y0 + b, z1), uv0, uv1, uv2, uv3, new Vector3(1f, 0f, 1f).normalized);
                AddQuad(new Vector3(x0, y1 - b, z1 - b), new Vector3(x0, y0 + b, z1 - b), new Vector3(x0 + b, y0 + b, z1), new Vector3(x0 + b, y1 - b, z1), uv0, uv1, uv2, uv3, new Vector3(-1f, 0f, 1f).normalized);
                AddQuad(new Vector3(x1, y1 - b, z0 + b), new Vector3(x1, y0 + b, z0 + b), new Vector3(x1 - b, y0 + b, z0), new Vector3(x1 - b, y1 - b, z0), uv0, uv1, uv2, uv3, new Vector3(1f, 0f, -1f).normalized);
                AddQuad(new Vector3(x0, y0 + b, z0 + b), new Vector3(x0, y1 - b, z0 + b), new Vector3(x0 + b, y1 - b, z0), new Vector3(x0 + b, y0 + b, z0), uv0, uv1, uv2, uv3, new Vector3(-1f, 0f, -1f).normalized);

                // Along Z (4 strips)
                AddQuad(new Vector3(x1 - b, y1, z0 + b), new Vector3(x1 - b, y1, z1 - b), new Vector3(x1, y1 - b, z1 - b), new Vector3(x1, y1 - b, z0 + b), uv0, uv1, uv2, uv3, new Vector3(1f, 1f, 0f).normalized);
                AddQuad(new Vector3(x0 + b, y1, z1 - b), new Vector3(x0 + b, y1, z0 + b), new Vector3(x0, y1 - b, z0 + b), new Vector3(x0, y1 - b, z1 - b), uv0, uv1, uv2, uv3, new Vector3(-1f, 1f, 0f).normalized);
                AddQuad(new Vector3(x1 - b, y0, z1 - b), new Vector3(x1 - b, y0, z0 + b), new Vector3(x1, y0 + b, z0 + b), new Vector3(x1, y0 + b, z1 - b), uv0, uv1, uv2, uv3, new Vector3(1f, -1f, 0f).normalized);
                AddQuad(new Vector3(x0 + b, y0, z0 + b), new Vector3(x0 + b, y0, z1 - b), new Vector3(x0, y0 + b, z1 - b), new Vector3(x0, y0 + b, z0 + b), uv0, uv1, uv2, uv3, new Vector3(-1f, -1f, 0f).normalized);

                // 8 Corner Triangles
                void AddCornerTri(Vector3 pA, Vector3 pB, Vector3 pC, Vector3 nCorner)
                {
                    int nc = AddVn(nCorner);
                    int va = AddV(pA), vb = AddV(pB), vc = AddV(pC);
                    int ta = AddVt(uvMid), tb = AddVt(uvMid), tc = AddVt(uvMid);
                    AddTri(va, vb, vc, ta, tb, tc, nc, nc, nc);
                }

                AddCornerTri(new Vector3(x1 - b, y1, z1 - b), new Vector3(x1, y1 - b, z1 - b), new Vector3(x1 - b, y1 - b, z1), new Vector3(1f, 1f, 1f).normalized);
                AddCornerTri(new Vector3(x0 + b, y1, z1 - b), new Vector3(x0 + b, y1 - b, z1), new Vector3(x0, y1 - b, z1 - b), new Vector3(-1f, 1f, 1f).normalized);
                AddCornerTri(new Vector3(x1 - b, y0, z1 - b), new Vector3(x1 - b, y0 + b, z1), new Vector3(x1, y0 + b, z1 - b), new Vector3(1f, -1f, 1f).normalized);
                AddCornerTri(new Vector3(x0 + b, y0, z1 - b), new Vector3(x0, y0 + b, z1 - b), new Vector3(x0 + b, y0 + b, z1), new Vector3(-1f, -1f, 1f).normalized);
                AddCornerTri(new Vector3(x1 - b, y1, z0 + b), new Vector3(x1 - b, y1 - b, z0), new Vector3(x1, y1 - b, z0 + b), new Vector3(1f, 1f, -1f).normalized);
                AddCornerTri(new Vector3(x0 + b, y1, z0 + b), new Vector3(x0, y1 - b, z0 + b), new Vector3(x0 + b, y1 - b, z0), new Vector3(-1f, 1f, -1f).normalized);
                AddCornerTri(new Vector3(x1 - b, y0, z0 + b), new Vector3(x1, y0 + b, z0 + b), new Vector3(x1 - b, y0 + b, z0), new Vector3(1f, -1f, -1f).normalized);
                AddCornerTri(new Vector3(x0 + b, y0, z0 + b), new Vector3(x0 + b, y0 + b, z0), new Vector3(x0, y0 + b, z0 + b), new Vector3(-1f, -1f, -1f).normalized);
            }

            public void AddBeveledCylinderY(float cx, float cz, float y0, float y1, float r, float bevel, int segments = 16,
                                            float angleOffset = 0f, bool capBot = true, bool capTop = true, Vector4 uvRect = default)
            {
                if (uvRect == default) uvRect = new Vector4(0f, 0f, 1f, 1f);
                float b = Mathf.Clamp(bevel, 0f, Mathf.Min((y1 - y0) * 0.45f, r * 0.45f));
                if (b <= 1e-5f)
                {
                    AddCylinderY(cx, cz, y0, y1, r, r, segments, angleOffset, capBot, capTop, uvRect);
                    return;
                }

                float yBodyBot = capBot ? y0 + b : y0;
                float yBodyTop = capTop ? y1 - b : y1;

                AddCylinderY(cx, cz, yBodyBot, yBodyTop, r, r, segments, angleOffset, false, false, uvRect);

                if (capTop)
                {
                    int[] vB = new int[segments + 1], vT = new int[segments + 1];
                    int[] tB = new int[segments + 1], tT = new int[segments + 1];
                    int[] nChamfer = new int[segments + 1];

                    for (int i = 0; i <= segments; i++)
                    {
                        float a = angleOffset + i * 2f * Mathf.PI / segments;
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        vB[i] = AddV(new Vector3(cx + ca * r, yBodyTop, cz + sa * r));
                        vT[i] = AddV(new Vector3(cx + ca * (r - b), y1, cz + sa * (r - b)));
                        float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)i / segments);
                        tB[i] = AddVt(new Vector2(u, uvRect.y));
                        tT[i] = AddVt(new Vector2(u, uvRect.w));
                        nChamfer[i] = AddVn(new Vector3(ca * 0.7071f, 0.7071f, sa * 0.7071f).normalized);
                    }

                    for (int i = 0; i < segments; i++)
                    {
                        AddTri(vB[i], vT[i], vT[i + 1], tB[i], tT[i], tT[i + 1], nChamfer[i], nChamfer[i], nChamfer[i + 1]);
                        AddTri(vB[i], vT[i + 1], vB[i + 1], tB[i], tT[i + 1], tB[i + 1], nChamfer[i], nChamfer[i + 1], nChamfer[i + 1]);
                    }

                    AddCylinderCapY(cx, cz, y1, r - b, segments, angleOffset, true, uvRect);
                }

                if (capBot)
                {
                    int[] vB = new int[segments + 1], vT = new int[segments + 1];
                    int[] tB = new int[segments + 1], tT = new int[segments + 1];
                    int[] nChamfer = new int[segments + 1];

                    for (int i = 0; i <= segments; i++)
                    {
                        float a = angleOffset + i * 2f * Mathf.PI / segments;
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        vB[i] = AddV(new Vector3(cx + ca * (r - b), y0, cz + sa * (r - b)));
                        vT[i] = AddV(new Vector3(cx + ca * r, yBodyBot, cz + sa * r));
                        float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)i / segments);
                        tB[i] = AddVt(new Vector2(u, uvRect.y));
                        tT[i] = AddVt(new Vector2(u, uvRect.w));
                        nChamfer[i] = AddVn(new Vector3(ca * 0.7071f, -0.7071f, sa * 0.7071f).normalized);
                    }

                    for (int i = 0; i < segments; i++)
                    {
                        AddTri(vB[i], vT[i], vT[i + 1], tB[i], tT[i], tT[i + 1], nChamfer[i], nChamfer[i], nChamfer[i + 1]);
                        AddTri(vB[i], vT[i + 1], vB[i + 1], tB[i], tT[i + 1], tB[i + 1], nChamfer[i], nChamfer[i + 1], nChamfer[i + 1]);
                    }

                    AddCylinderCapY(cx, cz, y0, r - b, segments, angleOffset, false, uvRect);
                }
            }

            public void AddBeveledCylinderZ(float cx, float cy, float z0, float z1, float r, float bevel, int segments = 16,
                                            float angleOffset = 0f, bool capZ0 = true, bool capZ1 = true, Vector4 uvRect = default)
            {
                if (uvRect == default) uvRect = new Vector4(0f, 0f, 1f, 1f);
                float b = Mathf.Clamp(bevel, 0f, Mathf.Min((z1 - z0) * 0.45f, r * 0.45f));
                if (b <= 1e-5f)
                {
                    AddCylinderZ(cx, cy, z0, z1, r, r, segments, angleOffset, capZ0, capZ1, uvRect);
                    return;
                }

                float zBody0 = capZ0 ? z0 + b : z0;
                float zBody1 = capZ1 ? z1 - b : z1;

                AddCylinderZ(cx, cy, zBody0, zBody1, r, r, segments, angleOffset, false, false, uvRect);

                if (capZ1)
                {
                    int[] v0 = new int[segments + 1], v1 = new int[segments + 1];
                    int[] t0 = new int[segments + 1], t1 = new int[segments + 1];
                    int[] nChamfer = new int[segments + 1];

                    for (int i = 0; i <= segments; i++)
                    {
                        float a = angleOffset + i * 2f * Mathf.PI / segments;
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        v0[i] = AddV(new Vector3(cx + ca * r, cy + sa * r, zBody1));
                        v1[i] = AddV(new Vector3(cx + ca * (r - b), cy + sa * (r - b), z1));
                        float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)i / segments);
                        t0[i] = AddVt(new Vector2(u, uvRect.y));
                        t1[i] = AddVt(new Vector2(u, uvRect.w));
                        nChamfer[i] = AddVn(new Vector3(ca * 0.7071f, sa * 0.7071f, 0.7071f).normalized);
                    }

                    for (int i = 0; i < segments; i++)
                    {
                        AddTri(v0[i], v0[i + 1], v1[i + 1], t0[i], t0[i + 1], t1[i + 1], nChamfer[i], nChamfer[i + 1], nChamfer[i + 1]);
                        AddTri(v0[i], v1[i + 1], v1[i], t0[i], t1[i + 1], t1[i], nChamfer[i], nChamfer[i + 1], nChamfer[i]);
                    }

                    AddCylinderCapZ(cx, cy, z1, r - b, segments, angleOffset, true, uvRect);
                }

                if (capZ0)
                {
                    int[] v0 = new int[segments + 1], v1 = new int[segments + 1];
                    int[] t0 = new int[segments + 1], t1 = new int[segments + 1];
                    int[] nChamfer = new int[segments + 1];

                    for (int i = 0; i <= segments; i++)
                    {
                        float a = angleOffset + i * 2f * Mathf.PI / segments;
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        v0[i] = AddV(new Vector3(cx + ca * (r - b), cy + sa * (r - b), z0));
                        v1[i] = AddV(new Vector3(cx + ca * r, cy + sa * r, zBody0));
                        float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)i / segments);
                        t0[i] = AddVt(new Vector2(u, uvRect.y));
                        t1[i] = AddVt(new Vector2(u, uvRect.w));
                        nChamfer[i] = AddVn(new Vector3(ca * 0.7071f, sa * 0.7071f, -0.7071f).normalized);
                    }

                    for (int i = 0; i < segments; i++)
                    {
                        AddTri(v0[i], v0[i + 1], v1[i + 1], t0[i], t0[i + 1], t1[i + 1], nChamfer[i], nChamfer[i + 1], nChamfer[i + 1]);
                        AddTri(v0[i], v1[i + 1], v1[i], t0[i], t1[i + 1], t1[i], nChamfer[i], nChamfer[i + 1], nChamfer[i]);
                    }

                    AddCylinderCapZ(cx, cy, z0, r - b, segments, angleOffset, false, uvRect);
                }
            }

            public void AddBeveledCylinderX(float cy, float cz, float x0, float x1, float r, float bevel, int segments = 16,
                                            float angleOffset = 0f, bool capX0 = true, bool capX1 = true, Vector4 uvRect = default)
            {
                if (uvRect == default) uvRect = new Vector4(0f, 0f, 1f, 1f);
                float b = Mathf.Clamp(bevel, 0f, Mathf.Min((x1 - x0) * 0.45f, r * 0.45f));
                if (b <= 1e-5f)
                {
                    AddCylinderX(cy, cz, x0, x1, r, r, segments, angleOffset, capX0, capX1, uvRect);
                    return;
                }

                float xBody0 = capX0 ? x0 + b : x0;
                float xBody1 = capX1 ? x1 - b : x1;

                AddCylinderX(cy, cz, xBody0, xBody1, r, r, segments, angleOffset, false, false, uvRect);

                if (capX1)
                {
                    int[] v0 = new int[segments + 1], v1 = new int[segments + 1];
                    int[] t0 = new int[segments + 1], t1 = new int[segments + 1];
                    int[] nChamfer = new int[segments + 1];

                    for (int i = 0; i <= segments; i++)
                    {
                        float a = angleOffset + i * 2f * Mathf.PI / segments;
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        v0[i] = AddV(new Vector3(xBody1, cy + ca * r, cz + sa * r));
                        v1[i] = AddV(new Vector3(x1, cy + ca * (r - b), cz + sa * (r - b)));
                        float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)i / segments);
                        t0[i] = AddVt(new Vector2(u, uvRect.y));
                        t1[i] = AddVt(new Vector2(u, uvRect.w));
                        nChamfer[i] = AddVn(new Vector3(0.7071f, ca * 0.7071f, sa * 0.7071f).normalized);
                    }

                    for (int i = 0; i < segments; i++)
                    {
                        AddTri(v0[i], v0[i + 1], v1[i + 1], t0[i], t0[i + 1], t1[i + 1], nChamfer[i], nChamfer[i + 1], nChamfer[i + 1]);
                        AddTri(v0[i], v1[i + 1], v1[i], t0[i], t1[i + 1], t1[i], nChamfer[i], nChamfer[i + 1], nChamfer[i]);
                    }

                    AddCylinderCapX(cy, cz, x1, r - b, segments, angleOffset, true, uvRect);
                }

                if (capX0)
                {
                    int[] v0 = new int[segments + 1], v1 = new int[segments + 1];
                    int[] t0 = new int[segments + 1], t1 = new int[segments + 1];
                    int[] nChamfer = new int[segments + 1];

                    for (int i = 0; i <= segments; i++)
                    {
                        float a = angleOffset + i * 2f * Mathf.PI / segments;
                        float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                        v0[i] = AddV(new Vector3(x0, cy + ca * (r - b), cz + sa * (r - b)));
                        v1[i] = AddV(new Vector3(xBody0, cy + ca * r, cz + sa * r));
                        float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)i / segments);
                        t0[i] = AddVt(new Vector2(u, uvRect.y));
                        t1[i] = AddVt(new Vector2(u, uvRect.w));
                        nChamfer[i] = AddVn(new Vector3(-0.7071f, ca * 0.7071f, sa * 0.7071f).normalized);
                    }

                    for (int i = 0; i < segments; i++)
                    {
                        AddTri(v0[i], v0[i + 1], v1[i + 1], t0[i], t0[i + 1], t1[i + 1], nChamfer[i], nChamfer[i + 1], nChamfer[i + 1]);
                        AddTri(v0[i], v1[i + 1], v1[i], t0[i], t1[i + 1], t1[i], nChamfer[i], nChamfer[i + 1], nChamfer[i]);
                    }

                    AddCylinderCapX(cy, cz, x0, r - b, segments, angleOffset, false, uvRect);
                }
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
                AddCylinderZ(cx, cy, z0, z1, r0, r1, segments, angleOffset, capZ0, capZ1, new Vector4(0f, 0f, 1f, 1f));
            }

            public void AddCylinderZ(float cx, float cy, float z0, float z1, float r0, float r1, int segments,
                                     float angleOffset, bool capZ0, bool capZ1, Vector4 uvRect)
            {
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

            public void AddCylinderX(float cy, float cz, float x0, float x1, float r0, float r1, int segments,
                                     float angleOffset = 0f, bool capX0 = true, bool capX1 = true)
            {
                AddCylinderX(cy, cz, x0, x1, r0, r1, segments, angleOffset, capX0, capX1, new Vector4(0f, 0f, 1f, 1f));
            }

            public void AddCylinderX(float cy, float cz, float x0, float x1, float r0, float r1, int segments,
                                     float angleOffset, bool capX0, bool capX1, Vector4 uvRect)
            {
                float dx = x1 - x0;
                float dr = r0 - r1;
                int[] v0 = new int[segments + 1], v1 = new int[segments + 1];
                int[] t0 = new int[segments + 1], t1 = new int[segments + 1];
                int[] nS = new int[segments + 1];

                for (int i = 0; i <= segments; i++)
                {
                    float a = angleOffset + i * 2f * Mathf.PI / segments;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    v0[i] = AddV(new Vector3(x0, cy + ca * r0, cz + sa * r0));
                    v1[i] = AddV(new Vector3(x1, cy + ca * r1, cz + sa * r1));
                    float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)i / segments);
                    t0[i] = AddVt(new Vector2(u, uvRect.y));
                    t1[i] = AddVt(new Vector2(u, uvRect.w));
                    nS[i] = AddVn(new Vector3(dr, ca * dx, sa * dx));
                }

                for (int i = 0; i < segments; i++)
                {
                    AddTri(v0[i], v0[i + 1], v1[i + 1], t0[i], t0[i + 1], t1[i + 1], nS[i], nS[i + 1], nS[i + 1]);
                    AddTri(v0[i], v1[i + 1], v1[i], t0[i], t1[i + 1], t1[i], nS[i], nS[i + 1], nS[i]);
                }

                if (capX0 && r0 > 1e-5f) AddCylinderCapX(cy, cz, x0, r0, segments, angleOffset, false, uvRect);
                if (capX1 && r1 > 1e-5f) AddCylinderCapX(cy, cz, x1, r1, segments, angleOffset, true, uvRect);
            }

            private void AddCylinderCapX(float cy, float cz, float x, float r, int segments, float angleOffset, bool rightPx, Vector4 uvRect)
            {
                int n = AddVn(rightPx ? Vector3.right : Vector3.left);
                int vc = AddV(new Vector3(x, cy, cz));
                float uc = (uvRect.x + uvRect.z) * 0.5f, vcUv = (uvRect.y + uvRect.w) * 0.5f;
                int tc = AddVt(new Vector2(uc, vcUv));
                int[] cv = new int[segments + 1], ct = new int[segments + 1];
                for (int i = 0; i <= segments; i++)
                {
                    float a = angleOffset + i * 2f * Mathf.PI / segments;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    cv[i] = AddV(new Vector3(x, cy + ca * r, cz + sa * r));
                    ct[i] = AddVt(new Vector2(uc + 0.45f * (uvRect.z - uvRect.x) * ca, vcUv + 0.45f * (uvRect.w - uvRect.y) * sa));
                }
                for (int i = 0; i < segments; i++)
                {
                    if (rightPx) AddTri(vc, cv[i], cv[i + 1], tc, ct[i], ct[i + 1], n, n, n);
                    else AddTri(vc, cv[i + 1], cv[i], tc, ct[i + 1], ct[i], n, n, n);
                }
            }

            public void AddTorusZ(float cx, float cy, float cz, float rMajor, float rMinor, int majorSegments = 16, int minorSegments = 8)
            {
                int[,] v = new int[majorSegments + 1, minorSegments + 1];
                int[,] t = new int[majorSegments + 1, minorSegments + 1];
                int[,] n = new int[majorSegments + 1, minorSegments + 1];

                for (int i = 0; i <= majorSegments; i++)
                {
                    float a = i * 2f * Mathf.PI / majorSegments;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    float u = (float)i / majorSegments;

                    for (int j = 0; j <= minorSegments; j++)
                    {
                        float b = j * 2f * Mathf.PI / minorSegments;
                        float cb = Mathf.Cos(b), sb = Mathf.Sin(b);
                        float vCoord = (float)j / minorSegments;

                        float r = rMajor + rMinor * cb;
                        Vector3 pos = new Vector3(cx + ca * r, cy + sa * r, cz + rMinor * sb);
                        Vector3 norm = new Vector3(ca * cb, sa * cb, sb);

                        v[i, j] = AddV(pos);
                        t[i, j] = AddVt(new Vector2(u, vCoord));
                        n[i, j] = AddVn(norm);
                    }
                }

                for (int i = 0; i < majorSegments; i++)
                {
                    for (int j = 0; j < minorSegments; j++)
                    {
                        AddTri(v[i, j], v[i, j + 1], v[i + 1, j + 1], t[i, j], t[i, j + 1], t[i + 1, j + 1], n[i, j], n[i, j + 1], n[i + 1, j + 1]);
                        AddTri(v[i, j], v[i + 1, j + 1], v[i + 1, j], t[i, j], t[i + 1, j + 1], t[i + 1, j], n[i, j], n[i + 1, j + 1], n[i + 1, j]);
                    }
                }
            }

            public void AddTorusY(float cx, float cy, float cz, float rMajor, float rMinor, int majorSegments = 16, int minorSegments = 8)
            {
                int[,] v = new int[majorSegments + 1, minorSegments + 1];
                int[,] t = new int[majorSegments + 1, minorSegments + 1];
                int[,] n = new int[majorSegments + 1, minorSegments + 1];

                for (int i = 0; i <= majorSegments; i++)
                {
                    float a = i * 2f * Mathf.PI / majorSegments;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    float u = (float)i / majorSegments;

                    for (int j = 0; j <= minorSegments; j++)
                    {
                        float b = j * 2f * Mathf.PI / minorSegments;
                        float cb = Mathf.Cos(b), sb = Mathf.Sin(b);
                        float vCoord = (float)j / minorSegments;

                        float r = rMajor + rMinor * cb;
                        Vector3 pos = new Vector3(cx + ca * r, cy + rMinor * sb, cz + sa * r);
                        Vector3 norm = new Vector3(ca * cb, sb, sa * cb);

                        v[i, j] = AddV(pos);
                        t[i, j] = AddVt(new Vector2(u, vCoord));
                        n[i, j] = AddVn(norm);
                    }
                }

                for (int i = 0; i < majorSegments; i++)
                {
                    for (int j = 0; j < minorSegments; j++)
                    {
                        AddTri(v[i, j], v[i, j + 1], v[i + 1, j + 1], t[i, j], t[i, j + 1], t[i + 1, j + 1], n[i, j], n[i, j + 1], n[i + 1, j + 1]);
                        AddTri(v[i, j], v[i + 1, j + 1], v[i + 1, j], t[i, j], t[i + 1, j + 1], t[i + 1, j], n[i, j], n[i + 1, j + 1], n[i + 1, j]);
                    }
                }
            }

            public void AddExtrudedTriangleZ(Vector2 a, Vector2 b, Vector2 c, float z0, float z1)
            {
                Vector2 uv0 = new Vector2(0f, 0f), uv1 = new Vector2(1f, 0f), uv2 = new Vector2(1f, 1f), uv3 = new Vector2(0f, 1f);

                int nBack = AddVn(Vector3.back);
                int nFwd = AddVn(Vector3.forward);
                int va0 = AddV(new Vector3(a.x, a.y, z0)), vb0 = AddV(new Vector3(b.x, b.y, z0)), vc0 = AddV(new Vector3(c.x, c.y, z0));
                int va1 = AddV(new Vector3(a.x, a.y, z1)), vb1 = AddV(new Vector3(b.x, b.y, z1)), vc1 = AddV(new Vector3(c.x, c.y, z1));
                int t0 = AddVt(uv0), t1 = AddVt(uv1), t2 = AddVt(uv2);

                AddTri(va0, vc0, vb0, t0, t2, t1, nBack, nBack, nBack);
                AddTri(va1, vb1, vc1, t0, t1, t2, nFwd, nFwd, nFwd);

                Vector3 nSideAB = Vector3.Cross(new Vector3(b.x - a.x, b.y - a.y, 0f), Vector3.forward).normalized;
                AddQuad(new Vector3(a.x, a.y, z0), new Vector3(b.x, b.y, z0), new Vector3(b.x, b.y, z1), new Vector3(a.x, a.y, z1), uv0, uv1, uv2, uv3, nSideAB);

                Vector3 nSideBC = Vector3.Cross(new Vector3(c.x - b.x, c.y - b.y, 0f), Vector3.forward).normalized;
                AddQuad(new Vector3(b.x, b.y, z0), new Vector3(c.x, c.y, z0), new Vector3(c.x, c.y, z1), new Vector3(b.x, b.y, z1), uv0, uv1, uv2, uv3, nSideBC);

                Vector3 nSideCA = Vector3.Cross(new Vector3(a.x - c.x, a.y - c.y, 0f), Vector3.forward).normalized;
                AddQuad(new Vector3(c.x, c.y, z0), new Vector3(a.x, a.y, z0), new Vector3(a.x, a.y, z1), new Vector3(c.x, c.y, z1), uv0, uv1, uv2, uv3, nSideCA);
            }

            public void AddExtrudedTriangleY(Vector2 a, Vector2 b, Vector2 c, float y0, float y1)
            {
                Vector2 uv0 = new Vector2(0f, 0f), uv1 = new Vector2(1f, 0f), uv2 = new Vector2(1f, 1f), uv3 = new Vector2(0f, 1f);

                int nDown = AddVn(Vector3.down);
                int nUp = AddVn(Vector3.up);
                int va0 = AddV(new Vector3(a.x, y0, a.y)), vb0 = AddV(new Vector3(b.x, y0, b.y)), vc0 = AddV(new Vector3(c.x, y0, c.y));
                int va1 = AddV(new Vector3(a.x, y1, a.y)), vb1 = AddV(new Vector3(b.x, y1, b.y)), vc1 = AddV(new Vector3(c.x, y1, c.y));
                int t0 = AddVt(uv0), t1 = AddVt(uv1), t2 = AddVt(uv2);

                AddTri(va0, vc0, vb0, t0, t2, t1, nDown, nDown, nDown);
                AddTri(va1, vb1, vc1, t0, t1, t2, nUp, nUp, nUp);

                Vector3 nSideAB = Vector3.Cross(new Vector3(b.x - a.x, 0f, b.y - a.y), Vector3.up).normalized;
                AddQuad(new Vector3(a.x, y0, a.y), new Vector3(b.x, y0, b.y), new Vector3(b.x, y1, b.y), new Vector3(a.x, y1, a.y), uv0, uv1, uv2, uv3, nSideAB);

                Vector3 nSideBC = Vector3.Cross(new Vector3(c.x - b.x, 0f, c.y - b.y), Vector3.up).normalized;
                AddQuad(new Vector3(b.x, y0, b.y), new Vector3(c.x, y0, c.y), new Vector3(c.x, y1, c.y), new Vector3(b.x, y1, b.y), uv0, uv1, uv2, uv3, nSideBC);

                Vector3 nSideCA = Vector3.Cross(new Vector3(a.x - c.x, 0f, a.y - c.y), Vector3.up).normalized;
                AddQuad(new Vector3(c.x, y0, c.y), new Vector3(a.x, y0, a.y), new Vector3(a.x, y1, a.y), new Vector3(c.x, y1, c.y), uv0, uv1, uv2, uv3, nSideCA);
            }

            public void AddExtrudedTriangleX(Vector2 a, Vector2 b, Vector2 c, float x0, float x1)
            {
                Vector2 uv0 = new Vector2(0f, 0f), uv1 = new Vector2(1f, 0f), uv2 = new Vector2(1f, 1f), uv3 = new Vector2(0f, 1f);

                int nLeft = AddVn(Vector3.left);
                int nRight = AddVn(Vector3.right);
                int va0 = AddV(new Vector3(x0, a.x, a.y)), vb0 = AddV(new Vector3(x0, b.x, b.y)), vc0 = AddV(new Vector3(x0, c.x, c.y));
                int va1 = AddV(new Vector3(x1, a.x, a.y)), vb1 = AddV(new Vector3(x1, b.x, b.y)), vc1 = AddV(new Vector3(x1, c.x, c.y));
                int t0 = AddVt(uv0), t1 = AddVt(uv1), t2 = AddVt(uv2);

                AddTri(va0, vc0, vb0, t0, t2, t1, nLeft, nLeft, nLeft);
                AddTri(va1, vb1, vc1, t0, t1, t2, nRight, nRight, nRight);

                Vector3 nSideAB = Vector3.Cross(new Vector3(0f, b.x - a.x, b.y - a.y), Vector3.right).normalized;
                AddQuad(new Vector3(x0, a.x, a.y), new Vector3(x0, b.x, b.y), new Vector3(x1, b.x, b.y), new Vector3(x1, a.x, a.y), uv0, uv1, uv2, uv3, nSideAB);

                Vector3 nSideBC = Vector3.Cross(new Vector3(0f, c.x - b.x, c.y - b.y), Vector3.right).normalized;
                AddQuad(new Vector3(x0, b.x, b.y), new Vector3(x0, c.x, c.y), new Vector3(x1, c.x, c.y), new Vector3(x1, b.x, b.y), uv0, uv1, uv2, uv3, nSideBC);

                Vector3 nSideCA = Vector3.Cross(new Vector3(0f, a.x - c.x, a.y - c.y), Vector3.right).normalized;
                AddQuad(new Vector3(x0, c.x, c.y), new Vector3(x0, a.x, a.y), new Vector3(x1, a.x, a.y), new Vector3(x1, c.x, c.y), uv0, uv1, uv2, uv3, nSideCA);
            }

            public void AddTorusX(float cx, float cy, float cz, float rMajor, float rMinor, int majorSegments = 16, int minorSegments = 8)
            {
                int[,] v = new int[majorSegments + 1, minorSegments + 1];
                int[,] t = new int[majorSegments + 1, minorSegments + 1];
                int[,] n = new int[majorSegments + 1, minorSegments + 1];

                for (int i = 0; i <= majorSegments; i++)
                {
                    float a = i * 2f * Mathf.PI / majorSegments;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    float u = (float)i / majorSegments;

                    for (int j = 0; j <= minorSegments; j++)
                    {
                        float b = j * 2f * Mathf.PI / minorSegments;
                        float cb = Mathf.Cos(b), sb = Mathf.Sin(b);
                        float vCoord = (float)j / minorSegments;

                        float r = rMajor + rMinor * cb;
                        Vector3 pos = new Vector3(cx + rMinor * sb, cy + ca * r, cz + sa * r);
                        Vector3 norm = new Vector3(sb, ca * cb, sa * cb);

                        v[i, j] = AddV(pos);
                        t[i, j] = AddVt(new Vector2(u, vCoord));
                        n[i, j] = AddVn(norm);
                    }
                }

                for (int i = 0; i < majorSegments; i++)
                {
                    for (int j = 0; j < minorSegments; j++)
                    {
                        AddTri(v[i, j], v[i, j + 1], v[i + 1, j + 1], t[i, j], t[i, j + 1], t[i + 1, j + 1], n[i, j], n[i, j + 1], n[i + 1, j + 1]);
                        AddTri(v[i, j], v[i + 1, j + 1], v[i + 1, j], t[i, j], t[i + 1, j + 1], t[i + 1, j], n[i, j], n[i + 1, j + 1], n[i + 1, j]);
                    }
                }
            }

            public void AddDomeY(float cx, float cy, float cz, float radius, float height, bool top, int rings = 6, int segments = 16, Vector4 uvRect = default)
            {
                if (uvRect == default) uvRect = new Vector4(0f, 0f, 1f, 1f);
                int[,] v = new int[rings + 1, segments + 1];
                int[,] t = new int[rings + 1, segments + 1];
                int[,] n = new int[rings + 1, segments + 1];

                for (int r = 0; r <= rings; r++)
                {
                    float theta = (float)r / rings * (Mathf.PI * 0.5f);
                    float ringR = radius * Mathf.Cos(theta);
                    float ringY = cy + (top ? 1f : -1f) * height * Mathf.Sin(theta);
                    float ny = (top ? 1f : -1f) * Mathf.Sin(theta);
                    float cosT = Mathf.Cos(theta);

                    for (int s = 0; s <= segments; s++)
                    {
                        float phi = s * 2f * Mathf.PI / segments;
                        float ca = Mathf.Cos(phi), sa = Mathf.Sin(phi);

                        Vector3 pos = new Vector3(cx + ca * ringR, ringY, cz + sa * ringR);
                        Vector3 norm = new Vector3(ca * cosT, ny, sa * cosT).normalized;

                        v[r, s] = AddV(pos);
                        float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)s / segments);
                        float vUv = Mathf.Lerp(uvRect.y, uvRect.w, (float)r / rings);
                        t[r, s] = AddVt(new Vector2(u, vUv));
                        n[r, s] = AddVn(norm);
                    }
                }

                for (int r = 0; r < rings; r++)
                {
                    for (int s = 0; s < segments; s++)
                    {
                        AddTri(v[r, s], v[r + 1, s], v[r + 1, s + 1], t[r, s], t[r + 1, s], t[r + 1, s + 1], n[r, s], n[r + 1, s], n[r + 1, s + 1]);
                        AddTri(v[r, s], v[r + 1, s + 1], v[r, s + 1], t[r, s], t[r + 1, s + 1], t[r, s + 1], n[r, s], n[r + 1, s + 1], n[r, s + 1]);
                    }
                }
            }

            public void AddDomeZ(float cx, float cy, float cz, float radius, float depth, bool frontPz, int rings = 6, int segments = 16, Vector4 uvRect = default)
            {
                if (uvRect == default) uvRect = new Vector4(0f, 0f, 1f, 1f);
                int[,] v = new int[rings + 1, segments + 1];
                int[,] t = new int[rings + 1, segments + 1];
                int[,] n = new int[rings + 1, segments + 1];

                for (int r = 0; r <= rings; r++)
                {
                    float theta = (float)r / rings * (Mathf.PI * 0.5f);
                    float ringR = radius * Mathf.Cos(theta);
                    float ringZ = cz + (frontPz ? 1f : -1f) * depth * Mathf.Sin(theta);
                    float nz = (frontPz ? 1f : -1f) * Mathf.Sin(theta);
                    float cosT = Mathf.Cos(theta);

                    for (int s = 0; s <= segments; s++)
                    {
                        float phi = s * 2f * Mathf.PI / segments;
                        float ca = Mathf.Cos(phi), sa = Mathf.Sin(phi);

                        Vector3 pos = new Vector3(cx + ca * ringR, cy + sa * ringR, ringZ);
                        Vector3 norm = new Vector3(ca * cosT, sa * cosT, nz).normalized;

                        v[r, s] = AddV(pos);
                        float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)s / segments);
                        float vUv = Mathf.Lerp(uvRect.y, uvRect.w, (float)r / rings);
                        t[r, s] = AddVt(new Vector2(u, vUv));
                        n[r, s] = AddVn(norm);
                    }
                }

                for (int r = 0; r < rings; r++)
                {
                    for (int s = 0; s < segments; s++)
                    {
                        AddTri(v[r, s], v[r + 1, s], v[r + 1, s + 1], t[r, s], t[r + 1, s], t[r + 1, s + 1], n[r, s], n[r + 1, s], n[r + 1, s + 1]);
                        AddTri(v[r, s], v[r + 1, s + 1], v[r, s + 1], t[r, s], t[r + 1, s + 1], t[r, s + 1], n[r, s], n[r + 1, s + 1], n[r, s + 1]);
                    }
                }
            }

            public void AddDomeX(float cx, float cy, float cz, float radius, float length, bool rightPx, int rings = 6, int segments = 16, Vector4 uvRect = default)
            {
                if (uvRect == default) uvRect = new Vector4(0f, 0f, 1f, 1f);
                int[,] v = new int[rings + 1, segments + 1];
                int[,] t = new int[rings + 1, segments + 1];
                int[,] n = new int[rings + 1, segments + 1];

                for (int r = 0; r <= rings; r++)
                {
                    float theta = (float)r / rings * (Mathf.PI * 0.5f);
                    float ringR = radius * Mathf.Cos(theta);
                    float ringX = cx + (rightPx ? 1f : -1f) * length * Mathf.Sin(theta);
                    float nx = (rightPx ? 1f : -1f) * Mathf.Sin(theta);
                    float cosT = Mathf.Cos(theta);

                    for (int s = 0; s <= segments; s++)
                    {
                        float phi = s * 2f * Mathf.PI / segments;
                        float ca = Mathf.Cos(phi), sa = Mathf.Sin(phi);

                        Vector3 pos = new Vector3(ringX, cy + ca * ringR, cz + sa * ringR);
                        Vector3 norm = new Vector3(nx, ca * cosT, sa * cosT).normalized;

                        v[r, s] = AddV(pos);
                        float u = Mathf.Lerp(uvRect.x, uvRect.z, (float)s / segments);
                        float vUv = Mathf.Lerp(uvRect.y, uvRect.w, (float)r / rings);
                        t[r, s] = AddVt(new Vector2(u, vUv));
                        n[r, s] = AddVn(norm);
                    }
                }

                for (int r = 0; r < rings; r++)
                {
                    for (int s = 0; s < segments; s++)
                    {
                        AddTri(v[r, s], v[r + 1, s], v[r + 1, s + 1], t[r, s], t[r + 1, s], t[r + 1, s + 1], n[r, s], n[r + 1, s], n[r + 1, s + 1]);
                        AddTri(v[r, s], v[r + 1, s + 1], v[r, s + 1], t[r, s], t[r + 1, s + 1], t[r, s + 1], n[r, s], n[r + 1, s + 1], n[r, s + 1]);
                    }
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
                ("Prop_Fuse",                      "Prefab_Fuse",                  BuildFusePrefabRoot),
                ("Prop_Fuse_Blown",                "Prefab_Fuse_Blown",            BuildFuseBlownPrefabRoot),
                ("Prop_KnifeSwitch",               "Prefab_KnifeSwitch",           BuildKnifeSwitchPrefabRoot),
                ("Prop_SteamValve",                "Prefab_SteamValve",            BuildSteamValvePrefabRoot),
                ("Prop_KeypadConsole",             "Prefab_KeypadConsole",         BuildKeypadConsolePrefabRoot),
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
            Debug.Log($"<color=green>[Sector 7] BakeAllPrefabs complete — {saved}/{entries.Length} prefabs saved to {prefabDir}/</color>");
        }

        public static GameObject BuildFusePrefabRoot()
        {
            return BuildPropPrefabFromModel("Assets/Models/Model_Fuse.obj", "Prop_Fuse", go =>
            {
                ApplyChildMaterial(go, "Fuse_CeramicBody", "Assets/Materials/Mat_Ceramic_Fuse.mat");
                ApplyChildMaterial(go, "Fuse_BrassCaps",   "Assets/Materials/Mat_Brass_PBR.mat");
                ApplyChildMaterial(go, "Fuse_Element",     "Assets/Materials/Mat_Copper_PBR.mat");

                var col = go.AddComponent<CapsuleCollider>();
                col.radius = 0.024f;
                col.height = 0.19f;
                col.direction = 1; // Y-axis
                var rb = go.AddComponent<Rigidbody>();
                rb.mass = 0.35f;
            });
        }

        public static GameObject BuildFuseBlownPrefabRoot()
        {
            return BuildPropPrefabFromModel("Assets/Models/Model_Fuse_Blown.obj", "Prop_Fuse_Blown", go =>
            {
                ApplyChildMaterial(go, "Fuse_CeramicBody", "Assets/Materials/Mat_Ceramic_Fuse_Blown.mat");
                ApplyChildMaterial(go, "Fuse_BrassCaps",   "Assets/Materials/Mat_Brass_PBR.mat");
                ApplyChildMaterial(go, "Fuse_Scorch",      "Assets/Materials/Mat_PowderCoat_Black.mat");

                var col = go.AddComponent<CapsuleCollider>();
                col.radius = 0.024f;
                col.height = 0.19f;
                col.direction = 1; // Y-axis
                var rb = go.AddComponent<Rigidbody>();
                rb.mass = 0.35f;
            });
        }

        public static GameObject BuildKnifeSwitchPrefabRoot()
        {
            return BuildPropPrefabFromModel("Assets/Models/Model_KnifeSwitch.obj", "Prop_KnifeSwitch", go =>
            {
                ApplyChildMaterial(go, "KnifeSwitch_Base",        "Assets/Materials/Mat_PowderCoat_Black.mat");
                ApplyChildMaterial(go, "KnifeSwitch_ArcBarriers", "Assets/Materials/Mat_Ceramic_Fuse.mat");
                ApplyChildMaterial(go, "KnifeSwitch_CopperJaws",  "Assets/Materials/Mat_Copper_PBR.mat");
                ApplyChildMaterial(go, "KnifeSwitch_Blades",      "Assets/Materials/Mat_Copper_PBR.mat");
                ApplyChildMaterial(go, "KnifeSwitch_Handle",      "Assets/Materials/Mat_CastIron_Valve.mat");
                ApplyChildMaterial(go, "KnifeSwitch_Hardware",    "Assets/Materials/Mat_Brass_PBR.mat");

                var col = go.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 0f, 0.06f);
                col.size = new Vector3(0.28f, 0.38f, 0.16f);
            });
        }

        public static GameObject BuildSteamValvePrefabRoot()
        {
            return BuildPropPrefabFromModel("Assets/Models/Model_SteamValve.obj", "Prop_SteamValve", go =>
            {
                ApplyChildMaterial(go, "SteamValve_Wheel",    "Assets/Materials/Mat_CastIron_Valve.mat");
                ApplyChildMaterial(go, "SteamValve_Stem",     "Assets/Materials/Mat_Brass_PBR.mat");
                ApplyChildMaterial(go, "SteamValve_Bonnet",   "Assets/Materials/Mat_PowderCoat_Black.mat");
                ApplyChildMaterial(go, "SteamValve_Hardware", "Assets/Materials/Mat_Chrome_PBR.mat");

                var col = go.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 0f, 0.10f);
                col.size = new Vector3(0.26f, 0.26f, 0.22f);
            });
        }

        public static GameObject BuildKeypadConsolePrefabRoot()
        {
            return BuildPropPrefabFromModel("Assets/Models/Model_KeypadConsole.obj", "Prop_KeypadConsole", go =>
            {
                ApplyChildMaterial(go, "Keypad_Housing",   "Assets/Materials/Mat_PowderCoat_Black.mat");
                ApplyChildMaterial(go, "Keypad_Display",   "Assets/Materials/Mat_LED_Green.mat");
                ApplyChildMaterial(go, "Keypad_Keys",      "Assets/Materials/Mat_Industrial_Rubber.mat");
                ApplyChildMaterial(go, "Keypad_Key_Clear", "Assets/Materials/Mat_Hazard_Yellow.mat");
                ApplyChildMaterial(go, "Keypad_Key_Enter", "Assets/Materials/Mat_LED_Green.mat");
                ApplyChildMaterial(go, "Keypad_Bezel",     "Assets/Materials/Mat_Chrome_PBR.mat");

                var col = go.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 0f, 0.045f);
                col.size = new Vector3(0.26f, 0.34f, 0.12f);
            });
        }

        private static GameObject BuildPropPrefabFromModel(string modelPath, string rootName, Action<GameObject> configure)
        {
            var modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            GameObject go;
            if (modelAsset != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
                go.name = rootName;
                PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                foreach (var mc in go.GetComponentsInChildren<MeshCollider>())
                    UnityEngine.Object.DestroyImmediate(mc);
            }
            else
            {
                go = new GameObject(rootName);
            }
            configure?.Invoke(go);
            return go;
        }

        private static void ApplyChildMaterial(GameObject parent, string childName, string matPath)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null) return;
            Transform t = parent.transform.Find(childName);
            if (t != null)
            {
                var mr = t.GetComponent<MeshRenderer>();
                if (mr != null) mr.sharedMaterial = mat;
            }
        }
    }
}
