using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StoryIsWrong.UI.Editor
{
    public class SetupFullScreenTransition
    {
#if UNITY_EDITOR
        [MenuItem("Tools/Story Is Wrong/Setup FullScreen Transition Effect")]
        public static void Setup()
        {
            // 기존 인스턴스 확인
            FullScreenTransitionEffect existingEffect = Object.FindObjectOfType<FullScreenTransitionEffect>();
            if (existingEffect != null)
            {
                Debug.Log("✓ FullScreenTransitionEffect가 이미 존재합니다.");
                return;
            }

            // FullScreenTransitionEffect GameObject 생성
            GameObject effectGO = new GameObject("FullScreenTransitionEffect");
            FullScreenTransitionEffect effect = effectGO.AddComponent<FullScreenTransitionEffect>();

            // 파라미터 설정
            var durationField = effect.GetType().GetField("transitionDuration", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            durationField?.SetValue(effect, 1.5f);

            Debug.Log("✓ FullScreenTransitionEffect 설정 완료!");
            Debug.Log("  - 검은 화면 Fade Out 효과");
            Debug.Log("  - 지속 시간: 1.5초");
            Debug.Log("  - Start/Continue 버튼에서 자동으로 실행됨");
        }
#endif
    }
}
