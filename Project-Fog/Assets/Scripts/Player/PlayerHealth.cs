using System;
using UnityEngine;

namespace StoryIsWrong.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerHealth : MonoBehaviour
    {
        [Header("Health")]
        [Min(1f)]
        [SerializeField] private float maxHp = 100f;
        [SerializeField] private float currentHp = 100f;

        public event Action<float> OnHealthChanged;

        public float MaxHp => maxHp;
        public float CurrentHp => currentHp;
        public float HealthRatio => maxHp > 0f ? Mathf.Clamp01(currentHp / maxHp) : 0f;

        private void OnValidate()
        {
            maxHp = Mathf.Max(1f, maxHp);
            currentHp = Mathf.Clamp(currentHp, 0f, maxHp);
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0f) return;
            SetHp(currentHp - amount);
        }

        public void Heal(float amount)
        {
            if (amount <= 0f) return;
            SetHp(currentHp + amount);
        }

        public void SetHp(float value)
        {
            float clamped = Mathf.Clamp(value, 0f, maxHp);
            if (Mathf.Approximately(clamped, currentHp)) return;
            currentHp = clamped;
            OnHealthChanged?.Invoke(HealthRatio);
        }
    }
}
