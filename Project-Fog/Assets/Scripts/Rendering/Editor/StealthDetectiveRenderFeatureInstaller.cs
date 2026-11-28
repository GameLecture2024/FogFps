using StoryIsWrong.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace StoryIsWrong.RenderingEditor
{
    public static class StealthDetectiveRenderFeatureInstaller
    {
        private const string RendererPath = "Assets/Settings/Renderer2D.asset";
        private const string FeatureName  = "Detective Outline";

        [MenuItem("StoryIsWrong/Rendering/Volume/Install Detective Outline Render Feature")]
        public static void InstallFeature()
        {
            ScriptableRendererData rendererData = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(RendererPath);
            if (rendererData == null)
            {
                Debug.LogError($"[StealthDetective] Renderer not found: {RendererPath}");
                return;
            }

            foreach (ScriptableRendererFeature f in rendererData.rendererFeatures)
            {
                if (f is DetectiveOutlineFeature)
                {
                    Debug.Log("[StealthDetective] DetectiveOutlineFeature already installed.");
                    return;
                }
            }

            DetectiveOutlineFeature feature = ScriptableObject.CreateInstance<DetectiveOutlineFeature>();
            feature.name = FeatureName;

            AssetDatabase.AddObjectToAsset(feature, rendererData);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long localId);

            SerializedObject rendererObject = new SerializedObject(rendererData);
            SerializedProperty features    = rendererObject.FindProperty("m_RendererFeatures");
            SerializedProperty featureMap  = rendererObject.FindProperty("m_RendererFeatureMap");
            int index = features.arraySize;

            features.InsertArrayElementAtIndex(index);
            features.GetArrayElementAtIndex(index).objectReferenceValue = feature;
            featureMap.InsertArrayElementAtIndex(index);
            featureMap.GetArrayElementAtIndex(index).longValue = localId;

            rendererObject.ApplyModifiedPropertiesWithoutUndo();
            rendererData.SetDirty();
            EditorUtility.SetDirty(rendererData);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[StealthDetective] Installed {FeatureName} into {RendererPath}");
        }
    }
}
