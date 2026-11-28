using UnityEngine;

namespace FogDefense
{
    [CreateAssetMenu(menuName = "Fog Defense/Weapon")]
    public sealed class WeaponData : ScriptableObject
    {
        public string label;
        public GameObject viewModel;
        public int magazine;
        public float damage, shotInterval, reloadSeconds, equipSeconds, spread, blastRadius;
        public bool automatic;
    }
}
