using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Sector7.Core;
using Sector7.Puzzles.Cooling;

namespace Sector7.EditorTools
{
    public static class Sector7VisualVerifier
    {
        private const string ScenePath = "Assets/Scenes/Sector7_Quarantine.unity";
        private const string OutputDir = @"C:\Users\strea\.gemini\antigravity\brain\31254976-fbd2-4f32-98fd-53999607f0bc";
        private const string SecondaryOutputDir = @"C:\Users\strea\.gemini\antigravity\brain\63c9b5b5-a8f6-4186-a44c-9a7fbd438d3d";
        private const int ImgWidth = 1920;
        private const int ImgHeight = 1080;

        [MenuItem("Sector 7/Run Full Verification & Capture", false, 50)]
        public static void RunFullVerificationAndCapture()
        {
            Directory.CreateDirectory(OutputDir);
            try { Directory.CreateDirectory(SecondaryOutputDir); } catch { }

            // Re-generate the 5-room facility scene to incorporate latest level builder & prop upgrades
            Sector7LevelBuilder.GeneratePrototypeRoom();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            if (!scene.IsValid())
            {
                Debug.LogError($"[VERIFY] Failed to open scene: {ScenePath}");
                return;
            }

            int passCount = 0;
            int failCount = 0;

            // 1. Asset & Scene Integrity Checks
            int missingScripts = 0;
            int nullMeshes = 0;
            int badMaterials = 0;

            // Check all scene GameObjects
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                CheckHierarchyIntegrity(root, "Scene", ref missingScripts, ref nullMeshes, ref badMaterials);
            }

            // Check all 7 prefabs in Assets/Prefabs/
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" });
            foreach (string guid in prefabGuids)
            {
                string pPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(pPath);
                if (prefab != null)
                {
                    CheckHierarchyIntegrity(prefab, Path.GetFileName(pPath), ref missingScripts, ref nullMeshes, ref badMaterials);
                }
            }

            bool integrityPass = (missingScripts == 0 && nullMeshes == 0 && badMaterials == 0);
            if (integrityPass) passCount++; else failCount++;
            Debug.Log($"[VERIFY] Integrity ({prefabGuids.Length} prefabs + scene): {(integrityPass ? "PASS" : "FAIL")} | missingScripts={missingScripts}, nullMeshes={nullMeshes}, badMaterials={badMaterials}");

            // 2. Zone C Laser Math Verification
            Vector3[] laserPath = null;
            bool laserPass = VerifyZoneCLaser(out laserPath);
            if (laserPass) passCount++; else failCount++;
            Debug.Log($"[VERIFY] Zone C Laser Raycast: {(laserPass ? "PASS" : "FAIL")}");

            // 3. Walkable Path Verification
            bool walkablePass = VerifyWalkablePaths();
            if (walkablePass) passCount++; else failCount++;
            Debug.Log($"[VERIFY] Walkable Paths: {(walkablePass ? "PASS" : "FAIL")}");

            // 4. Render 7 Screenshots
            int screenshotsCaptured = 0;
            try
            {
                CaptureShowroomModels(Path.Combine(OutputDir, "01_Showroom_Models.png"));
                screenshotsCaptured++;
                CaptureShowroomMaterials(Path.Combine(OutputDir, "02_Showroom_Materials.png"));
                screenshotsCaptured++;
                CaptureLabOverview(Path.Combine(OutputDir, "03_Lab_Overview.png"));
                screenshotsCaptured++;
                CaptureZoneAZoneB(Path.Combine(OutputDir, "04_ZoneA_ZoneB.png"));
                screenshotsCaptured++;
                CaptureZoneCLaserActive(Path.Combine(OutputDir, "05_ZoneC_Laser_Active.png"), laserPath);
                screenshotsCaptured++;
                CaptureZoneDTerminal(Path.Combine(OutputDir, "06_ZoneD_Terminal.png"));
                screenshotsCaptured++;
                CaptureZoneEChamberHatch(Path.Combine(OutputDir, "07_ZoneE_Chamber_Hatch.png"));
                screenshotsCaptured++;
            }
            catch (Exception ex)
            {
                failCount++;
                Debug.LogError($"[VERIFY] Screenshot capture exception: {ex}");
            }

