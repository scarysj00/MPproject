using System.IO;
using UnityEditor;
using UnityEngine;

// 압축 비교용 2048×2048 테스트 텍스처 4장 생성 (0·1 = 알파 없음, 2·3 = 알파 있음)
public static class TestTextureGenerator
{
    const int Size = 2048;
    const string Folder = "Assets/Art/Textures/Week7";

    [MenuItem("Tools/Week7/Generate Test Textures")]
    static void Generate()
    {
        Directory.CreateDirectory(Folder);
        var pixels = new Color32[Size * Size];

        for (int i = 0; i < 4; i++)
        {
            bool withAlpha = i >= 2;
            float ox = i * 37.1f, oy = i * 91.7f;

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float n = Mathf.Clamp01(Mathf.PerlinNoise(ox + x * 0.01f, oy + y * 0.01f));
                    byte v = (byte)(n * 255f);
                    bool grid = (x % 128 < 2) || (y % 128 < 2);   // 압축 손상이 잘 보이는 가는 격자선
                    byte a = withAlpha ? (byte)(x * 255 / (Size - 1)) : (byte)255;

                    pixels[y * Size + x] = grid
                        ? new Color32(255, 255, 255, a)
                        : new Color32(v, (byte)(255 - v), (byte)(i * 60), a);
                }
            }

            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            tex.SetPixels32(pixels);
            File.WriteAllBytes($"{Folder}/T_Test_{i}.png", tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        AssetDatabase.Refresh();
        Debug.Log($"테스트 텍스처 4장 생성 완료: {Folder}");
    }
}