using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.UI
{
    [DisallowMultipleComponent]
    public sealed class RadialDualGaugeTester : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RadialDualGaugeView gaugeView;
        [SerializeField] private Text debugText;

        [Header("Gauge")]
        [SerializeField] private float maxHp = 100f;
        [SerializeField] private float maxMp = 100f;
        [SerializeField] private float hp = 100f;
        [SerializeField] private float mp = 100f;
        [SerializeField] private float hpTrail = 100f;
        [SerializeField] private float mpTrail = 100f;

        [Header("Button Amounts")]
        [SerializeField] private float hpDamageAmount = 25f;
        [SerializeField] private float hpHealAmount = 15f;
        [SerializeField] private float mpUseAmount = 20f;
        [SerializeField] private float mpRecoverAmount = 15f;

        [Header("Trail")]
        [SerializeField] private float trailDelay = 0.2f;
        [SerializeField] private float trailFollowSpeed = 80f;

        private float hpTrailDelayTimer;
        private float mpTrailDelayTimer;
        private string lastAction = "Ready";

        private void Start()
        {
            hp = Mathf.Clamp(hp, 0f, maxHp);
            mp = Mathf.Clamp(mp, 0f, maxMp);
            hpTrail = Mathf.Clamp(hpTrail, 0f, maxHp);
            mpTrail = Mathf.Clamp(mpTrail, 0f, maxMp);
            PushValues();
        }

        private void Update()
        {
            UpdateTrail(ref hpTrail, hp, maxHp, ref hpTrailDelayTimer);
            UpdateTrail(ref mpTrail, mp, maxMp, ref mpTrailDelayTimer);
            PushValues();
        }

        public void DamageHp()
        {
            SetHp(hp - hpDamageAmount, true);
            lastAction = $"HP Damage -{hpDamageAmount:0}";
        }

        public void HealHp()
        {
            SetHp(hp + hpHealAmount, false);
            lastAction = $"HP Heal +{hpHealAmount:0}";
        }

        public void UseMp()
        {
            SetMp(mp - mpUseAmount, true);
            lastAction = $"MP Use -{mpUseAmount:0}";
        }

        public void RecoverMp()
        {
            SetMp(mp + mpRecoverAmount, false);
            lastAction = $"MP Recover +{mpRecoverAmount:0}";
        }

        public void ResetGauge()
        {
            hp = maxHp;
            mp = maxMp;
            hpTrail = hp;
            mpTrail = mp;
            hpTrailDelayTimer = 0f;
            mpTrailDelayTimer = 0f;
            lastAction = "Reset";
            PushValues();
        }

        public void Configure(RadialDualGaugeView view, Text debug)
        {
            gaugeView = view;
            debugText = debug;
        }

        private void SetHp(float value, bool delayTrail)
        {
            float previous = hp;
            hp = Mathf.Clamp(value, 0f, maxHp);

            if (delayTrail && hp < previous)
            {
                hpTrailDelayTimer = trailDelay;
                hpTrail = Mathf.Max(hpTrail, previous);
            }
            else
            {
                hpTrail = hp;
                hpTrailDelayTimer = 0f;
            }
        }

        private void SetMp(float value, bool delayTrail)
        {
            float previous = mp;
            mp = Mathf.Clamp(value, 0f, maxMp);

            if (delayTrail && mp < previous)
            {
                mpTrailDelayTimer = trailDelay;
                mpTrail = Mathf.Max(mpTrail, previous);
            }
            else
            {
                mpTrail = mp;
                mpTrailDelayTimer = 0f;
            }
        }

        private void UpdateTrail(ref float trail, float target, float maxValue, ref float delayTimer)
        {
            if (delayTimer > 0f)
            {
                delayTimer -= Time.deltaTime;
                return;
            }

            trail = Mathf.MoveTowards(trail, target, trailFollowSpeed * Time.deltaTime);
            trail = Mathf.Clamp(trail, 0f, maxValue);
        }

        private void PushValues()
        {
            float hpFill = maxHp > 0f ? hp / maxHp : 0f;
            float hpTrailFill = maxHp > 0f ? hpTrail / maxHp : 0f;
            float mpFill = maxMp > 0f ? mp / maxMp : 0f;
            float mpTrailFill = maxMp > 0f ? mpTrail / maxMp : 0f;

            if (gaugeView != null)
            {
                gaugeView.SetValues(hpFill, hpTrailFill, mpFill, mpTrailFill);
            }

            if (debugText == null)
            {
                return;
            }

            debugText.text =
                $"Last: {lastAction}\n" +
                $"HP: {hp:0}/{maxHp:0}  Trail: {hpTrail:0.0}  Shader: {hpFill:0.000}/{hpTrailFill:0.000}\n" +
                $"MP: {mp:0}/{maxMp:0}  Trail: {mpTrail:0.0}  Shader: {mpFill:0.000}/{mpTrailFill:0.000}\n" +
                "HP Direction: Clockwise  MP Direction: Counter-clockwise";
        }
    }
}