            if (screenshotsCaptured == 7) passCount++; else failCount++;

            Debug.Log($"[VERIFY_SUMMARY] PASS={passCount} FAIL={failCount} | missingScripts={missingScripts} nullMeshes={nullMeshes} badMaterials={badMaterials} laser={(laserPass ? "PASS" : "FAIL")} walkable={(walkablePass ? "PASS" : "FAIL")} screenshots={screenshotsCaptured}/7");
        }

        private static void CheckHierarchyIntegrity(GameObject root, string context, ref int missingScripts, ref int nullMeshes, ref int badMaterials)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                GameObject go = t.gameObject;
                int ms = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
                if (ms > 0)
                {
                    missingScripts += ms;
                    Debug.LogError($"[VERIFY] Missing script ({ms}) on {context}/{GetPath(t)}");
                }

                MeshFilter mf = go.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh == null)
                {
                    nullMeshes++;
                    Debug.LogError($"[VERIFY] Null MeshFilter.sharedMesh on {context}/{GetPath(t)}");
                }

                Renderer rend = go.GetComponent<Renderer>();
                if (rend != null)
                {
                    Material[] mats = rend.sharedMaterials;
                    if (mats == null || mats.Length == 0)
                    {
                        if (!(rend is ParticleSystemRenderer))
                        {
                            badMaterials++;
                            Debug.LogError($"[VERIFY] Empty sharedMaterials on {context}/{GetPath(t)}");
                        }
                    }
                    else
                    {
                        for (int i = 0; i < mats.Length; i++)
                        {
                            Material m = mats[i];
                            if (m == null)
                            {
                                if (!(rend is ParticleSystemRenderer))
                                {
                                    badMaterials++;
                                    Debug.LogError($"[VERIFY] Null material[{i}] on {context}/{GetPath(t)}");
                                }
                            }
                            else if (m.shader == null || m.shader.name == "Hidden/InternalErrorShader")
                            {
                                badMaterials++;
                                Debug.LogError($"[VERIFY] Pink/error shader '{m.shader?.name}' in material '{m.name}' on {context}/{GetPath(t)}");
                            }
                        }
                    }
                }
            }
        }

        private static string GetPath(Transform t)
        {
            string p = t.name;
            while (t.parent != null)
            {
                t = t.parent;
                p = t.name + "/" + p;
            }
            return p;
        }

        private static bool VerifyZoneCLaser(out Vector3[] pathPoints)
        {
            pathPoints = null;
            GameObject emitterGo = GameObject.Find("Laser_Emitter_Unit");
            GameObject r1Go = GameObject.Find("Optical_Reflector_01");
            GameObject r2Go = GameObject.Find("Optical_Reflector_02");
            GameObject receiverGo = GameObject.Find("Coolant_Heat_Exchanger");

            if (emitterGo == null || r1Go == null || r2Go == null || receiverGo == null)
            {
                Debug.LogError("[VERIFY] Zone C laser objects missing.");
                return false;
            }

            Transform head1 = r1Go.transform.Find("Mirror_Head");
            Transform head2 = r2Go.transform.Find("Mirror_Head");
            if (head1 == null || head2 == null)
            {
                Debug.LogError("[VERIFY] Mirror_Head child missing on reflectors.");
                return false;
            }

            Vector3 orig1 = head1.localEulerAngles;
            Vector3 orig2 = head2.localEulerAngles;

            try
            {
                head1.localEulerAngles = new Vector3(orig1.x, 135f, orig1.z);
                head2.localEulerAngles = new Vector3(orig2.x, 45f, orig2.z);
                Physics.SyncTransforms();

                Vector3 p0 = emitterGo.transform.position;
                Vector3 d0 = emitterGo.transform.forward;

                if (!Physics.Raycast(p0, d0, out RaycastHit hit1, 35f, ~0, QueryTriggerInteraction.Ignore))
                {
                    Debug.LogError("[VERIFY] Laser Seg1 missed everything.");
                    return false;
                }
                LaserReflector ref1 = hit1.collider.GetComponentInParent<LaserReflector>();
                if (ref1 == null || ref1.gameObject != r1Go)
                {
                    Debug.LogError($"[VERIFY] Laser Seg1 hit '{hit1.collider.name}' instead of Optical_Reflector_01.");
                    return false;
                }

                Vector3 d1 = Vector3.Reflect(d0, hit1.normal);
                Vector3 p1 = hit1.point + d1 * 0.005f;
                if (!Physics.Raycast(p1, d1, out RaycastHit hit2, 35f, ~0, QueryTriggerInteraction.Ignore))
                {
                    Debug.LogError("[VERIFY] Laser Seg2 missed everything.");
                    return false;
                }
                LaserReflector ref2 = hit2.collider.GetComponentInParent<LaserReflector>();
                if (ref2 == null || ref2.gameObject != r2Go)
                {
                    Debug.LogError($"[VERIFY] Laser Seg2 hit '{hit2.collider.name}' instead of Optical_Reflector_02.");
                    return false;
                }

                Vector3 d2 = Vector3.Reflect(d1, hit2.normal);
                Vector3 p2 = hit2.point + d2 * 0.005f;
                if (!Physics.Raycast(p2, d2, out RaycastHit hit3, 35f, ~0, QueryTriggerInteraction.Ignore))
                {
                    Debug.LogError("[VERIFY] Laser Seg3 missed everything.");
                    return false;
                }
                LaserReceiver rec = hit3.collider.GetComponentInParent<LaserReceiver>();
                if (rec == null || rec.gameObject != receiverGo)
                {
                    Debug.LogError($"[VERIFY] Laser Seg3 hit '{hit3.collider.name}' instead of Coolant_Heat_Exchanger.");
                    return false;
                }

                pathPoints = new[] { p0, hit1.point, hit2.point, hit3.point };
                Debug.Log($"[VERIFY] Laser path verified: {p0} -> {hit1.point} (d1={d1}) -> {hit2.point} (d2={d2}) -> {hit3.point}");
                return true;
            }
            finally
            {
                head1.localEulerAngles = orig1;
                head2.localEulerAngles = orig2;
                Physics.SyncTransforms();
            }
        }

        private static bool VerifyWalkablePaths()
        {
            Physics.SyncTransforms();
            bool ok = true;

            // 1. BlastDoor opening at (0, 1.0, -8.0): check no Door_Frame or Wall collider blocks the doorway
            Collider[] doorHits = Physics.OverlapBox(new Vector3(0f, 1.0f, -8.0f), new Vector3(0.4f, 0.8f, 0.3f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            foreach (Collider c in doorHits)
            {
                if (c.name.Contains("Door_Frame") || c.name.Contains("Wall_South"))
                {
                    Debug.LogError($"[VERIFY] BlastDoor opening blocked by solid collider: {c.name}");
                    ok = false;
                }
            }

            // 2. Zone E West wall split at world (-3.75, 1.2, -13.7): no Chamber_Wall_West_* collider blocking
            Collider[] hatchHits = Physics.OverlapBox(new Vector3(-3.75f, 1.2f, -13.7f), new Vector3(0.35f, 0.8f, 0.35f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            foreach (Collider c in hatchHits)
            {
                if (c.name.Contains("Chamber_Wall_West"))
                {
                    Debug.LogError($"[VERIFY] Zone E West wall split blocked by: {c.name}");
                    ok = false;
                }
            }

            // 3. Escape corridor leads to Final_Escape_Trigger
            GameObject escTrig = GameObject.Find("Final_Escape_Trigger");
            if (escTrig == null)
            {
                Debug.LogError("[VERIFY] Final_Escape_Trigger not found.");
                ok = false;
            }
            else
            {
                Collider trigCol = escTrig.GetComponent<Collider>();
                if (trigCol == null || !trigCol.isTrigger)
                {
                    Debug.LogError("[VERIFY] Final_Escape_Trigger missing trigger Collider.");
                    ok = false;
                }

                // Linecast from inside chamber (-1.5, 1.2, -13.7) to trigger (-9.0, 1.2, -13.7)
                Vector3 start = new Vector3(-1.5f, 1.2f, -13.7f);
                Vector3 end = escTrig.transform.position;
                end.y = 1.2f;
                RaycastHit[] hits = Physics.RaycastAll(start, (end - start).normalized, Vector3.Distance(start, end), ~0, QueryTriggerInteraction.Ignore);
                foreach (RaycastHit h in hits)
                {
                    if (!h.collider.name.Contains("Emergency_Maintenance_Hatch"))
                    {
                        Debug.LogError($"[VERIFY] Escape corridor path blocked by: {h.collider.name} at {h.point}");
                        ok = false;
                    }
                }
            }

            return ok;
        }

        // ═══════════════════════════════════════════════════════════════
        //  SCREENSHOT HELPERS
        // ═══════════════════════════════════════════════════════════════

        private static Font GetBuiltinFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private static TextMesh CreateLabel(Transform parent, string text, Vector3 localPos, float charSize = 0.08f)
        {
            var go = new GameObject("Label_" + text);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 36;
            tm.characterSize = charSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.white;
            Font f = GetBuiltinFont();
            if (f != null)
            {
                tm.font = f;
                var mr = go.GetComponent<MeshRenderer>();
                if (mr != null && f.material != null) mr.sharedMaterial = f.material;
            }
            return tm;
        }

        private static Camera CreateTempCamera(Vector3 pos, Vector3 lookAt, float fov = 55f, Color? bg = null)
        {
            var camGo = new GameObject("Temp_Verify_Camera");
            camGo.transform.position = pos;
            camGo.transform.LookAt(lookAt);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = fov;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 200f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bg ?? new Color(0.06f, 0.08f, 0.11f, 1f);
            camGo.AddComponent<Sector7.Core.Sector7PostProcessing>();
            return cam;
        }

        private static void CaptureCameraToPng(Camera cam, string filePath)
        {
            RenderTexture rt = new RenderTexture(ImgWidth, ImgHeight, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 1;
            rt.Create();

            Texture2D tex = new Texture2D(ImgWidth, ImgHeight, TextureFormat.RGBA32, false);
            RenderTexture prevActive = RenderTexture.active;
            try
            {
                cam.targetTexture = rt;
                cam.Render();

                var pp = cam.GetComponent<Sector7.Core.Sector7PostProcessing>();
                if (pp != null)
                {
                    RenderTexture processedRt = RenderTexture.GetTemporary(ImgWidth, ImgHeight, 24, RenderTextureFormat.ARGB32);
                    try
                    {
                        pp.Process(rt, processedRt);
                        RenderTexture.active = processedRt;
                        tex.ReadPixels(new Rect(0, 0, ImgWidth, ImgHeight), 0, 0);
                    }
                    finally
                    {
                        RenderTexture.ReleaseTemporary(processedRt);
                    }
                }
                else
                {
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, ImgWidth, ImgHeight), 0, 0);
                }

                tex.Apply();
                byte[] pngBytes = tex.EncodeToPNG();
                File.WriteAllBytes(filePath, pngBytes);
                try
                {
                    if (!string.IsNullOrEmpty(SecondaryOutputDir))
                    {
                        Directory.CreateDirectory(SecondaryOutputDir);
                        File.WriteAllBytes(Path.Combine(SecondaryOutputDir, Path.GetFileName(filePath)), pngBytes);
                    }
                }
                catch { }
            }
            finally
            {
                RenderTexture.active = prevActive;
                cam.targetTexture = null;
                UnityEngine.Object.DestroyImmediate(rt);
                UnityEngine.Object.DestroyImmediate(tex);
            }
        }

        private static GameObject CreateShowroomStage(Vector3 origin)
        {
            var stage = new GameObject("Temp_Showroom_Stage");
            stage.transform.position = origin;

            var dirLtGo = new GameObject("Showroom_DirLight");
            dirLtGo.transform.SetParent(stage.transform, false);
            dirLtGo.transform.eulerAngles = new Vector3(45f, -30f, 0f);
            var lt = dirLtGo.AddComponent<Light>();
            lt.type = LightType.Directional;
            lt.intensity = 1.4f;
            lt.color = Color.white;

            var fillLtGo = new GameObject("Showroom_FillLight");
            fillLtGo.transform.SetParent(stage.transform, false);
            fillLtGo.transform.eulerAngles = new Vector3(20f, 150f, 0f);
            var fill = fillLtGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.intensity = 0.6f;
            fill.color = new Color(0.8f, 0.9f, 1f);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Showroom_Floor";
            floor.transform.SetParent(stage.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            floor.transform.localScale = new Vector3(40f, 0.2f, 40f);
            var fMat = new Material(Shader.Find("Standard"));
            fMat.color = new Color(0.14f, 0.16f, 0.20f);
            floor.GetComponent<MeshRenderer>().sharedMaterial = fMat;

            return stage;
        }

        private static Bounds ComputeBounds(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.one);
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }

        private static void CaptureShowroomModels(string filePath)
        {
            Vector3 origin = new Vector3(1000f, 0f, 0f);
            GameObject stage = CreateShowroomStage(origin);
            string[] modelFiles = Directory.GetFiles("Assets/Models", "Model_*.obj").OrderBy(p => p).ToArray();

            const int cols = 6;
            const float spacingX = 3.4f;
            const float spacingZ = 3.4f;

            for (int i = 0; i < modelFiles.Length; i++)
            {
                int row = i / cols;
                int col = i % cols;
                float x = (col - 2.5f) * spacingX;
                float z = (2.0f - row) * spacingZ;

                var ped = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ped.transform.SetParent(stage.transform, false);
                ped.transform.localPosition = new Vector3(x, 0.25f, z);
                ped.transform.localScale = new Vector3(1.6f, 0.25f, 1.6f);
                var pMat = new Material(Shader.Find("Standard"));
                pMat.color = new Color(0.24f, 0.27f, 0.32f);
                ped.GetComponent<MeshRenderer>().sharedMaterial = pMat;

                string assetPath = modelFiles[i].Replace('\\', '/');
                GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                if (asset != null)
                {
                    GameObject inst = UnityEngine.Object.Instantiate(asset, stage.transform);
                    inst.transform.localPosition = new Vector3(x, 0.5f, z);
                    inst.transform.localEulerAngles = new Vector3(0f, 25f, 0f);
                    Bounds b = ComputeBounds(inst);
                    float maxDim = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
                    if (maxDim > 0.001f)
                    {
                        float scale = 1.6f / maxDim;
                        inst.transform.localScale = Vector3.one * scale;
                        Bounds b2 = ComputeBounds(inst);
                        float lift = (origin.y + 0.52f) - b2.min.y;
                        inst.transform.position += new Vector3(0f, lift, 0f);
                    }
                }

                string shortName = Path.GetFileNameWithoutExtension(assetPath).Replace("Model_", "");
                var lbl = CreateLabel(stage.transform, shortName, new Vector3(x, 0.28f, z - 1.05f), 0.065f);
                lbl.transform.localEulerAngles = new Vector3(30f, 0f, 0f);
            }

            Camera cam = CreateTempCamera(origin + new Vector3(0f, 13.5f, -17.5f), origin + new Vector3(0f, 0.4f, 0f), 46f);
            CaptureCameraToPng(cam, filePath);
            UnityEngine.Object.DestroyImmediate(cam.gameObject);
            UnityEngine.Object.DestroyImmediate(stage);
        }

        private static void CaptureShowroomMaterials(string filePath)
        {
            Vector3 origin = new Vector3(1000f, 0f, 0f);
            GameObject stage = CreateShowroomStage(origin);

            string[] matFiles = Directory.GetFiles("Assets/Materials", "Mat_*.mat").OrderBy(p => p).ToArray();
            string[] texFiles = Directory.GetFiles("Assets/Textures", "Tex_*.png").OrderBy(p => p).ToArray();

            // Materials on spheres (8 per row, up to 4 rows)
            int matCols = 8;
            for (int i = 0; i < matFiles.Length; i++)
            {
                int row = i / matCols;
                int col = i % matCols;
                float x = (col - (matCols - 1) * 0.5f) * 2.1f;
                float y = 9.2f - row * 1.9f;

                var sp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sp.transform.SetParent(stage.transform, false);
                sp.transform.localPosition = new Vector3(x, y, 0f);
                sp.transform.localScale = Vector3.one * 1.15f;
                Material m = AssetDatabase.LoadAssetAtPath<Material>(matFiles[i].Replace('\\', '/'));
                if (m != null) sp.GetComponent<MeshRenderer>().sharedMaterial = m;

                string shortName = Path.GetFileNameWithoutExtension(matFiles[i]).Replace("Mat_", "");
                CreateLabel(stage.transform, shortName, new Vector3(x, y - 0.85f, -0.1f), 0.045f);
            }

            // Textures on quads (7 per row, up to 3 rows)
            int texCols = 7;
            for (int i = 0; i < texFiles.Length; i++)
            {
                int row = i / texCols;
                int col = i % texCols;
                float x = (col - (texCols - 1) * 0.5f) * 2.3f;
                float y = 1.4f - row * 1.9f;

                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.transform.SetParent(stage.transform, false);
                q.transform.localPosition = new Vector3(x, y, 0f);
                q.transform.localScale = new Vector3(1.35f, 1.35f, 1f);
                Texture2D t2d = AssetDatabase.LoadAssetAtPath<Texture2D>(texFiles[i].Replace('\\', '/'));
                var qMat = new Material(Shader.Find("Unlit/Texture"));
                qMat.mainTexture = t2d;
                q.GetComponent<MeshRenderer>().sharedMaterial = qMat;

                string shortName = Path.GetFileNameWithoutExtension(texFiles[i]).Replace("Tex_", "");
                CreateLabel(stage.transform, shortName, new Vector3(x, y - 0.95f, -0.1f), 0.048f);
            }

            Camera cam = CreateTempCamera(origin + new Vector3(0f, 3.4f, -17.0f), origin + new Vector3(0f, 3.4f, 0f), 45f);
            CaptureCameraToPng(cam, filePath);
            UnityEngine.Object.DestroyImmediate(cam.gameObject);
            UnityEngine.Object.DestroyImmediate(stage);
        }

        private static void CaptureLabOverview(string filePath)
        {
            GameObject upperPivot = GameObject.Find("Toroidal_Upper_Pivot");
            GameObject lowerPivot = GameObject.Find("Toroidal_Lower_Pivot");
            Vector3 origUp = upperPivot != null ? upperPivot.transform.localEulerAngles : Vector3.zero;
            Vector3 origLo = lowerPivot != null ? lowerPivot.transform.localEulerAngles : Vector3.zero;

            try
            {
                if (upperPivot != null) upperPivot.transform.localEulerAngles = new Vector3(0f, 35f, 0f);
                if (lowerPivot != null) lowerPivot.transform.localEulerAngles = new Vector3(0f, -40f, 0f);

                Camera cam = CreateTempCamera(new Vector3(-4.2f, 3.5f, 4.2f), new Vector3(0f, 1.6f, 0f), 65f);
                CaptureCameraToPng(cam, filePath);
                UnityEngine.Object.DestroyImmediate(cam.gameObject);
            }
            finally
            {
                if (upperPivot != null) upperPivot.transform.localEulerAngles = origUp;
                if (lowerPivot != null) lowerPivot.transform.localEulerAngles = origLo;
            }
        }

        private static void CaptureZoneAZoneB(string filePath)
        {
            GameObject genSmkGo = GameObject.Find("Generator_Exhaust_Smoke");
            GameObject flywheel = GameObject.Find("Generator_Flywheel");
            GameObject bladePivot = GameObject.Find("KnifeSwitch_Blade_Pivot");
            GameObject vmNeedle = GameObject.Find("Voltmeter_Needle");

            Vector3 origFly = flywheel != null ? flywheel.transform.localEulerAngles : Vector3.zero;
            Vector3 origBlade = bladePivot != null ? bladePivot.transform.localEulerAngles : Vector3.zero;
            Vector3 origVm = vmNeedle != null ? vmNeedle.transform.localEulerAngles : Vector3.zero;

            try
            {
                if (genSmkGo != null)
                {
                    ParticleSystem ps = genSmkGo.GetComponent<ParticleSystem>();
                    if (ps != null) ps.Simulate(2.5f, true, true);
                }
                if (flywheel != null) flywheel.transform.localEulerAngles = new Vector3(45f, 0f, 0f);
                if (bladePivot != null) bladePivot.transform.localEulerAngles = new Vector3(-85f, 0f, 0f);
                if (vmNeedle != null) vmNeedle.transform.localEulerAngles = new Vector3(0f, 0f, 38f);

                Camera cam = CreateTempCamera(new Vector3(-4.2f, 2.2f, -1.2f), new Vector3(-6.6f, 1.15f, -3.2f), 64f);
                CaptureCameraToPng(cam, filePath);
                UnityEngine.Object.DestroyImmediate(cam.gameObject);
            }
            finally
            {
                if (flywheel != null) flywheel.transform.localEulerAngles = origFly;
                if (bladePivot != null) bladePivot.transform.localEulerAngles = origBlade;
                if (vmNeedle != null) vmNeedle.transform.localEulerAngles = origVm;
            }
        }

        private static void CaptureZoneCLaserActive(string filePath, Vector3[] laserPath)
        {
            GameObject emitterGo = GameObject.Find("Laser_Emitter_Unit");
            GameObject r1Go = GameObject.Find("Optical_Reflector_01");
            GameObject r2Go = GameObject.Find("Optical_Reflector_02");
            Transform head1 = r1Go != null ? r1Go.transform.Find("Mirror_Head") : null;
            Transform head2 = r2Go != null ? r2Go.transform.Find("Mirror_Head") : null;

            Vector3 orig1 = head1 != null ? head1.localEulerAngles : Vector3.zero;
            Vector3 orig2 = head2 != null ? head2.localEulerAngles : Vector3.zero;

            LineRenderer lr = emitterGo != null ? emitterGo.GetComponent<LineRenderer>() : null;
            bool origLrEnabled = lr != null && lr.enabled;
            int origPosCount = lr != null ? lr.positionCount : 0;
            Material origMat = lr != null ? lr.sharedMaterial : null;

            Light nozzleLt = emitterGo != null ? emitterGo.transform.Find("Nozzle_Light")?.GetComponent<Light>() : null;
            float origNozzleInt = nozzleLt != null ? nozzleLt.intensity : 0f;

            GameObject steamJet = GameObject.Find("Steam_Jet_Particles");
            GameObject freezeFog = GameObject.Find("Coolant_Freeze_Fog");
            GameObject blowoff = GameObject.Find("Compressor_Blowoff_Steam");

            try
            {
                if (head1 != null) head1.localEulerAngles = new Vector3(orig1.x, 135f, orig1.z);
                if (head2 != null) head2.localEulerAngles = new Vector3(orig2.x, 45f, orig2.z);

                if (lr != null && laserPath != null && laserPath.Length >= 4)
                {
                    lr.enabled = true;
                    lr.useWorldSpace = true;
                    lr.startWidth = 0.06f;
                    lr.endWidth = 0.06f;
                    Material beamMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Mat_Laser_Beam.mat");
                    if (beamMat != null) lr.sharedMaterial = beamMat;
                    lr.positionCount = laserPath.Length;
                    lr.SetPositions(laserPath);
                }
                if (nozzleLt != null) nozzleLt.intensity = 2.5f;

                if (steamJet != null) steamJet.GetComponent<ParticleSystem>()?.Simulate(1.5f, true, true);
                if (freezeFog != null) freezeFog.GetComponent<ParticleSystem>()?.Simulate(2.0f, true, true);
                if (blowoff != null) blowoff.GetComponent<ParticleSystem>()?.Simulate(1.2f, true, true);

                Camera cam = CreateTempCamera(new Vector3(-1.5f, 3.0f, 1.5f), new Vector3(-1.5f, 1.1f, 5.5f), 68f);
                CaptureCameraToPng(cam, filePath);
                UnityEngine.Object.DestroyImmediate(cam.gameObject);
            }
            finally
            {
                if (head1 != null) head1.localEulerAngles = orig1;
                if (head2 != null) head2.localEulerAngles = orig2;
                if (lr != null)
                {
                    lr.enabled = origLrEnabled;
                    lr.positionCount = origPosCount;
                    lr.sharedMaterial = origMat;
                }
                if (nozzleLt != null) nozzleLt.intensity = origNozzleInt;
                Physics.SyncTransforms();
            }
        }

        private static void CaptureZoneDTerminal(string filePath)
        {
            GameObject termTextGo = GameObject.Find("Terminal_Screen_Text");
            if (termTextGo != null)
            {
                TextMesh tm = termTextGo.GetComponent<TextMesh>();
                if (tm != null)
                {
                    tm.text = "╔═══════════════════════════════════════╗\n" +
                              "║ SECTOR 7 MAINFRAME OS v4.2.1 // NODE 1║\n" +
                              "╚═══════════════════════════════════════╝\n" +
                              "PWR: AUX GEN (480.0V) | CORE: NOMINAL (94.2K)\n" +
                              "─────────────────────────────────────────\n" +
                              "         >> REAL-TIME TELEMETRY <<\n" +
                              "[Z-A] CRYO RESEARCH LAB ... [ 94.2K ] NOMINAL\n" +
                              "[Z-B] POWER SUBSTATION .... [ 480V  ] FUSE OK\n" +
                              "[Z-C] COOLANT EXCHANGER ... [ 85PSI ] ISOLATED\n" +
                              "[Z-D] SECURITY COMMAND .... [LOCKED ] OVERRIDE\n" +
                              "[Z-E] EVACUATION CHAMBER .. [ 0 PSI ] READY\n" +
                              "─────────────────────────────────────────\n" +
                              "OVERRIDE PASSCODE: [ 7 4 2 9 ]_ █";
                    tm.fontSize = 20;
                    tm.color = new Color(0.2f, 1.0f, 0.45f);
                }
            }

            // Green phosphor screen glow fill light
            GameObject glowGo = new GameObject("Temp_Terminal_Phosphor_Glow");
            glowGo.transform.position = new Vector3(5.75f, 1.45f, -2.5f);
            Light glowLt = glowGo.AddComponent<Light>();
            glowLt.type = LightType.Point;
            glowLt.color = new Color(0.2f, 1.0f, 0.45f);
            glowLt.intensity = 1.6f;
            glowLt.range = 2.2f;
            glowLt.shadows = LightShadows.Soft;

            try
            {
                Camera cam = CreateTempCamera(new Vector3(4.55f, 1.44f, -2.5f), new Vector3(6.25f, 1.30f, -2.5f), 45f);
                CaptureCameraToPng(cam, filePath);
                UnityEngine.Object.DestroyImmediate(cam.gameObject);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(glowGo);
            }
        }

        private static void CaptureZoneEChamberHatch(string filePath)
        {
            GameObject chamber = GameObject.Find("Zone_E_DecompressionChamber");
            Transform hinge = chamber != null ? chamber.transform.Find("Hinge_Pivot") : null;
            Transform escLtTr = chamber != null ? chamber.transform.Find("Maintenance_Escape_Corridor/Escape_Corridor_Light") : null;
            Light escLt = escLtTr != null ? escLtTr.GetComponent<Light>() : null;

            Vector3 origHinge = hinge != null ? hinge.localEulerAngles : Vector3.zero;
            bool origEscEnabled = escLt != null && escLt.enabled;
            float origEscInt = escLt != null ? escLt.intensity : 0f;

            try
            {
                if (hinge != null) hinge.localEulerAngles = new Vector3(0f, -110f, 0f);
                if (escLt != null)
                {
                    escLt.enabled = true;
                    escLt.intensity = 3.5f;
                }

                Camera cam = CreateTempCamera(new Vector3(1.5f, 1.8f, -12.2f), new Vector3(-4.2f, 1.1f, -13.7f), 62f);
                CaptureCameraToPng(cam, filePath);
                UnityEngine.Object.DestroyImmediate(cam.gameObject);
            }
            finally
            {
                if (hinge != null) hinge.localEulerAngles = origHinge;
                if (escLt != null)
                {
                    escLt.enabled = origEscEnabled;
                    escLt.intensity = origEscInt;
                }
            }
        }
    }
}
