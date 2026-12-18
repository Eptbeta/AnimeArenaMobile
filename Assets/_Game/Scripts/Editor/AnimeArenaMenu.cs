#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using AnimeArena.Core;
using AnimeArena.Setup;

namespace AnimeArena.EditorTools
{
    public static class AnimeArenaMenu
    {
        [MenuItem("Anime Arena/1. Asset Registry Olustur")]
        public static void CreateAssetRegistry()
        {
            const string path = "Assets/_Game/Resources/AnimeArenaAssets.asset";
            var existing = AssetDatabase.LoadAssetAtPath<AssetRegistry>(path);
            if (existing != null)
            {
                Selection.activeObject = existing;
                EditorUtility.DisplayDialog("Anime Arena", "Asset Registry zaten mevcut ve secildi:\n" + path, "Tamam");
                return;
            }
            if (!AssetDatabase.IsValidFolder("Assets/_Game/Resources"))
                AssetDatabase.CreateFolder("Assets/_Game", "Resources");

            var asset = ScriptableObject.CreateInstance<AssetRegistry>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = asset;
            EditorUtility.DisplayDialog("Anime Arena", "AnimeArenaAssets olusturuldu!\nDokulari, sesleri ve VFX efektlerini Inspector uzerinden surukleyip birakabilirsin.", "Harika");
        }

        [MenuItem("Anime Arena/2. Sahneyi Otomatik Kur")]
        public static void SetupScene()
        {
            var existing = Object.FindObjectOfType<AnimeArenaBootstrapper>();
            if (existing == null)
            {
                var go = new GameObject("AnimeArena_Bootstrapper");
                existing = go.AddComponent<AnimeArenaBootstrapper>();
            }
            var reg = AssetDatabase.LoadAssetAtPath<AssetRegistry>("Assets/_Game/Resources/AnimeArenaAssets.asset");
            if (reg != null) existing.assetRegistry = reg;
            Selection.activeObject = existing.gameObject;
            EditorUtility.DisplayDialog("Anime Arena", "Sahne hazir! Game penceresini 9:16 (1080x1920 Portrait) secip Play tusuna basman yeterli.", "Basla");
        }
    }
}
#endif
