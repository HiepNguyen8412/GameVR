// Sector7LevelBuilder.cs — Fully Upgraded Level Builder
// Generates Assets/Scenes/Sector7_Quarantine.unity with all zones wired.
// STRICT OWNERSHIP: This file only. Do NOT modify Assets/Scripts/*.
// Unity 6000.6.7f1 / Built-in RP / Legacy Input / Zero external dependencies.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Sector7.Core;
using Sector7.Interaction;
using Sector7.Player;
using Sector7.Puzzles.Power;
using Sector7.Puzzles.Cooling;
using Sector7.Puzzles.Terminal;
using Sector7.UI;

namespace Sector7.EditorTools
{
    public static class Sector7LevelBuilder
    {
        // ── scene-level handles ────────────────────────────────────────
        static Light[]       s_emergencyRedLights;
        static Light[]       s_mainLabLights;
        static Transform[]   s_rotatingAlarmBeacons;
        static ParticleSystem s_smokeLeakPS;
        static ParticleSystem s_sparkPS;
        static ParticleSystem s_coolantSteamPS;
        static AudioSource   s_alarmSirenSource;
        static AudioSource   s_coreHumSource;
        static Light[]       s_chamberStripLights;
        static Transform     s_cameraTransform;

        static BlastDoorController   s_blastDoor;
        static TensionSystem         s_tensionSystem;
        static AIAssistant           s_aiAssistant;
        static DecompressionChamber  s_decompressionChamber;
        static FirstPersonController s_playerController;

        // ═══════════════════════════════════════════════════════════════
        //  MENU ENTRY
        // ═══════════════════════════════════════════════════════════════
        [MenuItem("Sector 7/Generate Prototype Room", false, 10)]
        public static void GeneratePrototypeRoom()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var root = new GameObject("Sector7_Room");

            SetupAmbientLighting();
            CreateLaboratoryShell(root.transform);
            CreateQuantumCore(root.transform);

            s_blastDoor           = CreateBlastDoor(root.transform);
            CreatePowerStation(root.transform);
            CreateCoolingArray(root.transform);
            CreateSecurityStation(root.transform);
            s_decompressionChamber = CreateDecompressionChamber(root.transform);

            s_playerController = CreatePlayerRig(root.transform);
            s_tensionSystem    = CreateTensionSystem(root.transform);
            s_aiAssistant      = root.AddComponent<AIAssistant>();

            // Game Manager
            var gmGo = new GameObject("Sector7_GameManager");
            gmGo.transform.SetParent(root.transform);
            var gm = gmGo.AddComponent<Sector7GameManager>();
            gm.SetupReferences(s_blastDoor, s_tensionSystem, s_aiAssistant,
                               s_decompressionChamber, s_playerController);

            // HUD
            var hudGo = new GameObject("Sector7_HUD");
            hudGo.transform.SetParent(root.transform);
            var hud = hudGo.AddComponent<Sector7HUD>();
            hud.SetupReferences(s_decompressionChamber);

