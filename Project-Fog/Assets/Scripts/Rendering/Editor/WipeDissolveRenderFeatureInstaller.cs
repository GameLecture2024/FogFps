using StoryIsWrong.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace StoryIsWrong.RenderingEditor
{
    public static class WipeDissolveRenderFeatureInstaller
    {
        private const string RendererPath = "Assets/Settings/Renderer2D.asset";
        private const string MaterialPath = "Assets/Art/Materials/URP/WipeDissolveTransition.mat";
        private const string FeatureName = "Wipe Dissolve Transition Full Screen Pass";

        [MenuItem("StoryIsWrong/UI/FullScreen/Install Wipe Dissolve Render Feature")]
        public static void InstallFeature()
        {
            ScriptableRendererData rendererData = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(RendererPath);
            if (rendererData == null)
            {
                Debug.LogError($"Renderer data not found: {RendererPath}");
                return;
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                Debug.LogError($"Transition material not found: {MaterialPath}");
                return;
            }

            if (TryFindFullScreenFeature(rendererData, out FullScreenPassRendererFeature existingFeature))
            {
                ConfigureFullScreenFeature(existingFeature, material);
                EditorUtility.SetDirty(existingFeature);
                EditorUtility.SetDirty(rendererData);
                AssetDatabase.SaveAssets();
                Debug.Log("Updated existing Wipe Dissolve Full Screen Pass Render Feature.");
                return;
            }

            FullScreenPassRendererFeature feature = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
            feature.name = FeatureName;
            ConfigureFullScreenFeature(feature, material);

            AssetDatabase.AddObjectToAsset(feature, rendererData);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long localId);

            SerializedObject rendererObject = new SerializedObject(rendererData);
            SerializedProperty features = rendererObject.FindProperty("m_RendererFeatures");
            SerializedProperty featureMap = rendererObject.FindProperty("m_RendererFeatureMap");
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

            Debug.Log($"Installed {FeatureName} into {RendererPath}");
        }

        private static bool TryFindFullScreenFeature(ScriptableRendererData rendererData, out FullScreenPassRendererFeature feature)
        {
            foreach (ScriptableRendererFeature rendererFeature in rendererData.rendererFeatures)
            {
                if (rendererFeature is FullScreenPassRendererFeature fullScreenFeature && rendererFeature.name == FeatureName)
                {
                    feature = fullScreenFeature;
                    return true;
                }
            }

            feature = null;
            return false;
        }

        private static void ConfigureFullScreenFeature(FullScreenPassRendererFeature feature, Material material)
        {
            feature.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.BeforeRenderingPostProcessing;
            feature.fetchColorBuffer = true;
            feature.requirements = ScriptableRenderPassInput.None;
            feature.passMaterial = material;
            feature.passIndex = 0;
            feature.bindDepthStencilAttachment = false;
        }
    }
}
