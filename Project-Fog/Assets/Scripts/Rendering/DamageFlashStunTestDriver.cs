using UnityEngine;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class DamageFlashStunTestDriver : MonoBehaviour
    {
        [SerializeField] private DamageFlashStunEffect effect;

        public void TriggerWeak()      => effect?.Trigger(0.3f);
        public void TriggerStrong()    => effect?.Trigger(0.7f);
        public void TriggerExplosion() => effect?.Trigger(1.0f);
    }
}
