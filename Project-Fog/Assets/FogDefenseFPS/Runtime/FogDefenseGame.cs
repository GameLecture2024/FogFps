using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FogDefense
{
    public sealed class FogDefenseGame : MonoBehaviour
    {
        public const int WeaponLayer = 30;
        private static readonly Vector3 TravelDirection = Vector3.forward;
        public SessionData data;
        public Camera worldCamera;
        public TextMeshProUGUI status, center;

        [Header("Crosshair")]
        [SerializeField] private string crosshairGlyph = "+";
        [SerializeField] private string hitGlyph = "x";
        [SerializeField] private Color hitColor = new(1, 0.64f, 0.25f);

        private sealed class Target
        {
            public ThreatData data;
            public Transform body;
            public float health;
        }

        private readonly List<Target> targets = new();
        private readonly float[] culling = new float[32];
        private int[] ammo;
        private int weaponIndex, health, wave, spawned;
        private float elapsed, nextSpawn, readyAt, reloadEnd, yaw, pitch, recoil, hitUntil;
        private float[] nextShot;
        private bool ended;
        private OutpostTrack track;
        private GameManager manager;
        private TutorialStage stage;
        [SerializeField] private CombatFeedback feedback;
        [SerializeField] private Transform scenery;
        private TextMeshProUGUI upgradeText;
        private GameObject upgradePanel;
        private float damageMultiplier = 1, reloadMultiplier = 1;
        private GameObject model;
        private Vector3 modelHome;
        private Color crosshairColor;
        private WeaponData Weapon => data.weapons[weaponIndex];

        public void Configure(GameManager owner, TutorialStage tutorial, SessionData practiceData)
        {
            manager = owner;
            stage = tutorial;
            if (practiceData) data = practiceData;
        }

        private bool CanAdvance => stage == TutorialStage.Complete || stage == TutorialStage.Track;

        private bool CanShoot => stage == TutorialStage.Complete || stage == TutorialStage.Fps
            || stage == TutorialStage.ScriptableObjects;

        private void Start()
        {
            if (!status.font || !center.font)
            {
                var font = TMP_FontAsset.CreateFontAsset(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
                if (!status.font) status.font = font;
                if (!center.font) center.font = font;
            }

            crosshairColor = center.color;
            if (!scenery)
                foreach (GameObject root in gameObject.scene.GetRootGameObjects())
                    if (root.name == "Outpost Environment") scenery = root.transform;

            var marker = scenery ? scenery.Find("Marker") : null;
            if (!feedback) feedback = new GameObject("Combat Feedback").AddComponent<CombatFeedback>();
            feedback.Initialize(marker ? marker.GetComponent<MeshFilter>().sharedMesh : null,
                marker ? marker.GetComponent<Renderer>().sharedMaterial : null);
            if (CanAdvance) worldCamera.cullingMask |= 1 << 29;
            if (CanAdvance && scenery && data.repeatTrack)
            {
                track = new OutpostTrack(scenery, worldCamera.transform.position.z, worldCamera.farClipPlane);
            }

            CreateUpgradePanel();
            health = data.playerHealth;
            ammo = new int[data.weapons.Length];
            nextShot = new float[ammo.Length];
            for (int i = 0; i < ammo.Length; i++) ammo[i] = data.weapons[i].magazine;
            if (CanShoot) Equip(0);
            LockCursor(true);
            UpdateFog();
        }

        private void Update()
        {
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            if (ended)
            {
                if (keys != null && keys.rKey.wasPressedThisFrame)
                {
                    if (manager) manager.RestartArena();
                    else SceneManager.LoadSceneAsync(gameObject.scene.buildIndex);
                }
                return;
            }

            if (upgradePanel.activeSelf)
            {
                if (keys != null) ReadUpgrade(keys);
                return;
            }

            if (keys != null && keys.escapeKey.wasPressedThisFrame) LockCursor(false);
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                center.color = crosshairColor;
                center.text = "CLICK TO RESUME";
                if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                {
                    LockCursor(true);
                    ShowCrosshair(false);
                }
                return;
            }

            elapsed += Time.deltaTime;
            if (CanAdvance) AdvanceCamera(Time.deltaTime);
            UpdateFog();
            if (mouse != null)
            {
                Vector2 delta = mouse.delta.ReadValue() * 0.095f;
                yaw += delta.x;
                pitch = Mathf.Clamp(pitch - delta.y, -75, 75);
                worldCamera.transform.rotation = Quaternion.Euler(pitch, yaw, 0);
            }

            if (!CanShoot)
            {
                UpdateObservation(keys);
                return;
            }

            if (keys != null)
            {
                if (keys.digit1Key.wasPressedThisFrame && weaponIndex != 0) Equip(0);
                if (keys.digit2Key.wasPressedThisFrame && weaponIndex != 1) Equip(1);
                if (keys.digit3Key.wasPressedThisFrame && weaponIndex != 2) Equip(2);
                if (keys.rKey.wasPressedThisFrame) BeginReload();
            }

            if (reloadEnd > 0 && elapsed >= reloadEnd)
            {
                ammo[weaponIndex] = Weapon.magazine;
                reloadEnd = 0;
            }

            if (mouse != null && (Weapon.automatic ? mouse.leftButton.isPressed : mouse.leftButton.wasPressedThisFrame))
                Fire();

            recoil = Mathf.MoveTowards(recoil, 0, Time.deltaTime * 0.7f);
            float stride = worldCamera.transform.position.z * 2.5f;
            Vector3 sway = new(Mathf.Sin(stride) * 0.008f, Mathf.Sin(stride * 2) * 0.005f, 0);
            model.transform.localPosition = modelHome + sway + Vector3.back * recoil
                + Vector3.down * (reloadEnd > 0 ? 0.18f : 0);
            ShowCrosshair(elapsed < hitUntil);
            UpdateTargets();
            if (stage == TutorialStage.Complete) UpdateWave();
            else UpdatePracticeTargets();
            string phase = stage == TutorialStage.Complete ? $"WAVE {wave + 1}/{data.waves.Length}" : stage.ToString();
            status.text = $"HP {health}     {phase}     {elapsed:0}s\n"
                + $"{Weapon.label}   {ammo[weaponIndex]}/{Weapon.magazine}"
                + (reloadEnd > 0 ? $"   RELOADING {reloadEnd - elapsed:0.0}s" : elapsed < readyAt ? "   EQUIPPING" : "")
                + "\n1 Pistol   2 Rifle   3 Bazooka   R Reload   Esc Pause";
            if (stage == TutorialStage.ScriptableObjects)
                status.text += $"\nSO  Damage {Weapon.damage:0.##}   Reload {Weapon.reloadSeconds:0.##}s";
        }

        private void UpdatePracticeTargets()
        {
            if (ended || targets.Count >= 4 || elapsed < nextSpawn) return;
            if (data.waves.Length == 0) return;
            ThreatData[] threats = data.waves[0].threats;
            if (threats.Length == 0) return;

            ThreatData threat = threats[spawned % threats.Length];
            if (threat && threat.prefab) SpawnThreat(threat, Mathf.Min(data.spawnDistance, 24));
            spawned++;
            nextSpawn = elapsed + 1.8f;
        }

        private void ShowCrosshair(bool hit)
        {
            center.text = hit ? hitGlyph : crosshairGlyph;
            center.color = hit ? hitColor : crosshairColor;
        }

        private void AdvanceCamera(float deltaTime)
        {
            worldCamera.transform.position += TravelDirection * (data.forwardSpeed * deltaTime);
            track?.Advance(worldCamera.transform.position.z, worldCamera.farClipPlane);
        }

        private void UpdateObservation(Keyboard keys)
        {
            ShowCrosshair(false);
            switch (stage)
            {
                case TutorialStage.Fog:
                    string fogShape = RenderSettings.fogMode == FogMode.Linear
                        ? $"Near {RenderSettings.fogStartDistance:0.0}m   Far {RenderSettings.fogEndDistance:0.0}m"
                        : $"Density {RenderSettings.fogDensity:0.000}";
                    status.text = $"FOG   {RenderSettings.fogMode}   {elapsed:0.0}s\n"
                        + $"{fogShape}   Cull {culling[0]:0.0}m";
                    break;
                case TutorialStage.Track:
                    status.text = $"TRACK   Z {worldCamera.transform.position.z:0.0}m"
                        + (track == null ? "\nFinite map   Repetition off"
                            : $"\nChunks {track.ChunkCount}   Recycled {track.RecycledChunks}");
                    break;
                case TutorialStage.DamageVolume:
                    if (keys != null && keys.hKey.wasPressedThisFrame) TakeDamage(1);
                    status.text = $"DAMAGE VOLUME   H to take 1 damage\nHP {health}   Volume weight {feedback.DamageWeight:0.00}";
                    break;
            }
        }

        private void CreateUpgradePanel()
        {
            upgradePanel = new GameObject("Wave Upgrade Panel", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)upgradePanel.transform;
            rect.SetParent(center.transform.parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(560, 300);
            var background = upgradePanel.GetComponent<Image>();
            background.color = new Color(0.035f, 0.073f, 0.090f, 0.97f);
            background.raycastTarget = false;

            upgradeText = Instantiate(center, rect, false);
            upgradeText.name = "Upgrade Options";
            upgradeText.rectTransform.anchorMin = Vector2.zero;
            upgradeText.rectTransform.anchorMax = Vector2.one;
            upgradeText.rectTransform.offsetMin = new Vector2(24, 16);
            upgradeText.rectTransform.offsetMax = new Vector2(-24, -16);
            upgradeText.fontSize = 24;
            upgradePanel.SetActive(false);
        }

        private void ShowUpgrades()
        {
            center.text = "";
            upgradeText.text = $"<color=#A0E6D9>WAVE {wave + 1} CLEARED</color>\nChoose one upgrade\n\n"
                + $"[1] Repair  +{data.repairAmount} HP (max {data.playerHealth})\n"
                + $"[2] Weapon Damage  +{data.damageUpgrade:P0} base damage\n"
                + $"[3] Quick Reload  {data.reloadUpgrade:P0} shorter reloads";
            upgradePanel.SetActive(true);
            LockCursor(false);
        }

        private void ReadUpgrade(Keyboard keys)
        {
            if (keys.digit1Key.wasPressedThisFrame)
                health = Mathf.Min(data.playerHealth, health + data.repairAmount);
            else if (keys.digit2Key.wasPressedThisFrame)
                damageMultiplier += data.damageUpgrade;
            else if (keys.digit3Key.wasPressedThisFrame)
                reloadMultiplier *= 1 - data.reloadUpgrade;
            else return;

            upgradePanel.SetActive(false);
            wave++;
            if (wave == data.waves.Length)
            {
                End("OUTPOST SECURED");
                return;
            }

            spawned = 0;
            nextSpawn = elapsed + data.intermission;
            ShowCrosshair(false);
            LockCursor(true);
        }

        private static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private void Equip(int index)
        {
            if (model) Destroy(model);
            weaponIndex = index;
            model = Instantiate(Weapon.viewModel, worldCamera.transform, false);
            foreach (Transform part in model.GetComponentsInChildren<Transform>(true))
                part.gameObject.layer = WeaponLayer;
            modelHome = model.transform.localPosition;
            recoil = 0;
            readyAt = elapsed + Weapon.equipSeconds;
            reloadEnd = 0;

        }

        private void UpdateFog()
        {
            bool fogActive = stage == TutorialStage.Complete || stage == TutorialStage.Fog;
            float fogTime = stage == TutorialStage.Fog ? elapsed * 4 : elapsed;
            float visibility = Mathf.Lerp(data.initialVisibility, data.finalVisibility,
                Mathf.Clamp01(fogTime / Mathf.Max(0.01f, data.fogSeconds)));
            RenderSettings.fog = fogActive;
            RenderSettings.fogMode = data.fogMode;
            RenderSettings.fogDensity = data.fogDensity * data.initialVisibility / Mathf.Max(0.01f, visibility);
            RenderSettings.fogColor = data.fogColor;
            RenderSettings.fogStartDistance = visibility * data.fogStartRatio;
            RenderSettings.fogEndDistance = visibility * Mathf.Max(data.fogEndRatio, data.fogStartRatio + 0.01f);
            worldCamera.backgroundColor = data.fogColor;
            culling[0] = fogActive ? visibility : 0;
            worldCamera.layerCullDistances = culling;
        }

        private void BeginReload()
        {
            if (reloadEnd == 0 && ammo[weaponIndex] < Weapon.magazine)
                reloadEnd = elapsed + Weapon.reloadSeconds * reloadMultiplier;
        }

        private void Fire()
        {
            if (elapsed < readyAt || elapsed < nextShot[weaponIndex] || reloadEnd > 0) return;
            if (ammo[weaponIndex] == 0)
            {
                BeginReload();
                return;
            }

            ammo[weaponIndex]--;
            nextShot[weaponIndex] = elapsed + Weapon.shotInterval;
            recoil = Weapon.blastRadius > 0 ? 0.17f : 0.055f;
            Transform eye = worldCamera.transform;
            Vector2 spread = Random.insideUnitCircle * Weapon.spread;
            Vector3 direction = eye.TransformDirection(new Vector3(spread.x, spread.y, 1).normalized);
            Vector3 origin = eye.position;
            float range = worldCamera.farClipPlane;
            if (RenderSettings.fog)
                range = data.fogMode == FogMode.Linear ? RenderSettings.fogEndDistance : culling[0];
            float nearest = range;
            Target hit = null;
            foreach (Target target in targets)
            {
                Vector3 offset = target.body.position - origin;
                float along = Vector3.Dot(offset, direction);
                float radius = target.data.hitRadius;
                float chordSquared = radius * radius - (offset - along * direction).sqrMagnitude;
                if (along < 0 || chordSquared < 0) continue;
                float entry = Mathf.Max(0, along - Mathf.Sqrt(chordSquared));
                if (entry >= nearest) continue;
                nearest = entry;
                hit = target;
            }

            bool blast = Weapon.blastRadius > 0;
            if (hit != null || blast) feedback.Hit(origin + direction * nearest, -direction, blast);
            if (blast)
            {
                Vector3 impact = origin + direction * nearest;
                if (hit != null) impact = hit.body.position;
                for (int i = targets.Count - 1; i >= 0; i--)
                    if (Vector3.Distance(targets[i].body.position, impact) <= Weapon.blastRadius)
                        Damage(targets[i], Weapon.damage);
            }
            else if (hit != null) Damage(hit, Weapon.damage);
        }

        private void Damage(Target target, float amount)
        {
            hitUntil = elapsed + 0.12f;
            target.health -= amount * damageMultiplier;
            if (target.health > 0) return;
            Destroy(target.body.gameObject);
            targets.Remove(target);
        }

        private void TakeDamage(int amount)
        {
            health = Mathf.Max(0, health - amount);
            feedback.Damage();
        }

        private void UpdateTargets()
        {
            Vector3 eye = worldCamera.transform.position;
            for (int i = targets.Count - 1; i >= 0; i--)
            {
                Target target = targets[i];
                target.body.position = Vector3.MoveTowards(target.body.position, eye, target.data.speed * Time.deltaTime);
                target.body.Rotate(27 * Time.deltaTime, 53 * Time.deltaTime, 19 * Time.deltaTime);
                if (Vector3.Distance(target.body.position, eye) > target.data.hitRadius + 0.4f) continue;
                TakeDamage(target.data.impactDamage);
                Destroy(target.body.gameObject);
                targets.RemoveAt(i);
            }
            if (health == 0) End("OUTPOST LOST");
        }

        private void UpdateWave()
        {
            if (ended) return;
            var settings = data.waves[wave];
            if (spawned == settings.count)
            {
                if (targets.Count != 0) return;
                ShowUpgrades();
                return;
            }

            if (elapsed < nextSpawn) return;
            ThreatData threat = settings.threats[spawned % settings.threats.Length];
            SpawnThreat(threat, data.spawnDistance);
            spawned++;
            nextSpawn = elapsed + settings.interval;
        }

        private void SpawnThreat(ThreatData threat, float distance)
        {
            float halfField = Mathf.Atan(Mathf.Tan(worldCamera.fieldOfView * 0.5f * Mathf.Deg2Rad)
                * worldCamera.aspect) * Mathf.Rad2Deg;
            float angle = Random.Range(-halfField, halfField) * 0.7f;
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * TravelDirection;
            Vector3 position = worldCamera.transform.position + direction * distance
                + Vector3.up * Random.Range(-0.1f, 4.4f);
            Transform body = Instantiate(threat.prefab, position, Random.rotation).transform;
            targets.Add(new Target { body = body, data = threat, health = threat.health });
        }

        private void End(string message)
        {
            ended = true;
            center.color = crosshairColor;
            center.text = message + "\nR TO RESTART";
            LockCursor(false);
        }
    }
}















