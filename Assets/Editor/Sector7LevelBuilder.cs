// Sector7LevelBuilder.cs — 5-Room Logical Facility Level Builder
// Generates Assets/Scenes/Sector7_Quarantine.unity with 5 dedicated, logically separated rooms
// connected by sliding bulkhead doors:
//   Room 1: Security Command Hub (spawn point, workstation desk, terminal, datapad, clipboard, tools, monitors)
//   Room 2: Power Substation (generator, battery crate, socket with clamp, breaker, floor conduits)
//   Room 3: Cryo-Cooling Lab (laser emitter, 2 reflector pedestals, coolant exchanger with frosted pipes)
//   Room 4: Central Quantum Reactor Hub (high-ceiling chamber, core in center, 2-wing blast door on south wall)
//   Room 5: Decompression Chamber (Zone E, falling seal door, chemical fog sprayers, emergency maintenance hatch)
// Sliding Bulkhead Doors:
//   Door 1: Security to Power (starts open/unlocked)
//   Door 2: Power to Cooling (unlocked when power is online)
//   Door 3: Cooling to Reactor (unlocked when core is stabilized)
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
        // ── Scene-level handles ────────────────────────────────────────
        static Light[]         s_emergencyRedLights;
        static Light[]         s_mainLabLights;
        static Transform[]     s_rotatingAlarmBeacons;
        static ParticleSystem  s_smokeLeakPS;
        static ParticleSystem  s_sparkPS;
        static ParticleSystem  s_coolantSteamPS;
        static AudioSource     s_alarmSirenSource;
        static AudioSource     s_coreHumSource;
        static Light[]         s_chamberStripLights;
        static Transform       s_cameraTransform;

        static BlastDoorController   s_blastDoor;
        static BulkheadDoor          s_doorSecurityPower;
        static BulkheadDoor          s_doorPowerCooling;
        static BulkheadDoor          s_doorCoolingReactor;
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

            // 1. Build Physical 5-Room Architecture & Perimeter/Dividing Walls
            CreateFiveRoomFacilityShell(root.transform);

            // 2. Sliding Bulkhead Doors connecting rooms
            CreateInterRoomBulkheadDoors(root.transform);

            // 3. Wall Conduits, High-Voltage Junction Boxes & Cable Trays
            CreateWallConduitsAndJunctionBoxes(root.transform);

            // 4. Room 4: Central Quantum Reactor Hub (Center)
            CreateQuantumCore(root.transform);

            // 5. Zone A: Heavy 2-Wing Blast Door (South wall of Room 4)
            s_blastDoor = CreateBlastDoor(root.transform);

            // 6. Room 2: Power Substation (West Wing)
            CreatePowerStation(root.transform);
            CreateGeneratorFloorPowerCables(root.transform);

            // 7. Room 3: Cryo-Cooling Lab (North Wing)
            CreateCoolingArray(root.transform);
            CreateCryogenicCoolantPipeRuns(root.transform);

            // 8. Room 1: Security Command Hub (East Wing)
            CreateSecurityStation(root.transform);

            // 9. Room 5: Decompression Chamber & Escape Corridor (Zone E)
            s_decompressionChamber = CreateDecompressionChamber(root.transform);

            // 10. Floor Demarcations, Safety Striping & Walkway Ramps
            CreateWalkwayCableRampsAndFloorDemarcations(root.transform);

            // 10b. Room 1 Elaborate Storytelling & Realistic Assets
            CreateRoom1ElaborateStorytelling(root.transform);

            // 10c. Room 2 Elaborate Storytelling & Realistic Assets
            CreateRoom2ElaborateStorytelling(root.transform);

            // 10d. Room 3 Elaborate Storytelling & Realistic Assets
            CreateRoom3ElaborateStorytelling(root.transform);

            // 10e. Room 4 Elaborate Storytelling & Realistic Assets
            CreateRoom4ElaborateStorytelling(root.transform);

            // 10f. Room 5 Elaborate Storytelling & Realistic Assets
            CreateRoom5ElaborateStorytelling(root.transform);

            // 10g. Facility Atmospheric Spotlights & Volumetric Fill Lighting
            CreateAtmosphericSpotlightsAndLighting(root.transform);

            // 10h. Contact Shadow Base Trims & Grounding Occlusion Pads
            CreateContactShadowTrims(root.transform);

            // 10i. Soft Volumetric Light Cones (God Rays) for Spotlights
            CreateVolumetricLightCones(root.transform);

            // 10j. Facility Industrial Caution Placards & Warning Stripes Dressing
            CreateFacilityCautionPlacardsAndStripes(root.transform);

            // 10k. Overhead Industrial Ventilation Fans with Dynamic Moving Shadow Blades
            CreateOverheadIndustrialVentilationFans(root.transform);

            // 11. Player Rig (Spawns inside Room 1 - Security Command Hub)
            s_playerController = CreatePlayerRig(root.transform);

            // 12. Tension System
            s_tensionSystem = CreateTensionSystem(root.transform);

            // 13. AI Assistant
            s_aiAssistant = root.AddComponent<AIAssistant>();

            // 14. Game Manager (Fully wired with all 3 bulkhead doors + blast door)
            var gmGo = new GameObject("Sector7_GameManager");
            gmGo.transform.SetParent(root.transform);
            var gm = gmGo.AddComponent<Sector7GameManager>();
            gm.SetupReferences(
                s_blastDoor,
                s_tensionSystem,
                s_aiAssistant,
                s_decompressionChamber,
                s_playerController,
                s_doorSecurityPower,
                s_doorPowerCooling,
                s_doorCoolingReactor);
            gm.SetupInterRoomDoors(
                s_doorSecurityPower,
                s_doorPowerCooling,
                s_doorCoolingReactor);

            // 15. HUD
            var hudGo = new GameObject("Sector7_HUD");
            hudGo.transform.SetParent(root.transform);
            var hud = hudGo.AddComponent<Sector7HUD>();
            hud.SetupReferences(s_decompressionChamber);

            // 16. Facility Automated Emergency Voice Broadcast & Rhythmic Warning Sirens
            var broadcastGo = new GameObject("Facility_Emergency_Broadcast_System");
            broadcastGo.transform.SetParent(root.transform);
            var broadcastComp = broadcastGo.AddComponent<FacilityEmergencyBroadcast>();
            broadcastComp.Setup(s_emergencyRedLights);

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
            Debug.Log("<color=green>[Sector 7] GeneratePrototypeRoom → " + scenePath + " (5 Dedicated Rooms Built)</color>");
        }

        // ═══════════════════════════════════════════════════════════════
        //  HELPERS
        // ═══════════════════════════════════════════════════════════════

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

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (prefab != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                go.name = goName;
                PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely,
                                                   InteractionMode.AutomatedAction);
                foreach (var mc in go.GetComponentsInChildren<MeshCollider>())
                    Object.DestroyImmediate(mc);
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

            var psr = go.GetComponent<ParticleSystemRenderer>();
            var builtinMat = Resources.GetBuiltinResource<Material>("Default-Particle.mat");
            if (builtinMat == null)
            {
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

        static GameObject Cube(string name, Transform parent, Vector3 lpos, Vector3 lrot, Vector3 scale,
                                string matPath = null, bool collider = true)
        {
            var go = Cube(name, parent, lpos, scale, matPath, collider);
            go.transform.localEulerAngles = lrot;
            return go;
        }

        static GameObject Cylinder(string name, Transform parent, Vector3 lpos, Vector3 lrot, Vector3 scale,
                                    string matPath = null, bool collider = false)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            var c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
            if (collider) go.AddComponent<CapsuleCollider>();
            go.transform.SetParent(parent, false);
            go.transform.localPosition    = lpos;
            go.transform.localEulerAngles = lrot;
            go.transform.localScale       = scale;
            if (!string.IsNullOrEmpty(matPath))
            {
                var mat = LoadMaterial(matPath);
                if (mat) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            return go;
        }

        static GameObject Pipe(string name, Transform parent, Vector3 start, Vector3 end, float diameter,
                               string matPath = null, bool collider = false)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            var c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
            if (collider) go.AddComponent<CapsuleCollider>();
            go.transform.SetParent(parent, false);

            Vector3 dir = end - start;
            float length = dir.magnitude;
            Vector3 center = start + dir * 0.5f;

            go.transform.localPosition = center;
            if (dir.sqrMagnitude > 0.0001f)
            {
                go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, dir.normalized);
            }
            go.transform.localScale = new Vector3(diameter, length * 0.5f, diameter);

            if (!string.IsNullOrEmpty(matPath))
            {
                var mat = LoadMaterial(matPath);
                if (mat) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            return go;
        }

        static GameObject PipeJoint(string name, Transform parent, Vector3 pos, float diameter, string matPath = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            var c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale    = new Vector3(diameter * 1.15f, diameter * 1.15f, diameter * 1.15f);
            if (!string.IsNullOrEmpty(matPath))
            {
                var mat = LoadMaterial(matPath);
                if (mat) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            return go;
        }

        static GameObject PipeFlange(string name, Transform parent, Vector3 pos, Vector3 normal, float pipeDiameter, string matPath = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            var c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            if (normal.sqrMagnitude > 0.0001f)
                go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, normal.normalized);
            go.transform.localScale = new Vector3(pipeDiameter * 1.6f, 0.02f, pipeDiameter * 1.6f);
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
            lt.type           = LightType.Point;
            lt.color          = col;
            lt.intensity      = intensity;
            lt.range          = range;
            lt.shadows        = LightShadows.Soft;
            lt.shadowStrength = 0.6f;
            return lt;
        }

        static Light AddSpotlight(Transform parent, Vector3 lpos, Vector3 lrot, Color col,
                                  float intensity = 1.8f, float range = 8f, float spotAngle = 50f,
                                  string lightName = "Spotlight")
        {
            var go = new GameObject(lightName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition    = lpos;
            go.transform.localEulerAngles = lrot;
            var lt = go.AddComponent<Light>();
            lt.type           = LightType.Spot;
            lt.color          = col;
            lt.intensity      = intensity;
            lt.range          = range;
            lt.spotAngle      = spotAngle;
            lt.shadows        = LightShadows.Soft;
            lt.shadowStrength = 0.65f;
            return lt;
        }

        static GameObject CreatePlacard(Transform parent, string name, Vector3 lpos, Vector3 lrot,
                                        Vector2 size, string text, Color textColor,
                                        string bgMatPath = "Assets/Materials/Mat_Hazard_Stripes.mat")
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition    = lpos;
            go.transform.localEulerAngles = lrot;

            var plate = Cube(name + "_Plate", go.transform, Vector3.zero, new Vector3(size.x, size.y, 0.015f), bgMatPath, false);

            var textGo = new GameObject(name + "_Text");
            textGo.transform.SetParent(go.transform, false);
            textGo.transform.localPosition    = new Vector3(0f, 0f, -0.012f);
            textGo.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            textGo.transform.localScale       = new Vector3(0.015f, 0.015f, 0.015f);
            var tm = textGo.AddComponent<TextMesh>();
            tm.text      = text;
            tm.fontSize  = 20;
            tm.color     = textColor;
            tm.anchor    = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;

            return go;
        }

        static ReflectionProbe AddRoomReflectionProbe(Transform parent, string name, Vector3 pos, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var probe = go.AddComponent<ReflectionProbe>();
            probe.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            probe.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.boxProjection = true;
            probe.size = size;
            probe.center = Vector3.zero;
            probe.intensity = 1.0f;
            probe.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.Skybox;
            return probe;
        }

        static GameObject CreateVolumetricLightCone(
            Transform parent, string name, Vector3 pos, Vector3 euler,
            Color lightColor, float range, float spotAngle, float intensity = 1.0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition    = pos;
            go.transform.localEulerAngles = euler;
            go.layer = 2; // Ignore Raycast layer (does not block physics or laser)

            int segments = 24;
            float rTop = 0.06f;
            float rBot = range * Mathf.Tan(spotAngle * 0.5f * Mathf.Deg2Rad);
            float length = range;

            var mesh = new Mesh();
            mesh.name = name + "_Mesh";

            var vertices = new List<Vector3>();
            var colors = new List<Color>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();

            for (int i = 0; i <= segments; i++)
            {
                float angle = (i % segments) * (360f / segments) * Mathf.Deg2Rad;
                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);

                vertices.Add(new Vector3(cos * rTop, sin * rTop, 0.05f));
                colors.Add(new Color(lightColor.r, lightColor.g, lightColor.b, 0.22f * intensity));
                uvs.Add(new Vector2((float)i / segments, 0f));

                vertices.Add(new Vector3(cos * rBot, sin * rBot, length));
                colors.Add(new Color(lightColor.r, lightColor.g, lightColor.b, 0.0f));
                uvs.Add(new Vector2((float)i / segments, 1f));
            }

            for (int i = 0; i < segments; i++)
            {
                int i0 = i * 2;
                int i1 = i0 + 1;
                int i2 = i0 + 2;
                int i3 = i0 + 3;

                triangles.Add(i0); triangles.Add(i1); triangles.Add(i2);
                triangles.Add(i2); triangles.Add(i1); triangles.Add(i3);

                triangles.Add(i2); triangles.Add(i1); triangles.Add(i0);
                triangles.Add(i3); triangles.Add(i1); triangles.Add(i2);
            }

            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;

            var mr = go.AddComponent<MeshRenderer>();
            var mat = new Material(Shader.Find("Standard"));
            mat.name = name + "_Mat";
            mat.SetFloat("_Mode", 3f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHABLEND_ON");
            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            mat.color = new Color(lightColor.r, lightColor.g, lightColor.b, 0.18f * intensity);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", lightColor * (0.35f * intensity));
            mr.sharedMaterial = mat;

            return go;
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
            RenderSettings.ambientLight = new Color(0.08f, 0.09f, 0.14f);

            var dl = new GameObject("Directional_Light");
            dl.transform.eulerAngles = new Vector3(50, -30, 0);
            var lt = dl.AddComponent<Light>();
            lt.type           = LightType.Directional;
            lt.color          = new Color(0.45f, 0.48f, 0.58f);
            lt.intensity      = 0.4f;
            lt.shadows        = LightShadows.Soft;
            lt.shadowStrength = 0.6f;
        }

        // ═══════════════════════════════════════════════════════════════
        //  1. FIVE-ROOM FACILITY SHELL & STRUCTURAL ARCHITECTURE
        // ═══════════════════════════════════════════════════════════════
        static void CreateFiveRoomFacilityShell(Transform root)
        {
            var shell = new GameObject("Facility_FiveRoom_Shell");
            shell.transform.SetParent(root, false);
            var t = shell.transform;

            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";
            var floorMat  = "Assets/Materials/Mat_SciFi_Floor.mat";

            // ── A. FLOORS FOR ALL 4 FACILITY ROOMS (Floor Y: -0.25, thickness: 0.5) ─
            // Room 1 (Security Command Hub, East): x[3.5..8.5], z[-8.0..1.2]
            Cube("Floor_Room1_Security", t, new Vector3(6.0f, -0.25f, -3.4f), new Vector3(5.0f, 0.5f, 9.2f), floorMat);
            // Room 2 (Power Substation, West): x[-8.5..-3.5], z[-8.0..1.2]
            Cube("Floor_Room2_Power", t, new Vector3(-6.0f, -0.25f, -3.4f), new Vector3(5.0f, 0.5f, 9.2f), floorMat);
            // Room 4 (Central Quantum Reactor Hub, Center): x[-3.5..3.5], z[-8.0..1.2]
            Cube("Floor_Room4_Reactor", t, new Vector3(0.0f, -0.25f, -3.4f), new Vector3(7.0f, 0.5f, 9.2f), floorMat);
            // Room 3 (Cryo-Cooling Lab, North): x[-8.5..8.5], z[1.2..8.5]
            Cube("Floor_Room3_Cooling", t, new Vector3(0.0f, -0.25f, 4.85f), new Vector3(17.0f, 0.5f, 7.3f), floorMat);

            // ── B. CEILINGS FOR DEDICATED ROOMS ──────────────────────────────
            // Room 1 (Security Hub): Height 4.0m -> ceiling y=4.25
            Cube("Ceiling_Room1_Security", t, new Vector3(6.0f, 4.25f, -3.4f), new Vector3(5.0f, 0.5f, 9.2f), wallMat);
            // Room 2 (Power Substation): Height 4.0m -> ceiling y=4.25
            Cube("Ceiling_Room2_Power", t, new Vector3(-6.0f, 4.25f, -3.4f), new Vector3(5.0f, 0.5f, 9.2f), wallMat);
            // Room 3 (Cryo-Cooling Lab): Height 4.2m -> ceiling y=4.45
            Cube("Ceiling_Room3_Cooling", t, new Vector3(0.0f, 4.45f, 4.85f), new Vector3(17.0f, 0.5f, 7.3f), wallMat);
            // Room 4 (Central Quantum Reactor Hub): Majestic High Ceiling 5.6m -> ceiling y=5.85!
            Cube("Ceiling_Room4_Reactor", t, new Vector3(0.0f, 5.85f, -3.4f), new Vector3(7.0f, 0.5f, 9.2f), wallMat);

            // ── C. OUTER BOUNDARY PERIMETER WALLS ─────────────────────────────
            // North Outer Wall: z = 8.65, x[-8.5..8.5], height 4.4m
            Cube("Wall_North_Outer", t, new Vector3(0.0f, 2.1f, 8.65f), new Vector3(17.5f, 4.2f, 0.5f), wallMat);
            // East Outer Wall: x = 8.65, z[-8.0..8.5], height 4.4m
            Cube("Wall_East_Outer", t, new Vector3(8.65f, 2.1f, 0.25f), new Vector3(0.5f, 4.2f, 17.5f), wallMat);
            // West Outer Wall: x = -8.65, z[-8.0..8.5], height 4.4m
            Cube("Wall_West_Outer", t, new Vector3(-8.65f, 2.1f, 0.25f), new Vector3(0.5f, 4.2f, 17.5f), wallMat);

            // South Outer Wall Segments:
            // Room 1 South Wall: x[3.5..8.5], z = -8.25
            Cube("Wall_South_Room1", t, new Vector3(6.0f, 2.0f, -8.25f), new Vector3(5.2f, 4.0f, 0.5f), wallMat);
            // Room 2 South Wall: x[-8.5..-3.5], z = -8.25
            Cube("Wall_South_Room2", t, new Vector3(-6.0f, 2.0f, -8.25f), new Vector3(5.2f, 4.0f, 0.5f), wallMat);

            // Room 4 South Wall: split around 5m wide x 4m tall Blast Door opening at x=0
            Cube("Wall_South_Reactor_Left",  t, new Vector3(-3.0f, 2.8f, -8.25f), new Vector3(1.2f, 5.6f, 0.5f), wallMat);
            Cube("Wall_South_Reactor_Right", t, new Vector3( 3.0f, 2.8f, -8.25f), new Vector3(1.2f, 5.6f, 0.5f), wallMat);
            Cube("Wall_South_Reactor_Top",   t, new Vector3( 0.0f, 4.8f, -8.25f), new Vector3(5.0f, 1.8f, 0.5f), wallMat);

            // ── D. INTERIOR DIVIDING WALLS SEPARATING ROOMS ───────────────────
            // 1. North Dividing Wall at z = 1.2 (separates Room 3 from Rooms 1, 2, 4)
            // Height spans up to 4.2m. Has 2 doorways:
            //   - Doorway 2 (Power to Cooling) at x = -5.5 (width 2.2m, height 2.5m)
            //   - Doorway 3 (Cooling to Reactor) at x = 0 (width 2.2m, height 2.5m)
            Cube("DivWall_North_W1",  t, new Vector3(-7.5f, 2.1f, 1.2f), new Vector3(2.2f, 4.2f, 0.4f), wallMat);
            Cube("DivWall_North_Top2",t, new Vector3(-5.5f, 3.4f, 1.2f), new Vector3(2.2f, 1.6f, 0.4f), wallMat); // Above Door 2
            Cube("DivWall_North_Mid1",t, new Vector3(-2.8f, 2.1f, 1.2f), new Vector3(3.4f, 4.2f, 0.4f), wallMat);
            Cube("DivWall_North_Top3",t, new Vector3( 0.0f, 3.4f, 1.2f), new Vector3(2.2f, 1.6f, 0.4f), wallMat); // Above Door 3
            Cube("DivWall_North_Mid2",t, new Vector3( 2.8f, 2.1f, 1.2f), new Vector3(3.4f, 4.2f, 0.4f), wallMat);
            Cube("DivWall_North_E1",  t, new Vector3( 6.5f, 2.1f, 1.2f), new Vector3(4.2f, 4.2f, 0.4f), wallMat);

            // 2. West Dividing Wall at x = -3.5 (separates Room 2 from Room 4)
            // Height spans up to 4.0m with clerestory bulkhead up to 5.6m.
            // Doorway at z = -4.5 (width 2.2m, height 2.5m) for cross-corridor access.
            Cube("DivWall_West_North",  t, new Vector3(-3.5f, 2.0f, -1.5f), new Vector3(0.4f, 4.0f, 5.0f), wallMat);
            Cube("DivWall_West_TopDoor",t, new Vector3(-3.5f, 3.3f, -4.5f), new Vector3(0.4f, 1.4f, 2.2f), wallMat); // Above corridor entry
            Cube("DivWall_West_South",  t, new Vector3(-3.5f, 2.0f, -6.8f), new Vector3(0.4f, 4.0f, 2.4f), wallMat);
            // High clerestory wall above Room 2 ceiling (y=4.0 to y=5.6) facing into Room 4:
            Cube("Reactor_Clerestory_West", t, new Vector3(-3.5f, 4.8f, -3.4f), new Vector3(0.4f, 1.6f, 9.2f), wallMat);

            // 3. East Dividing Wall at x = +3.5 (separates Room 1 from Room 4)
            // Doorway for Door 1 at z = -4.5 (width 2.2m, height 2.5m).
            // Observation window looking into Reactor Core at z = -1.5 (y=1.2 to 2.4).
            Cube("DivWall_East_North",  t, new Vector3(3.5f, 2.0f, 0.0f),  new Vector3(0.4f, 4.0f, 2.0f), wallMat);
            // Observation Window sill and header around z = -1.5:
            Cube("DivWall_East_WinSill",t, new Vector3(3.5f, 0.6f, -1.8f), new Vector3(0.4f, 1.2f, 2.6f), wallMat);
            Cube("DivWall_East_WinTop", t, new Vector3(3.5f, 3.2f, -1.8f), new Vector3(0.4f, 1.6f, 2.6f), wallMat);
            // Armored reinforced glass pane for viewing Quantum Core:
            var glass = Cube("Security_Observation_Glass", t, new Vector3(3.5f, 1.8f, -1.8f), new Vector3(0.08f, 1.2f, 2.4f), null, true);
            var glassMat = LoadMaterial("Assets/Materials/Mat_Laser_Beam.mat");
            if (glassMat) glass.GetComponent<MeshRenderer>().sharedMaterial = glassMat;

            Cube("DivWall_East_Mid",    t, new Vector3(3.5f, 2.0f, -3.2f), new Vector3(0.4f, 4.0f, 0.6f), wallMat);
            Cube("DivWall_East_TopDoor",t, new Vector3(3.5f, 3.3f, -4.5f), new Vector3(0.4f, 1.4f, 2.2f), wallMat); // Above Door 1
            Cube("DivWall_East_South",  t, new Vector3(3.5f, 2.0f, -6.8f), new Vector3(0.4f, 4.0f, 2.4f), wallMat);
            // High clerestory wall above Room 1 ceiling (y=4.0 to y=5.6) facing into Room 4:
            Cube("Reactor_Clerestory_East", t, new Vector3(3.5f, 4.8f, -3.4f), new Vector3(0.4f, 1.6f, 9.2f), wallMat);

            // ── E. STRUCTURAL STEEL SUPPORT PILLARS & GIRDERS ────────────────
            // 4x Majestic Pillars in Room 4 (Central Quantum Reactor Hub)
            Vector3[] rPillarPos = {
                new Vector3(-3.3f, 2.8f, -7.0f), new Vector3(3.3f, 2.8f, -7.0f),
                new Vector3(-3.3f, 2.8f,  0.5f), new Vector3(3.3f, 2.8f,  0.5f)
            };
            for (int i = 0; i < rPillarPos.Length; i++)
            {
                var pp = rPillarPos[i];
                Cube("Reactor_Pillar_" + i, t, pp, new Vector3(0.6f, 5.6f, 0.6f), wallMat);
                Cube("Reactor_Pillar_" + i + "_Base", t, new Vector3(pp.x, 0.25f, pp.z), new Vector3(0.85f, 0.5f, 0.85f), wallMat, false);
                Cube("Reactor_Pillar_" + i + "_Cap",  t, new Vector3(pp.x, 5.35f, pp.z), new Vector3(0.85f, 0.5f, 0.85f), wallMat, false);
            }

            // High overhead cross girders spanning Room 4 ceiling
            Cube("Reactor_Girder_Z1", t, new Vector3(0f, 5.45f, -6.0f), new Vector3(7.0f, 0.3f, 0.4f), wallMat, false);
            Cube("Reactor_Girder_Z2", t, new Vector3(0f, 5.45f, -3.0f), new Vector3(7.0f, 0.3f, 0.4f), wallMat, false);
            Cube("Reactor_Girder_Z3", t, new Vector3(0f, 5.45f,  0.0f), new Vector3(7.0f, 0.3f, 0.4f), wallMat, false);
            Cube("Reactor_Girder_X1", t, new Vector3(-2.0f, 5.45f, -3.4f), new Vector3(0.4f, 0.3f, 9.2f), wallMat, false);
            Cube("Reactor_Girder_X2", t, new Vector3( 2.0f, 5.45f, -3.4f), new Vector3(0.4f, 0.3f, 9.2f), wallMat, false);

            // ── F. ATMOSPHERIC PER-ROOM LIGHTING ─────────────────────────────
            var mainLabLightsList = new List<Light>();

            // Room 4 Lights (Reactor Hub): Majestic Cyan-White high floodlights
            var rLt1 = AddPointLight(t, new Vector3(0f, 5.0f, -4.5f), new Color(0.85f, 0.92f, 1.0f), 1.3f, 12f, "ReactorHighLight_1");
            var rLt2 = AddPointLight(t, new Vector3(0f, 5.0f, -1.0f), new Color(0.85f, 0.92f, 1.0f), 1.3f, 12f, "ReactorHighLight_2");
            mainLabLightsList.Add(rLt1);
            mainLabLightsList.Add(rLt2);

            // Room 3 Lights (Cryo-Cooling Lab): Crisp Arctic Cyan panels
            Vector3[] c3Pos = {
                new Vector3(-4.5f, 3.8f, 3.5f), new Vector3(2.5f, 3.8f, 3.5f),
                new Vector3(-4.5f, 3.8f, 6.8f), new Vector3(2.5f, 3.8f, 6.8f)
            };
            for (int i = 0; i < c3Pos.Length; i++)
            {
                CreateAssetModelOrPrimitive(
                    "Assets/Models/Model_CeilingLight.obj", PrimitiveType.Cylinder,
                    "CeilingLight_Cooling_" + i, t, c3Pos[i], Vector3.zero,
                    new Vector3(0.5f,0.18f,0.5f), null, false);
                var lt = AddPointLight(t, c3Pos[i] + Vector3.down * 0.4f,
                                       new Color(0.45f, 0.85f, 1.0f), 1.2f, 9f,
                                       "CoolingLabLight_" + i);
                mainLabLightsList.Add(lt);
            }

            // Room 2 Lights (Power Substation): High-Voltage Industrial Amber
            var pLt1 = AddPointLight(t, new Vector3(-6.0f, 3.6f, -3.0f), new Color(1.0f, 0.65f, 0.22f), 1.4f, 8f, "PowerSubstationLight_1");
            var pLt2 = AddPointLight(t, new Vector3(-6.0f, 3.6f, -6.0f), new Color(1.0f, 0.60f, 0.20f), 1.2f, 7f, "PowerSubstationLight_2");
            mainLabLightsList.Add(pLt1);
            mainLabLightsList.Add(pLt2);

            // Room 1 Lights (Security Command Hub): Clean Neutral / Surveillance Warm White
            var sLt1 = AddPointLight(t, new Vector3(6.0f, 3.6f, -2.5f), new Color(0.92f, 0.95f, 1.0f), 1.2f, 8f, "SecurityHubLight_Desk");
            var sLt2 = AddPointLight(t, new Vector3(6.0f, 3.6f, -5.5f), new Color(0.92f, 0.90f, 0.85f), 1.0f, 7f, "SecurityHubLight_Spawn");
            mainLabLightsList.Add(sLt1);
            mainLabLightsList.Add(sLt2);

            s_mainLabLights = mainLabLightsList.ToArray();

            // Emergency red lights (distributed across facility)
            Vector3[] redPos = {
                new Vector3(-6f, 3.2f, -3f), new Vector3(6f, 3.2f, -2.5f),
                new Vector3(-5f, 3.5f,  5f), new Vector3(3f, 3.5f,  5f),
                new Vector3( 0f, 4.5f, -2f), new Vector3(0f, 4.5f, -6f)
            };
            var redList = new List<Light>();
            for (int i = 0; i < redPos.Length; i++)
                redList.Add(AddPointLight(t, redPos[i], Color.red, 0f, 7f, "EmergencyRed_" + i));
            s_emergencyRedLights = redList.ToArray();

            // Rotating alarm beacons on Room 4 girder trims
            Vector3[] bPos = { new Vector3(0f, 5.3f, -3.0f), new Vector3(0f, 5.3f, -6.0f) };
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
                sp.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
                var bmat = new Material(Shader.Find("Standard"));
                bmat.SetColor("_EmissionColor", new Color(1f, 0.5f, 0f) * 2.5f);
                bmat.EnableKeyword("_EMISSION");
                sp.GetComponent<MeshRenderer>().sharedMaterial = bmat;
                beaconList.Add(bGo.transform);
            }
            s_rotatingAlarmBeacons = beaconList.ToArray();

            // ── G. REALTIME REFLECTION PROBES (PER-ROOM BOX PROJECTION) ─────────
            var probeGrp = new GameObject("Facility_Reflection_Probes");
            probeGrp.transform.SetParent(t, false);
            AddRoomReflectionProbe(probeGrp.transform, "ReflectionProbe_Room1_Security",      new Vector3( 6.0f, 2.0f, -3.4f),  new Vector3(5.0f,  4.0f, 9.2f));
            AddRoomReflectionProbe(probeGrp.transform, "ReflectionProbe_Room2_Power",         new Vector3(-6.0f, 2.0f, -3.4f),  new Vector3(5.0f,  4.0f, 9.2f));
            AddRoomReflectionProbe(probeGrp.transform, "ReflectionProbe_Room3_Cooling",       new Vector3( 0.0f, 2.1f,  4.85f), new Vector3(17.0f, 4.2f, 7.3f));
            AddRoomReflectionProbe(probeGrp.transform, "ReflectionProbe_Room4_Reactor",       new Vector3( 0.0f, 2.8f, -3.4f),  new Vector3(7.0f,  5.6f, 9.2f));
            AddRoomReflectionProbe(probeGrp.transform, "ReflectionProbe_Room5_Decompression", new Vector3( 0.0f, 2.0f, -12.5f), new Vector3(7.0f,  4.0f, 7.0f));

            // Shared particle systems
            s_smokeLeakPS    = MakeParticles(t, "SmokeLeakParticles",
                                              new Vector3(0, 0.5f, 0),
                                              new Color(0.6f, 0.6f, 0.6f, 0.5f));
            s_sparkPS        = MakeParticles(t, "SparkParticles",
                                              new Vector3(-6, 1.5f, -2.5f),
                                              new Color(1f, 0.8f, 0.2f), 0f);
            s_coolantSteamPS = MakeParticles(t, "CoolantSteamParticles",
                                              new Vector3(2.5f, 0.5f, 2.6f),
                                              new Color(0.5f, 0.8f, 1f, 0.6f));

            // Audio sources
            var alarmGo = new GameObject("AlarmSiren_AudioSource");
            alarmGo.transform.SetParent(t, false);
            alarmGo.transform.localPosition = new Vector3(0, 4.0f, -3.0f);
            s_alarmSirenSource = MakeAudioSource(alarmGo,
                LoadAudioClip("Assets/Audio/Alarm_Siren.wav"), true);

            var humGo = new GameObject("CoreHum_AudioSource");
            humGo.transform.SetParent(t, false);
            s_coreHumSource = MakeAudioSource(humGo,
                LoadAudioClip("Assets/Audio/Alarm_Siren.wav"), true, 0.35f);

            // Chamber strip accent lights
            var stripList = new List<Light>();
            Vector3[] slPos = { new Vector3(-3.4f, 2.2f, -4.5f), new Vector3(3.4f, 2.2f, -4.5f) };
            for (int i = 0; i < 2; i++)
                stripList.Add(AddPointLight(t, slPos[i], new Color(1f, 0.45f, 0f), 0f, 6f, "ChamberStripLight_" + i));
            s_chamberStripLights = stripList.ToArray();
        }

        // ═══════════════════════════════════════════════════════════════
        //  2. INTER-ROOM BULKHEAD DOORS
        // ═══════════════════════════════════════════════════════════════
        static void CreateInterRoomBulkheadDoors(Transform root)
        {
            var grp = new GameObject("InterRoom_Bulkhead_Doors");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            // Door 1: Security Command Hub (Room 1) to Power Substation (Room 2)
            // Positioned at X = +3.5, Z = -4.5 (Room 1 west doorway).
            // Starts OPEN and UNLOCKED!
            s_doorSecurityPower = CreateBulkheadDoor(
                t,
                "Door_Security_Power",
                "Door_01_Security_Power",
                new Vector3(3.5f, 0f, -4.5f),
                new Vector3(0f, 90f, 0f),
                startOpen: true,
                startLocked: false);

            // Door 2: Power Substation (Room 2) to Cryo-Cooling Lab (Room 3)
            // Positioned at X = -5.5, Z = +1.2 (Room 2 north doorway).
            // Starts CLOSED and LOCKED. Unlocks & opens when power is restored!
            s_doorPowerCooling = CreateBulkheadDoor(
                t,
                "Door_Power_Cooling",
                "Door_02_Power_Cooling",
                new Vector3(-5.5f, 0f, 1.2f),
                Vector3.zero,
                startOpen: false,
                startLocked: true);

            // Door 3: Cryo-Cooling Lab (Room 3) to Central Quantum Reactor Hub (Room 4)
            // Positioned at X = 0f, Z = +1.2 (Room 4 north doorway).
            // Starts CLOSED and LOCKED. Unlocks & opens when core is stabilized!
            s_doorCoolingReactor = CreateBulkheadDoor(
                t,
                "Door_Cooling_Reactor",
                "Door_03_Cooling_Reactor",
                new Vector3(0f, 0f, 1.2f),
                Vector3.zero,
                startOpen: false,
                startLocked: true);
        }

        static BulkheadDoor CreateBulkheadDoor(
            Transform parent,
            string goName,
            string doorId,
            Vector3 localPos,
            Vector3 localEuler,
            bool startOpen,
            bool startLocked)
        {
            var doorGo = new GameObject(goName);
            doorGo.transform.SetParent(parent, false);
            doorGo.transform.localPosition = localPos;
            doorGo.transform.localEulerAngles = localEuler;
            var t = doorGo.transform;

            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";
            var panelMat  = "Assets/Materials/Mat_BlastDoor_Caution.mat";
            var hazardMat = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var chromeMat = "Assets/Materials/Mat_Chrome_PBR.mat";
            var powderMat = "Assets/Materials/Mat_PowderCoat_Black.mat";
            var brassMat  = "Assets/Materials/Mat_Brass_PBR.mat";
            var dialMat   = "Assets/Materials/Mat_GaugeDial_PBR.mat";
            var ledRed    = LoadMaterial("Assets/Materials/Mat_LED_Red.mat");
            var ledGreen  = LoadMaterial("Assets/Materials/Mat_LED_Green.mat");

            // ── Door Frame (2.2m tall × 1.8m opening) ─────────────────
            Cube("Door_Frame_Left",  t, new Vector3(-1.05f, 1.15f, 0f), new Vector3(0.3f, 2.3f, 0.4f), wallMat, true);
            Cube("Door_Frame_Right", t, new Vector3( 1.05f, 1.15f, 0f), new Vector3(0.3f, 2.3f, 0.4f), wallMat, true);
            Cube("Door_Frame_Top",   t, new Vector3( 0.0f,  2.45f, 0f), new Vector3(2.4f, 0.3f, 0.4f), wallMat, true);

            // Hazard stripe floor threshold plate & frame hazard striping
            Cube("Door_Threshold_Plate", t, new Vector3(0f, 0.015f, 0f), new Vector3(1.8f, 0.02f, 0.45f), hazardMat, false);
            Cube("Door_Hazard_Trim_Left",  t, new Vector3(-0.92f, 1.15f, 0.21f), new Vector3(0.06f, 2.25f, 0.015f), hazardMat, false);
            Cube("Door_Hazard_Trim_Right", t, new Vector3( 0.92f, 1.15f, 0.21f), new Vector3(0.06f, 2.25f, 0.015f), hazardMat, false);
            Cube("Door_Hazard_Trim_Top",   t, new Vector3( 0.0f,  2.31f, 0.21f), new Vector3(1.78f, 0.06f, 0.015f), hazardMat, false);

            // ── Pneumatic Actuator Cylinder & Polished Chrome Piston Rods ──
            Cylinder("Bulkhead_Pneumatic_Barrel", t, new Vector3(0f, 2.58f, 0.14f), new Vector3(0f, 0f, 90f), new Vector3(0.09f, 0.50f, 0.09f), powderMat, false);
            Cylinder("Bulkhead_Chrome_Rod_Left",  t, new Vector3(-0.60f, 2.58f, 0.14f), new Vector3(0f, 0f, 90f), new Vector3(0.045f, 0.32f, 0.045f), chromeMat, false);
            Cylinder("Bulkhead_Chrome_Rod_Right", t, new Vector3( 0.60f, 2.58f, 0.14f), new Vector3(0f, 0f, 90f), new Vector3(0.045f, 0.32f, 0.045f), chromeMat, false);
            Cylinder("Bulkhead_Mount_Bracket_Left",  t, new Vector3(-0.95f, 2.58f, 0.14f), Vector3.zero, new Vector3(0.08f, 0.10f, 0.08f), brassMat, false);
            Cylinder("Bulkhead_Mount_Bracket_Right", t, new Vector3( 0.95f, 2.58f, 0.14f), Vector3.zero, new Vector3(0.08f, 0.10f, 0.08f), brassMat, false);

            // ── Hydraulic / Pneumatic Pressure Gauge Dial ─────────────
            Cube("Bulkhead_Gauge_Backplate", t, new Vector3(-1.08f, 1.80f, 0.21f), new Vector3(0.16f, 0.16f, 0.02f), powderMat, false);
            Cylinder("Bulkhead_Hydraulic_GaugeDial", t, new Vector3(-1.08f, 1.80f, 0.225f), new Vector3(90f, 0f, 0f), new Vector3(0.14f, 0.02f, 0.14f), dialMat, false);
            Cylinder("Bulkhead_Gauge_ChromeBezel",   t, new Vector3(-1.08f, 1.80f, 0.22f),  new Vector3(90f, 0f, 0f), new Vector3(0.155f, 0.015f, 0.155f), chromeMat, false);

            // ── 2 Sliding Door Panels (0.95m wide each, sliding left & right) ─
            var leftPanel = Cube("Door_Panel_Left", t, new Vector3(-0.45f, 1.15f, 0f), new Vector3(0.95f, 2.2f, 0.12f), panelMat, true);
            var rightPanel = Cube("Door_Panel_Right", t, new Vector3(0.45f, 1.15f, 0f), new Vector3(0.95f, 2.2f, 0.12f), panelMat, true);

            // ── Status LED Sphere & Soft-Shadow Status Light ──────────
            var ledGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ledGo.name = "Door_Status_LED";
            Object.DestroyImmediate(ledGo.GetComponent<Collider>());
            ledGo.transform.SetParent(t, false);
            ledGo.transform.localPosition = new Vector3(0f, 2.45f, 0.22f);
            ledGo.transform.localScale    = new Vector3(0.1f, 0.1f, 0.1f);
            var ledMr = ledGo.GetComponent<MeshRenderer>();
            if (ledMr) ledMr.sharedMaterial = startLocked ? ledRed : ledGreen;

            var statusLt = AddPointLight(t, new Vector3(0f, 2.45f, 0.35f),
                startLocked ? Color.red : Color.green, 0.8f, 3.5f, "Door_Status_Light");

            // ── Audio & BulkheadDoor Component ────────────────────────
            var audioSrc = MakeAudioSource(doorGo, LoadAudioClip("Assets/Audio/Door_Slide.wav"));
            var openClip = LoadAudioClip("Assets/Audio/Door_Slide.wav");
            var unlockClip = LoadAudioClip("Assets/Audio/Bolt_Unlock.wav");

            var bulkhead = doorGo.AddComponent<BulkheadDoor>();
            bulkhead.SetupReferences(
                doorId,
                leftPanel.transform,
                new Vector3(-0.95f, 0f, 0f),
                rightPanel.transform,
                new Vector3(0.95f, 0f, 0f),
                ledMr,
                statusLt,
                ledRed,
                ledGreen,
                audioSrc,
                openClip,
                unlockClip);

            bulkhead.SetInitialState(startOpen, startLocked);
            return bulkhead;
        }

        // ═══════════════════════════════════════════════════════════════
        //  3. ROOM 4 — CENTRAL QUANTUM REACTOR HUB (world 0,0,0)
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
            var sphereMr = sphere.GetComponent<MeshRenderer>();
            if (cm) sphereMr.sharedMaterial = cm;

            var pl = AddPointLight(t, new Vector3(0, 1.5f, 0),
                                   new Color(0.25f, 0.85f, 1.0f), 2.5f, 10f, "Core_Pulsing_Light");

            // ── Kinetic Toroidal Magnetic Containment Rings (Counter-Rotating) ──
            var chromeMat = "Assets/Materials/Mat_Chrome_PBR.mat";
            var copperMat = "Assets/Materials/Mat_Copper_PBR.mat";
            var hazardMat = "Assets/Materials/Mat_Hazard_Yellow.mat";
            var glowMat   = "Assets/Materials/Mat_Core_Glow.mat";

            // 1. Upper Toroidal Ring (Clockwise +24 RPM) at y = 2.15m
            var upperPivot = new GameObject("Toroidal_Upper_Pivot");
            upperPivot.transform.SetParent(t, false);
            upperPivot.transform.localPosition = new Vector3(0f, 2.15f, 0f);

            var upperRotator = upperPivot.AddComponent<KineticRotator>();
            upperRotator.Setup(KineticRotator.RotationAxis.Y, 24f, 60f, 60f, true);

            // 2. Lower Toroidal Ring (Counter-Clockwise -24 RPM) at y = 0.85m
            var lowerPivot = new GameObject("Toroidal_Lower_Pivot");
            lowerPivot.transform.SetParent(t, false);
            lowerPivot.transform.localPosition = new Vector3(0f, 0.85f, 0f);

            var lowerRotator = lowerPivot.AddComponent<KineticRotator>();
            lowerRotator.Setup(KineticRotator.RotationAxis.Y, -24f, 60f, 60f, true);

            var ringNodesList = new List<Renderer>();

            // Build Torus Geometry (12 polygonal segments + 6 magnetic emitter coils per ring)
            float ringRadius = 1.35f;
            for (int seg = 0; seg < 12; seg++)
            {
                float angDeg = seg * 30f;
                float angRad = angDeg * Mathf.Deg2Rad;
                Vector3 pUpper = new Vector3(Mathf.Sin(angRad) * ringRadius, 0f, Mathf.Cos(angRad) * ringRadius);
                Vector3 pLower = new Vector3(Mathf.Sin(angRad) * ringRadius, 0f, Mathf.Cos(angRad) * ringRadius);
                Vector3 rot = new Vector3(0f, angDeg, 0f);

                // Upper Ring segments
                Cube($"Upper_Ring_Seg_{seg}", upperPivot.transform, pUpper, rot, new Vector3(0.12f, 0.08f, 0.72f), chromeMat, false);

                // Lower Ring segments
                Cube($"Lower_Ring_Seg_{seg}", lowerPivot.transform, pLower, rot, new Vector3(0.12f, 0.08f, 0.72f), chromeMat, false);

                // 6 Magnetic Coils on Upper Ring
                if (seg % 2 == 0)
                {
                    Cube($"Upper_Coil_{seg}", upperPivot.transform, pUpper * 1.05f, rot, new Vector3(0.18f, 0.16f, 0.22f), copperMat, false);
                    Cube($"Upper_Hazard_{seg}", upperPivot.transform, pUpper * 1.15f, rot, new Vector3(0.04f, 0.18f, 0.14f), hazardMat, false);
                    var nodeGo = Cube($"Upper_EnergyNode_{seg}", upperPivot.transform, pUpper * 0.92f, rot, new Vector3(0.06f, 0.06f, 0.06f), glowMat, false);
                    var mr = nodeGo.GetComponent<MeshRenderer>();
                    if (mr != null) ringNodesList.Add(mr);
                }

                // 6 Magnetic Coils on Lower Ring
                if (seg % 2 == 1)
                {
                    Cube($"Lower_Coil_{seg}", lowerPivot.transform, pLower * 1.05f, rot, new Vector3(0.18f, 0.16f, 0.22f), copperMat, false);
                    Cube($"Lower_Hazard_{seg}", lowerPivot.transform, pLower * 1.15f, rot, new Vector3(0.04f, 0.18f, 0.14f), hazardMat, false);
                    var nodeGo = Cube($"Lower_EnergyNode_{seg}", lowerPivot.transform, pLower * 0.92f, rot, new Vector3(0.06f, 0.06f, 0.06f), glowMat, false);
                    var mr = nodeGo.GetComponent<MeshRenderer>();
                    if (mr != null) ringNodesList.Add(mr);
                }
            }

            var coreAudioSrc = MakeAudioSource(cGo, null, true);
            var containmentComp = cGo.AddComponent<ReactorMagneticContainment>();
            containmentComp.Setup(upperRotator, lowerRotator, sphereMr, pl, ringNodesList.ToArray(), coreAudioSrc);
        }

        // ═══════════════════════════════════════════════════════════════
        //  4. ZONE A — BLAST DOOR (South wall of Room 4 at world 0,0,-8)
        // ═══════════════════════════════════════════════════════════════
        static BlastDoorController CreateBlastDoor(Transform root)
        {
            var grp = new GameObject("Zone_A_BlastDoor");
            grp.transform.SetParent(root, false);
            grp.transform.localPosition = new Vector3(0,0,-8f);
            var t = grp.transform;

            var wallMat         = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat       = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var hazardYellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";
            var powderMat       = "Assets/Materials/Mat_PowderCoat_Black.mat";
            var brassMat        = "Assets/Materials/Mat_Brass_PBR.mat";
            var dialMat         = "Assets/Materials/Mat_GaugeDial_PBR.mat";
            var chromeMat       = LoadMaterial("Assets/Materials/Mat_Chrome_PBR.mat");

            // Frame (opening 5m wide × 4m tall, x=[-2.5..+2.5])
            Cube("Door_Frame_Left",  t, new Vector3(-2.3f,2f,0), new Vector3(0.3f,4f,0.4f), wallMat, false);
            Cube("Door_Frame_Right", t, new Vector3( 2.3f,2f,0), new Vector3(0.3f,4f,0.4f), wallMat, false);
            Cube("Door_Frame_Top",   t, new Vector3(0,3.85f,0),  new Vector3(4.9f,0.3f,0.4f), wallMat, false);

            // Demarcation trims & yellow hazard striping around frame
            Cube("BlastDoor_Demarcation_Left",  t, new Vector3(-2.48f, 2f, 0.05f), new Vector3(0.12f, 4f, 0.45f), hazardYellowMat, false);
            Cube("BlastDoor_Demarcation_Right", t, new Vector3( 2.48f, 2f, 0.05f), new Vector3(0.12f, 4f, 0.45f), hazardYellowMat, false);
            Cube("BlastDoor_Demarcation_Top",   t, new Vector3(0f, 4.02f, 0.05f), new Vector3(5.08f, 0.12f, 0.45f), hazardYellowMat, false);
            Cube("BlastDoor_Threshold_Caution", t, new Vector3(0f, 0.01f, 0.35f), new Vector3(5f, 0.02f, 0.5f), hazardYellowMat, false);
            Cube("BlastDoor_Hazard_Stripe_Left",  t, new Vector3(-2.35f, 2.0f, -0.05f), new Vector3(0.10f, 3.8f, 0.02f), hazardMat, false);
            Cube("BlastDoor_Hazard_Stripe_Right", t, new Vector3( 2.35f, 2.0f, -0.05f), new Vector3(0.10f, 3.8f, 0.02f), hazardMat, false);
            Cube("BlastDoor_Hazard_Stripe_Top",   t, new Vector3(0f, 3.92f, -0.05f),   new Vector3(4.8f, 0.10f, 0.02f), hazardMat, false);

            // ── Heavy Overhead Hydraulic Actuators & Chrome Piston Rods ──
            Cylinder("BlastDoor_Actuator_Barrel_Left",  t, new Vector3(-1.40f, 4.15f, 0.22f), new Vector3(0, 0, 90f), new Vector3(0.18f, 0.80f, 0.18f), powderMat, false);
            Cylinder("BlastDoor_Actuator_Rod_Left",     t, new Vector3(-0.50f, 4.15f, 0.22f), new Vector3(0, 0, 90f), new Vector3(0.09f, 0.45f, 0.09f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            Cylinder("BlastDoor_Actuator_Barrel_Right", t, new Vector3( 1.40f, 4.15f, 0.22f), new Vector3(0, 0, 90f), new Vector3(0.18f, 0.80f, 0.18f), powderMat, false);
            Cylinder("BlastDoor_Actuator_Rod_Right",    t, new Vector3( 0.50f, 4.15f, 0.22f), new Vector3(0, 0, 90f), new Vector3(0.09f, 0.45f, 0.09f), "Assets/Materials/Mat_Chrome_PBR.mat", false);

            // ── Dual Hydraulic Manifold Gauge Dials with Chrome Bezels ──
            Cylinder("BlastDoor_Hydraulic_GaugeDial_L", t, new Vector3(-2.45f, 3.20f, -0.15f), new Vector3(90f, 0, 0), new Vector3(0.20f, 0.03f, 0.20f), dialMat, false);
            Cylinder("BlastDoor_GaugeBezel_L",          t, new Vector3(-2.45f, 3.20f, -0.14f), new Vector3(90f, 0, 0), new Vector3(0.22f, 0.02f, 0.22f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            Cylinder("BlastDoor_Hydraulic_GaugeDial_R", t, new Vector3( 2.45f, 3.20f, -0.15f), new Vector3(90f, 0, 0), new Vector3(0.20f, 0.03f, 0.20f), dialMat, false);
            Cylinder("BlastDoor_GaugeBezel_R",          t, new Vector3( 2.45f, 3.20f, -0.14f), new Vector3(90f, 0, 0), new Vector3(0.22f, 0.02f, 0.22f), "Assets/Materials/Mat_Chrome_PBR.mat", false);

            // Left & Right Door Panels
            var leftPanel = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_BlastDoor.obj", PrimitiveType.Cube, "Left_Door_Panel",
                t, new Vector3(-1.0f,1.8f,0f), Vector3.zero, Vector3.one,
                "Assets/Materials/Mat_BlastDoor_Caution.mat", true);

            var rightPanel = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_BlastDoor.obj", PrimitiveType.Cube, "Right_Door_Panel",
                t, new Vector3(1.0f,1.8f,0f), new Vector3(0,180f,0), Vector3.one,
                "Assets/Materials/Mat_BlastDoor_Caution.mat", true);

            // 3 Hydraulic Bolts + LEDs + Cylinder Body Sleeves
            var ledRed   = LoadMaterial("Assets/Materials/Mat_LED_Red.mat");
            var ledGreen = LoadMaterial("Assets/Materials/Mat_LED_Green.mat");
            var bolts    = new BlastDoorController.BoltMechanism[3];

            for (int i = 0; i < 3; i++)
            {
                float yOff = 0.8f + i * 0.9f;

                // Hydraulic cylinder body housing & brass bushing
                Cylinder("Hydraulic_Cylinder_Body_" + (i + 1), t, new Vector3(2.35f, yOff, -0.1f), new Vector3(0, 0, 90f), new Vector3(0.14f, 0.18f, 0.14f), powderMat, false);
                Cylinder("Hydraulic_Brass_Bushing_" + (i + 1), t, new Vector3(2.24f, yOff, -0.1f), new Vector3(0, 0, 90f), new Vector3(0.11f, 0.025f, 0.11f), brassMat, false);

                var bGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                bGo.name = "Hydraulic_Bolt_" + (i + 1);
                Object.DestroyImmediate(bGo.GetComponent<Collider>());
                bGo.transform.SetParent(t, false);
                bGo.transform.localPosition    = new Vector3(2.1f, yOff, -0.1f);
                bGo.transform.localEulerAngles = new Vector3(0,0,90f);
                bGo.transform.localScale       = new Vector3(0.08f,0.35f,0.08f);
                if (chromeMat) bGo.GetComponent<MeshRenderer>().sharedMaterial = chromeMat;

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
        //  5. ROOM 2 — POWER SUBSTATION (West Wing, world -6.5, 0, -3)
        // ═══════════════════════════════════════════════════════════════
        static void CreatePowerStation(Transform root)
        {
            var grp = new GameObject("Zone_B_PowerSubstation");
            grp.transform.SetParent(root, false);
            grp.transform.localPosition = new Vector3(-6.5f,0,-3f);
            var t = grp.transform;

            // Auxiliary Generator
            var genGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_Generator.obj", PrimitiveType.Cube,
                "Auxiliary_Generator", t, Vector3.zero, Vector3.zero, Vector3.one,
                "Assets/Materials/Mat_Generator_Panel.mat", true);

            // ── Auxiliary Generator Kinetics ──────────────────────────
            // 1. Kinetic Rotating Flywheel (Spools dynamically when powered)
            var flywheelPivot = new GameObject("Flywheel_Pivot");
            flywheelPivot.transform.SetParent(t, false);
            flywheelPivot.transform.localPosition = new Vector3(0.82f, 0.90f, 0f);

            // Flywheel geometry: inner core disk, outer brass rim, chrome spokes & axle
            Cylinder("Flywheel_Rim", flywheelPivot.transform, Vector3.zero, new Vector3(0f, 0f, 90f), new Vector3(0.72f, 0.05f, 0.72f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            Cylinder("Flywheel_Hub", flywheelPivot.transform, Vector3.zero, new Vector3(0f, 0f, 90f), new Vector3(0.36f, 0.08f, 0.36f), "Assets/Materials/Mat_PowderCoat_Black.mat", false);
            Cylinder("Flywheel_Axle", flywheelPivot.transform, Vector3.zero, new Vector3(0f, 0f, 90f), new Vector3(0.08f, 0.16f, 0.08f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            // 4x Counterweight spokes
            Cube("Flywheel_Spoke_1", flywheelPivot.transform, Vector3.zero, new Vector3(0f, 0f, 0f), new Vector3(0.035f, 0.62f, 0.035f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            Cube("Flywheel_Spoke_2", flywheelPivot.transform, Vector3.zero, new Vector3(0f, 0f, 90f), new Vector3(0.035f, 0.62f, 0.035f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            Cube("Flywheel_Spoke_3", flywheelPivot.transform, Vector3.zero, new Vector3(0f, 0f, 45f), new Vector3(0.035f, 0.62f, 0.035f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            Cube("Flywheel_Spoke_4", flywheelPivot.transform, Vector3.zero, new Vector3(0f, 0f, -45f), new Vector3(0.035f, 0.62f, 0.035f), "Assets/Materials/Mat_Chrome_PBR.mat", false);

            var flywheelRot = flywheelPivot.AddComponent<KineticRotator>();
            flywheelRot.Setup(KineticRotator.RotationAxis.X, 1100f, 360f, 180f, false);

            // Flywheel safety cage arch
            Cylinder("Flywheel_Cage_Arch", t, new Vector3(0.82f, 0.90f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.78f, 0.02f, 0.78f), "Assets/Materials/Mat_Hazard_Yellow.mat", false);

            // 2. Kinetic Radiator Cooling Fan Blades
            var fanPivot = new GameObject("CoolingFan_Pivot");
            fanPivot.transform.SetParent(t, false);
            fanPivot.transform.localPosition = new Vector3(-0.82f, 0.90f, 0f);

            Cylinder("Fan_Hub", fanPivot.transform, Vector3.zero, new Vector3(0f, 0f, 90f), new Vector3(0.20f, 0.06f, 0.20f), "Assets/Materials/Mat_PowderCoat_Black.mat", false);
            for (int b = 0; b < 6; b++)
            {
                float bAng = b * 60f;
                Cube($"Fan_Blade_{b}", fanPivot.transform, Vector3.zero, new Vector3(bAng, 18f, 0f), new Vector3(0.02f, 0.26f, 0.06f), "Assets/Materials/Mat_Hazard_Yellow.mat", false);
            }

            var fanRot = fanPivot.AddComponent<KineticRotator>();
            fanRot.Setup(KineticRotator.RotationAxis.X, 850f, 260f, 140f, false);

            // Radiator grill casing
            Cube("Radiator_Casing", t, new Vector3(-0.82f, 0.90f, 0f), new Vector3(0.04f, 0.74f, 0.74f), "Assets/Materials/Mat_Industrial_Rubber.mat", false);

            // 3. Engine Chassis Physical Low-Frequency Vibration
            var genVib = genGo.AddComponent<KineticVibration>();
            genVib.Setup(34f, new Vector3(0.002f, 0.0035f, 0.002f), new Vector3(0.3f, 0.2f, 0.3f), false, false, Sector7AudioSynthesizer.SoundType.CompressorThrum);

            // 4. Exhaust Manifold (glowing under load) & Glow Light
            var manifoldGo = Cylinder("Exhaust_Manifold_Header", t, new Vector3(0.25f, 1.70f, 0f), Vector3.zero, new Vector3(0.14f, 0.40f, 0.14f), "Assets/Materials/Mat_Generator_Panel.mat", false);
            var manifoldMr = manifoldGo.GetComponent<MeshRenderer>();
            var manifoldLt = AddPointLight(t, new Vector3(0.25f, 1.70f, 0f), new Color(1.0f, 0.28f, 0.04f), 0f, 2.5f, "Exhaust_Manifold_GlowLight");

            // 5. Analog Voltmeter & Oil Pressure Gauges (front panel at z = 0.59f, y = 1.45f)
            // Voltmeter Gauge (0-480V, sweeps to 240V green operational zone)
            var vmGo = new GameObject("AnalogVoltmeter_Gauge");
            vmGo.transform.SetParent(t, false);
            vmGo.transform.localPosition = new Vector3(-0.25f, 1.45f, 0.59f);

            Cylinder("Voltmeter_DialFace", vmGo.transform, Vector3.zero, new Vector3(90f, 0f, 0f), new Vector3(0.16f, 0.015f, 0.16f), "Assets/Materials/Mat_GaugeDial_PBR.mat", false);
            Cylinder("Voltmeter_Bezel", vmGo.transform, Vector3.zero, new Vector3(90f, 0f, 0f), new Vector3(0.18f, 0.012f, 0.18f), "Assets/Materials/Mat_Chrome_PBR.mat", false);

            var vmNeedlePivot = new GameObject("Needle_Pivot");
            vmNeedlePivot.transform.SetParent(vmGo.transform, false);
            vmNeedlePivot.transform.localPosition = new Vector3(0f, 0f, -0.012f);
            Cube("Voltmeter_Needle", vmNeedlePivot.transform, new Vector3(0f, 0.035f, 0f), new Vector3(0.005f, 0.07f, 0.002f), "Assets/Materials/Mat_LED_Red.mat", false);

            var vmLt = AddPointLight(vmGo.transform, new Vector3(0f, 0f, -0.05f), Color.green, 0.3f, 0.8f, "Voltmeter_Backlight");
            var vmComp = vmGo.AddComponent<AnalogVoltmeterGauge>();
            vmComp.Setup(vmNeedlePivot.transform, -120f, 120f, 35f, vmGo.transform.Find("Voltmeter_DialFace")?.GetComponent<Renderer>(), null, vmLt);

            // Oil Pressure Gauge (0-120 PSI, sweeps to 60 PSI green operational zone)
            var opGo = new GameObject("AnalogOilPressure_Gauge");
            opGo.transform.SetParent(t, false);
            opGo.transform.localPosition = new Vector3(0.25f, 1.45f, 0.59f);

            Cylinder("OilPressure_DialFace", opGo.transform, Vector3.zero, new Vector3(90f, 0f, 0f), new Vector3(0.16f, 0.015f, 0.16f), "Assets/Materials/Mat_GaugeDial_PBR.mat", false);
            Cylinder("OilPressure_Bezel", opGo.transform, Vector3.zero, new Vector3(90f, 0f, 0f), new Vector3(0.18f, 0.012f, 0.18f), "Assets/Materials/Mat_Chrome_PBR.mat", false);

            var opNeedlePivot = new GameObject("Needle_Pivot");
            opNeedlePivot.transform.SetParent(opGo.transform, false);
            opNeedlePivot.transform.localPosition = new Vector3(0f, 0f, -0.012f);
            Cube("OilPressure_Needle", opNeedlePivot.transform, new Vector3(0f, 0.035f, 0f), new Vector3(0.005f, 0.07f, 0.002f), "Assets/Materials/Mat_PowderCoat_Black.mat", false);

            var opLt = AddPointLight(opGo.transform, new Vector3(0f, 0f, -0.05f), Color.green, 0.3f, 0.8f, "OilPressure_Backlight");
            var opComp = opGo.AddComponent<AnalogVoltmeterGauge>();
            opComp.Setup(opNeedlePivot.transform, -120f, 120f, 25f, opGo.transform.Find("OilPressure_DialFace")?.GetComponent<Renderer>(), null, opLt);

            // PowerCell crate / pedestal
            Cube("PowerCell_Crate", t, new Vector3(1.5f,0.3f,1.5f), new Vector3(0.6f,0.6f,0.6f));

            // Energy Power Cell
            var cellGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_PowerCell.obj", PrimitiveType.Cylinder,
                "Energy_Power_Cell", t,
                new Vector3(1.5f,0.75f,1.5f), Vector3.zero,
                new Vector3(0.3f,0.5f,0.3f),
                "Assets/Materials/Mat_PowerCell_Core.mat", false);

            foreach (var mc in cellGo.GetComponentsInChildren<MeshCollider>())
                Object.DestroyImmediate(mc);
            var cap = cellGo.AddComponent<CapsuleCollider>();
            cap.height = 0.5f; cap.radius = 0.12f;
            var rb = cellGo.AddComponent<Rigidbody>();
            rb.mass = 2f; rb.linearDamping = 1f;
            var pc = cellGo.AddComponent<PowerCell>();
            var cellMr  = cellGo.GetComponent<MeshRenderer>();
            var cellMat = LoadMaterial("Assets/Materials/Mat_PowerCell_Core.mat");
            pc.SetupVisuals(cellMr, cellMat);

            // ── Power Cell Multi-Material Dressing (Tactile Industrial Realism) ──
            // 1. Dual brass contact terminals and prongs
            Cylinder("Cell_Brass_Contact_Top",    cellGo.transform, new Vector3(0f,  0.25f, 0f), Vector3.zero, new Vector3(0.08f, 0.02f, 0.08f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            Cylinder("Cell_Brass_Contact_Bottom", cellGo.transform, new Vector3(0f, -0.25f, 0f), Vector3.zero, new Vector3(0.08f, 0.02f, 0.08f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            Cylinder("Cell_Brass_Prong_1",        cellGo.transform, new Vector3( 0.04f, -0.27f, 0f), Vector3.zero, new Vector3(0.02f, 0.03f, 0.02f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            Cylinder("Cell_Brass_Prong_2",        cellGo.transform, new Vector3(-0.04f, -0.27f, 0f), Vector3.zero, new Vector3(0.02f, 0.03f, 0.02f), "Assets/Materials/Mat_Brass_PBR.mat", false);

            // 2. Vertical LED charge pips
            for (int p = 0; p < 3; p++)
            {
                Cube($"Cell_ChargePip_{p}", cellGo.transform, new Vector3(0f, -0.08f + p * 0.08f, 0.13f), new Vector3(0.025f, 0.025f, 0.015f), "Assets/Materials/Mat_LED_Green.mat", false);
            }

            // 3. Ergonomic ribbed rubber grip collar
            Cylinder("Cell_Rubber_Grip", cellGo.transform, Vector3.zero, Vector3.zero, new Vector3(0.28f, 0.12f, 0.28f), "Assets/Materials/Mat_Industrial_Rubber.mat", false);

            // Battery socket
            var sockGo = new GameObject("Battery_Socket");
            sockGo.transform.SetParent(t, false);
            sockGo.transform.localPosition = new Vector3(0.6f,1.2f,0f);
            var sockCol = sockGo.AddComponent<BoxCollider>();
            sockCol.size = new Vector3(0.3f,0.3f,0.3f); sockCol.isTrigger = true;

            var snapPt = new GameObject("Socket_SnapPoint");
            snapPt.transform.SetParent(sockGo.transform, false);

            // ── Battery Socket Multi-Material Dressing ────────────────────
            // 1. Clamping latches on socket aperture with chrome pivot pins
            Cube("Socket_Latch_Left",    sockGo.transform, new Vector3(-0.18f, 0f, 0.08f), new Vector3(0.04f, 0.24f, 0.12f), "Assets/Materials/Mat_Hazard_Yellow.mat", false);
            Cylinder("Socket_LatchPin_Left",  sockGo.transform, new Vector3(-0.18f, 0.10f, 0.08f), new Vector3(0, 0, 90f), new Vector3(0.025f, 0.035f, 0.025f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            Cube("Socket_Latch_Right",   sockGo.transform, new Vector3( 0.18f, 0f, 0.08f), new Vector3(0.04f, 0.24f, 0.12f), "Assets/Materials/Mat_Hazard_Yellow.mat", false);
            Cylinder("Socket_LatchPin_Right", sockGo.transform, new Vector3( 0.18f, 0.10f, 0.08f), new Vector3(0, 0, 90f), new Vector3(0.025f, 0.035f, 0.025f), "Assets/Materials/Mat_Chrome_PBR.mat", false);

            // 2. Dual brass contact terminals inside receptacle
            Cylinder("Socket_Brass_Contact_1", sockGo.transform, new Vector3( 0.04f, 0f, -0.06f), new Vector3(90f, 0, 0), new Vector3(0.03f, 0.04f, 0.03f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            Cylinder("Socket_Brass_Contact_2", sockGo.transform, new Vector3(-0.04f, 0f, -0.06f), new Vector3(90f, 0, 0), new Vector3(0.03f, 0.04f, 0.03f), "Assets/Materials/Mat_Brass_PBR.mat", false);

            // 3. LED charge indicator pips on socket housing
            for (int p = 0; p < 3; p++)
            {
                Cube($"Socket_ChargePip_{p}", sockGo.transform, new Vector3(0.14f, -0.08f + p * 0.08f, 0.06f), new Vector3(0.018f, 0.03f, 0.015f), "Assets/Materials/Mat_LED_Green.mat", false);
            }

            // 4. Thick flexible conduit connecting socket to generator
            Pipe("Socket_FlexConduit_1", t, new Vector3(0.6f, 1.05f, -0.06f), new Vector3(0.55f, 0.65f, -0.04f), 0.065f, "Assets/Materials/Mat_Industrial_Rubber.mat", false);
            Pipe("Socket_FlexConduit_2", t, new Vector3(0.55f, 0.65f, -0.04f), new Vector3(0.35f, 0.35f, 0.02f), 0.065f, "Assets/Materials/Mat_Industrial_Rubber.mat", false);
            Cylinder("Conduit_Collar_Socket",    t, new Vector3(0.6f, 1.05f, -0.06f), Vector3.zero, new Vector3(0.085f, 0.03f, 0.085f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            Cylinder("Conduit_Collar_Generator", t, new Vector3(0.35f, 0.35f, 0.02f),  Vector3.zero, new Vector3(0.085f, 0.03f, 0.085f), "Assets/Materials/Mat_Brass_PBR.mat", false);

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
            sockLt.intensity = 0.6f; sockLt.range = 1.5f;
            sockLt.shadows = LightShadows.Soft;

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

            // ── Crisis Gameplay: Blown Fuse Replacement ─────────────────────
            var fuseBox = new GameObject("Fuse_Box_Station");
            fuseBox.transform.SetParent(t, false);
            fuseBox.transform.localPosition = new Vector3(0.6f, 1.6f, -0.2f);
            Cube("Fuse_Box_Housing", fuseBox.transform, Vector3.zero, new Vector3(0.25f, 0.35f, 0.15f), "Assets/Materials/Mat_PowderCoat_Black.mat", false);
            Cube("Fuse_Box_Clips", fuseBox.transform, new Vector3(0f, 0f, 0.08f), new Vector3(0.08f, 0.22f, 0.04f), "Assets/Materials/Mat_Brass_PBR.mat", false);

            var fuseSnap = new GameObject("Fuse_SnapPoint");
            fuseSnap.transform.SetParent(fuseBox.transform, false);
            fuseSnap.transform.localPosition = new Vector3(0f, 0f, 0.1f);

            var charredMat = LoadMaterial("Assets/Materials/Mat_PowderCoat_Black.mat");
            var freshMat = LoadMaterial("Assets/Materials/Mat_Ceramic_Fuse.mat") ?? LoadMaterial("Assets/Materials/Mat_Chrome_PBR.mat");

            // 1. Blown Fuse (stuck in clips initially)
            var blownFuseGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_Fuse_Blown.obj", PrimitiveType.Cylinder,
                "Blown_Fuse_Item", fuseSnap.transform, Vector3.zero, Vector3.zero, new Vector3(0.06f, 0.16f, 0.06f),
                "Assets/Materials/Mat_PowderCoat_Black.mat", false);
            var blownCol = blownFuseGo.AddComponent<CapsuleCollider>();
            blownCol.height = 0.18f; blownCol.radius = 0.04f;
            var blownRb = blownFuseGo.AddComponent<Rigidbody>();
            blownRb.isKinematic = true;
            var blownItem = blownFuseGo.AddComponent<FuseItem>();
            blownItem.Setup(true, true, freshMat, charredMat);

            // 2. Fresh Ceramic Fuse (on the battery crate nearby)
            var freshFuseGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_Fuse.obj", PrimitiveType.Cylinder,
                "Fresh_Ceramic_Fuse_Item", t, new Vector3(1.5f, 0.65f, 1.2f), new Vector3(0f, 45f, 90f), new Vector3(0.06f, 0.16f, 0.06f),
                "Assets/Materials/Mat_Chrome_PBR.mat", false);
            var freshCol = freshFuseGo.AddComponent<CapsuleCollider>();
            freshCol.height = 0.18f; freshCol.radius = 0.04f;
            var freshRb = freshFuseGo.AddComponent<Rigidbody>();
            freshRb.isKinematic = true;
            var freshItem = freshFuseGo.AddComponent<FuseItem>();
            freshItem.Setup(false, false, freshMat, charredMat);

            // ── Crisis Gameplay: Pneumatic Latch Lever ──────────────────────
            var leverGo = new GameObject("Pneumatic_Latch_Lever");
            leverGo.transform.SetParent(sockGo.transform, false);
            leverGo.transform.localPosition = new Vector3(0.24f, 0f, 0.08f);
            Cube("Lever_Mount", leverGo.transform, Vector3.zero, new Vector3(0.05f, 0.1f, 0.05f), "Assets/Materials/Mat_Generator_Panel.mat", false);

            var leverPivot = new GameObject("Lever_Pivot");
            leverPivot.transform.SetParent(leverGo.transform, false);
            leverPivot.transform.localPosition = new Vector3(0f, 0.03f, 0f);
            Cube("Lever_Arm", leverPivot.transform, new Vector3(0f, 0.08f, 0f), new Vector3(0.02f, 0.16f, 0.02f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            Cylinder("Lever_Handle_Knob", leverPivot.transform, new Vector3(0f, 0.16f, 0f), Vector3.zero, new Vector3(0.045f, 0.04f, 0.045f), "Assets/Materials/Mat_Hazard_Yellow.mat", false);

            var leverCol = leverGo.AddComponent<BoxCollider>();
            leverCol.size = new Vector3(0.12f, 0.25f, 0.12f);
            leverCol.center = new Vector3(0f, 0.08f, 0f);

            var ventPS = MakeParticles(leverGo.transform, "Pneumatic_Vent_Sparks", Vector3.zero, new Color(0.8f, 0.9f, 1f), 0f);
            var vpm = ventPS.main; vpm.loop = false; vpm.playOnAwake = false;

            var latchComp = leverGo.AddComponent<PneumaticLatchLever>();
            latchComp.Setup(leverPivot.transform, ventPS);

            // ── Crisis Gameplay: Battery Locking Clamp ──────────────────────
            var clampGo = new GameObject("Battery_Lock_Clamp");
            clampGo.transform.SetParent(sockGo.transform, false);
            clampGo.transform.localPosition = new Vector3(0f, 0.16f, 0.08f);

            var clampPivot = new GameObject("Clamp_Pivot");
            clampPivot.transform.SetParent(clampGo.transform, false);
            clampPivot.transform.localPosition = Vector3.zero;

            Cube("Clamp_Bar", clampPivot.transform, new Vector3(0f, 0f, 0.06f), new Vector3(0.36f, 0.035f, 0.04f), "Assets/Materials/Mat_Hazard_Yellow.mat", false);
            Cube("Clamp_Handle", clampPivot.transform, new Vector3(0.18f, 0f, 0.10f), new Vector3(0.04f, 0.04f, 0.10f), "Assets/Materials/Mat_Chrome_PBR.mat", false);

            var clampCol = clampGo.AddComponent<BoxCollider>();
            clampCol.size = new Vector3(0.4f, 0.1f, 0.2f);
            clampCol.center = new Vector3(0f, 0f, 0.06f);

            var clampComp = clampGo.AddComponent<BatteryClamp>();
            clampComp.Setup(clampPivot.transform);

            // ── Crisis Gameplay: Generator Exhaust Smoke ────────────────────
            var exhaustSmoke = MakeParticles(t, "Generator_Exhaust_Smoke",
                new Vector3(0f, 2.2f, 0f), new Color(0.25f, 0.25f, 0.28f, 0.7f), 0f);
            var esMain = exhaustSmoke.main;
            esMain.loop = true; esMain.playOnAwake = false;
            esMain.startSize = 0.4f; esMain.startLifetime = 2.5f; esMain.startSpeed = 1.2f;
            var esShape = exhaustSmoke.shape;
            esShape.shapeType = ParticleSystemShapeType.Cone;
            esShape.angle = 15f;

            // ── Crisis Gameplay: Heavy High-Voltage Knife Switch ────────────
            var switchGo = new GameObject("Heavy_Knife_Switch");
            switchGo.transform.SetParent(t, false);
            switchGo.transform.localPosition = new Vector3(-0.6f, 1.25f, 0f);

            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_KnifeSwitch.obj", PrimitiveType.Cube,
                "KnifeSwitch_Mesh", switchGo.transform, Vector3.zero, Vector3.zero, new Vector3(0.3f, 0.35f, 0.2f),
                "Assets/Materials/Mat_Generator_Panel.mat", false);

            var bladePivot = new GameObject("Blade_Pivot");
            bladePivot.transform.SetParent(switchGo.transform, false);
            bladePivot.transform.localPosition = new Vector3(0f, -0.05f, 0.06f);

            Cube("Switch_Blade_L", bladePivot.transform, new Vector3(-0.06f, 0.1f, 0f), new Vector3(0.015f, 0.20f, 0.02f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            Cube("Switch_Blade_R", bladePivot.transform, new Vector3( 0.06f, 0.1f, 0f), new Vector3(0.015f, 0.20f, 0.02f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            Cylinder("Switch_Crossbar", bladePivot.transform, new Vector3(0f, 0.19f, 0f), new Vector3(0, 0, 90f), new Vector3(0.03f, 0.16f, 0.03f), "Assets/Materials/Mat_PowderCoat_Black.mat", false);
            Cylinder("Switch_Handle_Red", bladePivot.transform, new Vector3(0f, 0.25f, 0f), Vector3.zero, new Vector3(0.04f, 0.10f, 0.04f), "Assets/Materials/Mat_LED_Red.mat", false);

            var switchCol = switchGo.AddComponent<BoxCollider>();
            switchCol.size = new Vector3(0.35f, 0.45f, 0.25f);
            switchCol.center = new Vector3(0f, 0.08f, 0.08f);

            var arcSparks = MakeParticles(switchGo.transform, "KnifeSwitch_ArcSparks", new Vector3(0f, 0.08f, 0.08f), new Color(0.4f, 0.8f, 1f), 0f);
            var asm = arcSparks.main; asm.loop = false; asm.playOnAwake = false;

            var arcFlashLt = AddPointLight(switchGo.transform, new Vector3(0f, 0.12f, 0.12f), new Color(0.4f, 0.8f, 1f), 0f, 4f, "Arc_Flash_Light");

            var knifeSwitchComp = switchGo.AddComponent<KnifeSwitch>();
            knifeSwitchComp.Setup(bladePivot.transform, ps2, arcSparks, arcFlashLt, exhaustSmoke);

            // Wire up Auxiliary Generator Kinetics
            var genKinetics = genGo.AddComponent<AuxiliaryGeneratorKinetics>();
            var genAudioSrc = MakeAudioSource(genGo, null, true);
            genKinetics.Setup(flywheelRot, fanRot, genVib, exhaustSmoke, manifoldMr, manifoldLt, vmComp, opComp, genAudioSrc);

            // Link all crisis components to PowerSocket
            ps2.LinkCrisisMechanisms(blownItem, fuseSnap.transform, latchComp, clampComp, knifeSwitchComp);
        }

        // ═══════════════════════════════════════════════════════════════
        //  6. ROOM 3 — CRYO-COOLING LAB (North Wing)
        // ═══════════════════════════════════════════════════════════════
        static void CreateCoolingArray(Transform root)
        {
            var grp = new GameObject("Zone_C_CoolingArray");
            grp.transform.SetParent(root, false);
            grp.transform.position = Vector3.zero;
            var t = grp.transform;

            var laserBeamMat = LoadMaterial("Assets/Materials/Mat_Laser_Beam.mat");
            var ledRed       = LoadMaterial("Assets/Materials/Mat_LED_Red.mat");
            var ledGreen     = LoadMaterial("Assets/Materials/Mat_LED_Green.mat");
            var mirrorMat    = LoadMaterial("Assets/Materials/Mat_Optical_Mirror.mat");

            // ── Laser Emitter at world (-5.5, 1.2, 2.5) ──────────────
            var emGo = new GameObject("Laser_Emitter_Unit");
            emGo.transform.SetParent(t, false);
            emGo.transform.position    = new Vector3(-5.5f, 1.2f, 2.5f);
            emGo.transform.eulerAngles = Vector3.zero; // fires +Z

            var emModel = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_LaserEmitter.obj", PrimitiveType.Cylinder,
                "Emitter_Mesh", emGo.transform,
                Vector3.zero, Vector3.zero, Vector3.one, null, false);
            foreach (var mr in emModel.GetComponentsInChildren<MeshRenderer>(true))
                mr.gameObject.layer = 2; // Ignore Raycast
            emModel.layer = 2;

            var emCol = emGo.AddComponent<BoxCollider>();
            emCol.size   = new Vector3(0.52f,0.64f,1.07f);
            emCol.center = Vector3.zero;

            var nozzleLtGo = new GameObject("Nozzle_Light");
            nozzleLtGo.transform.SetParent(emGo.transform, false);
            nozzleLtGo.transform.localPosition = new Vector3(0,0,0.65f);
            var nozzleLt = nozzleLtGo.AddComponent<Light>();
            nozzleLt.type = LightType.Point; nozzleLt.color = new Color(0,1f,0.5f);
            nozzleLt.intensity = 0f; nozzleLt.range = 3f;
            nozzleLt.shadows = LightShadows.Soft;

            var emSparks = MakeParticles(emGo.transform, "Emitter_HitSparks",
                                          new Vector3(0,0,0.65f), new Color(0,1f,0.3f), 0f);
            var esMain = emSparks.main; esMain.loop = false; esMain.playOnAwake = false;

            var emSrc = MakeAudioSource(emGo, LoadAudioClip("Assets/Audio/Laser_Hum.wav"), true);

            // ── Laser Emitter Multi-Material Dressing (PBR Precision Optics) ──
            // 1. Brass micrometer elevation and azimuth screws
            var emScrewTop = Cylinder("Emitter_MicrometerScrew_Top", emGo.transform, new Vector3(0f, 0.36f, -0.15f), Vector3.zero, new Vector3(0.06f, 0.08f, 0.06f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            emScrewTop.layer = 2;
            var emScrewSide = Cylinder("Emitter_MicrometerScrew_Side", emGo.transform, new Vector3(0.28f, 0f, -0.15f), new Vector3(0f, 0f, 90f), new Vector3(0.06f, 0.08f, 0.06f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            emScrewSide.layer = 2;

            // 2. Polished Chrome aperture rim and focus collar rings
            var emApRing = Cylinder("Emitter_Chrome_ApertureRing", emGo.transform, new Vector3(0f, 0f, 0.52f), new Vector3(90f, 0f, 0f), new Vector3(0.26f, 0.03f, 0.26f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            emApRing.layer = 2;
            var emFocusCollar = Cylinder("Emitter_Chrome_FocusCollar", emGo.transform, new Vector3(0f, 0f, 0.35f), new Vector3(90f, 0f, 0f), new Vector3(0.28f, 0.04f, 0.28f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            emFocusCollar.layer = 2;

            // 3. Angle indicator gauge dial with chrome bezel
            var emDial = Cylinder("Emitter_Angle_GaugeDial", emGo.transform, new Vector3(-0.27f, 0.08f, 0.05f), new Vector3(0f, 0f, 90f), new Vector3(0.14f, 0.02f, 0.14f), "Assets/Materials/Mat_GaugeDial_PBR.mat", false);
            emDial.layer = 2;
            var emDialBezel = Cylinder("Emitter_Dial_Bezel", emGo.transform, new Vector3(-0.26f, 0.08f, 0.05f), new Vector3(0f, 0f, 90f), new Vector3(0.16f, 0.015f, 0.16f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            emDialBezel.layer = 2;

            // 4. Industrial rubber vibration dampening feet
            Vector3[] emFootOffsets = {
                new Vector3(-0.22f, -0.32f, -0.35f),
                new Vector3( 0.22f, -0.32f, -0.35f),
                new Vector3(-0.22f, -0.32f,  0.35f),
                new Vector3( 0.22f, -0.32f,  0.35f)
            };
            for (int f = 0; f < emFootOffsets.Length; f++)
            {
                var foot = Cylinder($"Emitter_RubberFoot_{f + 1}", emGo.transform, emFootOffsets[f], Vector3.zero, new Vector3(0.08f, 0.04f, 0.08f), "Assets/Materials/Mat_Industrial_Rubber.mat", false);
                foot.layer = 2;
            }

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

            var exLensCol = exGo.AddComponent<BoxCollider>();
            exLensCol.size   = new Vector3(0.8f,0.4f,0.8f);
            exLensCol.center = new Vector3(0f,1.2f,0f);

            var exIntCol = exGo.AddComponent<BoxCollider>();
            exIntCol.size   = new Vector3(1.0f,1.0f,0.5f);
            exIntCol.center = new Vector3(0f,1.2f,0f);

            var coolSteamPS = MakeParticles(exGo.transform, "Coolant_SteamVfx",
                                             new Vector3(0,1.2f,0.3f),
                                             new Color(0.5f,0.8f,1f,0.8f), 0f);
            var csm = coolSteamPS.main; csm.loop = false; csm.playOnAwake = false;

            // ── Crisis Freezing Fog & Cryo Flash VFX ─────────────────────────
            var freezeFogPS = MakeParticles(exGo.transform, "Coolant_FreezingFog_VFX",
                new Vector3(0, 0.1f, 0f), new Color(0.7f, 0.9f, 1f, 0.6f), 0f);
            var ffm = freezeFogPS.main; ffm.loop = false; ffm.playOnAwake = false;
            ffm.startSize = 0.8f; ffm.startLifetime = 3.5f; ffm.startSpeed = 0.8f;
            var ffShape = freezeFogPS.shape; ffShape.shapeType = ParticleSystemShapeType.Box; ffShape.scale = new Vector3(3f, 0.1f, 3f);

            var cryoFlashLt = AddPointLight(exGo.transform, new Vector3(0, 1.2f, 0.5f), new Color(0.2f, 0.9f, 1.0f), 0f, 6.0f, "Cryo_IceFlash_Light");

            var sensorLtGo = new GameObject("Sensor_Glow_Light");
            sensorLtGo.transform.SetParent(exGo.transform, false);
            sensorLtGo.transform.localPosition = new Vector3(0,1.2f,0.3f);
            var sensorLt = sensorLtGo.AddComponent<Light>();
            sensorLt.type = LightType.Point; sensorLt.color = Color.cyan;
            sensorLt.intensity = 0f; sensorLt.range = 2.5f;
            sensorLt.shadows = LightShadows.Soft;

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
                ledRed, ledGreen, sensorLt, coolSteamPS, exSrc, freezeFogPS, cryoFlashLt);

            // ── Crisis Gameplay: Ruptured Steam Pipe Hazard & Shutoff Valve ───
            var steamHazardGo = new GameObject("Ruptured_Steam_Pipe_Hazard");
            steamHazardGo.transform.SetParent(t, false);
            steamHazardGo.transform.position = new Vector3(-2.5f, 1.4f, 4.5f);

            // Ruptured pipe manifold
            Pipe("Ruptured_Steam_Manifold", steamHazardGo.transform, new Vector3(-0.6f, 0f, 0f), new Vector3(0.6f, 0f, 0f), 0.12f, "Assets/Materials/Mat_Industrial_Rubber.mat", false);
            Cylinder("Steam_Fracture_Flange", steamHazardGo.transform, Vector3.zero, new Vector3(0, 0, 90f), new Vector3(0.18f, 0.06f, 0.18f), "Assets/Materials/Mat_Brass_PBR.mat", false);

            // Scalding steam jet particle system
            var steamJetPS = MakeParticles(steamHazardGo.transform, "Steam_Jet_Particles",
                new Vector3(0f, 0f, 0.05f), new Color(0.95f, 0.95f, 0.98f, 0.8f), 0f);
            var sjm = steamJetPS.main; sjm.loop = true; sjm.playOnAwake = true;
            sjm.startSize = 0.5f; sjm.startSpeed = 3.5f; sjm.startLifetime = 1.2f;
            var sjShape = steamJetPS.shape; sjShape.shapeType = ParticleSystemShapeType.Cone; sjShape.angle = 20f;
            steamJetPS.transform.localEulerAngles = new Vector3(0f, 180f, 0f);

            var hazardCol = steamHazardGo.AddComponent<BoxCollider>();
            hazardCol.size = new Vector3(1.2f, 1.2f, 2.0f);
            hazardCol.center = new Vector3(0f, 0f, -0.8f);
            hazardCol.isTrigger = true;

            var steamLt = AddPointLight(steamHazardGo.transform, new Vector3(0f, 0f, -0.4f), new Color(1f, 0.5f, 0.1f), 1.5f, 3.5f, "Steam_Hazard_Light");

            // Red Handwheel Valve (3 rotations required to shut off)
            var valveGo = new GameObject("Steam_Shutoff_Valve");
            valveGo.transform.SetParent(steamHazardGo.transform, false);
            valveGo.transform.localPosition = new Vector3(0.35f, 0f, 0f);

            Cylinder("Valve_Stem", valveGo.transform, Vector3.zero, new Vector3(0, 0, 90f), new Vector3(0.04f, 0.15f, 0.04f), "Assets/Materials/Mat_Brass_PBR.mat", false);

            var wheelPivot = new GameObject("Wheel_Pivot");
            wheelPivot.transform.SetParent(valveGo.transform, false);
            wheelPivot.transform.localPosition = new Vector3(0.12f, 0f, 0f);
            wheelPivot.transform.localEulerAngles = new Vector3(0f, 90f, 0f);

            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_SteamValve.obj", PrimitiveType.Cylinder,
                "Valve_Wheel_Model", wheelPivot.transform, Vector3.zero, Vector3.zero, new Vector3(0.28f, 0.04f, 0.28f),
                "Assets/Materials/Mat_LED_Red.mat", false);

            var valveCol = valveGo.AddComponent<SphereCollider>();
            valveCol.radius = 0.28f;
            valveCol.center = new Vector3(0.12f, 0f, 0f);

            var steamValve = valveGo.AddComponent<SteamLeakValve>();
            steamValve.Setup(wheelPivot.transform, steamJetPS, hazardCol, steamLt);

            // ── Heavy Industrial Cryogenic Cooling Compressor ──────────
            CreateIndustrialCryoCompressor(t);
        }

        static void BuildReflector(Transform parent, string goName,
                                   Vector3 worldPos, float startYaw,
                                   Material mirrorMat)
        {
            var pedGo = new GameObject(goName);
            pedGo.transform.SetParent(parent, false);
            pedGo.transform.position    = worldPos;
            pedGo.transform.eulerAngles = Vector3.zero;

            var pedModel = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_LaserReflector.obj", PrimitiveType.Cylinder,
                "Pedestal_Mesh", pedGo.transform,
                Vector3.zero, Vector3.zero,
                new Vector3(0.76f,0.95f,0.06f), null, false);

            var intCol = pedGo.AddComponent<BoxCollider>();
            intCol.size   = new Vector3(0.75f, 0.95f, 0.75f);
            intCol.center = new Vector3(0f, 0.475f, 0f);

            var mirrorHead = new GameObject("Mirror_Head");
            mirrorHead.transform.SetParent(pedGo.transform, false);
            mirrorHead.transform.localPosition    = new Vector3(0f,1.2f,0f);
            mirrorHead.transform.localEulerAngles = new Vector3(0f, startYaw, 0f);

            var surfGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            surfGo.name = "Mirror_Surface";
            Object.DestroyImmediate(surfGo.GetComponent<BoxCollider>());
            surfGo.transform.SetParent(mirrorHead.transform, false);
            surfGo.transform.localPosition    = Vector3.zero;
            surfGo.transform.localEulerAngles = Vector3.zero;
            surfGo.transform.localScale       = new Vector3(0.8f,0.8f,0.05f);
            if (mirrorMat) surfGo.GetComponent<MeshRenderer>().sharedMaterial = mirrorMat;

            // Polished chrome mirror frame bezel and micrometer adjustment knob
            var frameGo = Cube("Mirror_Chrome_Frame", mirrorHead.transform, new Vector3(0f, 0f, -0.015f), new Vector3(0.86f, 0.86f, 0.03f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            frameGo.layer = 2; // Ignore Raycast
            var knobGo = Cylinder("Reflector_Adjustment_Knob", pedGo.transform, new Vector3(0f, 0.95f, -0.2f), new Vector3(90f, 0f, 0f), new Vector3(0.08f, 0.05f, 0.08f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            knobGo.layer = 2; // Ignore Raycast

            // ── Optical Reflector Multi-Material Dressing (PBR Precision Kinematic Mount) ──
            // 1. Brass micrometer elevation screw on gimbal and yaw thumb screw on pedestal
            var refScrewPitch = Cylinder("Reflector_Brass_Screw_Pitch", mirrorHead.transform, new Vector3(0.44f, 0f, -0.02f), new Vector3(0f, 0f, 90f), new Vector3(0.045f, 0.06f, 0.045f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            refScrewPitch.layer = 2;
            var refScrewYaw = Cylinder("Reflector_Brass_Screw_Yaw", pedGo.transform, new Vector3(0f, 1.05f, 0.24f), new Vector3(90f, 0f, 0f), new Vector3(0.045f, 0.05f, 0.045f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            refScrewYaw.layer = 2;

            // 2. Polished Chrome aperture gimbal ring and retaining rim
            var refGimbalRing = Cylinder("Reflector_Chrome_GimbalRing", mirrorHead.transform, new Vector3(0f, 0f, -0.015f), new Vector3(90f, 0f, 0f), new Vector3(0.92f, 0.02f, 0.92f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            refGimbalRing.layer = 2;

            // 3. Radial angle indicator dial on pedestal collar with chrome rim
            var refAngleDial = Cylinder("Reflector_Angle_Dial", pedGo.transform, new Vector3(0f, 0.96f, 0f), Vector3.zero, new Vector3(0.48f, 0.02f, 0.48f), "Assets/Materials/Mat_GaugeDial_PBR.mat", false);
            refAngleDial.layer = 2;
            var refDialRim = Cylinder("Reflector_Angle_Dial_Rim", pedGo.transform, new Vector3(0f, 0.955f, 0f), Vector3.zero, new Vector3(0.52f, 0.025f, 0.52f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            refDialRim.layer = 2;

            // 4. Heavy industrial rubber vibration isolation feet at 4 base corners
            Vector3[] pedFootOffsets = {
                new Vector3(-0.35f, 0.025f, -0.35f),
                new Vector3( 0.35f, 0.025f, -0.35f),
                new Vector3(-0.35f, 0.025f,  0.35f),
                new Vector3( 0.35f, 0.025f,  0.35f)
            };
            for (int f = 0; f < pedFootOffsets.Length; f++)
            {
                var foot = Cylinder($"Reflector_RubberFoot_{f + 1}", pedGo.transform, pedFootOffsets[f], Vector3.zero, new Vector3(0.12f, 0.05f, 0.12f), "Assets/Materials/Mat_Industrial_Rubber.mat", false);
                foot.layer = 2;
            }

            var mbc = surfGo.AddComponent<BoxCollider>();
            mbc.size   = Vector3.one;
            mbc.center = Vector3.zero;

            var reflector = pedGo.AddComponent<LaserReflector>();
            reflector.SetupHead(mirrorHead.transform, 45f);
        }

        // ═══════════════════════════════════════════════════════════════
        //  7. ROOM 1 — SECURITY COMMAND HUB (East Wing, world 6.2, 0, -2.5)
        // ═══════════════════════════════════════════════════════════════
        static void CreateSecurityStation(Transform root)
        {
            var grp = new GameObject("Zone_D_SecurityTerminal");
            grp.transform.SetParent(root, false);
            grp.transform.localPosition    = new Vector3(6.2f,0f,-2.5f);
            grp.transform.localEulerAngles = new Vector3(0f,-90f,0f);
            var t = grp.transform;

            // Research Desk
            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_ResearchDesk.obj", PrimitiveType.Cube,
                "Research_Desk", t, Vector3.zero, Vector3.zero, Vector3.one,
                "Assets/Materials/Mat_Weathered_Machinery.mat", true);

            // Security Terminal
            var termGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_SecurityTerminal.obj", PrimitiveType.Cube,
                "Mainframe_Terminal", t,
                new Vector3(0f,1.0f,0.05f), Vector3.zero,
                Vector3.one,
                "Assets/Materials/Mat_PowderCoat_Black.mat", true);

            var crtMat = LoadMaterial("Assets/Materials/Mat_CRT_Display.mat") ?? LoadMaterial("Assets/Materials/Mat_Computer_Screen.mat");

            // Assign CRT display shader material to TerminalScreen submesh
            var screenTr = termGo.transform.Find("TerminalScreen");
            if (screenTr != null)
            {
                var smr = screenTr.GetComponent<MeshRenderer>();
                if (smr != null && crtMat != null) smr.sharedMaterial = crtMat;
            }

            var screenQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            screenQuad.name = "Terminal_Screen_Overlay";
            Object.DestroyImmediate(screenQuad.GetComponent<Collider>());
            screenQuad.transform.SetParent(termGo.transform, false);
            screenQuad.transform.localPosition    = new Vector3(0f,0.45f,-0.21f);
            screenQuad.transform.localEulerAngles = new Vector3(-12.5f,0f,0f);
            screenQuad.transform.localScale       = new Vector3(0.68f,0.40f,1f);
            if (crtMat != null) screenQuad.GetComponent<MeshRenderer>().sharedMaterial = crtMat;

            var textGo = new GameObject("Terminal_Screen_Text");
            textGo.transform.SetParent(screenQuad.transform, false);
            textGo.transform.localPosition    = new Vector3(0f,0.02f,-0.015f);
            textGo.transform.localEulerAngles = new Vector3(0f,180f,0f);
            textGo.transform.localScale       = new Vector3(0.016f,0.016f,0.016f);
            var tm = textGo.AddComponent<TextMesh>();
            tm.text      = "SECTOR 7 MAINFRAME OS v4.2.1\n" +
                           ">> REAL-TIME TELEMETRY <<\n" +
                           "[Z-A] CRYO LAB .... [ 94.2K ] NOMINAL\n" +
                           "[Z-B] POWER ....... [ 480V  ] FUSE OK\n" +
                           "[Z-C] COOLANT ..... [ 85PSI ] ISOLATED\n" +
                           "[Z-D] SECURITY .... [LOCKED ] PIN REQ\n" +
                           "[Z-E] EVAC CHAMBER  [ 0 PSI ] READY\n" +
                           "OVERRIDE CODE: [ 7429 ]_ █";
            tm.fontSize  = 22;
            tm.color     = new Color(0.2f, 1.0f, 0.45f);
            tm.anchor    = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;

            var termSrc = MakeAudioSource(termGo, LoadAudioClip("Assets/Audio/Key_Click.wav"));
            var offMat     = LoadMaterial("Assets/Materials/Mat_Computer_Screen.mat");
            var lockedMat  = LoadMaterial("Assets/Materials/Mat_Computer_Screen.mat");
            var successMat = LoadMaterial("Assets/Materials/Mat_LED_Green.mat");

            // Retro-Futuristic Sector 7 OS v4.2.1 Interactive Terminal Controller
            var osController = termGo.AddComponent<TerminalOSController>();
            osController.Setup(tm, screenQuad.GetComponent<MeshRenderer>(), crtMat);

            var secTerm = termGo.AddComponent<SecurityTerminal>();
            secTerm.SetupReferences(
                tm,
                screenQuad.GetComponent<MeshRenderer>(),
                offMat, lockedMat, successMat, termSrc, osController);

            SetFieldSafe(termSrc, "clip2", LoadAudioClip("Assets/Audio/Access_Granted.wav"));
            SetFieldSafe(termSrc, "clip3", LoadAudioClip("Assets/Audio/Access_Denied.wav"));

            // ── Security Workstation Accessories & Conduit Routing ──
            // Illuminated keycard intake slot with precision brass guide rollers
            Cube("Keycard_Intake_Housing", t, new Vector3(0.46f, 1.06f, 0.05f),   new Vector3(0.16f, 0.10f, 0.22f), "Assets/Materials/Mat_Generator_Panel.mat", false);
            Cube("Keycard_Intake_Bezel",   t, new Vector3(0.46f, 1.06f, -0.058f), new Vector3(0.14f, 0.06f, 0.015f), "Assets/Materials/Mat_PowderCoat_Black.mat", false);
            Cube("Keycard_Intake_Aperture",t, new Vector3(0.46f, 1.06f, -0.065f), new Vector3(0.10f, 0.012f, 0.008f), "Assets/Materials/Mat_LED_Green.mat", false);
            Cylinder("Keycard_GuideRoller_Top",    t, new Vector3(0.46f, 1.078f, -0.055f), new Vector3(0, 0, 90f), new Vector3(0.015f, 0.045f, 0.015f), "Assets/Materials/Mat_Brass_PBR.mat", false);
            Cylinder("Keycard_GuideRoller_Bottom", t, new Vector3(0.46f, 1.042f, -0.055f), new Vector3(0, 0, 90f), new Vector3(0.015f, 0.045f, 0.015f), "Assets/Materials/Mat_Brass_PBR.mat", false);

            // 4. Armored floor conduit with polished chrome clamp collars
            Cube("Workstation_Conduit_FloorFlange", t, new Vector3(-0.30f, 0.02f, 0.35f), new Vector3(0.18f, 0.04f, 0.18f), "Assets/Materials/Mat_PowderCoat_Black.mat", false);
            Pipe("Workstation_Armored_Conduit_V",    t, new Vector3(-0.30f, 0.04f, 0.35f), new Vector3(-0.30f, 0.70f, 0.25f), 0.065f, "Assets/Materials/Mat_Industrial_Rubber.mat", false);
            Pipe("Workstation_Armored_Conduit_Bend", t, new Vector3(-0.30f, 0.70f, 0.25f), new Vector3(-0.15f, 0.98f, 0.15f), 0.065f, "Assets/Materials/Mat_Industrial_Rubber.mat", false);
            Cylinder("Workstation_Conduit_Clamp_1",  t, new Vector3(-0.30f, 0.35f, 0.30f), Vector3.zero, new Vector3(0.085f, 0.025f, 0.085f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            Cylinder("Workstation_Conduit_Clamp_2",  t, new Vector3(-0.30f, 0.65f, 0.26f), Vector3.zero, new Vector3(0.085f, 0.025f, 0.085f), "Assets/Materials/Mat_Chrome_PBR.mat", false);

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

            // AudioLog on desk (contains emergency override passcode 7429)
            var alGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_AudioLog.obj", PrimitiveType.Cube,
                "AudioLog_Device", t,
                new Vector3(-0.4f,1.02f,-0.6f), Vector3.zero,
                new Vector3(0.12f,0.06f,0.08f),
                null, false);
            var alCol = alGo.AddComponent<BoxCollider>();
            alCol.size = new Vector3(0.25f,0.15f,0.2f);
            alGo.AddComponent<AudioLogPlayer>();

            // ── Crisis Gameplay: 3D Tactile Keypad Console ──────────────────
            var keypadGo = new GameObject("Tactile_3D_Keypad_Console");
            keypadGo.transform.SetParent(t, false);
            keypadGo.transform.localPosition = new Vector3(0.22f, 1.05f, -0.22f);

            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_KeypadConsole.obj", PrimitiveType.Cube,
                "Keypad_Housing", keypadGo.transform, Vector3.zero, Vector3.zero, new Vector3(0.24f, 0.08f, 0.22f),
                "Assets/Materials/Mat_PowderCoat_Black.mat", false);

            var readoutGo = new GameObject("Keypad_LED_Readout");
            readoutGo.transform.SetParent(keypadGo.transform, false);
            readoutGo.transform.localPosition = new Vector3(0f, 0.06f, 0.07f);
            readoutGo.transform.localEulerAngles = new Vector3(45f, 0f, 0f);
            readoutGo.transform.localScale = Vector3.one * 0.02f;
            var readoutTm = readoutGo.AddComponent<TextMesh>();
            readoutTm.text = "[ _ _ _ _ ]";
            readoutTm.fontSize = 24;
            readoutTm.color = Color.green;
            readoutTm.anchor = TextAnchor.MiddleCenter;

            var keypadLed = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            keypadLed.name = "Keypad_Status_LED";
            Object.DestroyImmediate(keypadLed.GetComponent<Collider>());
            keypadLed.transform.SetParent(keypadGo.transform, false);
            keypadLed.transform.localPosition = new Vector3(0.09f, 0.06f, 0.07f);
            keypadLed.transform.localScale = Vector3.one * 0.025f;
            var ledMatGreen = LoadMaterial("Assets/Materials/Mat_LED_Green.mat");
            var ledMatRed = LoadMaterial("Assets/Materials/Mat_LED_Red.mat");
            var ledMatAmber = LoadMaterial("Assets/Materials/Mat_Hazard_Yellow.mat");
            if (ledMatAmber) keypadLed.GetComponent<MeshRenderer>().sharedMaterial = ledMatAmber;

            var keypadCol = keypadGo.AddComponent<BoxCollider>();
            keypadCol.size = new Vector3(0.25f, 0.12f, 0.24f);

            var keypadComp = keypadGo.AddComponent<SecurityKeypadConsole>();
            keypadComp.Setup(readoutTm, keypadLed.GetComponent<MeshRenderer>(), ledMatAmber, ledMatGreen, ledMatRed);

            // ── Crisis Gameplay: Motorized Keycard Slot ─────────────────────
            var slotGo = new GameObject("Motorized_Keycard_Slot");
            slotGo.transform.SetParent(t, false);
            slotGo.transform.localPosition = new Vector3(0.46f, 1.06f, -0.06f);

            var internalCard = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_Keycard.obj", PrimitiveType.Cube,
                "Internal_Slotted_Card", slotGo.transform, Vector3.zero, Vector3.zero, new Vector3(0.12f, 0.015f, 0.075f),
                "Assets/Materials/Mat_Keycard.mat", false);

            var slotCol = slotGo.AddComponent<BoxCollider>();
            slotCol.size = new Vector3(0.18f, 0.12f, 0.18f);

            var slotLed = Cylinder("Slot_Status_LED", slotGo.transform, new Vector3(0.06f, 0.04f, 0f), Vector3.zero, new Vector3(0.015f, 0.015f, 0.015f), "Assets/Materials/Mat_Hazard_Yellow.mat", false);
            var slotLt = AddPointLight(slotGo.transform, new Vector3(0f, 0.05f, 0f), new Color(1f, 0.6f, 0.1f), 0.6f, 1.2f, "Slot_Light");

            var motorizedComp = slotGo.AddComponent<MotorizedKeycardSlot>();
            motorizedComp.Setup(internalCard.transform, slotLed.GetComponent<MeshRenderer>(), ledMatAmber, ledMatGreen, slotLt);

            // ── Crisis Gameplay: Biometric Thumbprint Scanner ───────────────
            var scannerGo = new GameObject("Optical_Thumbprint_Scanner");
            scannerGo.transform.SetParent(t, false);
            scannerGo.transform.localPosition = new Vector3(-0.35f, 1.03f, -0.15f);

            Cube("Scanner_Housing", scannerGo.transform, Vector3.zero, new Vector3(0.14f, 0.04f, 0.16f), "Assets/Materials/Mat_PowderCoat_Black.mat", false);

            var glassPad = Cube("Scanner_Glass_Pad", scannerGo.transform, new Vector3(0f, 0.022f, 0f), new Vector3(0.09f, 0.005f, 0.11f), "Assets/Materials/Mat_Computer_Screen.mat", false);

            var scanLine = Cube("Scanner_Laser_Bar", glassPad.transform, new Vector3(0f, 0.01f, 0f), new Vector3(0.085f, 0.004f, 0.01f), "Assets/Materials/Mat_Laser_Beam.mat", false);

            var scanLt = AddPointLight(scannerGo.transform, new Vector3(0f, 0.06f, 0f), Color.cyan, 0.8f, 1.5f, "Scanner_Glow_Light");

            var scanCol = scannerGo.AddComponent<BoxCollider>();
            scanCol.size = new Vector3(0.16f, 0.08f, 0.18f);

            var thumbComp = scannerGo.AddComponent<ThumbprintScanner>();
            thumbComp.Setup(scanLine.transform, glassPad.GetComponent<MeshRenderer>(), scanLt,
                LoadMaterial("Assets/Materials/Mat_Computer_Screen.mat"),
                LoadMaterial("Assets/Materials/Mat_Laser_Beam.mat"),
                ledMatGreen,
                null,
                keypadComp,
                motorizedComp);

            secTerm.LinkTactilePeripherals(keypadComp, motorizedComp, thumbComp);

            // Workstation accessories (datapad, clipboard, tools, PC tower, task lamp)
            CreateWorkstationAccessories(t);

            // Wall-mounted Security Status Monitors Array in Room 1
            CreateSecurityStatusMonitors(root);
        }

        static void CreateSecurityStatusMonitors(Transform root)
        {
            var monGrp = new GameObject("Room1_Security_Monitors");
            monGrp.transform.SetParent(root, false);
            monGrp.transform.localPosition = new Vector3(8.4f, 2.4f, -4.5f);
            monGrp.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
            var t = monGrp.transform;

            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";
            var screenMat = "Assets/Materials/Mat_Computer_Screen.mat";

            // Monitor mount frame
            Cube("Monitor_Frame_Backplate", t, Vector3.zero, new Vector3(3.2f, 1.2f, 0.08f), wallMat, false);

            // 3 Status Screens
            for (int i = -1; i <= 1; i++)
            {
                var s = Cube("Status_Monitor_" + (i + 1), t, new Vector3(i * 1.0f, 0f, -0.06f), new Vector3(0.85f, 0.55f, 0.04f), wallMat, false);
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "Screen_Display_" + (i + 1);
                Object.DestroyImmediate(q.GetComponent<Collider>());
                q.transform.SetParent(s.transform, false);
                q.transform.localPosition = new Vector3(0f, 0f, -0.52f);
                q.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
                q.transform.localScale = Vector3.one;
                var sm = LoadMaterial(screenMat);
                if (sm) q.GetComponent<MeshRenderer>().sharedMaterial = sm;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  8. ROOM 5 — DECOMPRESSION CHAMBER (Zone E, world 0,0,-12.5)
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

            // West wall split around Emergency Hatch opening: 1.4m wide × 2.2m tall at z=-1.2 local
            Cube("Chamber_Wall_West_Top",   t, new Vector3(-3.75f,3.35f,0),    new Vector3(0.5f,1.3f,7f),  wallMat);
            Cube("Chamber_Wall_West_North", t, new Vector3(-3.75f,1.1f,1.75f), new Vector3(0.5f,2.2f,3.5f), wallMat);
            Cube("Chamber_Wall_West_South", t, new Vector3(-3.75f,1.1f,-2.85f),new Vector3(0.5f,2.2f,1.3f), wallMat);

            var hazardMat = "Assets/Materials/Mat_Hazard_Yellow.mat";
            Cube("Hatch_Demarcation_South",    t, new Vector3(-3.48f, 1.1f, -2.18f), new Vector3(0.06f, 2.2f, 0.12f), hazardMat, false);
            Cube("Hatch_Demarcation_North",    t, new Vector3(-3.48f, 1.1f, -0.05f), new Vector3(0.06f, 2.2f, 0.12f), hazardMat, false);
            Cube("Hatch_Demarcation_Top",      t, new Vector3(-3.48f, 2.22f, -1.12f), new Vector3(0.06f, 0.12f, 2.25f), hazardMat, false);
            Cube("Hatch_Demarcation_Floor",    t, new Vector3(-3.3f,  0.01f, -1.12f), new Vector3(0.4f,  0.02f, 2.25f), hazardMat, false);
            Cube("Hatch_Frame_Casing_South",   t, new Vector3(-3.51f, 1.1f, -2.25f), new Vector3(0.12f, 2.3f, 0.1f),  wallMat,   false);
            Cube("Hatch_Frame_Casing_North",   t, new Vector3(-3.51f, 1.1f,  0.02f), new Vector3(0.12f, 2.3f, 0.1f),  wallMat,   false);
            Cube("Hatch_Frame_Casing_Top",     t, new Vector3(-3.51f, 2.28f, -1.12f), new Vector3(0.12f, 0.12f, 2.4f),  wallMat,   false);

            // Chamber seal door — falls shut when purge activates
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
                AddPointLight(t, new Vector3( 2,3,-1), Color.red, 0f, 5f, "PurgeWarn_R")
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

            // Hinge pivot for hatch
            var hingePivot = new GameObject("Hinge_Pivot");
            hingePivot.transform.SetParent(t, false);
            hingePivot.transform.localPosition = new Vector3(-3.5f,0.75f,-1.2f);

            // Emergency Maintenance Hatch
            var hatchGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_EmergencyHatch.obj", PrimitiveType.Cube,
                "Emergency_Maintenance_Hatch",
                hingePivot.transform, Vector3.zero, Vector3.zero,
                new Vector3(0.24f,1.20f,0.20f),
                "Assets/Materials/Mat_Hazard_Stripes.mat", true);

            var faultyLtGo = new GameObject("Faulty_Lock_Light");
            faultyLtGo.transform.SetParent(hatchGo.transform, false);
            faultyLtGo.transform.localPosition = new Vector3(0,0.3f,0.15f);
            var faultyLt = faultyLtGo.AddComponent<Light>();
            faultyLt.type = LightType.Point; faultyLt.color = new Color(1f,0.5f,0f);
            faultyLt.intensity = 0.5f; faultyLt.range = 1f;
            faultyLt.shadows = LightShadows.Soft;

            // Maintenance Escape Corridor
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
            escLt.shadows = LightShadows.Soft;

            // Final escape trigger
            var escTrigGo = new GameObject("Final_Escape_Trigger");
            escTrigGo.transform.SetParent(ct, false);
            escTrigGo.transform.localPosition = new Vector3(-2.5f,1f,0f);
            var estCol = escTrigGo.AddComponent<BoxCollider>();
            estCol.size = new Vector3(1.5f,2f,2f); estCol.isTrigger = true;
            escTrigGo.AddComponent<EscapeTrigger>();

            var dustPS = MakeParticles(hatchGo.transform, "Dust_Burst_VFX",
                                       new Vector3(0,0,0.15f),
                                       new Color(0.9f,0.85f,0.7f,0.7f), 0f);
            var dm = dustPS.main;
            dm.loop = false; dm.playOnAwake = false; dm.startSpeed = 3f;

            var purgeAlarmSrc = MakeAudioSource(grp.gameObject,
                LoadAudioClip("Assets/Audio/Purge_Klaxon.wav"), true);
            var hatchSrc = MakeAudioSource(hatchGo,
                LoadAudioClip("Assets/Audio/Hatch_Burst.wav"));

            var decomp = trigGo.AddComponent<DecompressionChamber>();
            var sealClosedLocalPos = new Vector3(0f,1.9f,3.25f);

            // ── Crisis Gameplay: Decompression Purge Lever ──────────────────
            var purgeLeverGo = new GameObject("Decompression_Purge_Lever");
            purgeLeverGo.transform.SetParent(t, false);
            purgeLeverGo.transform.localPosition = new Vector3(2.5f, 1.5f, 3.45f);

            Cube("Purge_Lever_Backplate", purgeLeverGo.transform, Vector3.zero, new Vector3(0.28f, 0.40f, 0.05f), "Assets/Materials/Mat_Hazard_Stripes.mat", false);

            var purgeArm = new GameObject("Purge_Arm_Pivot");
            purgeArm.transform.SetParent(purgeLeverGo.transform, false);
            purgeArm.transform.localPosition = new Vector3(0f, 0.05f, 0.04f);

            Cube("Purge_Handle_Shaft", purgeArm.transform, new Vector3(0f, 0.10f, 0f), new Vector3(0.03f, 0.20f, 0.03f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            Cylinder("Purge_Grip", purgeArm.transform, new Vector3(0f, 0.20f, 0f), Vector3.zero, new Vector3(0.05f, 0.05f, 0.05f), "Assets/Materials/Mat_LED_Red.mat", false);

            var purgeCol = purgeLeverGo.AddComponent<BoxCollider>();
            purgeCol.size = new Vector3(0.3f, 0.45f, 0.25f);
            purgeCol.center = new Vector3(0f, 0.1f, 0.1f);

            var ventBurstPS = MakeParticles(purgeLeverGo.transform, "Purge_Vent_Burst", new Vector3(0f, 0.25f, 0f), new Color(0.9f, 0.95f, 1f), 0f);
            var vbm = ventBurstPS.main; vbm.loop = false; vbm.playOnAwake = false;

            var purgeLeverComp = purgeLeverGo.AddComponent<DecompressionPurgeLever>();
            purgeLeverComp.Setup(purgeArm.transform, decomp, ventBurstPS);

            // ── Crisis Gameplay: Analog Pressure Gauge ──────────────────────
            var gaugeGo = new GameObject("Analog_Pressure_Gauge");
            gaugeGo.transform.SetParent(t, false);
            gaugeGo.transform.localPosition = new Vector3(2.0f, 1.5f, 3.45f);

            Cylinder("Gauge_Bezel", gaugeGo.transform, Vector3.zero, new Vector3(90f, 0, 0), new Vector3(0.24f, 0.03f, 0.24f), "Assets/Materials/Mat_Chrome_PBR.mat", false);
            var dialFace = Cylinder("Gauge_Face", gaugeGo.transform, new Vector3(0, 0, -0.018f), new Vector3(90f, 0, 0), new Vector3(0.22f, 0.01f, 0.22f), "Assets/Materials/Mat_GaugeDial_PBR.mat", false);

            var needlePivot = new GameObject("Needle_Pivot");
            needlePivot.transform.SetParent(gaugeGo.transform, false);
            needlePivot.transform.localPosition = new Vector3(0, 0, -0.025f);

            Cube("Needle_Pointer", needlePivot.transform, new Vector3(0, 0.06f, 0), new Vector3(0.008f, 0.11f, 0.004f), "Assets/Materials/Mat_LED_Red.mat", false);

            var gaugeLt = AddPointLight(gaugeGo.transform, new Vector3(0, 0, -0.1f), Color.white, 0.8f, 1.5f, "Gauge_Dial_Light");

            var gaugeComp = gaugeGo.AddComponent<AnalogPressureGauge>();
            gaugeComp.Setup(needlePivot.transform, dialFace.GetComponent<MeshRenderer>(),
                LoadMaterial("Assets/Materials/Mat_GaugeDial_PBR.mat"),
                LoadMaterial("Assets/Materials/Mat_LED_Red.mat"),
                gaugeLt);

            // ── Crisis Gameplay: Hatch Dog Wheel ────────────────────────────
            var dogWheelGo = new GameObject("Hatch_Dog_Wheel");
            dogWheelGo.transform.SetParent(hatchGo.transform, false);
            dogWheelGo.transform.localPosition = new Vector3(0f, 0f, 0.16f);

            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_SteamValve.obj", PrimitiveType.Cylinder,
                "Dog_Wheel_Mesh", dogWheelGo.transform, Vector3.zero, Vector3.zero, new Vector3(0.35f, 0.05f, 0.35f),
                "Assets/Materials/Mat_Hazard_Yellow.mat", false);

            decomp.SetupReferences(
                trigCol,
                sealDoor.transform,
                sealClosedLocalPos,
                warnLights,
                chemFogPS,
                ceilSprayPS,
                purgeAlarmSrc,
                LoadAudioClip("Assets/Audio/Purge_Klaxon.wav"),
                LoadAudioClip("Assets/Audio/Alarm_Siren.wav"),
                purgeLeverComp,
                gaugeComp);

            var emergHatch = hatchGo.AddComponent<EmergencyHatch>();
            emergHatch.SetupReferences(
                hingePivot.transform,
                new Vector3(0f,-110f,0f),
                faultyLt,
                hatchGo.GetComponent<MeshRenderer>(),
                escLt,
                dustPS,
                decomp,
                hatchSrc,
                dogWheelGo.transform,
                gaugeComp);

            return decomp;
        }

        // ═══════════════════════════════════════════════════════════════
        //  9. PLAYER RIG (Spawns inside Room 1 - Security Command Hub)
        // ═══════════════════════════════════════════════════════════════
        static FirstPersonController CreatePlayerRig(Transform root)
        {
            var existingCam = Camera.main;
            if (existingCam) Object.DestroyImmediate(existingCam.gameObject);

            var playerGo = new GameObject("Player_FirstPersonRig");
            playerGo.transform.SetParent(root, false);
            // Spawn inside Room 1 - Security Command Hub facing Door 1 & workstation desk
            playerGo.transform.localPosition = new Vector3(5.5f, 1.1f, -4.5f);
            playerGo.transform.localEulerAngles = new Vector3(0f, -45f, 0f);

            var cc = playerGo.AddComponent<CharacterController>();
            cc.height    = 1.8f; cc.radius = 0.3f;
            cc.center    = new Vector3(0,0.9f,0); cc.skinWidth = 0.02f;

            var fpc = playerGo.AddComponent<FirstPersonController>();
            playerGo.AddComponent<PlayerInteractor>();
            playerGo.AddComponent<PhysicsGrabber>();
            playerGo.AddComponent<VRInteractionBridge>();

            var pivotGo = new GameObject("Camera_Pivot");
            pivotGo.transform.SetParent(playerGo.transform, false);
            pivotGo.transform.localPosition = new Vector3(0,1.65f,0);

            var camGo = new GameObject("PlayerCamera");
            camGo.transform.SetParent(pivotGo.transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 75f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 300f;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<Sector7.Core.Sector7PostProcessing>();
            s_cameraTransform = camGo.transform;

            fpc.SetupCameraPivot(pivotGo.transform);
            return fpc;
        }

        // ═══════════════════════════════════════════════════════════════
        //  10. TENSION SYSTEM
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
        //  11. MECHANICAL WALL CONDUITS & JUNCTION BOXES
        // ═══════════════════════════════════════════════════════════════
        static void CreateWallConduitsAndJunctionBoxes(Transform root)
        {
            var grp = new GameObject("Mechanical_Wall_Conduits");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";
            var panelMat  = "Assets/Materials/Mat_Generator_Panel.mat";
            var hazardMat = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var copperMat = "Assets/Materials/Mat_Copper_PBR.mat";
            var ledRed    = "Assets/Materials/Mat_LED_Red.mat";
            var ledGreen  = "Assets/Materials/Mat_LED_Green.mat";

            // ── West Wall System (Room 2 Power Substation Grid) ───────
            Cube("JunctionBox_West_Master", t, new Vector3(-8.42f, 2.2f, -3.0f), new Vector3(0.18f, 0.50f, 0.52f), panelMat, false);
            Cube("JunctionBox_West_Bezel",  t, new Vector3(-8.32f, 2.2f, -3.0f), new Vector3(0.02f, 0.44f, 0.46f), wallMat,  false);
            Cube("JunctionBox_West_Breaker",t, new Vector3(-8.30f, 2.15f, -2.88f), new Vector3(0.04f, 0.12f, 0.03f), hazardMat, false);

            var ledW1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ledW1.name = "JunctionBox_West_LED_Green";
            Object.DestroyImmediate(ledW1.GetComponent<Collider>());
            ledW1.transform.SetParent(t, false);
            ledW1.transform.localPosition = new Vector3(-8.30f, 2.34f, -3.14f);
            ledW1.transform.localScale    = new Vector3(0.035f, 0.035f, 0.035f);
            var mG = LoadMaterial(ledGreen);
            if (mG) ledW1.GetComponent<MeshRenderer>().sharedMaterial = mG;

            var ledW2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ledW2.name = "JunctionBox_West_LED_Red";
            Object.DestroyImmediate(ledW2.GetComponent<Collider>());
            ledW2.transform.SetParent(t, false);
            ledW2.transform.localPosition = new Vector3(-8.30f, 2.22f, -3.14f);
            ledW2.transform.localScale    = new Vector3(0.035f, 0.035f, 0.035f);
            var mR = LoadMaterial(ledRed);
            if (mR) ledW2.GetComponent<MeshRenderer>().sharedMaterial = mR;

            Pipe("Conduit_West_Riser_1", t, new Vector3(-8.46f, 3.8f, -3.12f), new Vector3(-8.46f, 2.45f, -3.12f), 0.06f, copperMat, false);
            Pipe("Conduit_West_Riser_2", t, new Vector3(-8.46f, 3.8f, -2.88f), new Vector3(-8.46f, 2.45f, -2.88f), 0.06f, copperMat, false);
            PipeFlange("Conduit_West_Flange_Top1", t, new Vector3(-8.46f, 3.6f, -3.12f), Vector3.up, 0.06f, copperMat);
            PipeFlange("Conduit_West_Flange_Top2", t, new Vector3(-8.46f, 3.6f, -2.88f), Vector3.up, 0.06f, copperMat);

            Pipe("Conduit_West_FloorDrop", t, new Vector3(-8.46f, 1.95f, -3.0f), new Vector3(-8.46f, 0.05f, -3.0f), 0.08f, copperMat, false);
            Cube("Conduit_West_FloorCollar", t, new Vector3(-8.46f, 0.03f, -3.0f), new Vector3(0.16f, 0.06f, 0.16f), wallMat, false);

            // ── East Wall System (Room 1 Security Station Grid) ───────
            Cube("JunctionBox_East_Master", t, new Vector3(8.42f, 1.9f, -2.5f), new Vector3(0.18f, 0.44f, 0.40f), panelMat, false);
            Cube("JunctionBox_East_Bezel",  t, new Vector3(8.32f, 1.9f, -2.5f), new Vector3(0.02f, 0.38f, 0.34f), wallMat,  false);

            var ledE1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ledE1.name = "JunctionBox_East_LED_Green";
            Object.DestroyImmediate(ledE1.GetComponent<Collider>());
            ledE1.transform.SetParent(t, false);
            ledE1.transform.localPosition = new Vector3(8.30f, 2.02f, -2.42f);
            ledE1.transform.localScale    = new Vector3(0.035f, 0.035f, 0.035f);
            if (mG) ledE1.GetComponent<MeshRenderer>().sharedMaterial = mG;

            var ledE2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ledE2.name = "JunctionBox_East_LED_Red";
            Object.DestroyImmediate(ledE2.GetComponent<Collider>());
            ledE2.transform.SetParent(t, false);
            ledE2.transform.localPosition = new Vector3(8.30f, 2.02f, -2.58f);
            ledE2.transform.localScale    = new Vector3(0.035f, 0.035f, 0.035f);
            if (mR) ledE2.GetComponent<MeshRenderer>().sharedMaterial = mR;

            Pipe("Conduit_East_Riser", t, new Vector3(8.46f, 3.8f, -2.5f), new Vector3(8.46f, 2.12f, -2.5f), 0.06f, copperMat, false);
            PipeFlange("Conduit_East_Flange_Top", t, new Vector3(8.46f, 3.6f, -2.5f), Vector3.up, 0.06f, copperMat);
            Pipe("Conduit_East_DeskDrop", t, new Vector3(8.46f, 1.68f, -2.5f), new Vector3(8.46f, 0.85f, -2.5f), 0.06f, copperMat, false);
            PipeJoint("Conduit_East_DeskElbow", t, new Vector3(8.46f, 0.85f, -2.5f), 0.06f, copperMat);
            Pipe("Conduit_East_DeskFeed", t, new Vector3(8.46f, 0.85f, -2.5f), new Vector3(6.65f, 0.85f, -2.5f), 0.055f, copperMat, false);
        }

        static void CreateGeneratorFloorPowerCables(Transform root)
        {
            var grp = new GameObject("Zone_B_FloorPowerCables");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var wallMat         = "Assets/Materials/Mat_Metal_Wall.mat";
            var panelMat        = "Assets/Materials/Mat_Generator_Panel.mat";
            var hazardMat       = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var rubberMat       = "Assets/Materials/Mat_Industrial_Rubber.mat";
            var hazardYellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";
            var ledGreen        = "Assets/Materials/Mat_LED_Green.mat";

            Cube("Generator_CableCollector", t, new Vector3(-5.92f, 0.32f, -2.85f), new Vector3(0.16f, 0.30f, 0.36f), panelMat, false);
            Cube("Generator_CollectorStripe",t, new Vector3(-5.83f, 0.32f, -2.85f), new Vector3(0.02f, 0.08f, 0.32f), hazardMat, false);

            Cylinder("Generator_Gland_0", t, new Vector3(-5.83f, 0.28f, -2.96f), new Vector3(0f, 0f, 90f), new Vector3(0.07f, 0.03f, 0.07f), wallMat, false);
            Cylinder("Generator_Gland_1", t, new Vector3(-5.83f, 0.28f, -2.85f), new Vector3(0f, 0f, 90f), new Vector3(0.07f, 0.03f, 0.07f), wallMat, false);
            Cylinder("Generator_Gland_2", t, new Vector3(-5.83f, 0.28f, -2.74f), new Vector3(0f, 0f, 90f), new Vector3(0.07f, 0.03f, 0.07f), wallMat, false);

            Vector3[] waypoints = new Vector3[]
            {
                new Vector3(-5.84f, 0.28f,  -2.85f),
                new Vector3(-5.60f, 0.035f, -2.75f),
                new Vector3(-4.60f, 0.035f, -2.35f),
                new Vector3(-3.60f, 0.035f, -1.80f),
                new Vector3(-2.60f, 0.035f, -1.25f),
                new Vector3(-1.60f, 0.035f, -0.70f),
                new Vector3(-0.85f, 0.035f, -0.28f),
                new Vector3(-0.62f, 0.18f,  -0.15f)
            };

            float cableDiam = 0.045f;
            float spacing = 0.055f;

            for (int k = -1; k <= 1; k++)
            {
                float offsetVal = k * spacing;
                string cName = "PowerCable_Line_" + (k + 2);

                for (int i = 0; i < waypoints.Length - 1; i++)
                {
                    Vector3 pA = waypoints[i];
                    Vector3 pB = waypoints[i + 1];

                    Vector3 segDir = (pB - pA).normalized;
                    Vector3 perp = Vector3.Cross(segDir, Vector3.up).normalized;
                    if (perp.sqrMagnitude < 0.01f) perp = Vector3.forward;

                    Vector3 segStart = pA + perp * offsetVal;
                    Vector3 segEnd   = pB + perp * offsetVal;

                    Pipe(cName + "_Seg_" + i, t, segStart, segEnd, cableDiam, rubberMat, false);

                    if (i > 0)
                    {
                        PipeJoint(cName + "_Joint_" + i, t, segStart, cableDiam, rubberMat);
                    }
                }
            }

            Vector3[] clampPositions = new Vector3[]
            {
                new Vector3(-5.10f, 0.03f, -2.55f),
                new Vector3(-4.10f, 0.03f, -2.05f),
                new Vector3(-1.90f, 0.03f, -0.85f),
                new Vector3(-1.10f, 0.03f, -0.40f)
            };

            for (int i = 0; i < clampPositions.Length; i++)
            {
                var cp = clampPositions[i];
                var clampGo = Cube("FloorCableClamp_" + i, t, cp, new Vector3(0.08f, 0.06f, 0.24f), hazardYellowMat, false);
                clampGo.transform.localEulerAngles = new Vector3(0f, 30f, 0f);
            }

            Cube("Core_PowerTerminal", t, new Vector3(-0.62f, 0.22f, -0.15f), new Vector3(0.20f, 0.26f, 0.26f), panelMat, false);
            Cube("Core_TerminalCaution", t, new Vector3(-0.51f, 0.22f, -0.15f), new Vector3(0.02f, 0.10f, 0.20f), hazardMat, false);

            var pilotGo = new GameObject("Core_Terminal_PilotLight");
            pilotGo.transform.SetParent(t, false);
            pilotGo.transform.localPosition = new Vector3(-0.50f, 0.30f, -0.15f);
            var plt = pilotGo.AddComponent<Light>();
            plt.type = LightType.Point;
            plt.color = Color.cyan;
            plt.intensity = 0.5f;
            plt.range = 1.2f;

            var pilotSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pilotSphere.name = "Core_Terminal_LED";
            Object.DestroyImmediate(pilotSphere.GetComponent<Collider>());
            pilotSphere.transform.SetParent(t, false);
            pilotSphere.transform.localPosition = new Vector3(-0.50f, 0.30f, -0.15f);
            pilotSphere.transform.localScale    = new Vector3(0.035f, 0.035f, 0.035f);
            var mG = LoadMaterial(ledGreen);
            if (mG) pilotSphere.GetComponent<MeshRenderer>().sharedMaterial = mG;
        }

        static void CreateCryogenicCoolantPipeRuns(Transform root)
        {
            var grp = new GameObject("Zone_C_CoolantInfrastructure");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat = "Assets/Materials/Mat_Hazard_Yellow.mat";
            var frostMat  = "Assets/Materials/Mat_FrostCryo_PBR.mat";
            var brassMat  = "Assets/Materials/Mat_Brass_PBR.mat";
            var chromeMat = "Assets/Materials/Mat_Chrome_PBR.mat";
            var dialMat   = "Assets/Materials/Mat_GaugeDial_PBR.mat";

            Pipe("Cryo_Header_Pipe", t, new Vector3(0.3f, 3.5f, 2.0f), new Vector3(2.5f, 3.5f, 2.0f), 0.16f, frostMat, false);
            PipeFlange("Cryo_Header_Flange_1", t, new Vector3(0.9f, 3.5f, 2.0f), Vector3.right, 0.16f, brassMat);
            PipeFlange("Cryo_Header_Flange_2", t, new Vector3(1.7f, 3.5f, 2.0f), Vector3.right, 0.16f, brassMat);

            PipeJoint("Cryo_Elbow_Top", t, new Vector3(2.5f, 3.5f, 2.0f), 0.16f, frostMat);
            Pipe("Cryo_Feeder_To_Valve", t, new Vector3(2.5f, 3.5f, 2.0f), new Vector3(2.5f, 3.5f, 2.25f), 0.16f, frostMat, false);

            Cube("Cryo_Valve_Body", t, new Vector3(2.5f, 3.5f, 2.15f), new Vector3(0.24f, 0.24f, 0.24f), brassMat, false);
            Cylinder("Cryo_Valve_Spindle", t, new Vector3(2.5f, 3.66f, 2.15f), Vector3.zero, new Vector3(0.05f, 0.08f, 0.05f), brassMat, false);
            Cylinder("Cryo_Valve_Wheel",   t, new Vector3(2.5f, 3.74f, 2.15f), Vector3.zero, new Vector3(0.32f, 0.025f, 0.32f), hazardMat, false);
            Cube("Cryo_Valve_Spoke_1",     t, new Vector3(2.5f, 3.74f, 2.15f), new Vector3(0.30f, 0.03f, 0.04f), brassMat, false);
            Cube("Cryo_Valve_Spoke_2",     t, new Vector3(2.5f, 3.74f, 2.15f), new Vector3(0.04f, 0.03f, 0.30f), brassMat, false);

            PipeJoint("Cryo_Elbow_Drop", t, new Vector3(2.5f, 3.5f, 2.25f), 0.16f, frostMat);
            Pipe("Cryo_Drop_Upper", t, new Vector3(2.5f, 3.5f, 2.25f), new Vector3(2.5f, 2.75f, 2.25f), 0.13f, frostMat, false);
            PipeFlange("Cryo_Drop_Flange_Top", t, new Vector3(2.5f, 3.15f, 2.25f), Vector3.up, 0.13f, brassMat);

            Cube("Cryo_Regulator_Block", t, new Vector3(2.5f, 2.62f, 2.25f), new Vector3(0.22f, 0.24f, 0.22f), wallMat, false);

            Cylinder("Cryo_Gauge_Stem", t, new Vector3(2.36f, 2.62f, 2.25f), new Vector3(0f, 0f, 90f), new Vector3(0.04f, 0.04f, 0.04f), chromeMat, false);
            Cylinder("Cryo_Gauge_Dial", t, new Vector3(2.32f, 2.62f, 2.25f), new Vector3(0f, 0f, 90f), new Vector3(0.18f, 0.02f, 0.18f), chromeMat, false);
            Cylinder("Cryo_Gauge_Face", t, new Vector3(2.30f, 2.62f, 2.25f), new Vector3(0f, 0f, 90f), new Vector3(0.15f, 0.01f, 0.15f), dialMat, false);

            Cylinder("Cryo_Purge_Valve", t, new Vector3(2.65f, 2.62f, 2.25f), new Vector3(0f, 0f, 90f), new Vector3(0.05f, 0.05f, 0.05f), brassMat, false);

            Pipe("Cryo_Drop_Lower", t, new Vector3(2.5f, 2.50f, 2.25f), new Vector3(2.5f, 1.85f, 2.25f), 0.13f, frostMat, false);
            PipeFlange("Cryo_Drop_Flange_Bottom", t, new Vector3(2.5f, 2.05f, 2.25f), Vector3.up, 0.13f, brassMat);

            Cube("Cryo_Intake_Manifold", t, new Vector3(2.5f, 1.82f, 2.28f), new Vector3(0.40f, 0.12f, 0.36f), wallMat, false);
            Cube("Cryo_Manifold_Fin_L",  t, new Vector3(2.28f, 1.82f, 2.28f), new Vector3(0.03f, 0.10f, 0.32f), wallMat, false);
            Cube("Cryo_Manifold_Fin_R",  t, new Vector3(2.72f, 1.82f, 2.28f), new Vector3(0.03f, 0.10f, 0.32f), wallMat, false);

            Pipe("Cryo_Drain_Pipe", t, new Vector3(2.65f, 0.40f, 2.25f), new Vector3(2.65f, 0.02f, 2.25f), 0.05f, wallMat, false);
            Cube("Cryo_Drain_Grate", t, new Vector3(2.65f, 0.015f, 2.25f), new Vector3(0.20f, 0.015f, 0.20f), wallMat, false);
        }

        static void CreateWorkstationAccessories(Transform zoneD)
        {
            var wallMat    = "Assets/Materials/Mat_Metal_Wall.mat";
            var panelMat   = "Assets/Materials/Mat_Generator_Panel.mat";
            var screenMat  = "Assets/Materials/Mat_Computer_Screen.mat";
            var hazardMat  = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var cautionMat = "Assets/Materials/Mat_BlastDoor_Caution.mat";
            var ledGreen   = "Assets/Materials/Mat_LED_Green.mat";
            var chromeMat  = "Assets/Materials/Mat_Chrome_PBR.mat";
            var rubberMat  = "Assets/Materials/Mat_Industrial_Rubber.mat";
            var powderMat  = "Assets/Materials/Mat_PowderCoat_Black.mat";

            // 1. Diagnostic Datapad / Technician Tablet
            var padGo = Cube("Diagnostic_Datapad_Chassis", zoneD, new Vector3(0.35f, 1.015f, 0.24f), new Vector3(0.20f, 0.012f, 0.28f), wallMat, false);
            padGo.transform.localEulerAngles = new Vector3(0f, -12f, 0f);

            var screenQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            screenQuad.name = "Datapad_ActiveScreen";
            Object.DestroyImmediate(screenQuad.GetComponent<Collider>());
            screenQuad.transform.SetParent(padGo.transform, false);
            screenQuad.transform.localPosition    = new Vector3(0f, 0.52f, 0f);
            screenQuad.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            screenQuad.transform.localScale       = new Vector3(0.85f, 0.85f, 1f);
            var sm = LoadMaterial(screenMat);
            if (sm) screenQuad.GetComponent<MeshRenderer>().sharedMaterial = sm;

            var ledPad = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ledPad.name = "Datapad_LED";
            Object.DestroyImmediate(ledPad.GetComponent<Collider>());
            ledPad.transform.SetParent(padGo.transform, false);
            ledPad.transform.localPosition = new Vector3(0.35f, 0.6f, 0.42f);
            ledPad.transform.localScale    = new Vector3(0.08f, 0.08f, 0.08f);
            var mG = LoadMaterial(ledGreen);
            if (mG) ledPad.GetComponent<MeshRenderer>().sharedMaterial = mG;

            var penGo = Cylinder("Datapad_Stylus", zoneD, new Vector3(0.48f, 1.015f, 0.24f), new Vector3(90f, 0f, 0f), new Vector3(0.01f, 0.07f, 0.01f), wallMat, false);
            penGo.transform.localEulerAngles = new Vector3(0f, -12f, 90f);

            // 2. Technician Incident Clipboard & Maintenance Sheets
            var clipGo = Cube("Technician_Clipboard", zoneD, new Vector3(0.36f, 1.015f, -0.26f), new Vector3(0.22f, 0.012f, 0.30f), wallMat, false);
            clipGo.transform.localEulerAngles = new Vector3(0f, 8f, 0f);
            Cube("Clipboard_Paper", clipGo.transform, new Vector3(0f, 0.52f, -0.02f), new Vector3(0.90f, 0.10f, 0.90f), cautionMat, false);
            Cube("Clipboard_Clamp", clipGo.transform, new Vector3(0f, 0.60f, 0.42f),  new Vector3(0.45f, 0.30f, 0.12f), panelMat, false);

            // 3. Heavy-Duty Optical Alignment Scanner Tool
            var scnGo = Cube("Optical_Scanner_Tool", zoneD, new Vector3(0.18f, 1.025f, 0.44f), new Vector3(0.08f, 0.045f, 0.16f), panelMat, false);
            scnGo.transform.localEulerAngles = new Vector3(0f, 15f, 0f);
            Cube("Scanner_Rubber_Grip", scnGo.transform, new Vector3(0f, 0f, -0.25f), new Vector3(1.08f, 1.08f, 0.45f), rubberMat, false);

            var scnScreen = GameObject.CreatePrimitive(PrimitiveType.Quad);
            scnScreen.name = "Scanner_Screen";
            Object.DestroyImmediate(scnScreen.GetComponent<Collider>());
            scnScreen.transform.SetParent(scnGo.transform, false);
            scnScreen.transform.localPosition    = new Vector3(0f, 0.52f, 0.15f);
            scnScreen.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
            scnScreen.transform.localScale       = new Vector3(0.70f, 0.45f, 1f);
            if (sm) scnScreen.GetComponent<MeshRenderer>().sharedMaterial = sm;

            Cylinder("Scanner_Probe_Tip", scnGo.transform, new Vector3(0f, 0f, 0.55f), new Vector3(90f, 0f, 0f), new Vector3(0.3f, 0.15f, 0.3f), wallMat, false);

            // 4. Precision Hex Calibration Wrench
            var wrGo = new GameObject("Hex_Calibration_Wrench");
            wrGo.transform.SetParent(zoneD, false);
            wrGo.transform.localPosition    = new Vector3(0.16f, 1.012f, 0.26f);
            wrGo.transform.localEulerAngles = new Vector3(0f, 35f, 0f);
            Cylinder("Wrench_Shaft", wrGo.transform, new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.012f, 0.06f, 0.012f), chromeMat, false);
            Cylinder("Wrench_Handle", wrGo.transform, new Vector3(-0.055f, 0f, 0.02f), new Vector3(90f, 0f, 0f), new Vector3(0.012f, 0.025f, 0.012f), hazardMat, false);

            // 5. Pressurized Optical Cleaner Canister
            Cylinder("Lens_Cleaner_Canister", zoneD, new Vector3(0.48f, 1.08f, -0.44f), Vector3.zero, new Vector3(0.07f, 0.08f, 0.07f), wallMat, false);
            Cylinder("Cleaner_Hazard_Band",   zoneD, new Vector3(0.48f, 1.08f, -0.44f), Vector3.zero, new Vector3(0.072f, 0.035f, 0.072f), hazardMat, false);
            Cylinder("Cleaner_Nozzle_Cap",    zoneD, new Vector3(0.48f, 1.17f, -0.44f), Vector3.zero, new Vector3(0.025f, 0.015f, 0.025f), panelMat, false);

            // 6. Under-Desk Sub-Chassis PC Station & Cable Loom
            Cube("UnderDesk_PC_Tower", zoneD, new Vector3(-0.35f, 0.28f, 0.05f), new Vector3(0.24f, 0.54f, 0.46f), powderMat, false);
            Cube("UnderDesk_PC_Front", zoneD, new Vector3(-0.35f, 0.28f, 0.285f), new Vector3(0.22f, 0.50f, 0.02f), powderMat, false);
            Pipe("Data_Cable_Loom", zoneD, new Vector3(-0.35f, 0.55f, 0.05f), new Vector3(-0.10f, 0.95f, 0.12f), 0.05f, rubberMat, false);

            // 7. Desk Gooseneck Task Lamp
            Cube("TaskLamp_Clamp", zoneD, new Vector3(0.55f, 1.03f, -0.38f), new Vector3(0.06f, 0.06f, 0.06f), wallMat, false);
            Pipe("TaskLamp_Stem_1", zoneD, new Vector3(0.55f, 1.06f, -0.38f), new Vector3(0.55f, 1.25f, -0.35f), 0.02f, chromeMat, false);
            Pipe("TaskLamp_Stem_2", zoneD, new Vector3(0.55f, 1.25f, -0.35f), new Vector3(0.52f, 1.30f, -0.28f), 0.02f, chromeMat, false);

            var hoodGo = Cube("TaskLamp_Hood", zoneD, new Vector3(0.52f, 1.30f, -0.26f), new Vector3(0.08f, 0.05f, 0.12f), wallMat, false);
            hoodGo.transform.localEulerAngles = new Vector3(35f, 0f, 0f);

            var lampLtGo = new GameObject("TaskLamp_Light");
            lampLtGo.transform.SetParent(zoneD, false);
            lampLtGo.transform.localPosition = new Vector3(0.52f, 1.25f, -0.24f);
            var lampLt = lampLtGo.AddComponent<Light>();
            lampLt.type      = LightType.Point;
            lampLt.color     = new Color(1.0f, 0.92f, 0.75f);
            lampLt.intensity = 0.45f;
            lampLt.range     = 2.2f;
            lampLt.shadows   = LightShadows.Soft;

            // 8. Storage Lockers along the wall in Room 1
            for (int i = 0; i < 2; i++)
            {
                CreateAssetModelOrPrimitive(
                    "Assets/Models/Model_StorageLocker.obj", PrimitiveType.Cube,
                    "StorageLocker_" + i, zoneD,
                    new Vector3(1.3f, 1.05f, (i == 0 ? 1.8f : -1.8f)),
                    new Vector3(0f, 90f, 0f), new Vector3(0.8f, 2.1f, 0.6f), powderMat, true);
            }
        }

        static void CreateWalkwayCableRampsAndFloorDemarcations(Transform root)
        {
            var grp = new GameObject("Floor_Demarcations_And_Ramps");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var hazardMat = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";

            // Walkway Cable Ramp Protector Bridges
            var bridge1 = new GameObject("Walkway_CableRamp_Bridge_01");
            bridge1.transform.SetParent(t, false);
            bridge1.transform.localPosition    = new Vector3(-2.80f, 0.025f, -1.40f);
            bridge1.transform.localEulerAngles = new Vector3(0f, 30f, 0f);

            var ch1 = Cube("Ramp_CenterChannel", bridge1.transform, Vector3.zero, new Vector3(0.35f, 0.045f, 1.80f), hazardMat, true);
            var bc1 = ch1.GetComponent<BoxCollider>();
            if (bc1) bc1.size = new Vector3(0.70f, 0.035f, 1.80f);

            Cube("Ramp_Approach_Left",  bridge1.transform, new Vector3(-0.25f, -0.010f, 0f), new Vector3(0.18f, 0.025f, 1.80f), wallMat, false);
            Cube("Ramp_Departure_Right",bridge1.transform, new Vector3( 0.25f, -0.010f, 0f), new Vector3(0.18f, 0.025f, 1.80f), wallMat, false);
            Cube("Ramp_EndCap_North",   bridge1.transform, new Vector3(0f, 0f,  0.92f), new Vector3(0.68f, 0.048f, 0.05f), wallMat, false);
            Cube("Ramp_EndCap_South",   bridge1.transform, new Vector3(0f, 0f, -0.92f), new Vector3(0.68f, 0.048f, 0.05f), wallMat, false);

            var bridge2 = new GameObject("Walkway_CableRamp_Bridge_02");
            bridge2.transform.SetParent(t, false);
            bridge2.transform.localPosition    = new Vector3(-4.60f, 0.020f, -2.35f);
            bridge2.transform.localEulerAngles = new Vector3(0f, 30f, 0f);

            var ch2 = Cube("Ramp2_CenterChannel", bridge2.transform, Vector3.zero, new Vector3(0.30f, 0.035f, 1.10f), hazardMat, true);
            var bc2 = ch2.GetComponent<BoxCollider>();
            if (bc2) bc2.size = new Vector3(0.60f, 0.030f, 1.10f);

            Cube("Ramp2_Approach_Left",  bridge2.transform, new Vector3(-0.20f, -0.008f, 0f), new Vector3(0.14f, 0.020f, 1.10f), wallMat, false);
            Cube("Ramp2_Departure_Right",bridge2.transform, new Vector3( 0.20f, -0.008f, 0f), new Vector3(0.14f, 0.020f, 1.10f), wallMat, false);

            // Warning Floor Demarcations (Safety Striping Zones)
            Cube("Demarc_ZoneB_North", t, new Vector3(-6.35f, 0.006f, -1.75f), new Vector3(2.50f, 0.002f, 0.12f), hazardMat, false);
            Cube("Demarc_ZoneB_South", t, new Vector3(-6.35f, 0.006f, -4.25f), new Vector3(2.50f, 0.002f, 0.12f), hazardMat, false);
            Cube("Demarc_ZoneB_East",  t, new Vector3(-5.10f, 0.006f, -3.00f), new Vector3(0.12f, 0.002f, 2.62f), hazardMat, false);

            Cube("Demarc_ZoneC_LaserLeg1", t, new Vector3(-5.50f, 0.006f, 4.35f), new Vector3(0.14f, 0.002f, 3.70f), hazardMat, false);
            Cube("Demarc_ZoneC_LaserLeg2", t, new Vector3(-1.50f, 0.006f, 6.20f), new Vector3(8.00f, 0.002f, 0.14f), hazardMat, false);
            Cube("Demarc_ZoneC_LaserLeg3", t, new Vector3( 2.50f, 0.006f, 4.40f), new Vector3(0.14f, 0.002f, 3.60f), hazardMat, false);

            Cube("Demarc_ZoneC_Reflector1_Pad", t, new Vector3(-5.50f, 0.007f, 6.20f), new Vector3(1.10f, 0.002f, 1.10f), hazardMat, false);
            Cube("Demarc_ZoneC_Reflector2_Pad", t, new Vector3( 2.50f, 0.007f, 6.20f), new Vector3(1.10f, 0.002f, 1.10f), hazardMat, false);
            Cube("Demarc_ZoneC_Exchanger_Pad",  t, new Vector3( 2.50f, 0.007f, 2.60f), new Vector3(1.20f, 0.002f, 1.20f), hazardMat, false);

            Cube("Demarc_Core_North", t, new Vector3(0f, 0.006f, 1.60f), new Vector3(3.20f, 0.002f, 0.12f), hazardMat, false);
            Cube("Demarc_Core_South", t, new Vector3(0f, 0.006f, -1.60f), new Vector3(3.20f, 0.002f, 0.12f), hazardMat, false);
            Cube("Demarc_Core_East",  t, new Vector3(1.60f, 0.006f, 0f), new Vector3(0.12f, 0.002f, 3.20f), hazardMat, false);
            Cube("Demarc_Core_West_N",t, new Vector3(-1.60f, 0.006f, 0.90f), new Vector3(0.12f, 0.002f, 1.40f), hazardMat, false);
            Cube("Demarc_Core_West_S",t, new Vector3(-1.60f, 0.006f, -0.90f), new Vector3(0.12f, 0.002f, 1.40f), hazardMat, false);

            Cube("Demarc_ZoneD_North", t, new Vector3(5.30f, 0.006f, -1.65f), new Vector3(1.40f, 0.002f, 0.10f), hazardMat, false);
            Cube("Demarc_ZoneD_South", t, new Vector3(5.30f, 0.006f, -3.35f), new Vector3(1.40f, 0.002f, 0.10f), hazardMat, false);
            Cube("Demarc_ZoneD_West",  t, new Vector3(4.60f, 0.006f, -2.50f), new Vector3(0.10f, 0.002f, 1.80f), hazardMat, false);
        }

        // ═══════════════════════════════════════════════════════════════
        //  11. ROOM 1 — SECURITY COMMAND HUB (ELABORATE STORYTELLING)
        // ═══════════════════════════════════════════════════════════════
        static void CreateRoom1ElaborateStorytelling(Transform root)
        {
            var grp = new GameObject("Room1_Elaborate_Storytelling");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var screenMat = "Assets/Materials/Mat_Computer_Screen.mat";
            var redMat    = "Assets/Materials/Mat_LED_Red.mat";
            var greenMat  = "Assets/Materials/Mat_LED_Green.mat";
            var coreGlow  = "Assets/Materials/Mat_Core_Glow.mat";
            var powderMat = "Assets/Materials/Mat_PowderCoat_Black.mat";
            var rubberMat = "Assets/Materials/Mat_Industrial_Rubber.mat";
            var brassMat  = "Assets/Materials/Mat_Brass_PBR.mat";
            var chromeMat = "Assets/Materials/Mat_Chrome_PBR.mat";
            var dialMat   = "Assets/Materials/Mat_GaugeDial_PBR.mat";

            // 1. Server Racks along walls (East Wall & South Wall)
            Vector3[] rackPos = {
                new Vector3(7.9f, 1.2f, -6.0f),
                new Vector3(7.9f, 1.2f, -7.0f),
                new Vector3(6.2f, 1.2f, -7.8f)
            };
            Vector3[] rackRot = {
                new Vector3(0f, -90f, 0f),
                new Vector3(0f, -90f, 0f),
                new Vector3(0f, 0f, 0f)
            };

            for (int i = 0; i < rackPos.Length; i++)
            {
                var rGo = CreateAssetModelOrPrimitive(
                    "Assets/Models/Model_ServerRack.obj", PrimitiveType.Cube,
                    "ServerRack_0" + (i + 1), t, rackPos[i], rackRot[i],
                    new Vector3(0.85f, 2.4f, 0.85f), powderMat, true);

                // Front server blade mesh panel
                Cube("Rack_MeshPanel_" + i, rGo.transform, new Vector3(0f, 0f, 0.44f),
                     new Vector3(0.74f, 2.2f, 0.04f), screenMat, false);

                // LED status matrix (green/red/cyan status indicators)
                for (int row = -4; row <= 4; row++)
                {
                    var led = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    led.name = $"RackLED_{i}_{row}";
                    Object.DestroyImmediate(led.GetComponent<Collider>());
                    led.transform.SetParent(rGo.transform, false);
                    led.transform.localPosition = new Vector3(-0.28f, row * 0.22f, 0.47f);
                    led.transform.localScale    = new Vector3(0.04f, 0.04f, 0.04f);
                    var lmr = led.GetComponent<MeshRenderer>();
                    string mPath = (row % 3 == 0) ? redMat : ((row % 2 == 0) ? coreGlow : greenMat);
                    lmr.sharedMaterial = LoadMaterial(mPath);
                }

                // Exhaust fan cowls on top
                for (int f = -1; f <= 1; f += 2)
                {
                    Cylinder($"Rack_Fan_{i}_{f}", rGo.transform,
                             new Vector3(f * 0.22f, 1.22f, 0f), Vector3.zero,
                             new Vector3(0.24f, 0.04f, 0.24f), powderMat, false);
                }

                // Cable harness riser leading up into overhead cable tray
                Pipe($"Rack_CableRiser_{i}", t,
                     rackPos[i] + new Vector3(0f, 1.2f, 0f),
                     new Vector3(rackPos[i].x, 3.65f, rackPos[i].z),
                     0.06f, rubberMat, false);
            }

            // 2. Wall-mounted Fire Extinguisher Unit
            var feGrp = new GameObject("Wall_FireExtinguisher_Station");
            feGrp.transform.SetParent(t, false);
            feGrp.transform.localPosition    = new Vector3(3.72f, 1.35f, -6.0f);
            feGrp.transform.localEulerAngles = new Vector3(0f, 90f, 0f);

            Cube("FE_Wall_Bracket", feGrp.transform, new Vector3(0f, 0f, -0.02f), new Vector3(0.32f, 0.85f, 0.04f), wallMat, false);
            Cube("FE_Hazard_Header", feGrp.transform, new Vector3(0f, 0.35f, -0.005f), new Vector3(0.30f, 0.12f, 0.01f), hazardMat, false);

            CreatePlacard(feGrp.transform, "FE_Sign", new Vector3(0f, -0.32f, -0.005f), Vector3.zero,
                          new Vector2(0.28f, 0.12f), "FIRE EXTINGUISHER\nHALON 1211", Color.white, hazardMat);

            CreateAssetModelOrPrimitive(
                "Assets/Models/Model_FireExtinguisher.obj", PrimitiveType.Cylinder,
                "FE_Cylinder", feGrp.transform, Vector3.zero, Vector3.zero,
                new Vector3(0.18f, 0.45f, 0.18f), redMat, false);

            // Valve, squeeze handle & pressure gauge
            Cylinder("FE_Valve_Neck", feGrp.transform, new Vector3(0f, 0.26f, 0f), Vector3.zero, new Vector3(0.04f, 0.08f, 0.04f), brassMat, false);
            Cube("FE_Lever_Handle", feGrp.transform, new Vector3(0f, 0.30f, 0.06f), new Vector3(0.03f, 0.02f, 0.12f), redMat, false);
            Cylinder("FE_Gauge_Rim", feGrp.transform, new Vector3(0.06f, 0.26f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.065f, 0.012f, 0.065f), chromeMat, false);
            Cylinder("FE_Gauge_Dial", feGrp.transform, new Vector3(0.065f, 0.26f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.055f, 0.015f, 0.055f), dialMat, false);

            // Flexible hose & nozzle
            Pipe("FE_Hose", feGrp.transform, new Vector3(-0.04f, 0.26f, 0f), new Vector3(-0.11f, 0.05f, 0f), 0.025f, rubberMat, false);
            Cylinder("FE_Nozzle", feGrp.transform, new Vector3(-0.11f, -0.08f, 0f), Vector3.zero, new Vector3(0.04f, 0.12f, 0.04f), wallMat, false);

            // 3. Overhead Cable Trays with cables running across rooms
            CreateOverheadCableTraysNetwork(t);

            // 4. Multiple Surveillance Monitors Array (Angled Quad-Display suspended above desk)
            var monBank = new GameObject("Overhead_Surveillance_Bank");
            monBank.transform.SetParent(t, false);
            monBank.transform.localPosition    = new Vector3(6.2f, 2.75f, -2.5f);
            monBank.transform.localEulerAngles = new Vector3(25f, -90f, 0f);

            Pipe("MonBank_Support_L", monBank.transform, new Vector3(-0.55f, 0.5f, 0f), new Vector3(-0.55f, 1.25f, 0f), 0.04f, powderMat, false);
            Pipe("MonBank_Support_R", monBank.transform, new Vector3( 0.55f, 0.5f, 0f), new Vector3( 0.55f, 1.25f, 0f), 0.04f, powderMat, false);
            Cube("MonBank_Backframe", monBank.transform, Vector3.zero, new Vector3(1.6f, 0.95f, 0.06f), powderMat, false);

            string[] camTitles = {
                "CAM 01: CORE CHAMBER\nSTATUS: UNSTABLE",
                "CAM 02: POWER SUBSTATION\nSTATUS: OFFLINE",
                "CAM 03: CRYO LAB\nSTATUS: LOCKED",
                "CAM 04: AIRLOCK ZONE E\nSTATUS: PURGE READY"
            };
            Vector3[] scrOff = {
                new Vector3(-0.42f,  0.24f, -0.04f),
                new Vector3( 0.42f,  0.24f, -0.04f),
                new Vector3(-0.42f, -0.24f, -0.04f),
                new Vector3( 0.42f, -0.24f, -0.04f)
            };
            for (int k = 0; k < 4; k++)
            {
                var s = Cube($"Surveillance_Screen_{k}", monBank.transform, scrOff[k], new Vector3(0.76f, 0.42f, 0.02f), screenMat, false);
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = $"Surveillance_Text_{k}";
                Object.DestroyImmediate(q.GetComponent<Collider>());
                q.transform.SetParent(s.transform, false);
                q.transform.localPosition    = new Vector3(0f, 0f, -0.52f);
                q.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
                q.transform.localScale       = Vector3.one;
                var sm = LoadMaterial(screenMat);
                if (sm) q.GetComponent<MeshRenderer>().sharedMaterial = sm;

                var textGo = new GameObject($"Screen_Label_{k}");
                textGo.transform.SetParent(q.transform, false);
                textGo.transform.localPosition    = new Vector3(0f, 0f, -0.01f);
                textGo.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
                textGo.transform.localScale       = new Vector3(0.035f, 0.035f, 0.035f);
                var tm = textGo.AddComponent<TextMesh>();
                tm.text      = camTitles[k];
                tm.fontSize  = 16;
                tm.color     = (k == 0) ? Color.yellow : Color.cyan;
                tm.anchor    = TextAnchor.MiddleCenter;
                tm.alignment = TextAlignment.Center;
            }

            // 5. Technical Blueprints Display Board
            var bpGo = new GameObject("Technical_Blueprints_Display");
            bpGo.transform.SetParent(t, false);
            bpGo.transform.localPosition    = new Vector3(5.0f, 1.85f, -8.18f);
            bpGo.transform.localEulerAngles = Vector3.zero;

            Cube("Blueprint_Frame", bpGo.transform, Vector3.zero, new Vector3(1.6f, 1.1f, 0.04f), wallMat, false);
            Cube("Blueprint_Panel", bpGo.transform, new Vector3(0f, 0f, 0.015f), new Vector3(1.5f, 1.0f, 0.015f), coreGlow, false);

            CreatePlacard(bpGo.transform, "Blueprint_Title", new Vector3(0f, 0.38f, 0.025f), Vector3.zero,
                          new Vector2(1.4f, 0.16f), "FACILITY BLUEPRINT: SECTOR 7 SUB-LEVEL 3\nQUANTUM CONTAINMENT & QUARANTINE ZONES", Color.black, hazardMat);

            CreatePlacard(bpGo.transform, "Blueprint_Subtext", new Vector3(0f, -0.15f, 0.025f), Vector3.zero,
                          new Vector2(1.4f, 0.45f), "ZONE A: BLAST LOCK | ZONE B: SUBSTATION\nZONE C: OPTICS ARRAY | ZONE D: COMMAND\nZONE E: PURGE AIRLOCK (DECONTAMINATION)\nNOTE: OVERRIDE LOGS ARCHIVED IN MAIN TERMINAL", Color.black, hazardMat);

            // 6. Emergency Intercom Station
            var icGo = new GameObject("Emergency_Intercom_Station");
            icGo.transform.SetParent(t, false);
            icGo.transform.localPosition    = new Vector3(3.68f, 1.45f, -3.8f);
            icGo.transform.localEulerAngles = new Vector3(0f, -90f, 0f);

            Cube("IC_Box", icGo.transform, Vector3.zero, new Vector3(0.24f, 0.38f, 0.14f), hazardMat, false);
            Cube("IC_Faceplate", icGo.transform, new Vector3(0f, 0f, 0.075f), new Vector3(0.20f, 0.34f, 0.02f), wallMat, false);

            // Speaker grille studs
            for (int r = -1; r <= 1; r++)
            {
                for (int c = -2; c <= 2; c++)
                {
                    Cylinder($"IC_Grille_{r}_{c}", icGo.transform,
                             new Vector3(c * 0.035f, 0.08f + r * 0.035f, 0.09f),
                             new Vector3(90f, 0f, 0f),
                             new Vector3(0.015f, 0.01f, 0.015f), wallMat, false);
                }
            }

            // Push-to-talk button
            Cylinder("IC_PTT_Button", icGo.transform, new Vector3(0f, -0.06f, 0.09f),
                     new Vector3(90f, 0f, 0f), new Vector3(0.05f, 0.02f, 0.05f), redMat, false);

            // Handset cradle
            Cube("IC_Handset", icGo.transform, new Vector3(0.14f, 0f, 0.08f), new Vector3(0.04f, 0.22f, 0.06f), wallMat, false);
            Pipe("IC_CoiledCord", icGo.transform, new Vector3(0.14f, -0.10f, 0.08f), new Vector3(0f, -0.15f, 0.05f), 0.015f, rubberMat, false);

            CreatePlacard(icGo.transform, "IC_Label", new Vector3(0f, 0.16f, 0.09f), Vector3.zero,
                          new Vector2(0.18f, 0.05f), "A.R.I.A INTERCOM", Color.white, redMat);
        }

        static void CreateOverheadCableTraysNetwork(Transform parent)
        {
            var grp = new GameObject("Facility_Overhead_Cable_Trays");
            grp.transform.SetParent(parent, false);
            var t = grp.transform;

            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var cyanMat   = "Assets/Materials/Mat_Laser_Beam.mat";
            var orangeMat = "Assets/Materials/Mat_Generator_Panel.mat";
            var rubberMat = "Assets/Materials/Mat_Industrial_Rubber.mat";

            // Main East-West Trunk at y = 3.65m, z = -4.5m spanning x from -8.2f to +8.2f
            float yTray = 3.65f;
            float zTrunk = -4.5f;

            // Side rails of cable ladder
            Cube("CableTray_Main_Rail_N", t, new Vector3(0f, yTray, zTrunk + 0.22f), new Vector3(16.5f, 0.08f, 0.04f), wallMat, false);
            Cube("CableTray_Main_Rail_S", t, new Vector3(0f, yTray, zTrunk - 0.22f), new Vector3(16.5f, 0.08f, 0.04f), wallMat, false);

            // Cross rungs spaced across the length
            for (float x = -8.0f; x <= 8.0f; x += 0.5f)
            {
                Cube("CableTray_Rung_" + (int)(x * 10), t,
                     new Vector3(x, yTray - 0.03f, zTrunk),
                     new Vector3(0.04f, 0.02f, 0.40f), wallMat, false);
            }

            // Threaded steel ceiling hanger rods
            for (float x = -7.5f; x <= 7.5f; x += 3.0f)
            {
                Pipe($"CableTray_Hanger_N_{x}", t, new Vector3(x, yTray, zTrunk + 0.22f), new Vector3(x, 4.0f, zTrunk + 0.22f), 0.025f, wallMat, false);
                Pipe($"CableTray_Hanger_S_{x}", t, new Vector3(x, yTray, zTrunk - 0.22f), new Vector3(x, 4.0f, zTrunk - 0.22f), 0.025f, wallMat, false);
            }

            // Bundled cables running continuously inside the tray
            Pipe("Cable_HeavyPower_Black", t, new Vector3(-8.2f, yTray + 0.03f, zTrunk - 0.12f), new Vector3(8.2f, yTray + 0.03f, zTrunk - 0.12f), 0.045f, rubberMat, false);
            Pipe("Cable_HighVoltage_Striped", t, new Vector3(-8.2f, yTray + 0.03f, zTrunk - 0.04f), new Vector3(8.2f, yTray + 0.03f, zTrunk - 0.04f), 0.040f, hazardMat, false);
            Pipe("Cable_DataOptic_Cyan", t, new Vector3(-8.2f, yTray + 0.03f, zTrunk + 0.04f), new Vector3(8.2f, yTray + 0.03f, zTrunk + 0.04f), 0.035f, cyanMat, false);
            Pipe("Cable_Control_Orange", t, new Vector3(-8.2f, yTray + 0.03f, zTrunk + 0.12f), new Vector3(8.2f, yTray + 0.03f, zTrunk + 0.12f), 0.035f, orangeMat, false);
            Pipe("Cable_Copper_Busbar",  t, new Vector3(-8.2f, yTray + 0.06f, zTrunk),         new Vector3(8.2f, yTray + 0.06f, zTrunk),         0.025f, "Assets/Materials/Mat_Copper_PBR.mat", false);

            // Room 1 Branch (North-South along x = 7.5f from z = -7.5f to z = -2.5f)
            Cube("CableTray_R1_Rail_E", t, new Vector3(7.5f + 0.22f, yTray, -5.0f), new Vector3(0.04f, 0.08f, 5.0f), wallMat, false);
            Cube("CableTray_R1_Rail_W", t, new Vector3(7.5f - 0.22f, yTray, -5.0f), new Vector3(0.04f, 0.08f, 5.0f), wallMat, false);
            for (float z = -7.3f; z <= -2.7f; z += 0.5f)
            {
                Cube("CableTray_R1_Rung_" + (int)(z * 10), t,
                     new Vector3(7.5f, yTray - 0.03f, z),
                     new Vector3(0.40f, 0.02f, 0.04f), wallMat, false);
            }
            Pipe("Cable_R1_Data_Cyan", t, new Vector3(7.5f - 0.05f, yTray + 0.03f, -7.5f), new Vector3(7.5f - 0.05f, yTray + 0.03f, -2.5f), 0.035f, cyanMat, false);
            Pipe("Cable_R1_Power_Black", t, new Vector3(7.5f + 0.05f, yTray + 0.03f, -7.5f), new Vector3(7.5f + 0.05f, yTray + 0.03f, -2.5f), 0.040f, rubberMat, false);

            // Room 2 Branch (Power Substation, North-South along x = -7.5f from z = -7.5f to z = -2.5f)
            Cube("CableTray_R2_Rail_E", t, new Vector3(-7.5f + 0.22f, yTray, -5.0f), new Vector3(0.04f, 0.08f, 5.0f), wallMat, false);
            Cube("CableTray_R2_Rail_W", t, new Vector3(-7.5f - 0.22f, yTray, -5.0f), new Vector3(0.04f, 0.08f, 5.0f), wallMat, false);
            for (float z = -7.3f; z <= -2.7f; z += 0.5f)
            {
                Cube("CableTray_R2_Rung_" + (int)(z * 10), t,
                     new Vector3(-7.5f, yTray - 0.03f, z),
                     new Vector3(0.40f, 0.02f, 0.04f), wallMat, false);
            }
            Pipe("Cable_R2_Power_Black", t, new Vector3(-7.5f - 0.05f, yTray + 0.03f, -7.5f), new Vector3(-7.5f - 0.05f, yTray + 0.03f, -2.5f), 0.045f, rubberMat, false);
            Pipe("Cable_R2_HV_Hazard",   t, new Vector3(-7.5f + 0.05f, yTray + 0.03f, -7.5f), new Vector3(-7.5f + 0.05f, yTray + 0.03f, -2.5f), 0.040f, hazardMat, false);

            // Room 3 Branch (Cryo Lab Feed, North-South along x = -5.0f from z = -4.5f to z = 1.0f)
            Cube("CableTray_R3_Rail_E", t, new Vector3(-5.0f + 0.22f, yTray, -1.75f), new Vector3(0.04f, 0.08f, 5.5f), wallMat, false);
            Cube("CableTray_R3_Rail_W", t, new Vector3(-5.0f - 0.22f, yTray, -1.75f), new Vector3(0.04f, 0.08f, 5.5f), wallMat, false);
            for (float z = -4.2f; z <= 0.8f; z += 0.5f)
            {
                Cube("CableTray_R3_Rung_" + (int)(z * 10), t,
                     new Vector3(-5.0f, yTray - 0.03f, z),
                     new Vector3(0.40f, 0.02f, 0.04f), wallMat, false);
            }
            Pipe("Cable_R3_CryoFluid_Pipe", t, new Vector3(-5.0f - 0.05f, yTray + 0.04f, -4.5f), new Vector3(-5.0f - 0.05f, yTray + 0.04f, 1.0f), 0.050f, "Assets/Materials/Mat_FrostCryo_PBR.mat", false);
            Pipe("Cable_R3_Laser_Copper",   t, new Vector3(-5.0f + 0.05f, yTray + 0.03f, -4.5f), new Vector3(-5.0f + 0.05f, yTray + 0.03f, 1.0f), 0.035f, "Assets/Materials/Mat_Copper_PBR.mat", false);
        }

        // ═══════════════════════════════════════════════════════════════
        //  FACILITY CAUTION PLACARDS & WARNING STRIPES DRESSING
        // ═══════════════════════════════════════════════════════════════
        static void CreateFacilityCautionPlacardsAndStripes(Transform root)
        {
            var grp = new GameObject("Facility_Caution_Placards_And_Stripes");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var hazardMat = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var yellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";

            // 1. High-Visibility Caution Placards Across Key Doors and Stations
            // Door 1 (Security Command Hub East doorway)
            CreatePlacard(t, "Placard_Room1_Security", new Vector3(3.46f, 2.2f, -4.5f), new Vector3(0f, 90f, 0f),
                          new Vector2(0.65f, 0.25f), "ZONE D: SECURITY COMMAND\nAUTHORIZED PERSONNEL ONLY", Color.black, hazardMat);

            // Door 2 (Power Substation West doorway)
            CreatePlacard(t, "Placard_Room2_Substation", new Vector3(-5.5f, 2.2f, 1.16f), Vector3.zero,
                          new Vector2(0.65f, 0.25f), "ZONE B: POWER SUBSTATION\nDANGER: 480V ARC FLASH", Color.black, hazardMat);

            // Door 3 (Cryo-Cooling Lab North doorway)
            CreatePlacard(t, "Placard_Room3_CryoLab", new Vector3(0f, 2.2f, 1.16f), Vector3.zero,
                          new Vector2(0.65f, 0.25f), "ZONE C: CRYO-OPTICS LAB\nCLASS 4 COHERENT LASER", Color.black, hazardMat);

            // Laser Emitter Station (Room 3)
            CreatePlacard(t, "Placard_Laser_Hazard", new Vector3(-6.2f, 2.2f, 2.5f), new Vector3(0f, 90f, 0f),
                          new Vector2(0.70f, 0.28f), "WARNING: LASER RADIATION\nAVOID DIRECT EYE EXPOSURE", Color.black, hazardMat);

            // Cryo Heat Exchanger Station (Room 3)
            CreatePlacard(t, "Placard_Cryo_Hazard", new Vector3(3.4f, 2.0f, 2.6f), new Vector3(0f, -90f, 0f),
                          new Vector2(0.65f, 0.25f), "CAUTION: CRYOGENIC FLUID\nFROSTBITE HAZARD - 77 K", Color.black, hazardMat);

            // Quantum Core Containment (Room 4)
            CreatePlacard(t, "Placard_Core_Containment", new Vector3(0f, 2.8f, 2.8f), new Vector3(0f, 180f, 0f),
                          new Vector2(0.75f, 0.28f), "ZONE 4: QUANTUM CORE\nMAGNETIC CONTAINMENT FIELD", Color.black, hazardMat);

            // Zone A Heavy Blast Door (Room 4 South Wall)
            CreatePlacard(t, "Placard_BlastDoor_ZoneA", new Vector3(0f, 4.35f, -7.88f), Vector3.zero,
                          new Vector2(0.85f, 0.25f), "ZONE A: BLAST LOCK SYSTEM\nPNEUMATIC/HYDRAULIC INTERLOCK", Color.black, hazardMat);

            // Zone E Decompression Chamber (Room 5 Airlock)
            CreatePlacard(t, "Placard_Airlock_ZoneE", new Vector3(0f, 2.5f, -9.18f), Vector3.zero,
                          new Vector2(0.75f, 0.25f), "ZONE E: DECOMPRESSION AIRLOCK\nEMERGENCY EVACUATION HATCH", Color.black, hazardMat);

            // 2. Additional Warning Safety Stripes (Safety Demarcation Envelopes)
            // Power Substation generator approach warning stripe
            Cube("Stripe_Substation_Approach", t, new Vector3(-6.5f, 0.008f, -1.2f), new Vector3(2.8f, 0.002f, 0.10f), yellowMat, false);
            // Cryo lab optical array approach warning stripes
            Cube("Stripe_Cryo_Safety_West", t, new Vector3(-6.0f, 0.008f, 4.4f), new Vector3(0.10f, 0.002f, 3.8f), yellowMat, false);
            Cube("Stripe_Cryo_Safety_East", t, new Vector3( 3.0f, 0.008f, 4.4f), new Vector3(0.10f, 0.002f, 3.8f), yellowMat, false);
            // Core containment perimeter safety border
            Cube("Stripe_Core_Perimeter_N", t, new Vector3(0f, 0.008f,  2.2f), new Vector3(4.4f, 0.002f, 0.10f), yellowMat, false);
            Cube("Stripe_Core_Perimeter_S", t, new Vector3(0f, 0.008f, -2.2f), new Vector3(4.4f, 0.002f, 0.10f), yellowMat, false);
        }

        // ═══════════════════════════════════════════════════════════════
        //  12. ROOM 2 — POWER SUBSTATION (ELABORATE STORYTELLING)
        // ═══════════════════════════════════════════════════════════════
        static void CreateRoom2ElaborateStorytelling(Transform root)
        {
            var grp = new GameObject("Room2_Elaborate_Storytelling");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var wallMat         = "Assets/Materials/Mat_Metal_Wall.mat";
            var genMat          = "Assets/Materials/Mat_Generator_Panel.mat";
            var hazardMat       = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var greenMat        = "Assets/Materials/Mat_LED_Green.mat";
            var redMat          = "Assets/Materials/Mat_LED_Red.mat";
            var powderMat       = "Assets/Materials/Mat_PowderCoat_Black.mat";
            var copperMat       = "Assets/Materials/Mat_Copper_PBR.mat";
            var rubberMat       = "Assets/Materials/Mat_Industrial_Rubber.mat";
            var hazardYellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";

            // 1. High-Voltage Step-Up Transformer with Porcelain Ceramic Bushings
            var tfPos = new Vector3(-7.2f, 0f, -6.2f);
            var tfGo = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_TransformerBox.obj", PrimitiveType.Cube,
                "Substation_Transformer", t, tfPos + new Vector3(0f, 0.9f, 0f),
                Vector3.zero, new Vector3(1.4f, 1.8f, 1.2f), powderMat, true);

            // Radiator cooling fins on East and West sides
            for (int f = -3; f <= 3; f++)
            {
                Cube($"TFin_East_{f}", tfGo.transform, new Vector3(0.52f, 0f, f * 0.15f), new Vector3(0.08f, 0.75f, 0.02f), powderMat, false);
                Cube($"TFin_West_{f}", tfGo.transform, new Vector3(-0.52f, 0f, f * 0.15f), new Vector3(0.08f, 0.75f, 0.02f), powderMat, false);
            }

            // 3 Stepped Porcelain Insulator Bushings on top
            for (int b = -1; b <= 1; b++)
            {
                Vector3 bLocal = new Vector3(b * 0.35f, 1.05f, 0f);
                var bBase = Cylinder($"Bushing_Base_{b}", tfGo.transform, bLocal, Vector3.zero, new Vector3(0.18f, 0.08f, 0.18f), wallMat, false);

                // 4 stepped shed rings
                for (int s = 0; s < 4; s++)
                {
                    float yRing = 0.08f + s * 0.07f;
                    float diam = 0.16f - s * 0.02f;
                    Cylinder($"Bushing_Shed_{b}_{s}", bBase.transform, new Vector3(0f, yRing, 0f), Vector3.zero, new Vector3(diam, 0.025f, diam), wallMat, false);
                }

                // Electrode terminal & spark horn
                Cylinder($"Bushing_Stud_{b}", bBase.transform, new Vector3(0f, 0.38f, 0f), Vector3.zero, new Vector3(0.03f, 0.10f, 0.03f), copperMat, false);
                Cube($"Spark_Horn_{b}", bBase.transform, new Vector3(0.05f, 0.38f, 0f), new Vector3(0.08f, 0.015f, 0.015f), hazardYellowMat, false);
            }

            // Oil Conservator Tank on top rear
            Cylinder("Transformer_Conservator", tfGo.transform, new Vector3(0f, 1.15f, -0.35f), new Vector3(0f, 0f, 90f), new Vector3(0.24f, 0.55f, 0.24f), powderMat, false);

            // Grounding copper bus bar to floor
            Pipe("Transformer_Ground_Strap", t, tfPos + new Vector3(0.6f, 0.2f, -0.5f), tfPos + new Vector3(0.8f, 0.02f, -0.5f), 0.03f, copperMat, false);

            // Hazard Placard on Transformer front
            CreatePlacard(tfGo.transform, "Transformer_Hazard_Sign", new Vector3(0f, 0.15f, 0.52f), Vector3.zero,
                          new Vector2(0.65f, 0.35f), "DANGER: HIGH VOLTAGE\n10,000 VOLTS - ARC FLASH\nAUTHORIZED SERVICE ONLY", Color.black, hazardMat);

            // 2. Battery Charging Racks (South wall of Room 2)
            var bRackGo = new GameObject("Battery_Charging_Racks");
            bRackGo.transform.SetParent(t, false);
            bRackGo.transform.localPosition    = new Vector3(-5.2f, 0f, -7.8f);
            bRackGo.transform.localEulerAngles = Vector3.zero;

            // Heavy 3-tier steel shelving frame
            Cube("BRack_Frame_L", bRackGo.transform, new Vector3(-1.05f, 1.1f, 0f), new Vector3(0.08f, 2.2f, 0.55f), powderMat, true);
            Cube("BRack_Frame_R", bRackGo.transform, new Vector3( 1.05f, 1.1f, 0f), new Vector3(0.08f, 2.2f, 0.55f), powderMat, true);
            Cube("BRack_Frame_T", bRackGo.transform, new Vector3( 0f, 2.2f, 0f),    new Vector3(2.18f, 0.08f, 0.55f), powderMat, true);

            for (int tier = 0; tier < 3; tier++)
            {
                float yShelf = 0.45f + tier * 0.70f;
                Cube($"BRack_Shelf_{tier}", bRackGo.transform, new Vector3(0f, yShelf, 0f), new Vector3(2.1f, 0.05f, 0.52f), powderMat, false);

                // 2 battery charging modules per tier
                for (int m = -1; m <= 1; m += 2)
                {
                    var bat = Cube($"Charging_Battery_{tier}_{m}", bRackGo.transform,
                                   new Vector3(m * 0.52f, yShelf + 0.24f, 0f),
                                   new Vector3(0.72f, 0.42f, 0.45f), genMat, true);

                    // Caution hazard band across battery
                    Cube($"Bat_Band_{tier}_{m}", bat.transform, new Vector3(0f, 0f, 0f), new Vector3(1.02f, 0.15f, 1.02f), hazardYellowMat, false);

                    // Charging status indicator LEDs
                    var led = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    led.name = $"Bat_LED_{tier}_{m}";
                    Object.DestroyImmediate(led.GetComponent<Collider>());
                    led.transform.SetParent(bat.transform, false);
                    led.transform.localPosition = new Vector3(0.35f, 0.35f, 0.52f);
                    led.transform.localScale    = new Vector3(0.08f, 0.08f, 0.08f);
                    var lmr = led.GetComponent<MeshRenderer>();
                    lmr.sharedMaterial = LoadMaterial((tier == 0) ? greenMat : redMat);

                    // Charging cable from top bus bar
                    Pipe($"Bat_Cable_{tier}_{m}", bRackGo.transform,
                         new Vector3(m * 0.52f, 2.15f, 0f),
                         new Vector3(m * 0.52f, yShelf + 0.45f, 0f), 0.025f, rubberMat, false);
                }
            }

            CreatePlacard(bRackGo.transform, "BRack_Placard", new Vector3(0f, 2.32f, 0f), Vector3.zero,
                          new Vector2(1.2f, 0.15f), "EMERGENCY BACKUP BATTERY ARRAY - 480V DC BUS", Color.black, hazardMat);

            // 3. Floor Cable Trenches with Metal Grates
            var trGo = new GameObject("Floor_Cable_Trench");
            trGo.transform.SetParent(t, false);
            trGo.transform.localPosition = Vector3.zero;

            // Trench curbs running from x = -7.4f to -5.0f along z = -4.8f
            Cube("Trench_Curb_N", trGo.transform, new Vector3(-6.2f, 0.035f, -4.60f), new Vector3(2.4f, 0.05f, 0.05f), hazardYellowMat, false);
            Cube("Trench_Curb_S", trGo.transform, new Vector3(-6.2f, 0.035f, -5.00f), new Vector3(2.4f, 0.05f, 0.05f), hazardYellowMat, false);

            // 4 Metal cross grates
            for (int g = 0; g < 4; g++)
            {
                float xGrate = -7.1f + g * 0.6f;
                var grate = Cube($"Trench_Grate_{g}", trGo.transform,
                                 new Vector3(xGrate, 0.025f, -4.80f),
                                 new Vector3(0.55f, 0.02f, 0.36f), wallMat, false);

                // Slot openings
                for (int sl = -2; sl <= 2; sl++)
                {
                    Cube($"Grate_Slot_{g}_{sl}", grate.transform,
                         new Vector3(0f, 0.52f, sl * 0.16f),
                         new Vector3(0.85f, 0.1f, 0.05f), hazardMat, false);
                }
            }

            // High-voltage cables laying inside trench
            Pipe("Trench_Cable_1", trGo.transform, new Vector3(-7.4f, 0.015f, -4.75f), new Vector3(-5.0f, 0.015f, -4.75f), 0.04f, rubberMat, false);
            Pipe("Trench_Cable_2", trGo.transform, new Vector3(-7.4f, 0.015f, -4.85f), new Vector3(-5.0f, 0.015f, -4.85f), 0.04f, hazardYellowMat, false);

            // 4. Warning Placards on Walls
            CreatePlacard(t, "Sign_Substation_Main", new Vector3(-8.62f, 2.5f, -4.5f), new Vector3(0f, 90f, 0f),
                          new Vector2(0.8f, 0.4f), "SUBSTATION 02\nLOCKOUT / TAGOUT REQUIRED\nARC FLASH BOUNDARY 10FT", Color.black, hazardMat);

            CreatePlacard(t, "Sign_HighVoltage_North", new Vector3(-6.0f, 2.6f, 1.18f), Vector3.zero,
                          new Vector2(0.7f, 0.35f), "CAUTION: HIGH VOLTAGE BUSBARS\nAUTHORIZED PERSONNEL ONLY", Color.black, hazardMat);
        }

        // ═══════════════════════════════════════════════════════════════
        //  13. ROOM 3 — CRYO-COOLING LAB (ELABORATE STORYTELLING)
        // ═══════════════════════════════════════════════════════════════
        static void CreateRoom3ElaborateStorytelling(Transform root)
        {
            var grp = new GameObject("Room3_Elaborate_Storytelling");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var wallMat         = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat       = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var coreGlow        = "Assets/Materials/Mat_Core_Glow.mat";
            var screenMat       = "Assets/Materials/Mat_Computer_Screen.mat";
            var frostMat        = "Assets/Materials/Mat_FrostCryo_PBR.mat";
            var brassMat        = "Assets/Materials/Mat_Brass_PBR.mat";
            var chromeMat       = "Assets/Materials/Mat_Chrome_PBR.mat";
            var dialMat         = "Assets/Materials/Mat_GaugeDial_PBR.mat";
            var rubberMat       = "Assets/Materials/Mat_Industrial_Rubber.mat";
            var hazardYellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";

            // 1. Cryo Dewar Tanks (Placed safely along perimeter walls away from laser path)
            Vector3[] dewarPos = {
                new Vector3(-7.4f, 0f, 7.2f),
                new Vector3(-7.4f, 0f, 4.2f),
                new Vector3( 5.5f, 0f, 7.2f)
            };

            for (int i = 0; i < dewarPos.Length; i++)
            {
                var dGo = CreateAssetModelOrPrimitive(
                    "Assets/Models/Model_CryoDewar.obj", PrimitiveType.Cylinder,
                    "Cryo_Dewar_0" + (i + 1), t, dewarPos[i] + new Vector3(0f, 0.7f, 0f),
                    Vector3.zero, new Vector3(0.68f, 1.4f, 0.68f), wallMat, true);

                // Domed top cap with cryogenic frost
                var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                dome.name = $"Dewar_Dome_{i}";
                Object.DestroyImmediate(dome.GetComponent<Collider>());
                dome.transform.SetParent(dGo.transform, false);
                dome.transform.localPosition = new Vector3(0f, 0.5f, 0f);
                dome.transform.localScale    = new Vector3(1.0f, 0.4f, 1.0f);
                dome.GetComponent<MeshRenderer>().sharedMaterial = LoadMaterial(frostMat);

                // Neck collar & handles
                Cylinder($"Dewar_Neck_{i}", dGo.transform, new Vector3(0f, 0.72f, 0f), Vector3.zero, new Vector3(0.35f, 0.18f, 0.35f), frostMat, false);
                Cube($"Dewar_Handle_L_{i}", dGo.transform, new Vector3(-0.4f, 0.65f, 0f), new Vector3(0.12f, 0.04f, 0.08f), hazardYellowMat, false);
                Cube($"Dewar_Handle_R_{i}", dGo.transform, new Vector3( 0.4f, 0.65f, 0f), new Vector3(0.12f, 0.04f, 0.08f), hazardYellowMat, false);

                // Valves & pressure gauge (brass & polished chrome)
                Cylinder($"Dewar_Valve_Fill_{i}", dGo.transform, new Vector3(-0.15f, 0.85f, 0f), Vector3.zero, new Vector3(0.06f, 0.08f, 0.06f), brassMat, false);
                Cylinder($"Dewar_Valve_Vent_{i}", dGo.transform, new Vector3( 0.15f, 0.85f, 0f), Vector3.zero, new Vector3(0.06f, 0.08f, 0.06f), brassMat, false);
                Cylinder($"Dewar_Pressure_Dial_Rim_{i}", dGo.transform, new Vector3(0f, 0.75f, 0.22f), new Vector3(0f, 0f, 90f), new Vector3(0.13f, 0.018f, 0.13f), chromeMat, false);
                Cylinder($"Dewar_Pressure_Dial_{i}", dGo.transform, new Vector3(0f, 0.75f, 0.23f), new Vector3(0f, 0f, 90f), new Vector3(0.11f, 0.02f, 0.11f), dialMat, false);

                // Base caster transport ring
                Cylinder($"Dewar_Base_Ring_{i}", dGo.transform, new Vector3(0f, -0.48f, 0f), Vector3.zero, new Vector3(1.15f, 0.06f, 1.15f), wallMat, false);

                // Flexible transfer hose to wall/overhead
                Pipe($"Dewar_Hose_{i}", t, dewarPos[i] + new Vector3(0f, 1.55f, 0f), dewarPos[i] + new Vector3(0f, 3.2f, 0f), 0.045f, rubberMat, false);

                CreatePlacard(dGo.transform, $"Dewar_Sign_{i}", new Vector3(0f, 0f, 0.52f), Vector3.zero,
                              new Vector2(0.45f, 0.22f), "LIQUID NITROGEN\nLN2 -196°C", Color.white, hazardMat);
            }

            // 2. Frosted Overhead Manifold Branches with Condensation Drip Particles
            var mfdGo = new GameObject("Overhead_Frosted_Manifold");
            mfdGo.transform.SetParent(t, false);
            mfdGo.transform.localPosition = new Vector3(0f, 3.85f, 5.0f);

            // Overhead header pipe (at y = 3.85m, well above laser raycast)
            Pipe("Manifold_Header_Pipe", mfdGo.transform, new Vector3(-6.0f, 0f, 0f), new Vector3(3.0f, 0f, 0f), 0.14f, frostMat, false);

            for (float px = -5.0f; px <= 2.5f; px += 2.5f)
            {
                PipeFlange($"Manifold_Flange_{px}", mfdGo.transform, new Vector3(px, 0f, 0f), Vector3.right, 0.14f, brassMat);
                // Frost drop branch
                Pipe($"Manifold_Drop_{px}", mfdGo.transform, new Vector3(px, 0f, 0f), new Vector3(px, -0.45f, 0f), 0.10f, frostMat, false);
                Cylinder($"Manifold_ValveWheel_{px}", mfdGo.transform, new Vector3(px, -0.45f, 0.12f), new Vector3(90f, 0f, 0f), new Vector3(0.20f, 0.02f, 0.20f), hazardYellowMat, false);
            }

            // Condensation Drip Particle Systems
            MakeParticles(mfdGo.transform, "Condensation_Drip_L", new Vector3(-2.5f, -0.5f, 0f), new Color(0.6f, 0.9f, 1.0f, 0.6f), 3f);
            MakeParticles(mfdGo.transform, "Condensation_Drip_R", new Vector3( 1.5f, -0.5f, 0f), new Color(0.6f, 0.9f, 1.0f, 0.6f), 3f);

            // 3. Laser Hazard Acrylic Shields
            // CRITICAL: Must not block laser raycast!
            // We position them outside the beam corridors AND set layer = 2 (Ignore Raycast) with NO BoxCollider.
            CreateLaserAcrylicShield(t, "Laser_AcrylicShield_01", new Vector3(-4.3f, 1.1f, 4.35f), Vector3.zero, new Vector2(1.8f, 1.4f));
            CreateLaserAcrylicShield(t, "Laser_AcrylicShield_02", new Vector3(-1.5f, 1.1f, 5.1f), new Vector3(0f, 90f, 0f), new Vector2(1.8f, 1.4f));

            // 4. Floor Drainage Grates
            Cube("DrainGrate_Coolant_Receiver", t, new Vector3(2.5f, 0.015f, 1.9f), new Vector3(1.2f, 0.02f, 0.6f), wallMat, false);
            Cube("DrainGrate_Dewars_West",      t, new Vector3(-7.4f, 0.015f, 5.5f), new Vector3(0.8f, 0.02f, 2.5f), wallMat, false);
        }

        static void CreateLaserAcrylicShield(Transform parent, string name, Vector3 pos, Vector3 rot, Vector2 size)
        {
            var shieldGo = new GameObject(name);
            shieldGo.transform.SetParent(parent, false);
            shieldGo.transform.localPosition    = pos;
            shieldGo.transform.localEulerAngles = rot;
            shieldGo.layer = 2; // Ignore Raycast layer!

            var wallMat   = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var glassMat  = "Assets/Materials/Mat_Laser_Beam.mat";

            // Support stanchions
            var stL = Pipe("Shield_Stanchion_L", shieldGo.transform, new Vector3(-size.x * 0.5f, -size.y * 0.5f, 0f), new Vector3(-size.x * 0.5f, size.y * 0.5f, 0f), 0.04f, wallMat, false);
            stL.layer = 2;
            var stR = Pipe("Shield_Stanchion_R", shieldGo.transform, new Vector3( size.x * 0.5f, -size.y * 0.5f, 0f), new Vector3( size.x * 0.5f, size.y * 0.5f, 0f), 0.04f, wallMat, false);
            stR.layer = 2;

            // Clamping rails top & bottom
            var rTop = Cube("Shield_Rail_Top", shieldGo.transform, new Vector3(0f,  size.y * 0.5f, 0f), new Vector3(size.x, 0.05f, 0.04f), wallMat, false);
            rTop.layer = 2;
            var rBot = Cube("Shield_Rail_Bot", shieldGo.transform, new Vector3(0f, -size.y * 0.5f, 0f), new Vector3(size.x, 0.05f, 0.04f), wallMat, false);
            rBot.layer = 2;

            // Transparent acrylic panel (NO collider, layer 2)
            var pane = Cube("Shield_Acrylic_Pane", shieldGo.transform, Vector3.zero, new Vector3(size.x - 0.08f, size.y - 0.08f, 0.01f), glassMat, false);
            pane.layer = 2;

            // Caution border tape
            var caution = Cube("Shield_Caution_Tape", shieldGo.transform, new Vector3(0f, size.y * 0.42f, 0.008f), new Vector3(size.x - 0.08f, 0.08f, 0.012f), hazardMat, false);
            caution.layer = 2;

            foreach (Transform ch in shieldGo.GetComponentsInChildren<Transform>(true))
                ch.gameObject.layer = 2;
        }

        // ═══════════════════════════════════════════════════════════════
        //  14. ROOM 4 — CENTRAL QUANTUM REACTOR HUB (ELABORATE STORYTELLING)
        // ═══════════════════════════════════════════════════════════════
        static void CreateRoom4ElaborateStorytelling(Transform root)
        {
            var grp = new GameObject("Room4_Elaborate_Storytelling");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var wallMat         = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat       = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var coreGlow        = "Assets/Materials/Mat_Core_Glow.mat";
            var powderMat       = "Assets/Materials/Mat_PowderCoat_Black.mat";
            var hazardYellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";
            var copperMat       = "Assets/Materials/Mat_Copper_PBR.mat";
            var rubberMat       = "Assets/Materials/Mat_Industrial_Rubber.mat";

            // 1. Overhead Gantry Crane Hoist suspended from ceiling beams
            // Suspended at y = 5.2m spanning across x = [-2.8f .. 2.8f] at z = -0.5f
            var gantryGo = new GameObject("Overhead_Gantry_Crane");
            gantryGo.transform.SetParent(t, false);
            gantryGo.transform.localPosition = new Vector3(0f, 5.2f, -0.5f);

            // Dual heavy steel I-beam gantry bridge
            Cube("Gantry_Beam_North", gantryGo.transform, new Vector3(0f, 0f,  0.45f), new Vector3(6.5f, 0.35f, 0.20f), powderMat, false);
            Cube("Gantry_Beam_South", gantryGo.transform, new Vector3(0f, 0f, -0.45f), new Vector3(6.5f, 0.35f, 0.20f), powderMat, false);

            // End carriages with track wheels
            Cube("Gantry_EndTruck_West", gantryGo.transform, new Vector3(-3.2f, 0.05f, 0f), new Vector3(0.35f, 0.40f, 1.25f), powderMat, false);
            Cube("Gantry_EndTruck_East", gantryGo.transform, new Vector3( 3.2f, 0.05f, 0f), new Vector3(0.35f, 0.40f, 1.25f), powderMat, false);

            // Traveling Trolley Carriage in center
            var trolley = CreateAssetModelOrPrimitive(
                "Assets/Models/Model_OverheadGantry.obj", PrimitiveType.Cube,
                "Gantry_Trolley_Carriage", gantryGo.transform, Vector3.zero,
                Vector3.zero, new Vector3(1.1f, 0.45f, 0.95f), powderMat, false);

            // Motor drive & grooved cable drum
            Cylinder("Gantry_Motor_Housing", trolley.transform, new Vector3(-0.35f, 0.25f, 0f), Vector3.zero, new Vector3(0.32f, 0.35f, 0.32f), powderMat, false);
            Cylinder("Gantry_Cable_Drum", trolley.transform, new Vector3(0.15f, 0.20f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.30f, 0.45f, 0.30f), hazardYellowMat, false);

            // Heavy braided steel wire ropes hanging down
            Pipe("Hoist_Cable_L", gantryGo.transform, new Vector3(-0.15f, -0.1f, 0f), new Vector3(-0.15f, -2.4f, 0f), 0.035f, rubberMat, false);
            Pipe("Hoist_Cable_R", gantryGo.transform, new Vector3( 0.15f, -0.1f, 0f), new Vector3( 0.15f, -2.4f, 0f), 0.035f, rubberMat, false);

            // Heavy forged Crane Hook Block at y = 2.5m (hovering over reactor core)
            var hookGo = new GameObject("Crane_Hook_Block");
            hookGo.transform.SetParent(gantryGo.transform, false);
            hookGo.transform.localPosition = new Vector3(0f, -2.5f, 0f);

            Cube("Hook_Sheave_Housing", hookGo.transform, Vector3.zero, new Vector3(0.45f, 0.35f, 0.28f), hazardYellowMat, false);
            Cylinder("Hook_Shank", hookGo.transform, new Vector3(0f, -0.25f, 0f), Vector3.zero, new Vector3(0.08f, 0.18f, 0.08f), powderMat, false);
            Cylinder("Hook_Curved_Throat", hookGo.transform, new Vector3(0f, -0.42f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.24f, 0.08f, 0.24f), hazardYellowMat, false);
            Cube("Hook_Tip", hookGo.transform, new Vector3(0.12f, -0.32f, 0f), new Vector3(0.08f, 0.18f, 0.08f), hazardYellowMat, false);

            CreatePlacard(gantryGo.transform, "Gantry_Capacity_Sign", new Vector3(0f, 0.22f, 0.56f), Vector3.zero,
                          new Vector2(1.6f, 0.20f), "OVERHEAD GANTRY CRANE - 50 TON CAPACITY", Color.black, hazardMat);

            // 2. Toroidal Magnetic Containment Coil Rings around Core Pedestal
            var toroidGrp = new GameObject("Core_Magnetic_Toroids");
            toroidGrp.transform.SetParent(t, false);
            toroidGrp.transform.localPosition = Vector3.zero;

            float[] toroidY = { 0.42f, 0.82f };
            float[] toroidR = { 1.55f, 1.45f };

            for (int r = 0; r < 2; r++)
            {
                float yLvl = toroidY[r];
                float rad  = toroidR[r];

                // 12 radial copper coil segments per ring
                for (int i = 0; i < 12; i++)
                {
                    float ang = i * (360f / 12f) * Mathf.Deg2Rad;
                    Vector3 cPos = new Vector3(Mathf.Cos(ang) * rad, yLvl, Mathf.Sin(ang) * rad);
                    var coil = Cube($"Toroid_{r}_Coil_{i}", toroidGrp.transform, cPos, new Vector3(0.18f, 0.15f, 0.18f), copperMat, false);
                    coil.transform.localEulerAngles = new Vector3(0f, -i * 30f, 0f);
                }

                // 4 Magnetic field emitter nodes
                for (int n = 0; n < 4; n++)
                {
                    float nAng = (n * 90f + 45f) * Mathf.Deg2Rad;
                    Vector3 nPos = new Vector3(Mathf.Cos(nAng) * rad, yLvl, Mathf.Sin(nAng) * rad);
                    var node = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    node.name = $"Magnetic_EmitterNode_{r}_{n}";
                    Object.DestroyImmediate(node.GetComponent<Collider>());
                    node.transform.SetParent(toroidGrp.transform, false);
                    node.transform.localPosition = nPos;
                    node.transform.localScale    = new Vector3(0.12f, 0.12f, 0.12f);
                    node.GetComponent<MeshRenderer>().sharedMaterial = LoadMaterial(coreGlow);
                }
            }

            // 3. Safety Handrails with Yellow Kick-Plates surrounding Reactor Pit
            // CRITICAL: We leave wide open walkway gates (no colliders) on North, South, East, West!
            CreateReactorSafetyHandrails(t);

            // 4. Floor Maintenance Access Grates surrounding core
            Vector3[] gratePos = {
                new Vector3(-1.8f, 0.012f,  0f),
                new Vector3( 1.8f, 0.012f,  0f),
                new Vector3( 0f,   0.012f,  1.8f),
                new Vector3( 0f,   0.012f, -1.8f)
            };
            for (int i = 0; i < gratePos.Length; i++)
            {
                var mgr = Cube($"Core_FloorGrate_{i}", t, gratePos[i], new Vector3(1.0f, 0.015f, 1.0f), wallMat, false);
                // Subtle under-floor cyan glow indicator
                Cube($"Grate_Glow_{i}", mgr.transform, new Vector3(0f, -0.4f, 0f), new Vector3(0.8f, 0.05f, 0.8f), coreGlow, false);
            }
        }

        static void CreateReactorSafetyHandrails(Transform parent)
        {
            var railGrp = new GameObject("Reactor_Safety_Handrails");
            railGrp.transform.SetParent(parent, false);
            var t = railGrp.transform;

            var wallMat         = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardYellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";

            // Handrail segments placed along the 4 corners:
            // Top rail at y = 1.05m, mid rail at y = 0.55m, yellow kick-plate at y = 0.08m
            // 4 Corner L-sections: NW, NE, SW, SE
            Vector2[] cornerSigns = {
                new Vector2(-1f,  1f), // NW
                new Vector2( 1f,  1f), // NE
                new Vector2(-1f, -1f), // SW
                new Vector2( 1f, -1f)  // SE
            };

            for (int c = 0; c < 4; c++)
            {
                float sx = cornerSigns[c].x;
                float sz = cornerSigns[c].y;

                // Corner post
                Pipe($"Rail_Post_Corner_{c}", t, new Vector3(sx * 2.3f, 0.02f, sz * 2.3f), new Vector3(sx * 2.3f, 1.1f, sz * 2.3f), 0.05f, wallMat, true);

                // Arm along X toward gate
                Pipe($"Rail_Top_X_{c}", t, new Vector3(sx * 2.3f, 1.05f, sz * 2.3f), new Vector3(sx * 1.2f, 1.05f, sz * 2.3f), 0.045f, wallMat, true);
                Pipe($"Rail_Mid_X_{c}", t, new Vector3(sx * 2.3f, 0.55f, sz * 2.3f), new Vector3(sx * 1.2f, 0.55f, sz * 2.3f), 0.035f, wallMat, false);
                Cube($"KickPlate_X_{c}", t, new Vector3(sx * 1.75f, 0.08f, sz * 2.3f), new Vector3(1.1f, 0.14f, 0.03f), hazardYellowMat, false);

                // End post along X
                Pipe($"Rail_Post_XEnd_{c}", t, new Vector3(sx * 1.2f, 0.02f, sz * 2.3f), new Vector3(sx * 1.2f, 1.1f, sz * 2.3f), 0.05f, wallMat, true);

                // Arm along Z toward gate
                Pipe($"Rail_Top_Z_{c}", t, new Vector3(sx * 2.3f, 1.05f, sz * 2.3f), new Vector3(sx * 2.3f, 1.05f, sz * 1.2f), 0.045f, wallMat, true);
                Pipe($"Rail_Mid_Z_{c}", t, new Vector3(sx * 2.3f, 0.55f, sz * 2.3f), new Vector3(sx * 2.3f, 0.55f, sz * 1.2f), 0.035f, wallMat, false);
                Cube($"KickPlate_Z_{c}", t, new Vector3(sx * 2.3f, 0.08f, sz * 1.75f), new Vector3(0.03f, 0.14f, 1.1f), hazardYellowMat, false);

                // End post along Z
                Pipe($"Rail_Post_ZEnd_{c}", t, new Vector3(sx * 2.3f, 0.02f, sz * 1.2f), new Vector3(sx * 2.3f, 1.1f, sz * 1.2f), 0.05f, wallMat, true);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  15. ROOM 5 — DECOMPRESSION CHAMBER (ELABORATE STORYTELLING)
        // ═══════════════════════════════════════════════════════════════
        static void CreateRoom5ElaborateStorytelling(Transform root)
        {
            var grp = new GameObject("Room5_Elaborate_Storytelling");
            grp.transform.SetParent(root, false);
            grp.transform.localPosition = new Vector3(0f, 0f, -12.5f);
            var t = grp.transform;

            var wallMat         = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat       = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var bioMat          = "Assets/Materials/Mat_Biohazard_Sign.mat";
            var greenMat        = "Assets/Materials/Mat_LED_Green.mat";
            var screenMat       = "Assets/Materials/Mat_Computer_Screen.mat";
            var brassMat        = "Assets/Materials/Mat_Brass_PBR.mat";
            var chromeMat       = "Assets/Materials/Mat_Chrome_PBR.mat";
            var dialMat         = "Assets/Materials/Mat_GaugeDial_PBR.mat";
            var hazardYellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";

            // 1. Wall Decontamination Shower Heads
            // Unit 1: East wall at local (3.42f, 2.6f, 0f)
            CreateDeconShowerUnit(t, "Decon_Shower_East", new Vector3(3.42f, 2.6f, 0f), new Vector3(0f, -90f, 0f));
            // Unit 2: North wall at local (1.8f, 2.6f, 3.42f)
            CreateDeconShowerUnit(t, "Decon_Shower_North", new Vector3(1.8f, 2.6f, 3.42f), new Vector3(0f, 180f, 0f));

            // 2. Chemical Neutralizer Tanks (South wall, local z = -3.2f)
            float[] tankX = { -1.5f, 1.5f };
            for (int k = 0; k < 2; k++)
            {
                var tkPos = new Vector3(tankX[k], 1.1f, -3.2f);
                var tk = Cylinder($"Chemical_Agent_Tank_{k + 1}", t, tkPos, Vector3.zero,
                                  new Vector3(0.65f, 0.9f, 0.65f), wallMat, true);

                // Domed cap
                var tkDome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                tkDome.name = $"Tank_Dome_{k}";
                Object.DestroyImmediate(tkDome.GetComponent<Collider>());
                tkDome.transform.SetParent(tk.transform, false);
                tkDome.transform.localPosition = new Vector3(0f, 0.5f, 0f);
                tkDome.transform.localScale    = new Vector3(1.0f, 0.35f, 1.0f);
                tkDome.GetComponent<MeshRenderer>().sharedMaterial = LoadMaterial(wallMat);

                // Liquid level sight glass
                Cube($"Tank_SightGlass_{k}", tk.transform, new Vector3(0f, 0f, 0.52f),
                     new Vector3(0.08f, 0.70f, 0.04f), greenMat, false);

                // Pressure relief valve & gauge on top (machined brass & polished chrome)
                Cylinder($"Tank_PRV_{k}", tk.transform, new Vector3(0f, 0.65f, 0f), Vector3.zero, new Vector3(0.08f, 0.12f, 0.08f), brassMat, false);
                Cylinder($"Tank_Gauge_Rim_{k}", tk.transform, new Vector3(0.12f, 0.65f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.105f, 0.018f, 0.105f), chromeMat, false);
                Cylinder($"Tank_Gauge_{k}", tk.transform, new Vector3(0.125f, 0.65f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.09f, 0.02f, 0.09f), dialMat, false);

                CreatePlacard(tk.transform, $"Tank_BioPlacard_{k}", new Vector3(0f, 0.25f, 0.52f), Vector3.zero,
                              new Vector2(0.40f, 0.20f), "BIO-NEUTRALIZER 07\nCORROSIVE - CLASS 8", Color.black, bioMat);
            }

            // Pipe manifold connecting the two chemical tanks
            Pipe("Chem_Interconnect_Pipe", t, new Vector3(-1.5f, 1.9f, -3.2f), new Vector3(1.5f, 1.9f, -3.2f), 0.06f, wallMat, false);

            // 3. Biohazard Waste Receptacle Bin (East wall, local x = 2.8f, z = 1.8f)
            var binGo = new GameObject("Biohazard_Waste_Bin");
            binGo.transform.SetParent(t, false);
            binGo.transform.localPosition    = new Vector3(2.8f, 0.45f, 1.8f);
            binGo.transform.localEulerAngles = new Vector3(0f, -90f, 0f);

            Cube("Bin_Body", binGo.transform, Vector3.zero, new Vector3(0.50f, 0.85f, 0.45f), hazardYellowMat, true);
            Cube("Bin_Lid",  binGo.transform, new Vector3(0f, 0.45f, 0f), new Vector3(0.54f, 0.08f, 0.49f), bioMat, false);
            Cube("Bin_FootPedal", binGo.transform, new Vector3(0f, -0.40f, 0.26f), new Vector3(0.20f, 0.04f, 0.10f), wallMat, false);

            CreatePlacard(binGo.transform, "Bin_Sign", new Vector3(0f, 0.05f, 0.235f), Vector3.zero,
                          new Vector2(0.35f, 0.25f), "BIOHAZARD WASTE\nCONTAMINATED SOLIDS ONLY", Color.black, bioMat);

            // 4. Overhead Purge Nozzle Manifold Ring (Suspended at local y = 3.82m)
            var pManifold = new GameObject("Overhead_Purge_Nozzle_Manifold");
            pManifold.transform.SetParent(t, false);
            pManifold.transform.localPosition = new Vector3(0f, 3.82f, 0f);

            float rPurge = 2.0f;
            for (int i = 0; i < 8; i++)
            {
                float ang1 = i * 45f * Mathf.Deg2Rad;
                float ang2 = ((i + 1) % 8) * 45f * Mathf.Deg2Rad;
                Vector3 pA = new Vector3(Mathf.Cos(ang1) * rPurge, 0f, Mathf.Sin(ang1) * rPurge);
                Vector3 pB = new Vector3(Mathf.Cos(ang2) * rPurge, 0f, Mathf.Sin(ang2) * rPurge);

                Pipe($"Purge_Ring_Seg_{i}", pManifold.transform, pA, pB, 0.05f, wallMat, false);

                // Downward angled atomizing spray nozzle (golden brass)
                Cylinder($"Purge_Nozzle_{i}", pManifold.transform, pA,
                         new Vector3(45f, -i * 45f, 0f),
                         new Vector3(0.04f, 0.08f, 0.04f), brassMat, false);
            }

            // Feeder risers connecting ring to ceiling
            Pipe("Purge_Riser_1", pManifold.transform, new Vector3( 1.5f, 0f, 0f), new Vector3( 1.5f, 0.4f, 0f), 0.04f, wallMat, false);
            Pipe("Purge_Riser_2", pManifold.transform, new Vector3(-1.5f, 0f, 0f), new Vector3(-1.5f, 0.4f, 0f), 0.04f, wallMat, false);
        }

        static void CreateDeconShowerUnit(Transform parent, string name, Vector3 pos, Vector3 rot)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition    = pos;
            go.transform.localEulerAngles = rot;

            var wallMat         = "Assets/Materials/Mat_Metal_Wall.mat";
            var hazardMat       = "Assets/Materials/Mat_Hazard_Stripes.mat";
            var hazardYellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";
            var chromeMat       = "Assets/Materials/Mat_Chrome_PBR.mat";

            // Wall mounting flange
            Cube("Shower_WallFlange", go.transform, Vector3.zero, new Vector3(0.18f, 0.18f, 0.03f), wallMat, false);

            // Overhead pipe arm extending out 0.65m
            Pipe("Shower_Arm", go.transform, new Vector3(0f, 0f, 0.02f), new Vector3(0f, 0f, 0.65f), 0.045f, wallMat, false);

            // Perforated deluge shower head pointing downward (Hazard Yellow)
            Cylinder("Shower_Head", go.transform, new Vector3(0f, -0.06f, 0.65f), Vector3.zero, new Vector3(0.30f, 0.04f, 0.30f), hazardYellowMat, false);

            // Emergency pull-rod handle (Polished Chrome)
            Pipe("Shower_PullRod", go.transform, new Vector3(0.12f, 0f, 0.45f), new Vector3(0.12f, -1.0f, 0.45f), 0.015f, chromeMat, false);
            Cylinder("Shower_PullRing", go.transform, new Vector3(0.12f, -1.02f, 0.45f), new Vector3(90f, 0f, 0f), new Vector3(0.10f, 0.015f, 0.10f), chromeMat, false);

            CreatePlacard(go.transform, "Shower_Sign", new Vector3(0f, 0.28f, 0.02f), Vector3.zero,
                          new Vector2(0.40f, 0.15f), "EMERGENCY SHOWER\nDECONTAMINATION DELUGE", Color.black, hazardMat);
        }

        // ═══════════════════════════════════════════════════════════════
        //  16. FACILITY ATMOSPHERIC SPOTLIGHTS & VOLUMETRIC FILL LIGHTING
        // ═══════════════════════════════════════════════════════════════
        static void CreateAtmosphericSpotlightsAndLighting(Transform root)
        {
            var grp = new GameObject("Facility_Atmospheric_Spotlights");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            // ── Room 1: Security Command Hub ──────────────────────────
            // Focused spotlight highlighting research workstation desk & terminal
            AddSpotlight(t, new Vector3(6.2f, 3.6f, -2.5f), new Vector3(75f, 0f, 0f),
                         new Color(0.95f, 0.98f, 1.0f), 1.8f, 6.0f, 45f, "Spotlight_R1_Workstation");

            // Angled accent spotlight highlighting technical blueprints
            AddSpotlight(t, new Vector3(5.0f, 3.2f, -7.2f), new Vector3(50f, 180f, 0f),
                         new Color(0.55f, 0.85f, 1.0f), 1.5f, 5.0f, 48f, "Spotlight_R1_Blueprints");

            // ── Room 2: Power Substation ──────────────────────────────
            // Industrial tungsten spotlight over Auxiliary Generator
            AddSpotlight(t, new Vector3(-6.5f, 3.6f, -3.0f), new Vector3(75f, 0f, 0f),
                         new Color(1.0f, 0.75f, 0.35f), 2.0f, 6.5f, 55f, "Spotlight_R2_Generator");

            // Electrical amber spotlight highlighting Substation Transformer & bushings
            AddSpotlight(t, new Vector3(-7.2f, 3.6f, -6.2f), new Vector3(70f, 0f, 0f),
                         new Color(1.0f, 0.65f, 0.25f), 1.8f, 6.0f, 50f, "Spotlight_R2_Transformer");

            // ── Room 3: Cryo-Cooling Lab ──────────────────────────────
            // Cold focused spotlight on Optical Laser Emitter
            AddSpotlight(t, new Vector3(-5.5f, 3.6f, 2.5f), new Vector3(70f, 0f, 0f),
                         new Color(0.45f, 0.90f, 1.0f), 2.2f, 7.0f, 45f, "Spotlight_R3_LaserEmitter");

            // Frosted blue spotlight on Coolant Heat Exchanger
            AddSpotlight(t, new Vector3(2.5f, 3.6f, 2.6f), new Vector3(70f, 0f, 0f),
                         new Color(0.35f, 0.85f, 1.0f), 2.0f, 7.0f, 50f, "Spotlight_R3_HeatExchanger");

            // ── Room 4: Central Quantum Reactor Hub ───────────────────
            // Majestic high-bay crane spotlight shining straight down on Quantum Core
            AddSpotlight(t, new Vector3(0f, 5.0f, -0.5f), new Vector3(90f, 0f, 0f),
                         new Color(0.60f, 0.95f, 1.0f), 3.2f, 10.0f, 42f, "Spotlight_R4_QuantumCore");

            // Angled flood spotlight highlighting Zone A Blast Door
            AddSpotlight(t, new Vector3(0f, 4.6f, -6.2f), new Vector3(55f, 180f, 0f),
                         new Color(1.0f, 0.85f, 0.65f), 2.0f, 8.0f, 60f, "Spotlight_R4_BlastDoor");

            // ── Room 5: Decompression Chamber (Zone E) ────────────────
            // Decontamination airlock center spotlight
            AddSpotlight(t, new Vector3(0f, 3.8f, -12.5f), new Vector3(90f, 0f, 0f),
                         new Color(0.90f, 0.95f, 1.0f), 2.2f, 6.5f, 65f, "Spotlight_R5_DeconAirlock");

            // Emergency spotlight focused on Maintenance Escape Hatch
            AddSpotlight(t, new Vector3(-2.2f, 2.6f, -13.7f), new Vector3(45f, -90f, 0f),
                         new Color(1.0f, 0.60f, 0.15f), 1.8f, 5.0f, 50f, "Spotlight_R5_EscapeHatch");
        }

        // ═══════════════════════════════════════════════════════════════
        //  17. CONTACT SHADOW BASE TRIMS & GROUNDING OCCLUSION PADS
        // ═══════════════════════════════════════════════════════════════
        static void CreateContactShadowTrims(Transform root)
        {
            var grp = new GameObject("Facility_ContactShadow_Trims");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            var rubberMat = "Assets/Materials/Mat_Industrial_Rubber.mat";
            var powderMat = "Assets/Materials/Mat_PowderCoat_Black.mat";

            // Wall perimeter base contact shadow trims (0.04m tall, 0.04m deep along wall foot)
            // Room 1 (Security, East: x[3.5..8.5], z[-8.0..1.2])
            Cube("ShadowTrim_R1_East",   t, new Vector3( 8.43f, 0.02f, -3.4f),  new Vector3(0.06f, 0.04f, 9.2f), rubberMat, false);
            Cube("ShadowTrim_R1_South",  t, new Vector3( 6.0f,  0.02f, -8.03f), new Vector3(5.0f,  0.04f, 0.06f), rubberMat, false);
            Cube("ShadowTrim_R1_North",  t, new Vector3( 6.0f,  0.02f,  1.03f), new Vector3(5.0f,  0.04f, 0.06f), rubberMat, false);

            // Room 2 (Power, West: x[-8.5..-3.5], z[-8.0..1.2])
            Cube("ShadowTrim_R2_West",   t, new Vector3(-8.43f, 0.02f, -3.4f),  new Vector3(0.06f, 0.04f, 9.2f), rubberMat, false);
            Cube("ShadowTrim_R2_South",  t, new Vector3(-6.0f,  0.02f, -8.03f), new Vector3(5.0f,  0.04f, 0.06f), rubberMat, false);
            Cube("ShadowTrim_R2_North",  t, new Vector3(-6.0f,  0.02f,  1.03f), new Vector3(5.0f,  0.04f, 0.06f), rubberMat, false);

            // Room 3 (Cryo-Cooling Lab, North: x[-8.5..8.5], z[1.2..8.5])
            Cube("ShadowTrim_R3_North",  t, new Vector3( 0.0f,  0.02f,  8.43f), new Vector3(17.0f, 0.04f, 0.06f), rubberMat, false);
            Cube("ShadowTrim_R3_East",   t, new Vector3( 8.43f, 0.02f,  4.85f), new Vector3(0.06f, 0.04f, 7.3f),  rubberMat, false);
            Cube("ShadowTrim_R3_West",   t, new Vector3(-8.43f, 0.02f,  4.85f), new Vector3(0.06f, 0.04f, 7.3f),  rubberMat, false);
            Cube("ShadowTrim_R3_South",  t, new Vector3( 0.0f,  0.02f,  1.37f), new Vector3(17.0f, 0.04f, 0.06f), rubberMat, false);

            // Room 4 (Central Quantum Reactor Hub, Center: x[-3.5..3.5], z[-8.0..1.2])
            Cube("ShadowTrim_R4_West",   t, new Vector3(-3.33f, 0.02f, -3.4f),  new Vector3(0.06f, 0.04f, 9.2f), rubberMat, false);
            Cube("ShadowTrim_R4_East",   t, new Vector3( 3.33f, 0.02f, -3.4f),  new Vector3(0.06f, 0.04f, 9.2f), rubberMat, false);
            Cube("ShadowTrim_R4_North",  t, new Vector3( 0.0f,  0.02f,  1.03f), new Vector3(7.0f,  0.04f, 0.06f), rubberMat, false);

            // Room 5 (Decompression Chamber: x[-3.5..3.5], z[-16.0..-9.0])
            Cube("ShadowTrim_R5_East",   t, new Vector3( 3.43f, 0.02f, -12.5f), new Vector3(0.06f, 0.04f, 7.0f), rubberMat, false);
            Cube("ShadowTrim_R5_West",   t, new Vector3(-3.43f, 0.02f, -12.5f), new Vector3(0.06f, 0.04f, 7.0f), rubberMat, false);
            Cube("ShadowTrim_R5_South",  t, new Vector3( 0.0f,  0.02f, -15.93f), new Vector3(7.0f,  0.04f, 0.06f), rubberMat, false);

            // Machine contact shadow base pads (flush with floor y=0.005, giving ambient occlusion grounding)
            Cube("ContactPad_AuxGenerator",      t, new Vector3(-6.5f, 0.005f, -3.0f), new Vector3(2.4f, 0.01f, 1.8f), powderMat, false);
            Cube("ContactPad_Transformer",       t, new Vector3(-7.2f, 0.005f, -6.2f), new Vector3(1.6f, 0.01f, 1.4f), powderMat, false);
            Cube("ContactPad_BatteryRacks",      t, new Vector3(-5.2f, 0.005f, -7.8f), new Vector3(2.4f, 0.01f, 0.7f), powderMat, false);
            Cube("ContactPad_ServerRacks_E",     t, new Vector3( 7.9f, 0.005f, -6.5f), new Vector3(1.0f, 0.01f, 2.3f), powderMat, false);
            Cube("ContactPad_ServerRacks_S",     t, new Vector3( 6.2f, 0.005f, -7.8f), new Vector3(1.0f, 0.01f, 1.0f), powderMat, false);
            Cube("ContactPad_SecurityDesk",      t, new Vector3( 6.2f, 0.005f, -2.5f), new Vector3(1.8f, 0.01f, 1.2f), powderMat, false);
            Cube("ContactPad_HeatExchanger",     t, new Vector3( 2.5f, 0.005f,  2.6f), new Vector3(2.0f, 0.01f, 1.5f), powderMat, false);
            Cube("ContactPad_LaserEmitter",      t, new Vector3(-5.5f, 0.005f,  2.5f), new Vector3(1.1f, 0.01f, 1.3f), powderMat, false);
            Cube("ContactPad_Reflector_1",       t, new Vector3(-5.5f, 0.005f,  6.2f), new Vector3(1.0f, 0.01f, 1.0f), powderMat, false);
            Cube("ContactPad_Reflector_2",       t, new Vector3( 2.5f, 0.005f,  6.2f), new Vector3(1.0f, 0.01f, 1.0f), powderMat, false);
            Cube("ContactPad_QuantumCore",       t, new Vector3( 0.0f, 0.005f,  0.0f), new Vector3(3.6f, 0.01f, 3.6f), powderMat, false);
            Cube("ContactPad_ChemTanks",         t, new Vector3( 0.0f, 0.005f, -15.7f), new Vector3(4.0f, 0.01f, 1.2f), powderMat, false);
        }

        // ═══════════════════════════════════════════════════════════════
        //  18. SOFT VOLUMETRIC LIGHT CONES (GOD RAYS)
        // ═══════════════════════════════════════════════════════════════
        static void CreateVolumetricLightCones(Transform root)
        {
            var grp = new GameObject("Facility_Volumetric_LightCones");
            grp.transform.SetParent(root, false);
            var t = grp.transform;

            // 1. Central Quantum Core Spotlight God Ray (Room 4)
            // Shining straight down from y=5.0m at (0, 5.0, -0.5) to core pedestal at y=0.5m
            CreateVolumetricLightCone(t, "GodRay_QuantumCore",
                new Vector3(0f, 5.0f, -0.5f), new Vector3(90f, 0f, 0f),
                new Color(0.60f, 0.95f, 1.0f), 4.8f, 42f, 1.3f);

            // 2. Blast Door High Floodlight God Ray (Room 4)
            // Angled beam highlighting Zone A Blast Door from (0, 4.6, -6.2) to (0, 1.8, -8.0)
            CreateVolumetricLightCone(t, "GodRay_BlastDoor",
                new Vector3(0f, 4.6f, -6.2f), new Vector3(55f, 180f, 0f),
                new Color(1.0f, 0.85f, 0.65f), 3.5f, 50f, 1.0f);

            // 3. Laser Emitter Unit God Ray (Room 3)
            // Cold atmospheric beam highlighting laser emitter unit from (-5.5, 3.6, 2.5)
            CreateVolumetricLightCone(t, "GodRay_LaserEmitter",
                new Vector3(-5.5f, 3.6f, 2.5f), new Vector3(70f, 0f, 0f),
                new Color(0.45f, 0.90f, 1.0f), 3.6f, 45f, 1.2f);

            // 4. Coolant Heat Exchanger God Ray (Room 3)
            // Frosted blue volumetric beam over coolant heat exchanger from (2.5, 3.6, 2.6)
            CreateVolumetricLightCone(t, "GodRay_HeatExchanger",
                new Vector3(2.5f, 3.6f, 2.6f), new Vector3(70f, 0f, 0f),
                new Color(0.35f, 0.85f, 1.0f), 3.6f, 50f, 1.1f);
        }

        // ═══════════════════════════════════════════════════════════════
        //  15. KINETIC INDUSTRIAL MACHINERY: COMPRESSOR & CEILING FANS
        // ═══════════════════════════════════════════════════════════════
        static void CreateIndustrialCryoCompressor(Transform parent)
        {
            var compGo = new GameObject("Industrial_Cryo_Compressor");
            compGo.transform.SetParent(parent, false);
            compGo.transform.position = new Vector3(-2.8f, 0f, 7.5f);
            var t = compGo.transform;

            var blackMat  = "Assets/Materials/Mat_PowderCoat_Black.mat";
            var chromeMat = "Assets/Materials/Mat_Chrome_PBR.mat";
            var copperMat = "Assets/Materials/Mat_Copper_PBR.mat";
            var brassMat  = "Assets/Materials/Mat_Brass_PBR.mat";
            var yellowMat = "Assets/Materials/Mat_Hazard_Yellow.mat";

            // Heavy industrial base skid
            Cube("Compressor_SkidBase", t, new Vector3(0f, 0.18f, 0f), new Vector3(1.35f, 0.36f, 0.85f), blackMat, true);
            Cube("Compressor_HazardStripe", t, new Vector3(0f, 0.05f, 0.43f), new Vector3(1.35f, 0.08f, 0.02f), yellowMat, false);

            // Dual Piston Cylinders (Left & Right)
            Cylinder("Cylinder_Housing_L", t, new Vector3(-0.32f, 0.65f, 0f), Vector3.zero, new Vector3(0.28f, 0.45f, 0.28f), blackMat, false);
            Cylinder("Cylinder_Housing_R", t, new Vector3( 0.32f, 0.65f, 0f), Vector3.zero, new Vector3(0.28f, 0.45f, 0.28f), blackMat, false);

            // Reciprocating Pistons (Piston_L & Piston_R)
            var pLeftGo = Cylinder("Compressor_Piston_L", t, new Vector3(-0.32f, 0.92f, 0f), Vector3.zero, new Vector3(0.22f, 0.28f, 0.22f), chromeMat, false);
            var pRightGo = Cylinder("Compressor_Piston_R", t, new Vector3( 0.32f, 0.92f, 0f), Vector3.zero, new Vector3(0.22f, 0.28f, 0.22f), chromeMat, false);

            // High-Pressure Copper Manifolds & Expansion Loop
            var manifoldList = new List<Renderer>();
            var p1 = Pipe("Copper_Header_Bridge", t, new Vector3(-0.32f, 0.80f, 0.18f), new Vector3(0.32f, 0.80f, 0.18f), 0.07f, copperMat, false);
            var p2 = Pipe("Copper_Expansion_Loop_1", t, new Vector3(-0.32f, 0.80f, 0.18f), new Vector3(-0.55f, 1.25f, 0.18f), 0.06f, copperMat, false);
            var p3 = Pipe("Copper_Expansion_Loop_2", t, new Vector3(-0.55f, 1.25f, 0.18f), new Vector3( 0.55f, 1.25f, 0.18f), 0.06f, copperMat, false);
            var p4 = Pipe("Copper_Expansion_Loop_3", t, new Vector3( 0.55f, 1.25f, 0.18f), new Vector3( 0.32f, 0.80f, 0.18f), 0.06f, copperMat, false);

            if (p1 != null) manifoldList.Add(p1.GetComponent<Renderer>());
            if (p2 != null) manifoldList.Add(p2.GetComponent<Renderer>());
            if (p3 != null) manifoldList.Add(p3.GetComponent<Renderer>());
            if (p4 != null) manifoldList.Add(p4.GetComponent<Renderer>());

            // Automated Pressure Relief Blow-off Valve & Lever
            Cylinder("Relief_Valve_Body", t, new Vector3(0f, 1.15f, -0.05f), Vector3.zero, new Vector3(0.14f, 0.18f, 0.14f), brassMat, false);
            var leverPivot = new GameObject("Relief_Valve_Lever");
            leverPivot.transform.SetParent(t, false);
            leverPivot.transform.localPosition = new Vector3(0f, 1.22f, -0.05f);
            Cube("Lever_Arm", leverPivot.transform, new Vector3(0f, 0.02f, 0.10f), new Vector3(0.035f, 0.035f, 0.20f), yellowMat, false);
            Cylinder("Lever_Counterweight", leverPivot.transform, new Vector3(0f, 0.02f, 0.20f), Vector3.zero, new Vector3(0.07f, 0.05f, 0.07f), chromeMat, false);

            // Dual Vertical Blow-off Stacks
            Cylinder("BlowOff_Stack_L", t, new Vector3(-0.12f, 1.55f, -0.05f), Vector3.zero, new Vector3(0.065f, 0.45f, 0.065f), chromeMat, false);
            Cylinder("BlowOff_Stack_R", t, new Vector3( 0.12f, 1.55f, -0.05f), Vector3.zero, new Vector3(0.065f, 0.45f, 0.065f), chromeMat, false);

            // Steam Blow-off Particle System
            var blowOffPS = MakeParticles(t, "Compressor_Relief_Steam_VFX", new Vector3(0f, 1.80f, -0.05f), new Color(0.95f, 0.98f, 1f, 0.9f), 0f);
            var bom = blowOffPS.main;
            bom.loop = false; bom.playOnAwake = false;
            bom.startSize = 0.55f; bom.startSpeed = 5.5f; bom.startLifetime = 0.8f;
            var boShape = blowOffPS.shape;
            boShape.shapeType = ParticleSystemShapeType.Cone;
            boShape.angle = 12f;
            blowOffPS.transform.localEulerAngles = new Vector3(-90f, 0f, 0f); // Fires straight UP

            // Cold Frost Vapor Condensation Particle System
            var frostPS = MakeParticles(t, "Compressor_Frost_Vapor_VFX", new Vector3(0f, 0.95f, 0.18f), new Color(0.85f, 0.95f, 1.0f, 0.45f), 0f);
            var fpm = frostPS.main;
            fpm.loop = true; fpm.playOnAwake = true;
            fpm.startSize = 0.4f; fpm.startSpeed = 0.35f; fpm.startLifetime = 2.2f;
            var fpShape = frostPS.shape;
            fpShape.shapeType = ParticleSystemShapeType.Box;
            fpShape.scale = new Vector3(0.8f, 0.2f, 0.3f);

            var blowOffFlash = AddPointLight(t, new Vector3(0f, 1.80f, -0.05f), new Color(0.7f, 0.9f, 1.0f), 0f, 4.0f, "BlowOff_Flash_Light");

            var thrumSrc = MakeAudioSource(compGo, null, true);
            var blowOffSrc = MakeAudioSource(compGo, null, false);

            var comp = compGo.AddComponent<CryoCompressor>();
            comp.Setup(pLeftGo.transform, pRightGo.transform, blowOffPS, leverPivot.transform, manifoldList.ToArray(), frostPS, thrumSrc, blowOffSrc);
        }

        static void CreateOverheadIndustrialVentilationFans(Transform root)
        {
            var grp = new GameObject("Facility_Overhead_Ventilation_Fans");
            grp.transform.SetParent(root, false);

            // Ceiling exhaust fans in all 5 rooms:
            // 1. Room 1: Security Command Hub (Center x=6.0, z=-3.4, ceiling y=4.25)
            CreateSingleIndustrialVentFan(grp.transform, "CeilingFan_Room1_Security",
                new Vector3(6.0f, 4.00f, -3.4f), 2.2f, new Color(0.95f, 0.95f, 1.0f));

            // 2. Room 2: Power Substation (Center x=-6.0, z=-3.4, ceiling y=4.25)
            CreateSingleIndustrialVentFan(grp.transform, "CeilingFan_Room2_Power",
                new Vector3(-6.0f, 4.00f, -3.4f), 2.0f, new Color(1.0f, 0.85f, 0.65f));

            // 3. Room 3: Cryo-Cooling Lab (Center x=0.0, z=4.85, ceiling y=4.45)
            CreateSingleIndustrialVentFan(grp.transform, "CeilingFan_Room3_Cooling",
                new Vector3(0.0f, 4.20f, 4.85f), 2.4f, new Color(0.75f, 0.92f, 1.0f));

            // 4. Room 4: Central Quantum Reactor Hub (Center x=0.0, z=-3.4, ceiling y=5.85)
            CreateSingleIndustrialVentFan(grp.transform, "CeilingFan_Room4_Reactor",
                new Vector3(0.0f, 5.55f, -3.4f), 2.8f, new Color(0.85f, 0.95f, 1.0f));

            // 5. Room 5: Decompression Chamber (Center x=0.0, z=-12.5, ceiling y=4.00)
            CreateSingleIndustrialVentFan(grp.transform, "CeilingFan_Room5_Decompression",
                new Vector3(0.0f, 3.80f, -12.5f), 2.0f, new Color(1.0f, 0.65f, 0.55f));
        }

        static void CreateSingleIndustrialVentFan(
            Transform parent,
            string fanName,
            Vector3 worldPos,
            float lightIntensity,
            Color lightColor)
        {
            var fanGo = new GameObject(fanName);
            fanGo.transform.SetParent(parent, false);
            fanGo.transform.position = worldPos;
            var t = fanGo.transform;

            var blackMat  = "Assets/Materials/Mat_PowderCoat_Black.mat";
            var hazardMat = "Assets/Materials/Mat_Hazard_Yellow.mat";
            var chromeMat = "Assets/Materials/Mat_Chrome_PBR.mat";

            // Ceiling mounting bracket & vertical suspension column
            Cylinder("Fan_Mount_Flange", t, new Vector3(0f, 0.20f, 0f), Vector3.zero, new Vector3(0.35f, 0.05f, 0.35f), blackMat, false);
            Cylinder("Fan_Downrod", t, new Vector3(0f, 0.10f, 0f), Vector3.zero, new Vector3(0.08f, 0.18f, 0.08f), chromeMat, false);

            // Heavy electric induction motor housing
            Cylinder("Fan_Motor_Housing", t, Vector3.zero, Vector3.zero, new Vector3(0.42f, 0.20f, 0.42f), blackMat, false);
            Cylinder("Fan_Motor_Ribs", t, Vector3.zero, Vector3.zero, new Vector3(0.46f, 0.12f, 0.46f), blackMat, false);

            // Circular protective duct shroud (Radius 1.25m, Diameter 2.50m)
            int shroudSegments = 12;
            float shroudRadius = 1.25f;
            for (int s = 0; s < shroudSegments; s++)
            {
                float angDeg = s * 30f;
                float angRad = angDeg * Mathf.Deg2Rad;
                Vector3 segPos = new Vector3(Mathf.Sin(angRad) * shroudRadius, 0f, Mathf.Cos(angRad) * shroudRadius);
                Vector3 segRot = new Vector3(0f, angDeg, 0f);
                Cube($"Shroud_Seg_{s}", t, segPos, segRot, new Vector3(0.05f, 0.18f, 0.66f), (s % 2 == 0) ? hazardMat : blackMat, false);
            }

            // 4 Radial support strut brackets
            Cube("Strut_X_Pos", t, new Vector3( 0.62f, 0f, 0f), Vector3.zero, new Vector3(1.05f, 0.035f, 0.035f), blackMat, false);
            Cube("Strut_X_Neg", t, new Vector3(-0.62f, 0f, 0f), Vector3.zero, new Vector3(1.05f, 0.035f, 0.035f), blackMat, false);
            Cube("Strut_Z_Pos", t, new Vector3(0f, 0f,  0.62f), Vector3.zero, new Vector3(0.035f, 0.035f, 1.05f), blackMat, false);
            Cube("Strut_Z_Neg", t, new Vector3(0f, 0f, -0.62f), Vector3.zero, new Vector3(0.035f, 0.035f, 1.05f), blackMat, false);

            // ── Fan Rotor Pivot & 6 Aerodynamic Blades ───────────────────
            var rotorPivot = new GameObject("Fan_Rotor_Pivot");
            rotorPivot.transform.SetParent(t, false);
            rotorPivot.transform.localPosition = new Vector3(0f, -0.06f, 0f);

            // Central rotor nose hub
            Cylinder("Rotor_Hub", rotorPivot.transform, Vector3.zero, Vector3.zero, new Vector3(0.26f, 0.10f, 0.26f), chromeMat, false);

            // 6 Aerodynamic fan blades (60 degree spacing, 18 degree pitch)
            for (int b = 0; b < 6; b++)
            {
                float bladeAngle = b * 60f;
                var bladeArm = new GameObject($"Blade_Arm_{b}");
                bladeArm.transform.SetParent(rotorPivot.transform, false);
                bladeArm.transform.localEulerAngles = new Vector3(0f, bladeAngle, 0f);

                // Blade root strut
                Cube("Blade_Root", bladeArm.transform, new Vector3(0f, 0f, 0.22f), new Vector3(0.035f, 0.02f, 0.20f), chromeMat, false);
                // Aerodynamic pitched paddle
                Cube("Blade_Paddle", bladeArm.transform, new Vector3(0f, 0f, 0.62f), new Vector3(18f, 0f, 0f), new Vector3(0.22f, 0.015f, 0.65f), blackMat, false);
                // Blade yellow tip
                Cube("Blade_Tip", bladeArm.transform, new Vector3(0f, 0f, 0.98f), new Vector3(18f, 0f, 0f), new Vector3(0.22f, 0.016f, 0.12f), hazardMat, false);
            }

            var rotator = rotorPivot.AddComponent<KineticRotator>();
            rotator.Setup(KineticRotator.RotationAxis.Y, 115f, 50f, 50f, true, true, Sector7AudioSynthesizer.SoundType.FanWhoosh);

            // ── Downward Soft Shadow Casting Spotlight ─────────────────
            // Positioned right above the fan rotor pointing straight down (-Y)
            var spotGo = new GameObject("Fan_Shadow_Spotlight");
            spotGo.transform.SetParent(t, false);
            spotGo.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            spotGo.transform.localEulerAngles = new Vector3(90f, 0f, 0f); // Pointing down

            var spotLt = spotGo.AddComponent<Light>();
            spotLt.type = LightType.Spot;
            spotLt.color = lightColor;
            spotLt.intensity = lightIntensity;
            spotLt.range = 9.0f;
            spotLt.spotAngle = 82f;
            spotLt.shadows = LightShadows.Soft;
            spotLt.shadowStrength = 0.85f;

            var fanAudioSrc = MakeAudioSource(fanGo, null, true);
            var fanComp = fanGo.AddComponent<IndustrialCeilingFan>();
            fanComp.Setup(rotorPivot.transform, rotator, spotLt, fanAudioSrc);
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