            // ── Save scene & register in EditorBuildSettings ─────────
            const string scenePath = "Assets/Scenes/Sector7_Quarantine.unity";
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), scenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("<color=green>[Sector 7] GeneratePrototypeRoom → " + scenePath + "</color>");
        }

        // ═══════════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Load model prefab from Assets/Models/. If the .obj isn't importable
        /// as a prefab, instantiate a primitive fallback instead.
        /// </summary>
        public static GameObject CreateAssetModelOrPrimitive(
            string modelPath,
            PrimitiveType fallback,
            string goName,
            Transform parent,
            Vector3 localPos,
            Vector3 localEuler,
            Vector3 localScale,
            string matPath = null,
            bool addBoxCollider = true)
        {
            GameObject go = null;

            // Unity imports .obj as a model asset — load as GameObject prefab
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (prefab != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                go.name = goName;
                // Strip any existing PrefabInstance connection so we own it fully
                PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely,
                                                   InteractionMode.AutomatedAction);
                // Remove mesh colliders — replace with BoxCollider below
                foreach (var mc in go.GetComponentsInChildren<MeshCollider>())
                    Object.DestroyImmediate(mc);
                // Apply material to all MeshRenderers
                if (!string.IsNullOrEmpty(matPath))
                {
                    var mat = LoadMaterial(matPath);
                    if (mat != null)
                        foreach (var mr in go.GetComponentsInChildren<MeshRenderer>())
                            mr.sharedMaterial = mat;
                }
            }
            else
            {
                go = GameObject.CreatePrimitive(fallback);
                go.name = goName;
                // Remove default collider (we add BoxCollider below)
                var c = go.GetComponent<Collider>();
                if (c != null) Object.DestroyImmediate(c);
                if (!string.IsNullOrEmpty(matPath))
                {
                    var mat = LoadMaterial(matPath);
                    if (mat != null)
                    {
                        var mr = go.GetComponent<MeshRenderer>();
                        if (mr) mr.sharedMaterial = mat;
                    }
                }
            }

            go.transform.SetParent(parent, false);
            go.transform.localPosition    = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale       = localScale;

            if (addBoxCollider) go.AddComponent<BoxCollider>();
            return go;
        }

        public static Material LoadMaterial(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            return AssetDatabase.LoadAssetAtPath<Material>(path);
        }

        public static AudioClip LoadAudioClip(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        /// <summary>Create ParticleSystem with built-in Default-Particle material (no pink).</summary>
        public static ParticleSystem MakeParticles(
            Transform parent, string psName, Vector3 localPos,
            Color startColor, float rate = 5f)
        {
            var go = new GameObject(psName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            var ps   = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor    = startColor;
            main.startSpeed    = 1f;
            main.startLifetime = 2f;
            main.startSize     = 0.3f;
            main.loop          = true;
            main.playOnAwake   = true;
            main.maxParticles  = 50;

            var em = ps.emission;
            em.rateOverTime = rate;

            var shape = ps.shape;
            shape.enabled   = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle     = 15f;

            // Built-in Default-Particle material — prevents pink/magenta
            var psr = go.GetComponent<ParticleSystemRenderer>();
            var builtinMat = Resources.GetBuiltinResource<Material>("Default-Particle.mat");
            if (builtinMat == null)
            {
                // Fallback: load any material from project
                var guids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Materials" });
                if (guids.Length > 0)
                    builtinMat = AssetDatabase.LoadAssetAtPath<Material>(
                        AssetDatabase.GUIDToAssetPath(guids[0]));
            }
            if (builtinMat != null)
            {
                psr.sharedMaterial = builtinMat;
                psr.trailMaterial  = builtinMat;
            }
            psr.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        // ── Cube helper ───────────────────────────────────────────────
        static GameObject Cube(string name, Transform parent, Vector3 lpos, Vector3 scale,
                                string matPath = null, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<BoxCollider>());
            if (collider) go.AddComponent<BoxCollider>();
            go.transform.SetParent(parent, false);
            go.transform.localPosition = lpos;
            go.transform.localScale    = scale;
            if (!string.IsNullOrEmpty(matPath))
            {
                var mat = LoadMaterial(matPath);
                if (mat) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            return go;
        }

        static Light AddPointLight(Transform parent, Vector3 lpos, Color col,
                                   float intensity = 1f, float range = 8f, string lightName = "PointLight")
        {
            var go = new GameObject(lightName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = lpos;
            var lt = go.AddComponent<Light>();
            lt.type      = LightType.Point;
            lt.color     = col;
            lt.intensity = intensity;
            lt.range     = range;
            return lt;
        }

        static AudioSource MakeAudioSource(GameObject go, AudioClip clip,
                                           bool loop = false, float vol = 1f)
        {
            var src = go.AddComponent<AudioSource>();
            src.clip         = clip;
            src.loop         = loop;
            src.volume       = vol;
            src.playOnAwake  = false;
            src.spatialBlend = 1f;
            return src;
        }

        static void SetFieldSafe(object obj, string fieldName, object value)
        {
            if (obj == null || value == null) return;
            var field = obj.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            if (field != null)
                try { field.SetValue(obj, value); } catch { }
        }

        static void SetupAmbientLighting()
        {
            RenderSettings.ambientMode  = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.08f, 0.08f, 0.12f);

            var dl = new GameObject("Directional_Light");
            dl.transform.eulerAngles = new Vector3(50, -30, 0);
            var lt = dl.AddComponent<Light>();
            lt.type           = LightType.Directional;
            lt.color          = new Color(0.4f, 0.4f, 0.5f);
            lt.intensity      = 0.4f;
            lt.shadows        = LightShadows.Soft;
            lt.shadowStrength = 0.6f;
        }

        // ═══════════════════════════════════════════════════════════════
        //  1.  LABORATORY SHELL
        // ═══════════════════════════════════════════════════════════════
        static void CreateLaboratoryShell(Transform root)
        {
            var shell = new GameObject("Lab_Shell");
            shell.transform.SetParent(root, false);
            var t = shell.transform;

            // Floor / Ceiling
            Cube("Floor",   t, new Vector3(0,-0.25f, 0), new Vector3(16f,0.5f,16f),
                 "Assets/Materials/Mat_SciFi_Floor.mat");
            Cube("Ceiling", t, new Vector3(0, 4.25f, 0), new Vector3(16f,0.5f,16f));

            // Walls
            var wallMat = "Assets/Materials/Mat_Metal_Wall.mat";
            Cube("Wall_North", t, new Vector3(0,2f,8.25f),  new Vector3(16f,4f,0.5f), wallMat);
            Cube("Wall_East",  t, new Vector3(8.25f,2f,0),  new Vector3(0.5f,4f,16f), wallMat);
            Cube("Wall_West",  t, new Vector3(-8.25f,2f,0), new Vector3(0.5f,4f,16f), wallMat);

            // South wall split — 5m wide × 4m tall door opening at x=0
            Cube("Wall_South_Left",  t, new Vector3(-5.25f,2f,-8.25f), new Vector3(5.5f,4f,0.5f), wallMat);
            Cube("Wall_South_Right", t, new Vector3( 5.25f,2f,-8.25f), new Vector3(5.5f,4f,0.5f), wallMat);
            Cube("Wall_South_Top",   t, new Vector3(0,4.25f,-8.25f),   new Vector3(5f,0.5f,0.5f), wallMat);

            // Hazard stripes on floor edges
            var stripMat = "Assets/Materials/Mat_Hazard_Stripes.mat";
            Cube("Hazard_N", t, new Vector3(0,0.01f, 7.5f), new Vector3(16f,0.02f,0.5f), stripMat, false);
            Cube("Hazard_S", t, new Vector3(0,0.01f,-7.5f), new Vector3(16f,0.02f,0.5f), stripMat, false);
            Cube("Hazard_E", t, new Vector3( 7.5f,0.01f,0), new Vector3(0.5f,0.02f,16f), stripMat, false);
            Cube("Hazard_W", t, new Vector3(-7.5f,0.01f,0), new Vector3(0.5f,0.02f,16f), stripMat, false);

            // Biohazard sign on North wall (quad)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "Biohazard_Sign";
                Object.DestroyImmediate(q.GetComponent<Collider>());
                q.transform.SetParent(t, false);
                q.transform.localPosition    = new Vector3(0, 2.5f, 7.98f);
                q.transform.localEulerAngles = new Vector3(0, 180f, 0);
                q.transform.localScale       = new Vector3(1.2f, 1.2f, 1f);
                var bm = LoadMaterial("Assets/Materials/Mat_Biohazard_Sign.mat");
                if (bm) q.GetComponent<MeshRenderer>().sharedMaterial = bm;
            }

            // 4× Ceiling lights
            Vector3[] cPos = {
                new Vector3(-4,4,-4), new Vector3(4,4,-4),
                new Vector3(-4,4,4),  new Vector3(4,4,4)
            };
            var mainLightsList = new List<Light>();
            for (int i = 0; i < 4; i++)
            {
                CreateAssetModelOrPrimitive(
                    "Assets/Models/Model_CeilingLight.obj", PrimitiveType.Cylinder,
                    "CeilingLight_" + i, t, cPos[i], Vector3.zero,
                    new Vector3(0.5f,0.18f,0.5f), null, false);
                var lt = AddPointLight(t, cPos[i] + Vector3.down * 0.5f,
                                       new Color(0.9f,0.95f,1f), 1.2f, 12f,
                                       "MainLabLight_" + i);
                lt.shadows = LightShadows.Soft;
                mainLightsList.Add(lt);
            }
            s_mainLabLights = mainLightsList.ToArray();

            // Emergency red lights
            Vector3[] redPos = {
                new Vector3(-6,3,-6), new Vector3(6,3,-6),
                new Vector3(-6,3, 6), new Vector3(6,3, 6),
                new Vector3(0,3,0),   new Vector3(0,3,-5)
            };
            var redList = new List<Light>();
            for (int i = 0; i < redPos.Length; i++)
                redList.Add(AddPointLight(t, redPos[i], Color.red, 0f, 6f,
                                          "EmergencyRed_" + i));
            s_emergencyRedLights = redList.ToArray();

            // Rotating alarm beacons
            Vector3[] bPos = { new Vector3(0,3.8f,0), new Vector3(4,3.8f,4) };
            var beaconList = new List<Transform>();
            for (int i = 0; i < 2; i++)
            {
                var bGo = new GameObject("AlarmBeacon_" + i);
                bGo.transform.SetParent(t, false);
                bGo.transform.localPosition = bPos[i];
                var sp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sp.name = "Beacon_Sphere";
                Object.DestroyImmediate(sp.GetComponent<Collider>());
                sp.transform.SetParent(bGo.transform, false);
                sp.transform.localScale = new Vector3(0.2f,0.2f,0.2f);
                var bmat = new Material(Shader.Find("Standard"));
                bmat.SetColor("_EmissionColor", new Color(1f,0.5f,0f)*2f);
                bmat.EnableKeyword("_EMISSION");
                sp.GetComponent<MeshRenderer>().sharedMaterial = bmat;
                beaconList.Add(bGo.transform);
            }
            s_rotatingAlarmBeacons = beaconList.ToArray();

            // Shared particle systems
            s_smokeLeakPS    = MakeParticles(t, "SmokeLeakParticles",
                                              new Vector3(0,0.5f,0),
                                              new Color(0.6f,0.6f,0.6f,0.5f));
            s_sparkPS        = MakeParticles(t, "SparkParticles",
                                              new Vector3(-4,1.5f,-4),
                                              new Color(1f,0.8f,0.2f), 0f);
            s_coolantSteamPS = MakeParticles(t, "CoolantSteamParticles",
                                              new Vector3(0,0,4),
                                              new Color(0.5f,0.8f,1f,0.6f));

            // 2× Storage Lockers
            for (int i = 0; i < 2; i++)
                CreateAssetModelOrPrimitive(
                    "Assets/Models/Model_StorageLocker.obj", PrimitiveType.Cube,
                    "StorageLocker_" + i, t,
                    new Vector3(7.5f, 1.05f, (i == 0 ? 3f : -3f)),
                    Vector3.zero, new Vector3(0.8f,2.1f,0.6f), null, true);

            // Coolant pipes overhead
            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_CoolantPipes.obj", PrimitiveType.Cylinder,
                "CoolantPipes_Overhead", t,
                new Vector3(0,3.5f,2f), Vector3.zero, new Vector3(0.3f,0.3f,1f),
                null, false);

            // Audio sources
            var alarmGo = new GameObject("AlarmSiren_AudioSource");
            alarmGo.transform.SetParent(t, false);
            alarmGo.transform.localPosition = new Vector3(0,3.5f,0);
            s_alarmSirenSource = MakeAudioSource(alarmGo,
                LoadAudioClip("Assets/Audio/Alarm_Siren.wav"), true);

            var humGo = new GameObject("CoreHum_AudioSource");
            humGo.transform.SetParent(t, false);
            s_coreHumSource = MakeAudioSource(humGo,
                LoadAudioClip("Assets/Audio/Alarm_Siren.wav"), true, 0.3f);

            // Chamber strip accent lights
            var stripList = new List<Light>();
            Vector3[] slPos = { new Vector3(-8,1.5f,0), new Vector3(8,1.5f,0) };
            for (int i = 0; i < 2; i++)
                stripList.Add(AddPointLight(t, slPos[i], new Color(1f,0.4f,0f), 0f, 10f,
                                            "ChamberStripLight_" + i));
            s_chamberStripLights = stripList.ToArray();

            // ── Structural Steel Support Pillars (8× along walls at 4m intervals) ─
            // Lab perimeter is 16m × 16m (x[-8..8], z[-8..8], y[0..4]).
            // Pillars placed 4m from corners:
            // North wall (z=7.8): Pillar 01 (x=-4), Pillar 02 (x=4)
            // East wall  (x=7.8): Pillar 03 (z=4),  Pillar 04 (z=-4)
            // South wall (z=-7.8): Pillar 05 (x=4),  Pillar 06 (x=-4)
            // West wall  (x=-7.8): Pillar 07 (z=-4), Pillar 08 (z=4)
            var pillarConfigs = new[]
            {
                new { name = "Lab_Pillar_01", pos = new Vector3(-4f, 2f, 7.8f),  scale = new Vector3(0.6f, 4f, 0.4f), basePos = new Vector3(-4f, 0.15f, 7.75f), capPos = new Vector3(-4f, 3.85f, 7.75f), collarScale = new Vector3(0.75f, 0.3f, 0.5f), sconcePos = new Vector3(-4f, 2.3f, 7.55f), sconceScale = new Vector3(0.22f, 0.15f, 0.12f), lightPos = new Vector3(-4f, 2.2f, 7.42f) },
                new { name = "Lab_Pillar_02", pos = new Vector3( 4f, 2f, 7.8f),  scale = new Vector3(0.6f, 4f, 0.4f), basePos = new Vector3( 4f, 0.15f, 7.75f), capPos = new Vector3( 4f, 3.85f, 7.75f), collarScale = new Vector3(0.75f, 0.3f, 0.5f), sconcePos = new Vector3( 4f, 2.3f, 7.55f), sconceScale = new Vector3(0.22f, 0.15f, 0.12f), lightPos = new Vector3( 4f, 2.2f, 7.42f) },
                new { name = "Lab_Pillar_03", pos = new Vector3( 7.8f, 2f, 4f),  scale = new Vector3(0.4f, 4f, 0.6f), basePos = new Vector3( 7.75f, 0.15f, 4f), capPos = new Vector3( 7.75f, 3.85f, 4f), collarScale = new Vector3(0.5f, 0.3f, 0.75f), sconcePos = new Vector3( 7.55f, 2.3f, 4f), sconceScale = new Vector3(0.12f, 0.15f, 0.22f), lightPos = new Vector3( 7.42f, 2.2f, 4f) },
                new { name = "Lab_Pillar_04", pos = new Vector3( 7.8f, 2f, -4f), scale = new Vector3(0.4f, 4f, 0.6f), basePos = new Vector3( 7.75f, 0.15f, -4f), capPos = new Vector3( 7.75f, 3.85f, -4f), collarScale = new Vector3(0.5f, 0.3f, 0.75f), sconcePos = new Vector3( 7.55f, 2.3f, -4f), sconceScale = new Vector3(0.12f, 0.15f, 0.22f), lightPos = new Vector3( 7.42f, 2.2f, -4f) },
                new { name = "Lab_Pillar_05", pos = new Vector3( 4f, 2f, -7.8f), scale = new Vector3(0.6f, 4f, 0.4f), basePos = new Vector3( 4f, 0.15f, -7.75f), capPos = new Vector3( 4f, 3.85f, -7.75f), collarScale = new Vector3(0.75f, 0.3f, 0.5f), sconcePos = new Vector3( 4f, 2.3f, -7.55f), sconceScale = new Vector3(0.22f, 0.15f, 0.12f), lightPos = new Vector3( 4f, 2.2f, -7.42f) },
                new { name = "Lab_Pillar_06", pos = new Vector3(-4f, 2f, -7.8f), scale = new Vector3(0.6f, 4f, 0.4f), basePos = new Vector3(-4f, 0.15f, -7.75f), capPos = new Vector3(-4f, 3.85f, -7.75f), collarScale = new Vector3(0.75f, 0.3f, 0.5f), sconcePos = new Vector3(-4f, 2.3f, -7.55f), sconceScale = new Vector3(0.22f, 0.15f, 0.12f), lightPos = new Vector3(-4f, 2.2f, -7.42f) },
                new { name = "Lab_Pillar_07", pos = new Vector3(-7.8f, 2f, -4f), scale = new Vector3(0.4f, 4f, 0.6f), basePos = new Vector3(-7.75f, 0.15f, -4f), capPos = new Vector3(-7.75f, 3.85f, -4f), collarScale = new Vector3(0.5f, 0.3f, 0.75f), sconcePos = new Vector3(-7.55f, 2.3f, -4f), sconceScale = new Vector3(0.12f, 0.15f, 0.22f), lightPos = new Vector3(-7.42f, 2.2f, -4f) },
                new { name = "Lab_Pillar_08", pos = new Vector3(-7.8f, 2f, 4f),  scale = new Vector3(0.4f, 4f, 0.6f), basePos = new Vector3(-7.75f, 0.15f, 4f), capPos = new Vector3(-7.75f, 3.85f, 4f), collarScale = new Vector3(0.5f, 0.3f, 0.75f), sconcePos = new Vector3(-7.55f, 2.3f, 4f), sconceScale = new Vector3(0.12f, 0.15f, 0.22f), lightPos = new Vector3(-7.42f, 2.2f, 4f) }
            };

            var sconceAmberColor = new Color(1.0f, 0.65f, 0.25f);
            for (int i = 0; i < pillarConfigs.Length; i++)
            {
                var cfg = pillarConfigs[i];
                // Main pillar shaft
                Cube(cfg.name, t, cfg.pos, cfg.scale, wallMat);
                // Base footing & top capital
                Cube(cfg.name + "_Base", t, cfg.basePos, cfg.collarScale, wallMat, false);
                Cube(cfg.name + "_Cap",  t, cfg.capPos,  cfg.collarScale, wallMat, false);

                // Subtle warm/amber accent wall sconce
                Cube(cfg.name + "_SconceFixture", t, cfg.sconcePos, cfg.sconceScale, wallMat, false);
                AddPointLight(t, cfg.lightPos, sconceAmberColor, 0.4f, 4.5f, cfg.name + "_SconceLight");
            }

            // ── Ceiling Girder Trims (Structural cross beams & perimeter framing) ─
            // Longitudinal girders (Z-span at x=±4)
            Cube("Ceiling_Girder_X_Neg4", t, new Vector3(-4f, 3.9f, 0f), new Vector3(0.4f, 0.2f, 16f), wallMat, false);
            Cube("Ceiling_Girder_X_Pos4", t, new Vector3( 4f, 3.9f, 0f), new Vector3(0.4f, 0.2f, 16f), wallMat, false);
            // Transverse girders (X-span at z=±4)
            Cube("Ceiling_Girder_Z_Neg4", t, new Vector3(0f, 3.9f, -4f), new Vector3(16f, 0.2f, 0.4f), wallMat, false);
            Cube("Ceiling_Girder_Z_Pos4", t, new Vector3(0f, 3.9f,  4f), new Vector3(16f, 0.2f, 0.4f), wallMat, false);
            // Perimeter ceiling cornice trims
            Cube("Ceiling_Trim_North", t, new Vector3(0f, 3.95f, 7.85f),  new Vector3(16f, 0.15f, 0.3f), wallMat, false);
            Cube("Ceiling_Trim_South", t, new Vector3(0f, 3.95f, -7.85f), new Vector3(16f, 0.15f, 0.3f), wallMat, false);
            Cube("Ceiling_Trim_East",  t, new Vector3( 7.85f, 3.95f, 0f), new Vector3(0.3f, 0.15f, 16f), wallMat, false);
            Cube("Ceiling_Trim_West",  t, new Vector3(-7.85f, 3.95f, 0f), new Vector3(0.3f, 0.15f, 16f), wallMat, false);
        }

        // ═══════════════════════════════════════════════════════════════
        //  2.  QUANTUM CORE (world 0,0,0)
        // ═══════════════════════════════════════════════════════════════
        static void CreateQuantumCore(Transform root)
        {
            var cGo = new GameObject("Zone_Center_QuantumCore");
            cGo.transform.SetParent(root, false);
            var t = cGo.transform;

            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_CorePedestal.obj", PrimitiveType.Cylinder,
                "Core_Pedestal", t, Vector3.zero, Vector3.zero,
                new Vector3(1.2f,0.5f,1.2f), null, true);

            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_CoreContainmentPylons.obj", PrimitiveType.Cylinder,
                "Core_ContainmentPylons", t, Vector3.zero, Vector3.zero,
                Vector3.one, null, false);

            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "Quantum_Core_Sphere";
            Object.DestroyImmediate(sphere.GetComponent<SphereCollider>());
            sphere.transform.SetParent(t, false);
            sphere.transform.localPosition = new Vector3(0, 1.5f, 0);
            sphere.transform.localScale    = new Vector3(1.2f,1.2f,1.2f);
            var cm = LoadMaterial("Assets/Materials/Mat_Core_Glow.mat");
            if (cm) sphere.GetComponent<MeshRenderer>().sharedMaterial = cm;

            var pl = AddPointLight(t, new Vector3(0,1.5f,0),
                                   new Color(0.3f,0.8f,1f), 2.5f, 8f, "Core_Pulsing_Light");
        }

        // ═══════════════════════════════════════════════════════════════
        //  3.  ZONE A — BLAST DOOR (world 0,0,-8)
        // ═══════════════════════════════════════════════════════════════
        static BlastDoorController CreateBlastDoor(Transform root)
        {
            var grp = new GameObject("Zone_A_BlastDoor");
            grp.transform.SetParent(root, false);
            grp.transform.localPosition = new Vector3(0,0,-8f);
            var t = grp.transform;

            // ── HOLLOW 3-piece frame (opening 5m wide × 4m tall, x=[-2.5..+2.5]) ─
            // Per coordinator: Left pos=(-2.3,2,0) scale=(0.3,4,0.4), Right=(2.3,2,0), Top=(0,3.85,0) scale=(4.9,0.3,0.4)
            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat = "Assets/Materials/Mat_Hazard_Stripes.mat";

            var fLeft  = Cube("Door_Frame_Left",  t, new Vector3(-2.3f,2f,0), new Vector3(0.3f,4f,0.4f), wallMat, false);
            var fRight = Cube("Door_Frame_Right", t, new Vector3(2.3f,2f,0),  new Vector3(0.3f,4f,0.4f), wallMat, false);
            var fTop   = Cube("Door_Frame_Top",   t, new Vector3(0,3.85f,0),  new Vector3(4.9f,0.3f,0.4f), wallMat, false);
            // No colliders on frame pieces per coordinator spec

            // ── Visual Demarcation Trims around Blast Door Frame ────────────────
            Cube("BlastDoor_Demarcation_Left",  t, new Vector3(-2.48f, 2f, 0.05f), new Vector3(0.12f, 4f, 0.45f), hazardMat, false);
            Cube("BlastDoor_Demarcation_Right", t, new Vector3( 2.48f, 2f, 0.05f), new Vector3(0.12f, 4f, 0.45f), hazardMat, false);
            Cube("BlastDoor_Demarcation_Top",   t, new Vector3(0f, 4.02f, 0.05f), new Vector3(5.08f, 0.12f, 0.45f), hazardMat, false);
            Cube("BlastDoor_Threshold_Caution", t, new Vector3(0f, 0.01f, 0.35f), new Vector3(5f, 0.02f, 0.5f), hazardMat, false);

            // ── Left & Right Door Panels ──────────────────────────────
            var leftPanel = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_BlastDoor.obj", PrimitiveType.Cube, "Left_Door_Panel",
                t, new Vector3(-1.0f,1.8f,0f), Vector3.zero, Vector3.one,
                "Assets/Materials/Mat_BlastDoor_Caution.mat", true);

            var rightPanel = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_BlastDoor.obj", PrimitiveType.Cube, "Right_Door_Panel",
                t, new Vector3(1.0f,1.8f,0f), new Vector3(0,180f,0), Vector3.one,
                "Assets/Materials/Mat_BlastDoor_Caution.mat", true);

            // ── 3 Hydraulic Bolts + LEDs ──────────────────────────────
            var ledRed   = LoadMaterial("Assets/Materials/Mat_LED_Red.mat");
            var ledGreen = LoadMaterial("Assets/Materials/Mat_LED_Green.mat");
            var bolts    = new BlastDoorController.BoltMechanism[3];

            for (int i = 0; i < 3; i++)
            {
                float yOff = 0.8f + i * 0.9f;

                var bGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                bGo.name = "Hydraulic_Bolt_" + (i + 1);
                Object.DestroyImmediate(bGo.GetComponent<Collider>());
                bGo.transform.SetParent(t, false);
                bGo.transform.localPosition    = new Vector3(2.1f, yOff, -0.1f);
                bGo.transform.localEulerAngles = new Vector3(0,0,90f);
                bGo.transform.localScale       = new Vector3(0.08f,0.35f,0.08f);

                var led = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                led.name = "Bolt_LED_" + (i + 1);
                Object.DestroyImmediate(led.GetComponent<Collider>());
                led.transform.SetParent(t, false);
                led.transform.localPosition = new Vector3(2.4f, yOff, -0.1f);
                led.transform.localScale    = new Vector3(0.08f,0.08f,0.08f);
                var ledRenderer = led.GetComponent<MeshRenderer>();
                if (ledRed) ledRenderer.sharedMaterial = ledRed;

                bolts[i] = new BlastDoorController.BoltMechanism
                {
                    name = "Bolt_0" + (i + 1),
                    boltTransform = bGo.transform,
                    statusLedRenderer = ledRenderer
                };
            }

            var ctrl = grp.AddComponent<BlastDoorController>();
            ctrl.SetupMechanisms(leftPanel.transform, rightPanel.transform,
                                  bolts[0], bolts[1], bolts[2]);
            SetFieldSafe(ctrl, "ledLockedMaterial",   ledRed);
            SetFieldSafe(ctrl, "ledUnlockedMaterial", ledGreen);

            var src = MakeAudioSource(grp, LoadAudioClip("Assets/Audio/Door_Slide.wav"));
            SetFieldSafe(ctrl, "boltUnlockSfx", LoadAudioClip("Assets/Audio/Bolt_Unlock.wav"));
            SetFieldSafe(ctrl, "doorSlideSfx",  LoadAudioClip("Assets/Audio/Door_Slide.wav"));
            SetFieldSafe(ctrl, "doorAlarmSfx",  LoadAudioClip("Assets/Audio/Radio_Chime.wav"));
            SetFieldSafe(ctrl, "audioSource",   src);

            return ctrl;
        }

        // ═══════════════════════════════════════════════════════════════
        //  4.  ZONE B — POWER STATION (world -6.5,0,-3)
        // ═══════════════════════════════════════════════════════════════
        static void CreatePowerStation(Transform root)
        {
            var grp = new GameObject("Zone_B_PowerSubstation");
            grp.transform.SetParent(root, false);
            grp.transform.localPosition = new Vector3(-6.5f,0,-3f);
            var t = grp.transform;

            // Generator
            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_Generator.obj", PrimitiveType.Cube,
                "Auxiliary_Generator", t, Vector3.zero, Vector3.zero, Vector3.one,
                "Assets/Materials/Mat_Generator_Panel.mat", true);

            // PowerCell crate/pedestal
            Cube("PowerCell_Crate", t, new Vector3(1.5f,0.3f,1.5f), new Vector3(0.6f,0.6f,0.6f));

            // PowerCell — world (-5f, 0.4f, -4.5f) → local (1.5, 0.75, 1.5)
            var cellGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_PowerCell.obj", PrimitiveType.Cylinder,
                "Energy_Power_Cell", t,
                new Vector3(1.5f,0.75f,1.5f), Vector3.zero,
                new Vector3(0.3f,0.5f,0.3f),
                "Assets/Materials/Mat_PowerCell_Core.mat", false);

            // Remove any MeshCollider, use CapsuleCollider (Rigidbody-safe)
            foreach (var mc in cellGo.GetComponentsInChildren<MeshCollider>())
                Object.DestroyImmediate(mc);
            var cap = cellGo.AddComponent<CapsuleCollider>();
            cap.height = 0.5f; cap.radius = 0.12f;
            var rb = cellGo.AddComponent<Rigidbody>();
            rb.mass = 2f; rb.drag = 1f;
            var pc = cellGo.AddComponent<PowerCell>();
            var cellMr  = cellGo.GetComponent<MeshRenderer>();
            var cellMat = LoadMaterial("Assets/Materials/Mat_PowerCell_Core.mat");
            pc.SetupVisuals(cellMr, cellMat);

            // Battery socket
            var sockGo = new GameObject("Battery_Socket");
            sockGo.transform.SetParent(t, false);
            sockGo.transform.localPosition = new Vector3(0.6f,1.2f,0f);
            var sockCol = sockGo.AddComponent<BoxCollider>();
            sockCol.size = new Vector3(0.3f,0.3f,0.3f); sockCol.isTrigger = true;

            var snapPt = new GameObject("Socket_SnapPoint");
            snapPt.transform.SetParent(sockGo.transform, false);

            // Socket LED
            var sockLed = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sockLed.name = "Socket_LED";
            Object.DestroyImmediate(sockLed.GetComponent<Collider>());
            sockLed.transform.SetParent(sockGo.transform, false);
            sockLed.transform.localPosition = new Vector3(0.2f,0.2f,0f);
            sockLed.transform.localScale    = new Vector3(0.08f,0.08f,0.08f);
            var ledR = LoadMaterial("Assets/Materials/Mat_LED_Red.mat");
            var ledG = LoadMaterial("Assets/Materials/Mat_LED_Green.mat");
            var sockLedMr = sockLed.GetComponent<MeshRenderer>();
            if (ledR) sockLedMr.sharedMaterial = ledR;

            // Socket light
            var sockLtGo = new GameObject("Socket_StatusLight");
            sockLtGo.transform.SetParent(sockGo.transform, false);
            sockLtGo.transform.localPosition = new Vector3(0.2f,0.4f,0f);
            var sockLt = sockLtGo.AddComponent<Light>();
            sockLt.type = LightType.Point; sockLt.color = Color.red;
            sockLt.intensity = 0.5f; sockLt.range = 1f;

            // Socket sparks
            var sockSparks = MakeParticles(sockGo.transform, "Socket_Sparks",
                                           Vector3.zero, new Color(1f,0.8f,0.2f), 0f);
            var spMain = sockSparks.main;
            spMain.loop = false; spMain.playOnAwake = false;

            var ps2 = sockGo.AddComponent<PowerSocket>();
            var sockSrc = MakeAudioSource(sockGo,
                LoadAudioClip("Assets/Audio/Power_PlugIn.wav"));
            ps2.SetupReferences(snapPt.transform, sockLedMr, ledR, ledG,
                                 sockLt, sockSparks, sockSrc);
        }

        // ═══════════════════════════════════════════════════════════════
        //  5.  ZONE C — LASER COOLING ARRAY
        //
        //  Reflection chain (verified):
        //   Emitter at (-5.5, 1.2, 2.5) → fires +Z (rotation 0,0,0)
        //   Reflector_01 at (-5.5, 0, 6.2):
        //     Mirror_Head yaw=90° (initially). After 1×[E] → yaw=135°.
        //     Normal direction at yaw 135°: (-sin135°, 0, -cos135°) ≈ (-0.707, 0, +0.707)
        //     Reflect(d=+Z, n=N135) = d - 2(d·n)n = (0,0,1)-2(-0.707)(-0.707,0,+0.707)
        //       = (0,0,1) - 2(−0.5)(−0.707,0,+0.707) = (0,0,1)+(−0.707,0,0.707)... 
        //       Actually: d·n = 0*(-0.707)+0*0+1*(0.707)=0.707
        //       Reflect = (0,0,1) - 2*0.707*(-0.707,0,0.707) = (0,0,1)+(1,0,-1) = (1,0,0) = +X ✓
        //   Reflector_02 at (2.5, 0, 6.2):
        //     Mirror_Head yaw=0° (initially). After 1×[E] → yaw=45°.
        //     Normal at yaw 45°: (-sin45°, 0, -cos45°) ≈ (-0.707, 0, -0.707)
        //     Reflect(d=+X, n=N45): d·n = 1*(-0.707)+0+0 = -0.707
        //     Reflect = (1,0,0) - 2*(-0.707)*(-0.707,0,-0.707) = (1,0,0)-(1,0,1)=(0,0,-1)=-Z ✓
        //   CoolantReceiver at (2.5, 0, 2.6) rot (0,180,0):
        //     Lens faces +Z (model lens at -Z, 180° Y-rotation flips it to +Z).
        //     -Z beam from Reflector_02 arrives from +Z side → hits lens ✓
        // ═══════════════════════════════════════════════════════════════
        static void CreateCoolingArray(Transform root)
        {
            var grp = new GameObject("Zone_C_CoolingArray");
            grp.transform.SetParent(root, false);
            grp.transform.position = Vector3.zero; // world-space origin
            var t = grp.transform;

            var laserBeamMat = LoadMaterial("Assets/Materials/Mat_Laser_Beam.mat");
            var ledRed       = LoadMaterial("Assets/Materials/Mat_LED_Red.mat");
            var ledGreen     = LoadMaterial("Assets/Materials/Mat_LED_Green.mat");
            var mirrorMat    = LoadMaterial("Assets/Materials/Mat_Optical_Mirror.mat");

            // ── Laser Emitter at world (-5.5, 1.2, 2.5) ──────────────
            var emGo = new GameObject("Laser_Emitter_Unit");
            emGo.transform.SetParent(t, false);
            emGo.transform.position    = new Vector3(-5.5f, 1.2f, 2.5f);
            emGo.transform.eulerAngles = Vector3.zero; // barrel = +Z

            // Load model as visual child (layer 2 = Ignore Raycast → no self-hit)
            var emModel = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_LaserEmitter.obj", PrimitiveType.Cylinder,
                "Emitter_Mesh", emGo.transform,
                Vector3.zero, Vector3.zero, Vector3.one, null, false);
            foreach (var mr in emModel.GetComponentsInChildren<MeshRenderer>(true))
                mr.gameObject.layer = 2;
            emModel.layer = 2;

            // BoxCollider on root (layer 0) for PlayerInteractor
            var emCol = emGo.AddComponent<BoxCollider>();
            emCol.size   = new Vector3(0.52f,0.64f,1.07f);
            emCol.center = Vector3.zero;

            // Nozzle light
            var nozzleLtGo = new GameObject("Nozzle_Light");
            nozzleLtGo.transform.SetParent(emGo.transform, false);
            nozzleLtGo.transform.localPosition = new Vector3(0,0,0.65f);
            var nozzleLt = nozzleLtGo.AddComponent<Light>();
            nozzleLt.type = LightType.Point; nozzleLt.color = new Color(0,1f,0.5f);
            nozzleLt.intensity = 0f; nozzleLt.range = 3f;

            // Hit sparks
            var emSparks = MakeParticles(emGo.transform, "Emitter_HitSparks",
                                          new Vector3(0,0,0.65f), new Color(0,1f,0.3f), 0f);
            var esMain = emSparks.main; esMain.loop = false; esMain.playOnAwake = false;

            var emSrc = MakeAudioSource(emGo, LoadAudioClip("Assets/Audio/Laser_Hum.wav"), true);

            var laserEmitter = emGo.AddComponent<LaserEmitter>();
            laserEmitter.SetupReferences(laserBeamMat, emSparks, nozzleLt, emSrc);

            // ── Reflector_01 at world (-5.5, 0, 6.2), Mirror_Head yaw=90° ─
            BuildReflector(t, "Optical_Reflector_01",
                           new Vector3(-5.5f,0f,6.2f), 90f, mirrorMat);

            // ── Reflector_02 at world (2.5, 0, 6.2), Mirror_Head yaw=0° ──
            BuildReflector(t, "Optical_Reflector_02",
                           new Vector3(2.5f,0f,6.2f), 0f, mirrorMat);

            // ── Coolant Heat Exchanger at world (2.5, 0, 2.6) ────────
            var exGo = new GameObject("Coolant_Heat_Exchanger");
            exGo.transform.SetParent(t, false);
            exGo.transform.position    = new Vector3(2.5f,0f,2.6f);
            exGo.transform.eulerAngles = new Vector3(0,180f,0); // lens faces +Z

            var exModel = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_CoolantReceiver.obj", PrimitiveType.Cube,
                "Exchanger_Mesh", exGo.transform,
                Vector3.zero, Vector3.zero, Vector3.one, null, false);

            // BoxCollider covering lens at y=1.2 for laser hit
            var exLensCol = exGo.AddComponent<BoxCollider>();
            exLensCol.size   = new Vector3(0.8f,0.4f,0.8f);
            exLensCol.center = new Vector3(0f,1.2f,0f);

            // Interactor collider at eye level
            var exIntCol = exGo.AddComponent<BoxCollider>();
            exIntCol.size   = new Vector3(1.0f,1.0f,0.5f);
            exIntCol.center = new Vector3(0f,1.2f,0f);

            // Coolant steam VFX
            var coolSteamPS = MakeParticles(exGo.transform, "Coolant_SteamVfx",
                                             new Vector3(0,1.2f,0.3f),
                                             new Color(0.5f,0.8f,1f,0.8f), 0f);
            var csm = coolSteamPS.main; csm.loop = false; csm.playOnAwake = false;

            // Sensor glow light
            var sensorLtGo = new GameObject("Sensor_Glow_Light");
            sensorLtGo.transform.SetParent(exGo.transform, false);
            sensorLtGo.transform.localPosition = new Vector3(0,1.2f,0.3f);
            var sensorLt = sensorLtGo.AddComponent<Light>();
            sensorLt.type = LightType.Point; sensorLt.color = Color.cyan;
            sensorLt.intensity = 0f; sensorLt.range = 2f;

            // Indicator sphere
            var indGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            indGo.name = "Receiver_Indicator";
            Object.DestroyImmediate(indGo.GetComponent<Collider>());
            indGo.transform.SetParent(exGo.transform, false);
            indGo.transform.localPosition = new Vector3(0,2.3f,0);
            indGo.transform.localScale    = new Vector3(0.2f,0.2f,0.2f);
            if (ledRed) indGo.GetComponent<MeshRenderer>().sharedMaterial = ledRed;

            var exSrc = MakeAudioSource(exGo,
                LoadAudioClip("Assets/Audio/Coolant_Flush.wav"));

            var receiver = exGo.AddComponent<LaserReceiver>();
            receiver.SetupReferences(
                indGo.GetComponent<MeshRenderer>(),
                ledRed, ledGreen, sensorLt, coolSteamPS, exSrc);
        }

        static void BuildReflector(Transform parent, string goName,
                                   Vector3 worldPos, float startYaw,
                                   Material mirrorMat)
        {
            // Pedestal root (at world position)
            var pedGo = new GameObject(goName);
            pedGo.transform.SetParent(parent, false);
            pedGo.transform.position    = worldPos;
            pedGo.transform.eulerAngles = Vector3.zero;

            // Load pedestal model as visual child
            var pedModel = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_LaserReflector.obj", PrimitiveType.Cylinder,
                "Pedestal_Mesh", pedGo.transform,
                Vector3.zero, Vector3.zero,
                new Vector3(0.76f,0.95f,0.06f), null, false);

            // BoxCollider on pedestal only (y <= 0.95m) so it never blocks the y=1.2m laser beam
            var intCol = pedGo.AddComponent<BoxCollider>();
            intCol.size   = new Vector3(0.75f, 0.95f, 0.75f);
            intCol.center = new Vector3(0f, 0.475f, 0f);

            // Mirror_Head: rotatable child at localPos (0, 1.2, 0)
            var mirrorHead = new GameObject("Mirror_Head");
            mirrorHead.transform.SetParent(pedGo.transform, false);
            mirrorHead.transform.localPosition    = new Vector3(0f,1.2f,0f);
            mirrorHead.transform.localEulerAngles = new Vector3(0f, startYaw, 0f);

            // Mirror_Surface: flat slab on Mirror_Head
            var surfGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            surfGo.name = "Mirror_Surface";
            Object.DestroyImmediate(surfGo.GetComponent<BoxCollider>());
            surfGo.transform.SetParent(mirrorHead.transform, false);
            surfGo.transform.localPosition    = Vector3.zero;
            surfGo.transform.localEulerAngles = Vector3.zero;
            surfGo.transform.localScale       = new Vector3(0.8f,0.8f,0.05f);
            if (mirrorMat) surfGo.GetComponent<MeshRenderer>().sharedMaterial = mirrorMat;

            // BoxCollider on mirror surface for laser raycast hit
            var mbc = surfGo.AddComponent<BoxCollider>();
            mbc.size   = Vector3.one;
            mbc.center = Vector3.zero;

            // LaserReflector component
            var reflector = pedGo.AddComponent<LaserReflector>();
            reflector.SetupHead(mirrorHead.transform, 45f);
        }

        // ═══════════════════════════════════════════════════════════════
        //  6.  ZONE D — SECURITY STATION (world 6.2, 0, -2.5)
        //  Group rot (0,-90,0): local -Z → world -X, screen faces -X (player)
        // ═══════════════════════════════════════════════════════════════
        static void CreateSecurityStation(Transform root)
        {
            var grp = new GameObject("Zone_D_SecurityTerminal");
            grp.transform.SetParent(root, false);
            grp.transform.localPosition    = new Vector3(6.2f,0f,-2.5f);
            grp.transform.localEulerAngles = new Vector3(0f,-90f,0f);
            var t = grp.transform;

            // Research Desk (tabletop top at y=1.00m)
            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_ResearchDesk.obj", PrimitiveType.Cube,
                "Research_Desk", t, Vector3.zero, Vector3.zero, Vector3.one,
                null, true);

            // Security Terminal (front face = -Z local = -X world)
            var termGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_SecurityTerminal.obj", PrimitiveType.Cube,
                "Mainframe_Terminal", t,
                new Vector3(0f,1.0f,0.1f), Vector3.zero,
                new Vector3(0.9f,1.0f,0.4f),
                null, true);

            // Screen overlay quad IN FRONT of terminal (-Z local face of terminal model)
            // TerminalScreen z[-0.15,-0.02] → quad at z=-0.21 (just in front), tilt 12.5° down
            var screenQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            screenQuad.name = "Terminal_Screen_Overlay";
            Object.DestroyImmediate(screenQuad.GetComponent<Collider>());
            screenQuad.transform.SetParent(termGo.transform, false);
            screenQuad.transform.localPosition    = new Vector3(0f,0.45f,-0.21f);
            screenQuad.transform.localEulerAngles = new Vector3(-12.5f,0f,0f);
            screenQuad.transform.localScale       = new Vector3(0.68f,0.40f,1f);
            var screenMat = LoadMaterial("Assets/Materials/Mat_Computer_Screen.mat");
            if (screenMat) screenQuad.GetComponent<MeshRenderer>().sharedMaterial = screenMat;

            // TextMesh for terminal text (rotated 180 on Y so it faces -Z toward the player, not mirrored)
            var textGo = new GameObject("Terminal_Screen_Text");
            textGo.transform.SetParent(screenQuad.transform, false);
            textGo.transform.localPosition    = new Vector3(0f,0f,-0.01f);
            textGo.transform.localEulerAngles = new Vector3(0f,180f,0f);
            textGo.transform.localScale       = new Vector3(0.03f,0.03f,0.03f);
            var tm = textGo.AddComponent<TextMesh>();
            tm.text      = "ENTER OVERRIDE PIN: [    ]";
            tm.fontSize  = 20;
            tm.color     = new Color(0f,1f,0.5f);
            tm.anchor    = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;

            var termSrc = MakeAudioSource(termGo, LoadAudioClip("Assets/Audio/Key_Click.wav"));
            var offMat     = LoadMaterial("Assets/Materials/Mat_Computer_Screen.mat");
            var lockedMat  = LoadMaterial("Assets/Materials/Mat_Computer_Screen.mat");
            var successMat = LoadMaterial("Assets/Materials/Mat_LED_Green.mat");

            var secTerm = termGo.AddComponent<SecurityTerminal>();
            secTerm.SetupReferences(
                tm,
                screenQuad.GetComponent<MeshRenderer>(),
                offMat, lockedMat, successMat, termSrc);

            SetFieldSafe(termSrc, "clip2", LoadAudioClip("Assets/Audio/Access_Granted.wav"));
            SetFieldSafe(termSrc, "clip3", LoadAudioClip("Assets/Audio/Access_Denied.wav"));

            // Keycard on desk
            var kcGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_Keycard.obj", PrimitiveType.Cube,
                "Keycard_Item", t,
                new Vector3(-0.4f,1.02f,0.6f), Vector3.zero,
                new Vector3(0.15f,0.02f,0.09f),
                "Assets/Materials/Mat_Keycard.mat", false);
            var kcCol = kcGo.AddComponent<BoxCollider>();
            kcCol.size = new Vector3(0.3f,0.15f,0.2f);
            kcGo.AddComponent<KeycardItem>();

            // AudioLog on desk
            var alGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_AudioLog.obj", PrimitiveType.Cube,
                "AudioLog_Device", t,
                new Vector3(-0.4f,1.02f,-0.6f), Vector3.zero,
                new Vector3(0.12f,0.06f,0.08f),
                null, false);
            var alCol = alGo.AddComponent<BoxCollider>();
            alCol.size = new Vector3(0.25f,0.15f,0.2f);
            alGo.AddComponent<AudioLogPlayer>();
        }

        // ═══════════════════════════════════════════════════════════════
        //  7.  ZONE E — DECOMPRESSION CHAMBER (world 0, 0, -12.5)
        // ═══════════════════════════════════════════════════════════════
        static DecompressionChamber CreateDecompressionChamber(Transform root)
        {
            var grp = new GameObject("Zone_E_DecompressionChamber");
            grp.transform.SetParent(root, false);
            grp.transform.localPosition = new Vector3(0f,0f,-12.5f);
            var t = grp.transform;

            var wallMat  = "Assets/Materials/Mat_Metal_Wall.mat";
            var floorMat = "Assets/Materials/Mat_SciFi_Floor.mat";

            // Chamber 7m × 7m × 4m (x[-3.5..3.5], z[-3.5..3.5], y[0..4])
            Cube("Chamber_Floor",   t, new Vector3(0,-0.25f,0), new Vector3(7f,0.5f,7f), floorMat);
            Cube("Chamber_Ceiling", t, new Vector3(0,4.25f,0),  new Vector3(7f,0.5f,7f));
            Cube("Chamber_Wall_East",          t, new Vector3(3.75f,2f,0),   new Vector3(0.5f,4f,7f), wallMat);
            Cube("Chamber_Wall_South_DeadEnd", t, new Vector3(0,2f,-3.75f),  new Vector3(7f,4f,0.5f), wallMat);
            Cube("Chamber_Wall_North",         t, new Vector3(0,2f,3.75f),   new Vector3(7f,4f,0.5f), wallMat);

            // West wall SPLIT around hatch opening: 1.4m wide × 2.2m tall at z=-1.2 local
            // Top slab (above y=2.3): full width z[-3.5..3.5]
            Cube("Chamber_Wall_West_Top",   t, new Vector3(-3.75f,3.35f,0),    new Vector3(0.5f,1.3f,7f),  wallMat);
            // North side piece (z=[0..3.5], beside hatch to north)
            Cube("Chamber_Wall_West_North", t, new Vector3(-3.75f,1.1f,1.75f), new Vector3(0.5f,2.2f,3.5f), wallMat);
            // South side piece (z=[-3.5..-2.2])
            Cube("Chamber_Wall_West_South", t, new Vector3(-3.75f,1.1f,-2.85f),new Vector3(0.5f,2.2f,1.3f), wallMat);

            // Visual demarcation trims & casing around Emergency Hatch opening (x=-3.5, z[-2.2..0], y[0..2.2])
            var hazardMat = "Assets/Materials/Mat_Hazard_Stripes.mat";
            Cube("Hatch_Demarcation_South",    t, new Vector3(-3.48f, 1.1f, -2.18f), new Vector3(0.06f, 2.2f, 0.12f), hazardMat, false);
            Cube("Hatch_Demarcation_North",    t, new Vector3(-3.48f, 1.1f, -0.05f), new Vector3(0.06f, 2.2f, 0.12f), hazardMat, false);
            Cube("Hatch_Demarcation_Top",      t, new Vector3(-3.48f, 2.22f, -1.12f), new Vector3(0.06f, 0.12f, 2.25f), hazardMat, false);
            Cube("Hatch_Demarcation_Floor",    t, new Vector3(-3.3f,  0.01f, -1.12f), new Vector3(0.4f,  0.02f, 2.25f), hazardMat, false);
            Cube("Hatch_Frame_Casing_South",   t, new Vector3(-3.51f, 1.1f, -2.25f), new Vector3(0.12f, 2.3f, 0.1f),  wallMat,   false);
            Cube("Hatch_Frame_Casing_North",   t, new Vector3(-3.51f, 1.1f,  0.02f), new Vector3(0.12f, 2.3f, 0.1f),  wallMat,   false);
            Cube("Hatch_Frame_Casing_Top",     t, new Vector3(-3.51f, 2.28f, -1.12f), new Vector3(0.12f, 0.12f, 2.4f),  wallMat,   false);

            // Chamber seal door — high above chamber initially, falls when activated
            // localPos=(0, 1.9, 3.25) per coordinator; starts off-screen high
            var sealDoor = Cube("Chamber_Seal_Door", t,
                                new Vector3(0,5.5f,3.2f), new Vector3(4f,3.8f,0.3f));

            // Chamber trigger zone
            var trigGo = new GameObject("Chamber_Trigger_Zone");
            trigGo.transform.SetParent(t, false);
            var trigCol = trigGo.AddComponent<BoxCollider>();
            trigCol.size    = new Vector3(5f,3f,6f);
            trigCol.center  = new Vector3(0f,1.5f,0f);
            trigCol.isTrigger = true;

            // Warning lights
            var warnLights = new Light[]
            {
                AddPointLight(t, new Vector3(-2,3,-1), Color.red, 0f, 5f, "PurgeWarn_L"),
                AddPointLight(t, new Vector3(2,3,-1),  Color.red, 0f, 5f, "PurgeWarn_R")
            };

            // VFX
            var chemFogPS = MakeParticles(t, "Chemical_Fog_VFX",
                                           new Vector3(0,0.2f,0),
                                           new Color(0.4f,1f,0.4f,0.5f), 0f);
            var cfm = chemFogPS.main; cfm.loop = false; cfm.playOnAwake = false;

            var ceilSprayPS = MakeParticles(t, "Ceiling_Spray_VFX",
                                             new Vector3(0,3.8f,0),
                                             new Color(0.4f,1f,0.5f,0.6f), 0f);
            var csm = ceilSprayPS.main; csm.loop = false; csm.playOnAwake = false;
            var csShape = ceilSprayPS.shape;
            csShape.shapeType = ParticleSystemShapeType.Box;
            csShape.scale     = new Vector3(5f,0.1f,5f);

            // Hinge pivot for hatch (at wall edge x=-3.5, z=-1.2 local to chamber)
            var hingePivot = new GameObject("Hinge_Pivot");
            hingePivot.transform.SetParent(t, false);
            hingePivot.transform.localPosition = new Vector3(-3.5f,0.75f,-1.2f);

            // Emergency Maintenance Hatch (child of Hinge_Pivot)
            var hatchGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_EmergencyHatch.obj", PrimitiveType.Cube,
                "Emergency_Maintenance_Hatch",
                hingePivot.transform, Vector3.zero, Vector3.zero,
                new Vector3(0.24f,1.20f,0.20f),
                "Assets/Materials/Mat_Hazard_Stripes.mat", true);

            // Faulty lock light on hatch
            var faultyLtGo = new GameObject("Faulty_Lock_Light");
            faultyLtGo.transform.SetParent(hatchGo.transform, false);
            faultyLtGo.transform.localPosition = new Vector3(0,0.3f,0.15f);
            var faultyLt = faultyLtGo.AddComponent<Light>();
            faultyLt.type = LightType.Point; faultyLt.color = new Color(1f,0.5f,0f);
            faultyLt.intensity = 0.5f; faultyLt.range = 1f;

            // Escape corridor — attached to chamber group, runs west
            var corrGrp = new GameObject("Maintenance_Escape_Corridor");
            corrGrp.transform.SetParent(t, false);
            corrGrp.transform.localPosition = new Vector3(-6.5f,0f,-1.2f);
            var ct = corrGrp.transform;

            Cube("Corridor_Floor",      ct, new Vector3(0,-0.25f,0),  new Vector3(6f,0.5f,2.5f));
            Cube("Corridor_Ceiling",    ct, new Vector3(0,4.25f,0),   new Vector3(6f,0.5f,2.5f));
            Cube("Corridor_Wall_North", ct, new Vector3(0,2f,1.25f),  new Vector3(6f,4f,0.5f));
            Cube("Corridor_Wall_South", ct, new Vector3(0,2f,-1.25f), new Vector3(6f,4f,0.5f));
            Cube("Corridor_Wall_West",  ct, new Vector3(-3.25f,2f,0), new Vector3(0.5f,4f,2.5f));

            var escLtGo = new GameObject("Escape_Corridor_Light");
            escLtGo.transform.SetParent(ct, false);
            escLtGo.transform.localPosition = new Vector3(0,3f,0);
            var escLt = escLtGo.AddComponent<Light>();
            escLt.type = LightType.Point; escLt.color = new Color(0,1f,0.8f);
            escLt.intensity = 2f; escLt.range = 8f;

            // Final escape trigger
            // world coords: chamber at (0,0,-12.5), corridor at (-6.5,0,-13.7), trigger at (-2.5,1,0 local)
            // → world (-9,1,-13.7) ≈ (-9f,1f,-12.5f) using chamber-relative z
            var escTrigGo = new GameObject("Final_Escape_Trigger");
            escTrigGo.transform.SetParent(ct, false);
            escTrigGo.transform.localPosition = new Vector3(-2.5f,1f,0f);
            var estCol = escTrigGo.AddComponent<BoxCollider>();
            estCol.size = new Vector3(1.5f,2f,2f); estCol.isTrigger = true;
            escTrigGo.AddComponent<EscapeTrigger>();

            // Dust burst VFX near hatch
            var dustPS = MakeParticles(hatchGo.transform, "Dust_Burst_VFX",
                                       new Vector3(0,0,0.15f),
                                       new Color(0.9f,0.85f,0.7f,0.7f), 0f);
            var dm = dustPS.main;
            dm.loop = false; dm.playOnAwake = false; dm.startSpeed = 3f;

            // Audio
            var purgeAlarmSrc = MakeAudioSource(grp.gameObject,
                LoadAudioClip("Assets/Audio/Purge_Klaxon.wav"), true);
            var hatchSrc = MakeAudioSource(hatchGo,
                LoadAudioClip("Assets/Audio/Hatch_Burst.wav"));

            // DecompressionChamber component
            var decomp = trigGo.AddComponent<DecompressionChamber>();
            var sealClosedLocalPos = new Vector3(0f,1.9f,3.25f);
            decomp.SetupReferences(
                trigCol,
                sealDoor.transform,
                sealClosedLocalPos,
                warnLights,
                chemFogPS,
                ceilSprayPS,
                purgeAlarmSrc,
                LoadAudioClip("Assets/Audio/Purge_Klaxon.wav"),
                LoadAudioClip("Assets/Audio/Alarm_Siren.wav"));

            // EmergencyHatch component
            var emergHatch = hatchGo.AddComponent<EmergencyHatch>();
            emergHatch.SetupReferences(
                hingePivot.transform,
                new Vector3(0f,-110f,0f),   // yaw rotation opens hatch
                faultyLt,
                hatchGo.GetComponent<MeshRenderer>(),
                escLt,
                dustPS,
                decomp,
                hatchSrc);

            return decomp;
        }

        // ═══════════════════════════════════════════════════════════════
        //  8.  PLAYER RIG
        // ═══════════════════════════════════════════════════════════════
        static FirstPersonController CreatePlayerRig(Transform root)
        {
            var existingCam = Camera.main;
            if (existingCam) Object.DestroyImmediate(existingCam.gameObject);

            var playerGo = new GameObject("Player_FirstPersonRig");
            playerGo.transform.SetParent(root, false);
            playerGo.transform.localPosition = new Vector3(0f,1.1f,-5f);

            var cc = playerGo.AddComponent<CharacterController>();
            cc.height    = 1.8f; cc.radius = 0.3f;
            cc.center    = new Vector3(0,0.9f,0); cc.skinWidth = 0.02f;

            var fpc = playerGo.AddComponent<FirstPersonController>();
            playerGo.AddComponent<PlayerInteractor>();
            playerGo.AddComponent<PhysicsGrabber>();
            playerGo.AddComponent<VRInteractionBridge>();

            // Camera pivot
            var pivotGo = new GameObject("Camera_Pivot");
            pivotGo.transform.SetParent(playerGo.transform, false);
            pivotGo.transform.localPosition = new Vector3(0,1.65f,0);

            // Camera
            var camGo = new GameObject("PlayerCamera");
            camGo.transform.SetParent(pivotGo.transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 75f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 300f;
            camGo.AddComponent<AudioListener>();
            s_cameraTransform = camGo.transform;

            fpc.SetupCameraPivot(pivotGo.transform);
            return fpc;
        }

        // ═══════════════════════════════════════════════════════════════
        //  9.  TENSION SYSTEM
        // ═══════════════════════════════════════════════════════════════
        static TensionSystem CreateTensionSystem(Transform root)
        {
            var tsGo = new GameObject("TensionSystem");
            tsGo.transform.SetParent(root, false);
            var ts = tsGo.AddComponent<TensionSystem>();
            ts.SetupReferences(
                s_emergencyRedLights,
                s_mainLabLights,
                s_rotatingAlarmBeacons,
                s_smokeLeakPS,
                s_sparkPS,
                s_coolantSteamPS,
                s_alarmSirenSource,
                s_coreHumSource,
                s_chamberStripLights,
                s_cameraTransform);
            return ts;
        }

        // ═══════════════════════════════════════════════════════════════
        //  PREFAB BUILDER HELPERS (called by Sector7AssetBaker.BakeAllPrefabs)
        // ═══════════════════════════════════════════════════════════════
        public static GameObject BuildQuantumCorePrefabRoot()
        {
            var go = new GameObject("Zone_Center_QuantumCore"); CreateQuantumCore(go.transform); return go;
        }
        public static GameObject BuildBlastDoorPrefabRoot()
        {
            var go = new GameObject("Zone_A_BlastDoor");
            s_blastDoor = CreateBlastDoor(go.transform); return go;
        }
        public static GameObject BuildPowerStationPrefabRoot()
        {
            var go = new GameObject("Zone_B_PowerSubstation"); CreatePowerStation(go.transform); return go;
        }
        public static GameObject BuildCoolingArrayPrefabRoot()
        {
            var go = new GameObject("Zone_C_CoolingArray"); CreateCoolingArray(go.transform); return go;
        }
        public static GameObject BuildSecurityTerminalPrefabRoot()
        {
            var go = new GameObject("Zone_D_SecurityTerminal"); CreateSecurityStation(go.transform); return go;
        }
        public static GameObject BuildDecompressionChamberPrefabRoot()
        {
            var go = new GameObject("Zone_E_DecompressionChamber");
            s_decompressionChamber = CreateDecompressionChamber(go.transform); return go;
        }
        public static GameObject BuildPlayerRigPrefabRoot()
        {
            var go = new GameObject("Player_FirstPersonRig");
            s_playerController = CreatePlayerRig(go.transform); return go;
        }
    }
}
