using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.Player
{
    [DisallowMultipleComponent]
    public sealed class LowHealthTestDriver : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private Image healthBarFill;
        [SerializeField] private Text healthText;

        private void Awake()
        {
            if (playerHealth != null)
                playerHealth.OnHealthChanged += _ => RefreshUI();
            RefreshUI();
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
                playerHealth.OnHealthChanged -= _ => RefreshUI();
        }

        public void DamageTen()       => playerHealth?.TakeDamage(10f);
        public void DamageTwentyFive() => playerHealth?.TakeDamage(25f);
        public void HealTen()          => playerHealth?.Heal(10f);
        public void HealFull()         => playerHealth?.SetHp(playerHealth.MaxHp);

        private void RefreshUI()
        {
            if (playerHealth == null) return;
            if (healthBarFill != null)
                healthBarFill.fillAmount = playerHealth.HealthRatio;
            if (healthText != null)
                healthText.text = $"{Mathf.CeilToInt(playerHealth.CurrentHp)} / {Mathf.CeilToInt(playerHealth.MaxHp)}";
        }
    }
}
