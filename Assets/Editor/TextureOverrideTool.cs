using UnityEditor;
using UnityEngine;

// 테스트 텍스처 폴더의 모든 텍스처에 플랫폼별 Max Size · Format 오버라이드를 일괄 적용
public static class TextureOverrideTool
{
    const string Folder = "Assets/Art/Textures/Week7";   // TestTextureGenerator가 텍스처를 만드는 폴더

    [MenuItem("Tools/Week7/Apply Platform Texture Overrides")]
    static void Apply()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
        {
            Debug.LogWarning($"{Folder} 폴더가 없습니다. Tools → Week7 → Generate Test Textures를 먼저 실행하세요.");
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Folder });
        int count = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            bool hasAlpha = importer.DoesSourceTextureHaveAlpha();

            SetOverride(importer, "Standalone", 2048, TextureImporterFormat.BC7);
            SetOverride(importer, "Android", 1024, TextureImporterFormat.ASTC_6x6);
            SetOverride(importer, "WebGL", 1024,
                hasAlpha ? TextureImporterFormat.DXT5 : TextureImporterFormat.DXT1);

            importer.SaveAndReimport();
            count++;
        }

        Debug.Log($"플랫폼 오버라이드 적용: {count}개 ({Folder})");
    }

    static void SetOverride(TextureImporter importer, string platform, int maxSize, TextureImporterFormat format)
    {
        TextureImporterPlatformSettings s = importer.GetPlatformTextureSettings(platform);
        s.name = platform;
        s.overridden = true;
        s.maxTextureSize = maxSize;
        s.format = format;
        importer.SetPlatformTextureSettings(s);
    }
}