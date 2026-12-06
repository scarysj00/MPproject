using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class QualityTierController : MonoBehaviour
{
    public TMP_Text perfText;
    public float refreshInterval = 0.5f;   // 0.5초 평균으로 표시

    float elapsed;
    int frames;

    void Start()
    {
        // Android는 targetFrameRate 기본값(-1)이면 30fps 고정 → 60으로 지정 (런타임 분기)
        if (Application.platform == RuntimePlatform.Android)
            Application.targetFrameRate = 60;

        Debug.Log($"시작 품질 레벨: {CurrentTierName()}");
    }

    // 품질 버튼에서 호출: Low → Medium → High 순환
    public void NextTier()
    {
        int next = (QualitySettings.GetQualityLevel() + 1) % QualitySettings.names.Length;
        QualitySettings.SetQualityLevel(next, true);
        elapsed = 0f;
        frames = 0;
        Debug.Log($"품질 레벨 변경: {CurrentTierName()}");
    }

    void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        frames++;
        if (elapsed < refreshInterval) return;

        float ms = elapsed * 1000f / frames;
        var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        string assetName = urp != null ? urp.name : "None";
        float scale = urp != null ? urp.renderScale : 1f;

        if (perfText != null)
        {
            perfText.text =
                $"{CurrentTierName()} | {assetName} | Scale {scale:0.00}\n" +
                $"{ms:0.0} ms ({1000f / ms:0} fps) | {SystemInfo.graphicsDeviceType} | {Screen.width}x{Screen.height}";
        }

        elapsed = 0f;
        frames = 0;
    }

    string CurrentTierName() => QualitySettings.names[QualitySettings.GetQualityLevel()];
}