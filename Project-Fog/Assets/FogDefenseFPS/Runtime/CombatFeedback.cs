using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FogDefense
{
    public sealed class CombatFeedback : MonoBehaviour
    {
        [SerializeField] private Volume damageVolume;

        [Header("Hit Particles")]
        [SerializeField] private Mesh sparkMesh = null;
        [SerializeField] private Material sparkMaterial = null;
        [SerializeField, Min(0)] private int sparkCount = 12;
        [SerializeField, Min(0)] private int blastSparkCount = 30;
        [SerializeField, Min(0)] private float sparkSpeed = 6;
        [SerializeField, Min(0)] private float sparkSizeScale = 1;
        private VolumeProfile damageProfile;
        private ParticleSystem sparks;

        public void Initialize(Mesh fallbackMesh, Material fallbackMaterial)
        {
            if (!damageVolume) damageVolume = gameObject.AddComponent<Volume>();
            if (!damageVolume.sharedProfile)
            {
                damageProfile = ScriptableObject.CreateInstance<VolumeProfile>();
                var tint = damageProfile.Add<ColorAdjustments>();
                tint.colorFilter.Override(new Color(1f, 0.62f, 0.62f));
                var vignette = damageProfile.Add<Vignette>();
                vignette.color.Override(new Color(0.85f, 0.015f, 0.025f));
                vignette.intensity.Override(0.68f);
                vignette.smoothness.Override(0.55f);
                damageVolume.sharedProfile = damageProfile;
            }
            damageVolume.isGlobal = true;
            damageVolume.priority = Mathf.Max(10, damageVolume.priority);
            damageVolume.weight = 0;
            sparks = gameObject.AddComponent<ParticleSystem>();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = sparks.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.7f;
            var emission = sparks.emission;
            emission.enabled = false;
            var shape = sparks.shape;
            shape.enabled = false;
            var renderer = sparks.GetComponent<ParticleSystemRenderer>();
            Mesh mesh = sparkMesh ? sparkMesh : fallbackMesh;
            Material material = sparkMaterial ? sparkMaterial : fallbackMaterial;
            if (mesh && material)
            {
                renderer.renderMode = ParticleSystemRenderMode.Mesh;
                renderer.mesh = mesh;
                renderer.sharedMaterial = material;
            }
            var size = sparks.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
        }

        public void Hit(Vector3 position, Vector3 outward, bool blast)
        {
            if (!sparks.isPlaying) sparks.Play();
            int count = blast ? blastSparkCount : sparkCount;
            for (int i = 0; i < count; i++)
            {
                var particle = new ParticleSystem.EmitParams
                {
                    position = position,
                    velocity = (Random.insideUnitSphere + outward * 0.65f) * sparkSpeed * (blast ? 11f / 6f : 1),
                    startSize = Random.Range(0.07f, 0.19f) * sparkSizeScale * (blast ? 1.7f : 1),
                    startLifetime = Random.Range(0.18f, 0.42f)
                };
                sparks.Emit(particle, 1);
            }
        }

        public float DamageWeight => damageVolume.weight;
        public void Damage() => damageVolume.weight = 1;

        private void Update()
        {
            if (damageVolume) damageVolume.weight = Mathf.MoveTowards(damageVolume.weight, 0, Time.unscaledDeltaTime * 2.7f);
        }

        private void OnDestroy()
        {
            if (!damageProfile) return;
            foreach (VolumeComponent component in damageProfile.components) Destroy(component);
            Destroy(damageProfile);
        }
    }
}





